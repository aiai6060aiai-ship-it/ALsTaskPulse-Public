// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;

internal static partial class Program
{
    private static void ProjectReviewChecks()
    {
        static Tracker Reload(Tracker t)=>new(t.Options,JsonSerializer.Deserialize<Journal>(JsonSerializer.Serialize(t.Log))!);
        long at=Clock.Now;
        var a=TaskAt(1);var b=TaskAt(2);
        var reply=a with{LastReply=at+250};
        var input=new NotificationEvent("win:ask",Signal.Input,at,["Input required"]);
        foreach(bool identified in new[]{true,false})
        {
            var t=Model();t.Apply(Snap([a],at));
            t.AddWindows(identified?input with{Labels=[a.Id]}:input);
            Check(t.Requests.Single().Candidates.SequenceEqual([a.Id]),"single candidate before reply, named="+identified);
            t.Apply(Snap([reply],at+500));
            Check(!t.Requests.Any()&&t.Running.Count==1,"reply clears input even if the question never appeared in history, named="+identified);
            t=Reload(t);t.Apply(Snap([reply],at+30000));
            Check(!t.Requests.Any(),"answered prompt stays gone across restart, named="+identified);
        }
        {
            var t=Model();t.Apply(Snap([a,b],at));t.AddWindows(input);
            t.Apply(Snap([reply,b],at+500));
            Check(t.Requests.Single().Candidates.SequenceEqual([b.Id]),"only unanswered candidates remain");
            t=Reload(t);t.Apply(Snap([reply,b with{LastReply=at+650}],at+750));
            Check(!t.Requests.Any(),"last candidate answered after restart");
        }
        {
            var t=Model();t.Apply(Snap([],at));t.AddWindows(input);
            t.Tick(at+15000);
            Check(t.Requests.Count()==1,"late projection has its full matching interval");
            var restored=Reload(t);
            var before=t.ContentRevision;t.Tick(at+15001);
            Check(!t.Requests.Any()&&t.ContentRevision>before&&t.Log.Processed.ContainsKey(input.Key),
                "never matched request expires even without a new database snapshot");
            restored.Apply(Snap([a],at+86400000));
            Check(!restored.Requests.Any()&&restored.Running.Count==1,"expired request cannot be rebound on restart");
            t=Model();t.Apply(Snap([],at));t.AddWindows(input);
            t.Apply(Snap([a],at+14000));t.Tick(at+90000);
            Check(t.Requests.Single().Candidates.Length==1,"live candidates do not time out");
            t.Apply(Snap([a with{Question="q:ask",QuestionTime=at}],at+90000));
            t.Tick(at+86400000);
            Check(t.Requests.Single().Key=="q:ask","formal question survives overnight");
        }
        {
            var t=Model();t.Apply(Snap([a],at));
            var events=new AttentionEvents(t);
            var one=new NotificationEvent("win:1",Signal.Approval,at,[a.Id,"Approval required for A"]);
            var two=new NotificationEvent("win:2",Signal.Approval,at+60000,[a.Id,"Approval required for B"]);
            t.AddWindows(one);var old=t.Requests.Single();
            Check(events.Observe()==Signal.Approval,"first approval signals");
            t.AddWindows(one);Check(events.Observe()==null,"redelivery of the same approval is silent");
            t.AddWindows(two);t.AddWindows(two);
            Check(events.Observe()==Signal.Approval&&t.Requests.Count()==2&&t.Log.Processed.Count==2,
                "different approval keys remain separate on the same turn");
            t=Reload(t);t.Apply(Snap([reply],at+61000));t.Dismiss(old,at+62000);
            Check(t.Requests.Single().Key==two.Key&&t.Running.Count==0,"reply and dismissing first do not hide second approval");
            t.Apply(Snap([a with{Phase=Phase.Completed,End=at+63000,Read=false}],at+64000));
            Check(!t.Requests.Any()&&t.Unread.Count==1,"completion clears remaining approvals");
            t=Model();t.Apply(Snap([a],at));t.AddWindows(one);
            t.AddWindows(two with{Time=at+300,Labels=["Approval required"]});
            Check(t.Requests.Count()==2,"anonymous approval is independent from another identified approval");
        }
        {
            var t=Model();t.Apply(Snap([a,b],at));t.Move(b.Id,a.Id);
            t.Apply(Snap([a with{Phase=Phase.Unknown},b with{Phase=Phase.Unknown}],at+200000) with{HasActiveIndex=false});
            Check(!t.Running.Any()&&t.Log.Order.SequenceEqual([b.Id,a.Id])&&t.Log.Observed.Count==2,
                "index outage hides unverified rows while retaining order and previous observation");
            t=Reload(t);t.Apply(Snap([a,b],at+202000));
            Check(t.Running.SequenceEqual([b,a]),"order survives full outage and restart");
            t.Apply(Snap([a,b with{Phase=Phase.Unknown}],at+203000));
            Check(t.Running.SequenceEqual([a]),"partial outage shows only active tasks");
            t.Apply(Snap([a,b],at+204000));
            Check(t.Running.SequenceEqual([b,a]),"partial recovery restores existing slots");
            t.Apply(Snap([a,b with{Phase=Phase.Stopped}],at+205000));
            Check(t.Log.Order.SequenceEqual([a.Id]),"confirmed end releases the old slot");
        }
        Signal? Kind(params string[] lines)=>CodexNotifications.Classify(CodexNotifications.Family,lines);
        foreach(var label in new[]{"No further approval required.","No additional input required.","No more permission needed.",
            "不用等待你的回复。","不必等待你的回答。","The task is complete. No further input required.","请检查等待回复的样式"})
            Check(Kind(label)==null,"non-actionable wording ignored: "+label);
        Check(Kind("等待回复")==Signal.Input&&Kind("Codex · 正在等待选择。")==Signal.Input,"short Chinese status requests");
        Check(Kind("项目一","需要授权")==Signal.Approval&&Kind("Approval required","No additional input required.")==null,
            "body and trailing cancellation rules");
        OptionalIndexCheck();
    }

    private static void OptionalIndexCheck()
    {
        string path=Path.Combine(Dir,Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(path,"sqlite"));
        SqliteConnection Writer(string file)
        {
            var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=Path.Combine(path,file),Pooling=false}.ToString());
            c.Open();return c;
        }
        static void Sql(SqliteConnection c,string sql){using var cmd=c.CreateCommand();cmd.CommandText=sql;cmd.ExecuteNonQuery();}
        string id=Id(2);
        using var state=Writer("state_5.sqlite");using var history=Writer("thread_history_1.sqlite");
        using var index=Writer("sqlite/codex.db");
        Sql(state,$"""
            CREATE TABLE threads(id,name,title,cwd,updated_at_ms,recency_at_ms,created_at_ms,archived,attached_thread_parent_id,source,originator,thread_source);
            CREATE TABLE thread_read_receipts(thread_id,first_unread_turn,last_published_turn,revision);
            INSERT INTO threads VALUES ('{id}','A','','D:/Test',{now},{now},0,0,null,'vscode','Codex Desktop','user');
            """);
        Sql(history,$"""
            CREATE TABLE thread_turns(thread_id,turn_id,status,started_at,completed_at,rollout_ordinal,duration_ms);
            CREATE TABLE thread_items(thread_id,turn_id,item_id,item_type,item_json,created_at_ms,completed_at_ms,rollout_ordinal,updated_at_ordinal);
            INSERT INTO thread_turns VALUES ('{id}','test','inProgress',{now/1000-5},null,1,null);
            """);
        Sql(index,$"CREATE TABLE active_chat_turns(thread_id);INSERT INTO active_chat_turns VALUES ('{id}');");
        using var reader=new CodexReader(path,now-10000);
        var t=Model();var first=reader.Poll()!;
        t.Apply(first);
        Check(first.HasActiveIndex&&t.Running.Count==1,"optional index initially available");
        t.AddWindows(new("win:between",Signal.Input,now,["Input required"]));
        Sql(history,$$"""
            INSERT INTO thread_items VALUES ('{{id}}','test','first','agentMessage','{"questions":[{"id":"ask"}]}',{{now}},null,1,1);
            INSERT INTO thread_items VALUES ('{{id}}','test','reply','userMessage','{"text":"<send_user_message_question_reply>test</send_user_message_question_reply>"}',{{now+1}},null,2,2);
            """);
        t.Apply(reader.Poll()!);
        Check(t.Chats[id].LastReply>now&&!t.Requests.Any(),"paired question and answer projected in the same poll clear the anonymous notification");
        Sql(state,$"INSERT INTO thread_read_receipts VALUES ('{id}','test','test','r1')");
        Sql(history,$"UPDATE thread_turns SET status='completed',completed_at={now/1000}");
        Sql(index,"BEGIN EXCLUSIVE;");
        try
        {
            var result=reader.Poll()!;t.Apply(result);
            Check(!result.HasActiveIndex&&t.Running.Count==0&&t.Unread.Count==1&&t.Visible.Count==1,
                "completion arrives while the optional index is exclusively locked");
            Sql(state,"UPDATE thread_read_receipts SET first_unread_turn=NULL,revision='r2'");
            var read=reader.Poll()!;t.Apply(read);
            Check(!read.HasActiveIndex&&!t.Unread.Any()&&!t.Visible.Any(),"read receipts keep moving during index backoff");
        }
        finally{Sql(index,"ROLLBACK;");}
        var restored=reader.Poll(true)!;t.Apply(restored);
        Check(restored.HasActiveIndex&&!t.Unread.Any()&&!t.Visible.Any(),"index recovery does not repeat old results");
    }
}
