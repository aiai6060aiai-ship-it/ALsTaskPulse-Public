// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Linq;

internal static partial class Program
{
    private static void ReliabilityChecks()
    {
        var a=TaskAt(1);var b=TaskAt(2);
        var done=a with{Turn="previous",Phase=Phase.Completed,Start=now-30000,End=now-20000,Read=true};
        var ask=a with{Question="q:formal",QuestionTime=now-150};
        var approval=new NotificationEvent("win:approval",Signal.Approval,now,[a.Id]);
        var generic=new NotificationEvent("win:generic",Signal.Input,now,["Input required"]);
        var t=Model();
        t.Apply(Snap([ask]));
        t.Apply(Snap([a with{Phase=Phase.Unknown}]));
        Check(t.Requests.Single().Key==ask.Question&&!t.Log.Dismissed.ContainsKey(ask.Question!),
            "unknown phase does not resolve or dismiss an unanswered question");
        t.Apply(Snap([ask]));
        t.Dismiss(t.Requests.Single(),now);t.AddWindows(approval);
        Check(t.Requests.Single().Type==Signal.Approval,"dismissing an input cannot silence a later approval");
        t.Apply(Snap([a with{LastReply=now+20}]));
        Check(t.Requests.Single().Type==Signal.Approval,"a reply cannot clear a separate approval");
        foreach(var label in new[]{a.Id,a.Name})
        {
            t=Model();t.Apply(Snap([done,b]));t.AddWindows(approval with{Labels=[label]});
            Check(!t.Requests.Any(),"an early named toast never falls through to an unrelated live chat");
            t.Apply(Snap([a,b],now+400));t.AddWindows(approval);
            Check(t.Requests.Single() is {Type:Signal.Approval} n&&n.ChatId==a.Id&&n.Turn==a.Turn,
                "early approval attaches once by ID or exact title after history arrives");
        }
        foreach(var late in new[]{false,true})
        {
            t=Model();t.Apply(Snap([done,b]));
            t.AddWindows(approval with{Time=late?done.End-1:now});
            t.Apply(Snap([a,b],late?now+100:now+20000));
            Check(!t.Requests.Any(),"a stale or expired notification cannot follow the chat into its successor");
        }
        foreach(bool osFirst in new[]{true,false})
        {
            t=Model();t.Apply(Snap([osFirst?a:ask,b]));t.AddWindows(generic);t.Apply(Snap([ask,b]));
            Check(t.Requests.Single().Key==ask.Question,"one question across two active chats in either delivery order");
            t.Apply(Snap([a with{LastReply=now+100},b]));t.Apply(Snap([a with{Phase=Phase.Stopped},b]));
            Check(!t.Requests.Any(),"an answered question cannot leave a candidate on the unrelated chat");
        }
        t=Model();t.Apply(Snap([ask,b]));t.AddWindows(generic with{Labels=[b.Id]});
        Check(t.Requests.Count()==2,"an identified input for another task must not be merged");
        t=Model();t.Apply(Snap([ask,b]));t.AddWindows(generic with{Time=now+5000});
        Check(t.Requests.Count()==2,"a distinct event outside the correlation window is retained");
        t=Model();t.Apply(Snap([a,b]));t.AddWindows(generic);
        t.Apply(Snap([ask with{Phase=Phase.Completed,End=now},b]));
        Check(t.Requests.Single().Key==ask.Question,"a formal final question replaces the anonymous toast before filtering live candidates");
        t=Model();t.Apply(Snap([done with{SegmentId=Id(901)},b]));
        t.AddWindows(approval with{Labels=[Id(901)]});t.Apply(Snap([a with{SegmentId=Id(902)},b]));
        Check(!t.Requests.Any(),"a toast naming the old segment cannot follow a rollover");
        t=Model();t.Apply(Snap([a with{Turn=Chat.PendingTurn(a.Id),Start=now+500}]));
        t.AddWindows(approval);t.Apply(Snap([a],now+800));
        Check(t.Requests.Single().Turn==a.Turn,"late placeholder timestamp yields to the actual start of a new turn");
        t=Model();t.Apply(Snap([done]));
        var dir=Path.Combine(Dir,Guid.NewGuid().ToString("N"));var store=new Store(dir);
        store.Save("tracking.json",t.Log);store.Flush();
        t=new Tracker(new(),new Store(dir).Load<Journal>("tracking.json"));
        t.Apply(Snap([done with{Read=null}]));
        Check(t.Unread.Count==0&&t.Chats[a.Id].Read==true,"positive receipt survives a real journal reload");
        t.Apply(Snap([done with{Read=false}]));t.Apply(Snap([done with{Read=null}]));
        Check(t.Unread.Count==1,"an explicit unread revokes the stored positive receipt");
        t.Apply(Snap([done]));t.Apply(Snap([done with{Turn="another",Read=null}]));
        Check(t.Unread.Count==1,"a different turn cannot inherit a persisted receipt");
        const string family=CodexNotifications.Family;
        Check(CodexNotifications.Classify(family,["整理已完成的项目","Codex 需要你的批准"])==Signal.Approval,
            "a past-tense title cannot mask the actionable body");
        Check(CodexNotifications.Classify(family,["This task doesn't require approval."])==null&&
              CodexNotifications.Classify(family,["We don’t need your input"])==null,
            "negative contractions in English cannot request input or approval");
        ReliabilityDatabase();
    }
    private static void ReliabilityDatabase()
    {
        var path=Path.Combine(Dir,Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(path,"sqlite"));
        using var db=new SqliteConnection("Data Source=:memory:;Pooling=false");db.Open();
        void Sql(string sql)
        {
            using var cmd=db.CreateCommand();cmd.CommandText=sql;cmd.ExecuteNonQuery();
        }
        void Attach(string file,string schema)
        {
            using var cmd=db.CreateCommand();cmd.CommandText="ATTACH $file AS "+schema;
            cmd.Parameters.AddWithValue("$file",Path.Combine(path,file));cmd.ExecuteNonQuery();
        }
        Attach("state_5.sqlite","s");Attach("thread_history_1.sqlite","h");Attach("sqlite/codex.db","a");
        var id=Id(1);var other=Id(2);long old=now-600000;
        Sql($"""
            CREATE TABLE s.threads(id,name,title,cwd,updated_at_ms,recency_at_ms,created_at_ms,archived,attached_thread_parent_id,source,originator,thread_source);
            CREATE TABLE s.thread_read_receipts(thread_id,first_unread_turn,last_published_turn);
            CREATE TABLE a.active_chat_turns(thread_id);
            CREATE TABLE h.thread_turns(thread_id,turn_id,status,started_at,completed_at,rollout_ordinal,duration_ms);
            CREATE TABLE h.thread_items(thread_id,turn_id,item_id,item_type,item_json,created_at_ms,completed_at_ms,rollout_ordinal,updated_at_ordinal);
            INSERT INTO s.threads VALUES ('{id}','A','','D:/Test',{now},{now},0,0,null,'vscode','Codex Desktop','user'),
              ('{other}','B','','D:/Test',{old},{old},0,0,null,'vscode','Codex Desktop','user');
            INSERT INTO s.thread_read_receipts VALUES ('{other}',null,'done');
            INSERT INTO h.thread_turns VALUES ('{other}','done','completed',{old/1000-60},{old/1000},1,null);
            INSERT INTO a.active_chat_turns VALUES ('{id}');
            """);
        using var r=new CodexReader(path,old-70000);
        var t=Model();
        Chat Read()
        {
            var snap=r.Poll()!;t.Apply(snap);return snap.Chats.Single(c=>c.Id==id);
        }
        Check(Read().Turn==Chat.PendingTurn(id),"ordinary active chat gets a placeholder before its first history row");
        Sql($"INSERT INTO h.thread_turns VALUES ('{id}','old','completed',{old/1000-100},{old/1000},1,null)");
        Check(Read().Turn==Chat.PendingTurn(id)&&t.Visible.Count==0,"old completion is hidden while a newer active turn syncs");
        t.AddWindows(new("win:early",Signal.Approval,now,[id]));
        Sql($"INSERT INTO h.thread_turns VALUES ('{id}','run','inProgress',{now/1000},null,2,null)");
        Check(Read().Turn=="run"&&t.Requests.Single().Turn=="run","ordinary chat binds the approval to its projected turn");
        t.Dismiss(t.Requests.Single(),now);
        Sql($$"""
            INSERT INTO h.thread_items VALUES ('{{id}}','run','ask','agentMessage','{"questions":[{}]}',{{now}},null,3,3),
             ('{{id}}','run','quote','userMessage','{"content":[{"text":"Explain <send_user_message_question_reply>example</send_user_message_question_reply> please"}]}',{{now+1}},null,4,4);
            """);
        var sample=r.Poll()!;t.Apply(sample);
        Check(sample.Inspected==1&&t.Requests.Single().Type==Signal.Input,"quoted tags are prose and unrelated acknowledged chats stay cached");
        Sql($"UPDATE s.threads SET updated_at_ms={old},recency_at_ms={old} WHERE id='{id}';DELETE FROM a.active_chat_turns");
        Check(Read().Phase==Phase.Unknown&&t.Requests.Count()==1,"an index outage cannot dismiss the unanswered prompt");
        using(var resume=new CodexReader(path,now-5000,[id]))
            Check(resume.Poll()!.Chats.Single().Id==id,"resume includes an older pending chat even with the index unavailable");
        Sql($"INSERT INTO a.active_chat_turns VALUES ('{id}')");
        Check(Read().Phase==Phase.Running&&t.Requests.Count()==1&&t.Running.Count==0,"index recovery leaves a single actionable row");
        Sql($$"""
            INSERT INTO h.thread_items VALUES ('{{id}}','run','reply','userMessage','{"content":[{"text":"\u003csend_user_message_question_reply\u003eok\u003c/send_user_message_question_reply\u003e"}]}',{{now+2}},null,5,5);
            """);
        Check(Read().LastReply==now+2&&!t.Requests.Any(),"a JSON-escaped standalone reply is recognized");
        Sql($"UPDATE h.thread_turns SET status='completed',completed_at={now/1000} WHERE turn_id='run';UPDATE s.threads SET recency_at_ms={now+2000} WHERE id='{id}'");
        Check(Read().Phase==Phase.Completed,"an index entry lingering after a known running turn cannot hide its completion");
        Sql($$"""
            INSERT INTO h.thread_items VALUES ('{{other}}','done','new','agentMessage','{"questions":[{}]}',{{now+5}},null,3,3);
            """);
        Check(r.Poll()!.Chats.Single(c=>c.Id==other).Question!=null,"a new history item invalidates an acknowledged cached turn");
    }
}
