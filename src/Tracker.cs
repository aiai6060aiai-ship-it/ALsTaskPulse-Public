// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

// All state transitions run on the dispatcher. The journal contains IDs and timestamps, never notification text.
internal sealed class Tracker
{
    public readonly Journal Log;
    public readonly Settings Options;
    public Dictionary<string,Chat> Chats {get;private set;}=new();
    public Dictionary<string,Chat> Unread {get;private set;}=new();
    public Dictionary<string,Chat> Failed {get;private set;}=new();
    public List<Chat> Running {get;private set;}=new();
    public int ResultCount=>Unread.Count+Failed.Count;
    public bool ResultsOnly=>ResultCount>0&&Running.Count==0&&Log.Pending.Count==0;
    public IEnumerable<Chat> Failures=>Failed.Values.OrderByDescending(t=>t.End).ThenByDescending(t=>t.Start);
    public IEnumerable<Notice> Requests=>Log.Pending.Values.OrderBy(n=>n.At);
    public readonly List<Card> Visible=new();
    public readonly List<Notice> Waiting=new();
    // A named toast can arrive just before the first projection of the next
    // turn. Never retry against a different chat, or retain notification text.
    private readonly Dictionary<string,(Notice Request,string? Segment)> deferred=new();
    private const int ProjectionWaitMs=15000,QuestionMatchMs=3000;
    public sealed class Card(Notice item,long since,int duration)
    {
        public Notice Event=>item;
        public long Since {get;private set;}=since;
        public long Until=>Since+duration;
        private bool entering;
        public void BeginEntry()=>entering=true;
        public void Arrive(long now)
        {
            if(!entering)return;
            Since=now;entering=false;
        }
        public bool Expired(long now)=>!entering&&now>=Until;
    }
    private bool started;
    public bool Ready=>started;
    public int Revision {get; private set;}
    // Expiring a toast changes the window stack, but not the list or its scroll position.
    public int ContentRevision {get; private set;}
    private void ContentChanged(){ContentRevision++;Revision++;}
    public Tracker(Settings settings,Journal journal)
    {
        Options=settings;Log=journal;
        Log.Validate();
        if(Log.FirstSeen<=0)Log.FirstSeen=Clock.Now;
        if(Log.FailureSince<=0)Log.FailureSince=Log.FirstSeen;
    }
    public bool Apply(Snapshot snapshot)
    {
        var previous=Revision;
        var beforeRunning=Running;
        var beforeUnread=Unread;
        var beforeFailed=Failed;
        var beforePending=Log.Pending.Values.ToArray();
        var now=snapshot.At;
        var last=Chats;
        Chats=snapshot.Chats.ToDictionary(t=>t.Id);
        foreach(var n in beforePending)
        {
            if(n.ChatId is null)continue;
            if(!Chats.TryGetValue(n.ChatId,out var t)|| !t.MatchesRequest(n.Turn,n.At) ||
                t.Phase is Phase.Failed or Phase.Stopped ||
                (t.Phase==Phase.Completed && t.Question!=n.Key) ||
                (n.Type==Signal.Input && t.LastReply>n.At && t.Question!=n.Key) ||
                (n.Key.StartsWith("q:") && t.Phase!=Phase.Unknown && t.Question!=n.Key))
                Resolve(n,now);
            else if(t.Turn!=n.Turn)Log.Pending[n.Key]=n with{Turn=t.Turn};
        }
        Unread=new();Failed=new();
        foreach(var t in snapshot.Chats)
        {
            bool active=t.Phase==Phase.Running;
            bool previouslyLive=last.TryGetValue(t.Id,out var old)&&old.Key==t.Key&&old.Phase==Phase.Running;
            bool tracked=Log.Observed.ContainsKey(t.Key)||Log.Unread.Contains(t.Key)||previouslyLive;
            // Exclude completed history on first launch, including completions from the same second.
            long since=t.Phase==Phase.Failed?Log.FailureSince:Log.FirstSeen;
            bool eligible=tracked||t.Start>=since||t.End>=since;
            if(Log.ClearedFailures.TryGetValue(t.Id,out var cleared)&&t.Turn!=cleared&&
                t.Phase!=Phase.Unknown&&!t.Turn.StartsWith("pending:",StringComparison.Ordinal))
                Log.ClearedFailures.Remove(t.Id);
            if(active)Log.Observed.TryAdd(t.Key,now);
            if(!active&&!eligible)continue;
            // An explicit unread revokes a cached Codex receipt. A manual
            // acknowledgement is independent and applies to just this result.
            if(t.Read==false)Log.ReadTurns.Remove(t.Id);
            bool manual=t.Phase==Phase.Completed&&Log.ManualReadTurns.GetValueOrDefault(t.Id)==t.Turn;
            if(t.Phase==Phase.Completed&&t.Read==true)
            {
                Log.ReadTurns[t.Id]=t.Turn;
                // Once Codex confirms, honor a later explicit "mark unread".
                if(manual)Log.ManualReadTurns.Remove(t.Id);
            }
            else if(manual||t.Read==null&&(Log.ReadTurns.GetValueOrDefault(t.Id)==t.Turn||
               old?.Key==t.Key&&old.Read==true))Chats[t.Id]=t with{Read=true};
            if(t.Question!=null && (active||t.Phase==Phase.Completed))
            {
                var existing=Log.Pending.Values.FirstOrDefault(n=>n.ChatId==t.Id&&n.Type==Signal.Input&&n.Turn==t.Turn);
                if(existing!=null && existing.Key!=t.Question)Log.Pending.Remove(existing.Key);
                if(!Log.Dismissed.ContainsKey(t.Question))
                    Log.Pending.TryAdd(t.Question,new(t.Question,Signal.Input,t.Id,t.QuestionTime,[t.Id],t.Turn));
            }
            if(active||t.Phase is Phase.Unknown or Phase.Stopped)continue;
            bool changed=started && (old==null||old.Key!=t.Key||old.Phase!=t.Phase);
            if(t.Phase==Phase.Failed)
            {
                if(Log.ClearedFailures.GetValueOrDefault(t.Id)==t.Turn)continue;
                Failed[t.Id]=t;
                Log.Observed.TryAdd(t.Key,now);
                if(changed)Enqueue(new(t.Key,Signal.Error,t.Id,t.End,[t.Id],t.Turn));
                continue;
            }
            if(t.Question!=null||Chats[t.Id].Read==true||Log.Pending.Values.Any(n=>n.ChatId==t.Id&&n.Turn==t.Turn))continue;
            Unread[t.Id]=t;
            if(changed)Enqueue(new(t.Key,Signal.Success,t.Id,t.End,[t.Id],t.Turn));
        }
        Log.Unread=Unread.Values.Select(t=>t.Key).ToHashSet();
        foreach(var id in Log.ReadTurns.Keys.Where(id=>!Chats.ContainsKey(id)).ToArray())Log.ReadTurns.Remove(id);
        var liveKeys=Chats.Values.Where(t=>t.Phase is Phase.Running or Phase.Unknown).Select(t=>t.Key).ToHashSet();
        liveKeys.UnionWith(Failed.Values.Select(t=>t.Key));
        foreach(var k in Log.Observed.Keys.Where(k=>!liveKeys.Contains(k)&&!Log.Unread.Contains(k)).ToArray())Log.Observed.Remove(k);
        foreach(var k in Log.Dismissed.Where(v=>v.Value<now-86400000L*30&&!Chats.Values.Any(t=>t.Question==v.Key)).Select(v=>v.Key).ToArray())Log.Dismissed.Remove(k);
        RetryNamed(now);
        ExpireUnmatched(now);
        foreach(var n in Log.Pending.Values.Where(n=>n.ChatId==null).ToArray())
        {
            // An unbound notification can arrive ahead of its first snapshot.
            // Once it has candidates, never recycle it for a later turn or a different chat.
            // Match a final question before its completed chat leaves the live set.
            if(n.Type==Signal.Input&&MatchesQuestion(n.Candidates,n.At)){Resolve(n,now);continue;}
            var possible=n.Candidates.Length==0
                ?ActiveIds().Where(id=>Eligible(Chats[id],n.Type,n.At)).ToArray()
                :n.Candidates.Where(id=>Chats.TryGetValue(id,out var t)&&t.Start<=n.At&&
                    (t.Phase is Phase.Running or Phase.Unknown)&&
                    (n.Type!=Signal.Input||t.LastReply<=n.At)&&
                    (!last.TryGetValue(id,out var old)||t.MatchesRequest(old.Turn,n.At))).ToArray();
            if(possible.Length==0&&n.Candidates.Length!=0){Resolve(n,now);continue;}
            if(n.Candidates.Length==0&&n.Type==Signal.Input&&MatchesQuestion(possible,n.At)){Resolve(n,now);continue;}
            if(!possible.SequenceEqual(n.Candidates))Log.Pending[n.Key]=n with{Candidates=possible};
        }
        Sort();
        started=true;
        Tick(now);
        if(!beforeRunning.SequenceEqual(Running)||beforeUnread.Count!=Unread.Count||
            beforeUnread.Any(p=>Unread.GetValueOrDefault(p.Key)!=p.Value)||
            beforeFailed.Count!=Failed.Count||beforeFailed.Any(p=>Failed.GetValueOrDefault(p.Key)!=p.Value)||
            !beforePending.SequenceEqual(Log.Pending.Values)||
            beforePending.Any(n=>n.ChatId!=null&&last.GetValueOrDefault(n.ChatId)!=Chats.GetValueOrDefault(n.ChatId)))
            ContentChanged();
        return previous!=Revision;
    }
    private string[] ActiveIds()=>Chats.Values.Where(t=>t.Phase==Phase.Running).OrderByDescending(t=>t.Start).Select(t=>t.Id).ToArray();
    private void Sort()
    {
        var active=ActiveIds();
        var activeSet=active.ToHashSet();
        // A gap in the activity index hides a row without losing its position.
        // Do not add unknown historical chats that were never displayed.
        var keep=Log.Order.Where(id=>id!=null&&Chats.TryGetValue(id,out var chat)&&
            chat.Phase is Phase.Running or Phase.Unknown).Distinct().ToList();
        Log.Order=active.Except(keep).Concat(keep).ToList();
        var pending=Log.Pending.Values.Select(n=>n.ChatId).ToHashSet();
        Running=Log.Order.Where(id=>activeSet.Contains(id)&&!pending.Contains(id)).Select(id=>Chats[id]).ToList();
    }
    public void Move(string id,string target)
    {
        int i=Log.Order.IndexOf(id), j=Log.Order.IndexOf(target);
        if(i<0||j<0||i==j)return;
        Log.Order.RemoveAt(i);Log.Order.Insert(j,id);
        Sort(); ContentChanged();
    }
    private void Resolve(Notice n,long now)
    {
        Log.Pending.Remove(n.Key);
        Log.Dismissed[n.Key]=now;
    }
    public void Dismiss(Notice n,long now)
    {
        Resolve(n,now);Sort();ContentChanged();
    }
    private static bool Eligible(Chat t,Signal type,long at)=>t.Start<=at&&t.Phase==Phase.Running&&
        (type!=Signal.Input||t.LastReply<=at);
    private bool MatchesQuestion(string[] ids,long at)
    {
        // Only unbound input events are candidates for coalescing. An identified
        // request from another chat, or a separate approval, remains independent.
        return ids.Count(id=>Chats.TryGetValue(id,out var c)&&c.Start<=at&&c.Question!=null&&
            Math.Abs(c.QuestionTime-at)<QuestionMatchMs)==1;
    }
    private bool Bind(Notice request,Chat t)
    {
        // Distinct approvals on one turn have independent notification IDs.
        // The same Windows ID and creation time is already deduplicated in AddWindows.
        if(request.Type==Signal.Input&&
           (Log.Pending.Values.Any(n=>n.ChatId==t.Id&&n.Type==Signal.Input)||
            t.Question!=null&&Log.Dismissed.ContainsKey(t.Question)))return false;
        Log.Pending[request.Key]=request with{Turn=t.Turn};
        return true;
    }
    private void RetryNamed(long now)
    {
        foreach(var (n,segment) in deferred.Values.ToArray())
        {
            if(now-n.At<=ProjectionWaitMs&&Chats.TryGetValue(n.ChatId!,out var t)&&
               (segment==null||segment==t.SegmentId))
            {
                if(t.Turn==Chat.PendingTurn(t.SegmentId??t.Id)&&t.Start>n.At)continue;
                if(t.Turn==n.Turn&&t.Phase!=Phase.Running)continue;
                if(Eligible(t,n.Type,n.At))Bind(n,t);
            }
            deferred.Remove(n.Key);
        }
    }
    public void AddWindows(NotificationEvent ev)
    {
        if(ev.Time<Log.FirstSeen || Log.Dismissed.ContainsKey(ev.Key)||Log.Pending.ContainsKey(ev.Key))return;
        if(Log.Processed.ContainsKey(ev.Key))return;
        Log.Processed.Add(ev.Key,ev.Time);
        foreach(var key in Log.Processed.Where(k=>ev.Time-k.Value>86400000L*15).Select(k=>k.Key).ToArray())Log.Processed.Remove(key);
        // Match identity before filtering stale turns. Otherwise a known, finished
        // chat falls through to the chooser for every unrelated running task.
        var identified=Chats.Values.Where(t=>ev.Labels.Any(line=>line.Contains(t.Id,StringComparison.OrdinalIgnoreCase)||
            (t.SegmentId!=null&&line.Contains(t.SegmentId,StringComparison.OrdinalIgnoreCase)))).ToArray();
        if(identified.Length==0)identified=Chats.Values.Where(t=>ev.Labels.Any(line=>line.Equals(t.Name,StringComparison.OrdinalIgnoreCase))).ToArray();
        var match=identified.Where(t=>Eligible(t,ev.Type,ev.Time)).ToArray();
        if(identified.Length>0&&match.Length==0)
        {
            if(identified is [var old]&&
               (old.Phase!=Phase.Running&&old.End<ev.Time&&old.Start<=ev.Time||
                old.Turn==Chat.PendingTurn(old.SegmentId??old.Id))&&
               !(ev.Type==Signal.Input&&old.Question!=null&&Math.Abs(old.QuestionTime-ev.Time)<QuestionMatchMs))
            {
                var segment=old.SegmentId is string sid&&ev.Labels.Any(x=>x.Contains(sid,StringComparison.OrdinalIgnoreCase))?sid:null;
                deferred[ev.Key]=(new(ev.Key,ev.Type,old.Id,ev.Time,[old.Id],old.Turn),segment);
            }
            return;
        }
        if(match.Length==1)
        {
            var t=match[0];
            if(!Bind(new(ev.Key,ev.Type,t.Id,ev.Time,[t.Id]),t))return;
        }
        else
        {
            var candidates=match.Length>0?match.Select(t=>t.Id).ToArray():ActiveIds().Where(id=>Eligible(Chats[id],ev.Type,ev.Time)).ToArray();
            if(ev.Type==Signal.Input&&MatchesQuestion(candidates,ev.Time))return;
            if(ev.Type==Signal.Input)
            {
                var explicitPending=Log.Pending.Values.Where(n=>n.Type==ev.Type&&Math.Abs(ev.Time-n.At)<QuestionMatchMs&&n.ChatId!=null).ToArray();
                if(explicitPending.Length==1&&(candidates.Length==0||candidates.Length==1&&candidates[0]==explicitPending[0].ChatId))return;
            }
            if(candidates.Length==0&&Clock.Now-ev.Time>ProjectionWaitMs)return;
            Log.Pending[ev.Key]=new(ev.Key,ev.Type,null,ev.Time,candidates);
        }
        Sort();ContentChanged();
    }
    private void Enqueue(Notice n)
    {
        if(Visible.Any(c=>c.Event.Key==n.Key)||Waiting.Any(c=>c.Key==n.Key))return;
        Waiting.Add(n);
    }
    private bool Current(Notice n)=>n.ChatId!=null&&Chats.TryGetValue(n.ChatId,out var t)&&t.Turn==n.Turn&&
        (n.Type==Signal.Error?Failed.ContainsKey(t.Id):Unread.ContainsKey(t.Id));
    private bool ExpireUnmatched(long now)
    {
        // A never-matched toast has the same grace period as a named toast
        // awaiting projection. Never time out a real question or live candidate.
        bool changed=false;
        foreach(var n in Log.Pending.Values)
        {
            if(n.ChatId!=null||n.Candidates.Length!=0||now-n.At<=ProjectionWaitMs)continue;
            Resolve(n,now);
            changed=true;
        }
        return changed;
    }
    public bool Tick(long now)
    {
        bool expired=ExpireUnmatched(now);
        if(expired)ContentChanged();
        var changed=Visible.RemoveAll(c=>c.Expired(now)||!Current(c.Event))>0;
        Waiting.RemoveAll(n=>!Current(n));
        while(Waiting.Count>0&&Visible.Count<3)
        {
            var n=Waiting.MinBy(n=>n.At)!;Waiting.Remove(n);
            Visible.Add(new(n,now,Options.Seconds*1000));changed=true;
        }
        if(changed)Revision++;
        return changed||expired;
    }
    public bool Acknowledge(Chat item)
    {
        // The button may belong to a retiring card or a previous turn.
        if(!Chats.TryGetValue(item.Id,out var current)||current.Turn!=item.Turn||current.Phase!=item.Phase)return false;
        if(current.Phase==Phase.Failed)
        {
            if(!Failed.Remove(current.Id))return false;
            Log.ClearedFailures[current.Id]=current.Turn;
            Log.Observed.Remove(current.Key);
            ContentChanged();
            Tick(Clock.Now);
            return true;
        }
        if(current.Phase!=Phase.Completed||item.ReadRevision!=current.ReadRevision||!Unread.Remove(current.Id))return false;
        Log.ManualReadTurns[current.Id]=current.Turn;
        Log.Unread.Remove(current.Key);
        Log.Observed.Remove(current.Key);
        Chats[current.Id]=current with{Read=true};
        ContentChanged();
        Tick(Clock.Now);
        return true;
    }
    public void Opened(Notice n)=>Opened(n.Key);
    public void Opened(string key)
    {
        Waiting.RemoveAll(c=>c.Key==key);
        Visible.RemoveAll(c=>c.Event.Key==key);Tick(Clock.Now);Revision++;
    }
}
