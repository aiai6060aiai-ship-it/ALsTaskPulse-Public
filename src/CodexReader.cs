// SPDX-License-Identifier: MPL-2.0
using Microsoft.Data.Sqlite;

namespace ALsTaskPulse;

internal sealed record HistoryChat(string Id,string Name,HistoryProject Project,long Updated);

internal sealed class CodexReader(string home,long since,IEnumerable<string>? resume=null) : IDisposable
{
    public static string Home => Environment.GetEnvironmentVariable("CODEX_HOME") is {Length:>0} custom
        ? custom : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".codex");
    private SqliteConnection? state,history,index;
    private bool hasRolloutPath,hasReadRevision;
    private long refresh,checkIndex;
    private long cachedHistoryVersion=-1;
    private string versions="";
    private sealed record Cached(string HistoryId,Chat Value,string Stamp,long CheckedAt);
    private readonly Dictionary<string,Cached> completed=new();
    private string stamp="";
    // Also inspect tasks that were already running before the first launch during
    // a temporary loss of active_chat_turns. Archived rows are still excluded.
    private HashSet<string> watching=new(resume??[]);
    private readonly Dictionary<string,string> indexedTurns=new();
    private static SqliteConnection Open(string path)
    {
        var c=new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource=path,Mode=SqliteOpenMode.ReadOnly,Cache=SqliteCacheMode.Private,Pooling=false,DefaultTimeout=1
        }.ToString());
        try
        {
            c.Open();
            using var q=c.CreateCommand();q.CommandText="PRAGMA query_only=ON";q.ExecuteNonQuery();
            return c;
        }
        catch { c.Dispose();throw; }
    }
    private static long Version(SqliteConnection? c)
    {
        if(c==null)return -1;
        using var q=c.CreateCommand();q.CommandText="PRAGMA data_version";return (long)q.ExecuteScalar()!;
    }
    internal static (bool? Read,string? Revision) Receipt(string home,Chat item)
    {
        // A completed history row can appear before its receipt is published.
        // Never take a revision from another turn in the same chat.
        using var db=Open(Path.Combine(home,"state_5.sqlite"));
        using var query=Command(db,"""
            SELECT r.first_unread_turn IS NULL,r.revision
            FROM thread_read_receipts r JOIN threads t ON t.id=r.thread_id
            WHERE t.id=$id AND t.archived=0 AND r.last_published_turn=$turn
            ""","$id","$turn");
        query.Parameters[0].Value=item.Id;query.Parameters[1].Value=item.Turn;
        using var row=query.ExecuteReader();
        if(!row.Read())return (null,null);
        return (row.GetBoolean(0),row.IsDBNull(1)?null:row.GetString(1));
    }
    private static SqliteCommand Command(SqliteConnection c,string text,params string[] keys)
    {
        var cmd=c.CreateCommand();cmd.CommandText=text;
        foreach(var k in keys)cmd.Parameters.Add(k,SqliteType.Text);
        cmd.Prepare();return cmd;
    }
    private const string DesktopChats="""
        t.archived=0 AND t.attached_thread_parent_id IS NULL AND t.source='vscode'
          AND t.originator IN ('Codex Desktop','codex_work_desktop') AND coalesce(t.thread_source,'user') IN ('user','chatgpt_handoff')
        """;
    private const string ChatColumns="""
        t.id,substr(coalesce(nullif(trim(t.name),''),t.title,''),1,180),coalesce(t.cwd,''),
        max(coalesce(t.updated_at_ms,0),coalesce(t.recency_at_ms,0),coalesce(t.created_at_ms,0)) AS last_activity
        """;
    private static string Title(string raw)
    {
        var title=raw.Split(['\r','\n'],2)[0].Trim();
        return title.Length==0||title.StartsWith("# AGENTS.md")?"未命名聊天":title;
    }
    private static string Project(string path)=>Path.GetFileName(path.TrimEnd('\\','/'));

    // A history lookup is independent of FirstSeen, receipts and the active turn
    // cache. Even a rolled-over thread has exactly one public ID here.
    internal static List<HistoryChat> ReadHistory(string home)
    {
        using var db=Open(Path.Combine(home,"state_5.sqlite"));
        var projects=new HistoryProjects(db,home);
        using var query=Command(db,$"""
            SELECT {ChatColumns},{(projects.HasProjectId?"t.project_id":"NULL")}
            FROM threads t WHERE {DesktopChats}
            ORDER BY last_activity DESC,t.id DESC
            """);
        using var rows=query.ExecuteReader();
        var result=new List<HistoryChat>();
        while(rows.Read())
        {
            if(rows.IsDBNull(0)||!Guid.TryParseExact(rows.GetString(0),"D",out var id)||id==Guid.Empty)continue;
            var key=id.ToString("D");
            var project=projects.Resolve(key,rows.GetString(2),rows.IsDBNull(4)?null:rows.GetString(4));
            result.Add(new(key,Title(rows.GetString(1)),project,rows.GetInt64(3)));
        }
        return result;
    }
    private static string HistoryStamp(SqliteConnection db)
    {
        using var columns=Command(db,"SELECT 1 FROM pragma_table_info('thread_items') WHERE name='updated_at_ordinal'");
        var edits=columns.ExecuteScalar()==null?"NULL":
            "(SELECT max(i.updated_at_ordinal) FROM thread_items i WHERE i.thread_id=h.thread_id AND i.turn_id=h.turn_id)";
        return $"""
            json_array(h.turn_id,h.status,h.started_at,h.completed_at,h.duration_ms,
              (SELECT max(i.rollout_ordinal) FROM thread_items i WHERE i.thread_id=h.thread_id AND i.turn_id=h.turn_id),
              {edits})
            """;
    }
    private void RevalidateHistory(long now)
    {
        // A write to one chat changes data_version for the entire database.
        // Compare indexed metadata in one batch before decoding any message JSON.
        // Re-read unacknowledged turns and questions, including late replies.
        Dictionary<string,string> keys=new();
        foreach(var (id,c) in completed.ToArray())
        {
            if(c.Value.Read!=true||c.Value.Question!=null||now-c.CheckedAt>=60000)
                completed.Remove(id);
            else keys[id]=c.HistoryId;
        }
        if(keys.Count==0)return;
        using var query=Command(history!,$"""
            SELECT batch.key,(SELECT {stamp} FROM thread_turns h
              WHERE h.thread_id=batch.value ORDER BY h.rollout_ordinal DESC LIMIT 1)
            FROM json_each($keys) batch
            ""","$keys");
        query.Parameters[0].Value=JsonSerializer.Serialize(keys);
        using var rows=query.ExecuteReader();
        while(rows.Read())
        {
            var id=rows.GetString(0);
            if(rows.IsDBNull(1)||rows.GetString(1)!=completed[id].Stamp)completed.Remove(id);
        }
    }
    // A chat keeps its public ID across rollovers. Only the history tables use the
    // segment UUID in rollout-<timestamp>-<chat>_<segment>.jsonl[.zst].
    private static string HistoryId(string id,string path)
    {
        var name=Path.GetFileName(path.AsSpan());
        if(name.EndsWith(".zst",StringComparison.OrdinalIgnoreCase))name=name[..^4];
        if(!name.EndsWith(".jsonl",StringComparison.OrdinalIgnoreCase))return id;
        var stem=name[..^6];
        int split=stem.LastIndexOf('_');
        int start=split-id.Length;
        if(start<0 || (start>0&&stem[start-1]!='-') || !stem[start..split].Equals(id,StringComparison.OrdinalIgnoreCase))
            return id;
        var suffix=stem[(split+1)..];
        return suffix.Length==36&&Guid.TryParseExact(suffix,"D",out var key)&&key!=Guid.Empty
            ?key.ToString("D"):id;
    }
    public Snapshot? Poll(bool force=false)
    {
        try{return Read(force);}
        catch{Dispose();throw;}
    }
    private Snapshot? Read(bool force)
    {
        long now=Clock.Now;
        if(state==null)
        {
            state=Open(Path.Combine(home,"state_5.sqlite"));
            using var schema=Command(state,"""
                SELECT EXISTS(SELECT 1 FROM pragma_table_info('threads') WHERE name='rollout_path'),
                       EXISTS(SELECT 1 FROM pragma_table_info('thread_read_receipts') WHERE name='revision')
                """);
            using var columns=schema.ExecuteReader();
            columns.Read();
            hasRolloutPath=columns.GetBoolean(0);hasReadRevision=columns.GetBoolean(1);
        }
        if(history==null)
        {
            history=Open(Path.Combine(home,"thread_history_1.sqlite"));
            stamp=HistoryStamp(history);
        }
        long historyVersion=Version(history);
        long indexVersion=-1;
        // data_version itself can fail under an exclusive lock. An unavailable
        // optional index must never invalidate the state/history connections.
        try
        {
            if(index==null&&(force||now>=checkIndex))
                index=Open(Path.Combine(home,"sqlite","codex.db"));
            indexVersion=Version(index);
        }
        catch(Exception ex) when(IndexUnavailable(ex)){DropIndex(now);}
        var v=$"{Version(state)}/{historyVersion}/{indexVersion}";
        if(!force && versions==v&&now<refresh)return null;
        // History and published receipts are committed independently. Even an
        // old completed turn can gain a reply while its state row is unchanged.
        if(historyVersion!=cachedHistoryVersion)
        {
            RevalidateHistory(now);
            cachedHistoryVersion=historyVersion;
        }
        var live=new HashSet<string>();
        if(index!=null)
        {
            try
            {
                using var cmd=Command(index,"select thread_id from active_chat_turns");
                using var rows=cmd.ExecuteReader();
                while(rows.Read())live.Add(rows.GetString(0));
            }
            catch(Exception ex) when(IndexUnavailable(ex)){DropIndex(now);live.Clear();}
        }
        // Always include running IDs even if the chat started well before our initial launch.
        string rollout=hasRolloutPath?"CASE WHEN instr(t.rollout_path,'_')>0 THEN t.rollout_path END":"NULL";
        using var all=Command(state,$"""
            SELECT {ChatColumns},
                   r.first_unread_turn,r.last_published_turn,{rollout},coalesce(t.recency_at_ms,0),
                   {(hasReadRevision?"r.revision":"NULL")}
            FROM threads t LEFT JOIN thread_read_receipts r ON r.thread_id=t.id
            WHERE {DesktopChats}
            """);
        using var last=Command(history,$"""
            SELECT turn_id,status,started_at,completed_at,duration_ms,
                   CASE WHEN status='completed' THEN {stamp} END
            FROM thread_turns h WHERE thread_id=$id
            ORDER BY rollout_ordinal DESC LIMIT 1
            ""","$id");
        // No agent text or tool output leaves SQLite. Look for structured prompts, not prose questions.
        using var items=Command(history,"""
            SELECT item_type,item_id,created_at_ms,completed_at_ms,
              CASE WHEN item_type='agentMessage' AND json_valid(item_json) THEN
                (coalesce(json_array_length(item_json,'$.questions'),0)>0 OR
                 (json_extract(item_json,'$.phase')='final_answer' AND
                  instr(char(10)||ltrim(json_extract(item_json,'$.text')),char(10)||':::question_for_user')>0))
              WHEN item_type='userMessage' AND instr(item_json,'send_user_message_question_reply')>0
                   AND json_valid(item_json) THEN
                (json_extract(item_json,'$.text')='send_user_message_question_reply' OR
                 trim(coalesce(json_extract(item_json,'$.text'),json_extract(item_json,'$.content[0].text')),
                      char(9)||char(10)||char(13)||' ')
                   GLOB '<send_user_message_question_reply>*</send_user_message_question_reply>')
              ELSE 0 END
            FROM thread_items WHERE thread_id=$id AND turn_id=$turn
              AND item_type IN ('agentMessage','userMessage')
            ORDER BY rollout_ordinal DESC
            ""","$id","$turn");
        using var rowsAll=all.ExecuteReader();
        List<Chat> chats=new();
        int inspected=0;
        while(rowsAll.Read())
        {
            string id=rowsAll.GetString(0);
            if(!Guid.TryParseExact(id,"D",out _))continue;
            var historyId=rowsAll.IsDBNull(6)?id:HistoryId(id,rowsAll.GetString(6));
            bool active=live.Contains(id)||(historyId!=id&&live.Contains(historyId));
            var updated=rowsAll.GetInt64(3);
            if(!active)indexedTurns.Remove(id);
            if(!active&&!watching.Contains(id)&&updated<Math.Min(since-3000,now-180000))continue;
            string? published=rowsAll.IsDBNull(5)?null:rowsAll.GetString(5);
            string? revision=rowsAll.IsDBNull(4)||rowsAll.IsDBNull(8)?null:rowsAll.GetString(8);
            var title=Title(rowsAll.GetString(1));
            var project=Project(rowsAll.GetString(2));
            var recency=rowsAll.GetInt64(7);
            Chat AwaitingHistory()=>new(id,title,project,Chat.PendingTurn(historyId),Phase.Running,
                recency>0?recency:updated,0){SegmentId=historyId==id?null:historyId};
            if(!active&&updated<now-180000&&completed.TryGetValue(id,out var cached)
                &&cached.HistoryId==historyId&&cached.Value.End>=updated-1000&&published==cached.Value.Turn)
            {
                chats.Add(cached.Value with{Read=rowsAll.IsDBNull(4),ReadRevision=revision,Name=title,Project=project});continue;
            }
            inspected++;
            last.Parameters[0].Value=historyId;
            using var row=last.ExecuteReader();
            if(!row.Read())
            {
                // The active index can lead history in both ordinary and segmented chats.
                // Never replay an old completion while waiting for that projection.
                completed.Remove(id);
                if(active)chats.Add(AwaitingHistory());
                continue;
            }
            string turn=row.GetString(0);
            long start=row.IsDBNull(2)?0:row.GetInt64(2)*1000;
            long end=row.IsDBNull(3)?0:row.GetInt64(3)*1000;
            if(end>0&&!row.IsDBNull(4))
            {
                var ms=start+row.GetInt64(4);
                if(ms>=end&&ms<end+1000)end=ms;
            }
            var phase=row.GetString(1) switch
            {
                "inProgress" when active||updated>now-180000=>Phase.Running,
                "completed"=>Phase.Completed,"failed"=>Phase.Failed,"interrupted"=>Phase.Stopped,_=>Phase.Unknown
            };
            // The index can lag a real completion, too. Require evidence of a
            // later interaction outside the last turn's one-second time bucket.
            if(active&&(phase is Phase.Completed or Phase.Failed or Phase.Stopped)&&
               end>0&&recency/1000>end/1000&&indexedTurns.GetValueOrDefault(id)!=turn)
            {
                completed.Remove(id);chats.Add(AwaitingHistory());continue;
            }
            if(active&&phase==Phase.Running)indexedTurns[id]=turn;
            bool? read=published==turn?rowsAll.IsDBNull(4):null;
            string? question=null;
            long questionTime=0,reply=0;
            if(phase==Phase.Running||phase==Phase.Completed&&(end>=since-1000||active)||
               phase==Phase.Unknown&&watching.Contains(id))
            {
                items.Parameters[0].Value=historyId;items.Parameters[1].Value=turn;
                using var parts=items.ExecuteReader();
                while(parts.Read())
                {
                    var type=parts.GetString(0);
                    long at=parts.IsDBNull(2)?0:parts.GetInt64(2);
                    bool formal=!parts.IsDBNull(4)&&parts.GetBoolean(4);
                    if(type=="userMessage")
                    {
                        if(formal)reply=Math.Max(reply,at);
                        if(reply>0)break;
                    }
                    else if(type=="agentMessage")
                    {
                        if(formal&&question==null){question="q:"+id+"/"+parts.GetString(1);questionTime=at;}
                    }
                    if(!parts.IsDBNull(3)&&end>0&&parts.GetInt64(3)/1000==end/1000)
                        end=Math.Max(end,parts.GetInt64(3));
                }
            }
            Chat chat=new(id,title,project,turn,phase,start,end,read,question,questionTime,reply)
                {SegmentId=historyId==id?null:historyId,ReadRevision=published==turn?revision:null};
            if(phase==Phase.Completed)completed[id]=new(historyId,chat,row.GetString(5),now);
            else completed.Remove(id);
            chats.Add(chat);
        }
        watching=chats.Where(c=>c.Phase is Phase.Running or Phase.Unknown or Phase.Failed).Select(c=>c.Id).ToHashSet();
        versions=v;refresh=now+5000;
        return new(chats,now,index!=null,inspected);
    }
    private static bool IndexUnavailable(Exception error)=>
        error is SqliteException or IOException or UnauthorizedAccessException or InvalidCastException;
    private void DropIndex(long now)
    {
        index?.Dispose();index=null;
        checkIndex=now+5000;
    }
    public void Dispose()
    {
        state?.Dispose();history?.Dispose();index?.Dispose();
        state=history=index=null;versions="";checkIndex=0;completed.Clear();
    }
}
