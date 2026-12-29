// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

internal static partial class Program
{
    // Opt-in local comparison. No chat text, IDs or project paths in the report.
    private static void AuditSegments()
    {
        static SqliteConnection OpenLocal(string file)
        {
            var db=new SqliteConnection(new SqliteConnectionStringBuilder {
                DataSource=Path.Combine(CodexReader.Home,file),Mode=SqliteOpenMode.ReadOnly,Pooling=false
            }.ToString());
            db.Open();return db;
        }
        using var state=OpenLocal("state_5.sqlite");
        using var history=OpenLocal("thread_history_1.sqlite");
        using var index=OpenLocal("sqlite/codex.db");
        using var reader=new CodexReader(CodexReader.Home,0);
        var snapshot=reader.Poll(true)!;
        var chats=snapshot.Chats.ToDictionary(c=>c.Id);
        var active=new HashSet<string>();
        using var live=index.CreateCommand();
        live.CommandText="SELECT thread_id FROM active_chat_turns";
        using(var ids=live.ExecuteReader())while(ids.Read())active.Add(ids.GetString(0));
        using var all=state.CreateCommand();
        all.CommandText="""
            SELECT t.id,t.rollout_path,t.archived,r.last_published_turn,r.first_unread_turn,
                max(t.created_at_ms,t.updated_at_ms,t.recency_at_ms),r.revision
            FROM threads t LEFT JOIN thread_read_receipts r ON t.id=r.thread_id
            WHERE t.source='vscode' AND t.attached_thread_parent_id IS NULL
                AND t.originator IN ('Codex Desktop','codex_work_desktop')
                AND coalesce(t.thread_source,'user') IN ('user','chatgpt_handoff')
            """;
        using var latest=history.CreateCommand();
        latest.CommandText="""
            SELECT turn_id,status,started_at,completed_at FROM thread_turns
            WHERE thread_id=$key AND rollout_ordinal=(SELECT MAX(rollout_ordinal) FROM thread_turns WHERE thread_id=$key)
            """;
        var key=latest.Parameters.Add("$key",SqliteType.Text);
        var segments=new List<(string File,long Start)>();
        int regular=0,archived=0,activeCount=0,errors=0,empty=0;
        var phases=new Dictionary<Phase,int>();
        using var rows=all.ExecuteReader();
        while(rows.Read())
        {
            var id=rows.GetString(0);
            var file=Path.GetFileName(rows.GetString(1));
            var match=Regex.Match(file,@"(?<root>[\da-f-]{36})(?:_(?<segment>[\da-f-]{36}))?\.jsonl(?:\.zst)?$",RegexOptions.IgnoreCase);
            if(!match.Success||match.Groups["root"].Value!=id){errors++;continue;}
            bool split=match.Groups["segment"].Success;
            if(rows.GetBoolean(2))
            {
                if(split)archived++;
                if(chats.ContainsKey(id))errors++;
                continue;
            }
            string lookup=split?match.Groups["segment"].Value:id;
            bool running=active.Contains(id)||active.Contains(lookup);
            key.Value=lookup;
            using var last=latest.ExecuteReader();
            if(!last.Read())
            {
                if(split||running||chats.ContainsKey(id))errors++;
                else empty++;
                continue;
            }
            var turn=last.GetString(0);
            bool? read=rows.IsDBNull(3)||rows.GetString(3)!=turn?null:rows.IsDBNull(4);
            var revision=read==false?rows.GetString(6):null;
            var phase=last.GetString(1) switch {
                "inProgress" when running||rows.GetInt64(5)>snapshot.At-180000=>Phase.Running,
                "completed"=>Phase.Completed,"interrupted"=>Phase.Stopped,"failed"=>Phase.Failed,_=>Phase.Unknown
            };
            var start=last.IsDBNull(2)?0:last.GetInt64(2);
            var end=last.IsDBNull(3)?0:last.GetInt64(3);
            if(!chats.TryGetValue(id,out var chat)||chat.Turn!=turn||chat.Read!=read||chat.ReadRevision!=revision||chat.Phase!=phase||
                chat.Start!=start*1000||chat.End/1000!=end||(split&&chats.ContainsKey(lookup)))
            {errors++;continue;}
            if(running&&phase==Phase.Running)activeCount++;
            if(!split){regular++;continue;}
            phases[phase]=phases.GetValueOrDefault(phase)+1;
            // Preserve the observed filename format and timing, not real identifiers.
            int i=segments.Count;
            segments.Add((file.Replace(id,Id(i)).Replace(lookup,Id(i+100000)),start));
        }
        Console.WriteLine($"Regular={regular}, segmented={segments.Count}, archived segments excluded={archived}, empty ordinary={empty}, live={activeCount}, differences={errors}");
        Console.WriteLine(string.Join(", ",phases.Select(x=>$"{x.Key}={x.Value}")));
        Check(errors==0&&regular+segments.Count==chats.Count,
            "independent lookup matches latest turn, phase, start, end, receipt and unread revision for every projected desktop chat");
        if(segments.Count>0)ReplaySegments(segments);
    }

    // Replay all observed layouts as simultaneously active using anonymous metadata only.
    private static void ReplaySegments(List<(string File,long Start)> samples)
    {
        var root=Directory.CreateTempSubdirectory("ALsTaskPulse-segments-");
        try
        {
            Directory.CreateDirectory(Path.Combine(root.FullName,"sqlite"));
            using var db=new SqliteConnection("Data Source=:memory:");
            db.Open();
            using var cmd=db.CreateCommand();
            void Attach(string file,string schema)
            {
                cmd.CommandText="ATTACH $path AS "+schema;
                cmd.Parameters.AddWithValue("$path",Path.Combine(root.FullName,file));
                cmd.ExecuteNonQuery();cmd.Parameters.Clear();
            }
            Attach("state_5.sqlite","s");Attach("thread_history_1.sqlite","h");Attach("sqlite/codex.db","a");
            cmd.CommandText="""
                CREATE TABLE s.threads(id,name,title,cwd,updated_at_ms,recency_at_ms,created_at_ms,archived,attached_thread_parent_id,source,originator,thread_source,rollout_path);
                CREATE TABLE s.thread_read_receipts(thread_id,first_unread_turn,last_published_turn);
                CREATE TABLE h.thread_turns(thread_id,turn_id,status,started_at,completed_at,rollout_ordinal,duration_ms);
                CREATE TABLE h.thread_items(thread_id,turn_id,item_id,item_type,item_json,created_at_ms,completed_at_ms,rollout_ordinal);
                CREATE TABLE a.active_chat_turns(thread_id);
                BEGIN;
                """;
            cmd.ExecuteNonQuery();
            cmd.CommandText="""
                INSERT INTO s.threads VALUES($id,'Sample','','D:\Test',0,$start*1000,0,0,null,'vscode','Codex Desktop','user',$file);
                INSERT INTO h.thread_turns VALUES($id,'old','interrupted',1,2,900,null),($seg,'current','inProgress',$start,null,1,null);
                INSERT INTO a.active_chat_turns VALUES($id);
                """;
            for(int i=0;i<samples.Count;i++)
            {
                cmd.Parameters.AddWithValue("$id",Id(i));cmd.Parameters.AddWithValue("$seg",Id(i+100000));
                cmd.Parameters.AddWithValue("$file",samples[i].File);cmd.Parameters.AddWithValue("$start",samples[i].Start);
                cmd.ExecuteNonQuery();cmd.Parameters.Clear();
            }
            cmd.CommandText="COMMIT";cmd.ExecuteNonQuery();
            using var replay=new CodexReader(root.FullName,now);
            var t=Model();t.Apply(replay.Poll()!);
            Check(t.Running.Count==samples.Count&&t.Running.Select(c=>c.Id).ToHashSet().SetEquals(Enumerable.Range(0,samples.Count).Select(Id))
                &&t.Running.All(c=>c.Turn=="current")&&t.Unread.Count==0,
                $"all {samples.Count} simulated active segments tracked once despite stale stopped roots");
            cmd.CommandText="""
                DELETE FROM a.active_chat_turns;
                UPDATE h.thread_turns SET status='completed',completed_at=$end/1000 WHERE turn_id='current';
                UPDATE s.threads SET updated_at_ms=$end;
                INSERT INTO s.thread_read_receipts SELECT id,'current','current' FROM s.threads;
                """;
            cmd.Parameters.AddWithValue("$end",now);cmd.ExecuteNonQuery();cmd.Parameters.Clear();
            t.Apply(replay.Poll()!);t.Apply(replay.Poll(true)!);
            Check(t.Running.Count==0&&t.Unread.Count==samples.Count&&t.Visible.Count+t.Waiting.Count==samples.Count,
                $"all {samples.Count} simulated completions produce one result per chat");
            cmd.CommandText="UPDATE s.thread_read_receipts SET first_unread_turn=null";cmd.ExecuteNonQuery();
            t.Apply(replay.Poll()!);
            Check(t.Unread.Count+t.Visible.Count+t.Waiting.Count==0,"all simulated public read receipts clear their results");
        }
        finally
        {
            foreach(string file in new[]{"state_5.sqlite","thread_history_1.sqlite","sqlite/codex.db"})
                File.Delete(Path.Combine(root.FullName,file));
            Directory.Delete(Path.Combine(root.FullName,"sqlite"));root.Delete();
        }
    }
}
