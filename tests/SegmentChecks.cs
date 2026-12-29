// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Linq;

internal static partial class Program
{
    private static void SegmentChecks()
    {
        var path=Path.Combine(Dir,Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(path,"sqlite"));
        SqliteConnection Db(string file)
        {
            var db=new SqliteConnection($"Data Source={Path.Combine(path,file)};Pooling=false");
            db.Open();return db;
        }
        static void Run(SqliteConnection db,string sql)
        {
            using var cmd=db.CreateCommand();cmd.CommandText=sql;cmd.ExecuteNonQuery();
        }
        using var state=Db("state_5.sqlite");
        using var history=Db("thread_history_1.sqlite");
        using var index=Db("sqlite/codex.db");
        string id=Id(1),first=Id(101),second=Id(102),third=Id(103);
        long old=now-600000,started=old/1000;
        // The original thread has stopped. Each segment starts a new ordinal sequence.
        Run(state,$"""
            CREATE TABLE threads(id,name,title,cwd,updated_at_ms,recency_at_ms,created_at_ms,archived,attached_thread_parent_id,source,originator,thread_source,rollout_path);
            CREATE TABLE thread_read_receipts(thread_id,first_unread_turn,last_published_turn,revision);
            INSERT INTO threads VALUES ('{id}','长会话','','\\?\D:\测试项目',{old},{old},0,0,null,'vscode','Codex Desktop','user',
                '\\?\C:\Fixtures\sessions\rollout-2024-01-01T00-00-00-{id}_{first}.jsonl');
            INSERT INTO thread_read_receipts VALUES ('{id}',null,'old','stale');
            """);
        Run(index,$"CREATE TABLE active_chat_turns(thread_id);INSERT INTO active_chat_turns VALUES ('{id}')");
        Run(history,$"""
            CREATE TABLE thread_turns(thread_id,turn_id,status,started_at,completed_at,rollout_ordinal,duration_ms);
            CREATE TABLE thread_items(thread_id,turn_id,item_id,item_type,item_json,created_at_ms,completed_at_ms,rollout_ordinal);
            INSERT INTO thread_turns VALUES
                ('{id}','old','interrupted',{started-100},{started-90},9999,null),
                ('{first}','current','inProgress',{started},null,2,null),
                ('{second}','next','inProgress',{started+25},null,1,null);
            """);
        using var reader=new CodexReader(path,now-5000);
        var tracker=Model();
        Chat Poll()
        {
            var snapshot=reader.Poll(true)!;
            tracker.Apply(snapshot);
            return snapshot.Chats.Single();
        }
        var chat=Poll();
        Check(chat.Turn=="current"&&chat.Phase==Phase.Running&&chat.Start==started*1000,
            "segmented running turn beats stopped root even with a lower ordinal");
        Check(chat.Id==id&&chat.Project=="测试项目"&&chat.Name=="长会话"&&chat.Read==null&&
            tracker.Running.Single().Key==id+"/current"&&WindowsServices.ThreadUri(chat.Id).AbsoluteUri.EndsWith(id),
            "display, order, key and chat link use the public thread ID");
        Check(reader.Poll()==null,"segmented reader idles between database changes");
        Run(history,$$"""
            INSERT INTO thread_items VALUES ('{{first}}','current','ask','agentMessage','{"questions":[1]}',{{old+1}},null,3),
                ('{{id}}','current','wrong','userMessage','{"text":"send_user_message_question_reply"}',{{old+2}},null,4);
            """);
        chat=Poll();
        Check(chat.Question=="q:"+id+"/ask"&&tracker.Requests.Single().ChatId==id&&tracker.Running.Count==0,
            "pending question reads segment items but retains public identity");
        Run(history,$$"""INSERT INTO thread_items VALUES ('{{first}}','current','reply','userMessage','{"text":"send_user_message_question_reply"}',{{old+3}},null,5)""");
        chat=Poll();
        Check(chat.Question==null&&chat.LastReply==old+3&&!tracker.Requests.Any()&&tracker.Running.Single().Id==id,
            "segment reply clears just its pending question");
        tracker.AddWindows(new("win:segment",Signal.Approval,now,[id]));
        Check(tracker.Requests.Single().Turn=="current","approval matches the public chat ID");
        tracker.Dismiss(tracker.Requests.Single(),now);
        Run(history,$"UPDATE thread_turns SET status='completed',completed_at={now/1000} WHERE thread_id='{first}'");
        Run(index,"DELETE FROM active_chat_turns");
        Run(state,$"UPDATE threads SET updated_at_ms={now};UPDATE thread_read_receipts SET last_published_turn='current',first_unread_turn='current',revision='v1'");
        chat=Poll();
        Check(chat.Phase==Phase.Completed&&chat.Read==false&&tracker.Unread[id].Turn=="current"&&
            tracker.Visible.Single().Event.ChatId==id,"segment completion has one unread result and one notification");
        Check(chat.ReadRevision=="v1"&&CodexReader.Receipt(path,chat)==(false,"v1"),"segment receipt uses public ID and exact published revision");
        Poll();
        Check(tracker.Visible.Count==1,"polling a completed segment cannot duplicate the notification");
        Run(state,"UPDATE thread_read_receipts SET first_unread_turn=null");
        Check(Poll().Read==true&&tracker.Unread.Count==0&&tracker.Visible.Count==0,"public receipt acknowledges segment completion");

        // A state-only rollover must invalidate even a hot completed cache with the same receipt.
        Run(state,$"UPDATE threads SET updated_at_ms={old}");
        using var wide=new CodexReader(path,old-5000);
        Check(wide.Poll()!.Chats.Single().Turn=="current"&&wide.Poll(true)!.Inspected==0,
            "stable completed segment is cached");
        Run(state,"UPDATE thread_read_receipts SET first_unread_turn='current',revision='v2'");
        Check(wide.Poll()!.Chats.Single().ReadRevision=="v2","cached segment refreshes its displayed read revision");
        Run(state,$"UPDATE threads SET rollout_path='D:/data/rollout-{id}_{second}.jsonl.zst'");
        chat=wide.Poll()!.Chats.Single();
        Check(chat.Turn=="next"&&chat.Read==null&&chat.ReadRevision==null&&chat.Phase==Phase.Unknown,
            "state-only segment change drops the cache and does not revive stale activity");
        Run(index,$"INSERT INTO active_chat_turns VALUES ('{second}')");
        Check(Poll().Phase==Phase.Running&&tracker.Running.Single().Id==id,
            "a segment-indexed live signal also resolves to the public chat");
        Run(index,"DELETE FROM active_chat_turns");
        Run(state,$"UPDATE threads SET updated_at_ms={now}");
        Check(Poll().Phase==Phase.Running,"a recent segmented turn can run without an active index entry");
        Run(index,$"INSERT INTO active_chat_turns VALUES ('{id}')");
        Check(Poll().Turn=="next"&&tracker.Running.Single().Id==id&&tracker.Unread.Count==0,
            "rollover while open tracks only the current segment");
        Run(state,$"UPDATE threads SET rollout_path='rollout-{id}_{third}.jsonl',recency_at_ms={now-1000}");
        chat=Poll();
        Check(chat.Phase==Phase.Running&&chat.Start==now-1000&&chat.Read==null&&chat.Turn!="old"&&
            tracker.Running.Single().Id==id,"active segment awaiting projection never inherits a terminal row");
        tracker.AddWindows(new("win:early",Signal.Approval,now,[id]));
        Run(history,$"INSERT INTO thread_turns VALUES ('{third}','newest','inProgress',{now/1000},null,1,null)");
        Check(Poll().Turn=="newest"&&tracker.Log.Order.SequenceEqual([id])&&tracker.Visible.Count==0,
            "history catches up without duplicate rows or a spurious completion");
        Check(tracker.Requests.SingleOrDefault()?.Turn=="newest"&&tracker.Running.Count==0,
            "an approval received during the projection gap stays with the same segment");
        Check(!tracker.Chats[id].MatchesRequest(Chat.PendingTurn(second),now)&&
            !tracker.Chats[id].MatchesRequest(Chat.PendingTurn(third),now-2000),
            "a pending approval cannot cross segments or move to a later turn");
        tracker.Dismiss(tracker.Requests.Single(),now);
        tracker.AddWindows(new("win:segment-id",Signal.Approval,now,[third]));
        Check(tracker.Requests.Single().ChatId==id,"a notification naming the segment opens the public chat");
        Run(history,$"UPDATE thread_turns SET status='failed',completed_at={now/1000} WHERE thread_id='{third}'");
        Check(Poll().Phase==Phase.Failed&&tracker.Visible.Single().Event.Type==Signal.Error&&tracker.Unread.Count==0,
            "failure of the current segment is reported as failure");
        Run(history,$"UPDATE thread_turns SET status='interrupted' WHERE thread_id='{third}'");
        Check(Poll().Phase==Phase.Stopped&&tracker.Visible.Count==0&&!tracker.Requests.Any(),
            "interrupted segments produce no success or pending result");
        Run(state,$"UPDATE threads SET rollout_path='rollout-{id}_{Id(104)}.jsonl',updated_at_ms={now}");
        Run(index,"DELETE FROM active_chat_turns");
        Check(reader.Poll()!.Chats.Count==0,"an empty inactive segment cannot replay the old result");
        foreach(string pathSql in new[]{"NULL",$"'rollout-{id}.jsonl'",$"'rollout-{Id(4)}_{first}.jsonl'",
            $"'rollout-{id}_bad.jsonl'",$"'D:/dir-{id}_{first}.jsonl/rollout-{id}.jsonl'",$"'rollout-{id}_{first}.jsonl.bak'"})
        {
            Run(state,$"UPDATE threads SET rollout_path={pathSql}");
            Check(Poll().Turn=="old","ordinary, missing or unrelated path keeps the root lookup: "+pathSql);
        }
        Run(index,$"INSERT INTO active_chat_turns VALUES ('{id}')");
        Run(state,$"UPDATE threads SET rollout_path='rollout-{id}_{first}.jsonl',archived=1");
        Check(reader.Poll()!.Chats.Count==0,"archived segmented chat stays excluded");
        Run(state,$"UPDATE threads SET archived=0,attached_thread_parent_id='{Id(9)}'");
        Check(reader.Poll()!.Chats.Count==0,"segmented subagent stays excluded");
    }
}
