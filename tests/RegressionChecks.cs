// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

internal static partial class Program
{
    private static void RegressionChecks()
    {
        List<string> failed=[];
        void Expect(bool ok,string title)
        {
            if(ok)Check(true,title);
            else {failed.Add(title);Console.WriteLine("FAIL "+title);}
        }
        RequestChecks(Expect);
        Fixture(Expect);
        RecoveryChecks(Expect);
        if(failed.Count!=0)throw new Exception(string.Join(Environment.NewLine,failed));
    }

    private static void RecoveryChecks(Action<bool,string> expect)
    {
        var t=Model();var done=TaskAt(0,Phase.Completed,true);
        t.Apply(Snap([done]));
        t.Apply(Snap([done with{Read=null}]));
        expect(t.Unread.Count==0,"a temporary missing receipt does not resurrect a read result");
        t.Apply(Snap([done with{Read=null,Turn="different"}]));
        expect(t.Unread.Count==1,"a different turn does not inherit the prior receipt");

        var path=Path.Combine(Dir,Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        var store=new Store(path);
        var prefs=Path.Combine(path,"settings.json");
        File.WriteAllText(prefs,"""{"Rows":9,"Pinned":false}""");
        Settings fallback;
        using(var locked=File.Open(prefs,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
            fallback=store.Load<Settings>("settings.json");
        store.Save("settings.json",fallback);store.Flush();
        expect(store.Warning!=null&&store.Load<Settings>("settings.json") is {Rows:9,Pinned:false},
            "a locked settings file cannot be overwritten with fallback defaults");
        store.Save("settings.json",new Settings{Rows=6});store.Flush();
        expect(store.Warning==null&&store.Load<Settings>("settings.json").Rows==6,"saving resumes after a successful reload");
        File.WriteAllText(Path.Combine(path,"tracking.json"),$$"""
            {"FirstSeen":{{now-10000}},"Order":null,"Observed":null,"Unread":null,"Processed":null,"Dismissed":null,
             "Pending":{"broken":null,"ok":{"Key":"ok","Type":3,"At":{{now}},"Candidates":null} } }
            """);
        try
        {
            var recovered=new Tracker(new(),store.Load<Journal>("tracking.json"));
            recovered.Apply(Snap([TaskAt(0)]));
            expect(recovered.Log.FirstSeen==now-10000&&recovered.Running.Count==1&&
                recovered.Requests.SingleOrDefault()?.Candidates.SequenceEqual([Id(0)])==true,
                "partial journal recovery keeps valid requests and first launch time");
        }
        catch(NullReferenceException){expect(false,"null journal members must not terminate tracking");}
    }

    private static void RequestChecks(Action<bool,string> expect)
    {
        var t=Model();
        var a=TaskAt(0);var b=TaskAt(1);var c=TaskAt(2);
        var done=a with{Phase=Phase.Completed,End=now+500,Read=false};
        t.Apply(Snap([a,b]));
        t.AddWindows(new("win:input",Signal.Input,now,[a.Id]));
        t.Apply(Snap([done,b],now+600));
        expect(!t.Requests.Any()&&t.Unread.ContainsKey(a.Id)&&t.Visible.SingleOrDefault()?.Event.Type==Signal.Success,
            "Windows input ends with its turn and no longer masks the unread result");
        t.AddWindows(new("win:late",Signal.Approval,now,[a.Id]));
        expect(!t.Requests.Any(),"late notification for a finished chat cannot target another chat");

        t=Model();
        t.Apply(Snap([a,b,c]));t.Move(c.Id,b.Id);
        t.AddWindows(new("win:waiting",Signal.Approval,now,[b.Id]));
        expect(t.Running.Select(x=>x.Id).SequenceEqual([a.Id,c.Id]),"pending row excluded from running count");
        t.Dismiss(t.Requests.Single(),now+10);
        expect(t.Running.Select(x=>x.Id).SequenceEqual([a.Id,c.Id,b.Id]),"manual order survives waiting and dismissal");
        t.Apply(Snap([a,b with{Turn="next",Start=now+800},c],now+1000));
        t.AddWindows(new("win:old",Signal.Input,now,[b.Id]));
        expect(!t.Requests.Any(),"late request from a previous turn cannot hide its successor");

        t=Model();
        var named=b with{Name=a.Name};
        t.Apply(Snap([a,named,c]));
        t.AddWindows(new("win:choice",Signal.Approval,now,[a.Name]));
        t.Apply(Snap([done,named,c],now+600));
        expect(t.Requests.SingleOrDefault()?.Candidates.SequenceEqual([b.Id])==true,
            "ambiguous request keeps only original live candidates");
        t.Apply(Snap([done,named with{Phase=Phase.Stopped},c],now+700));
        expect(!t.Requests.Any(),"ended candidates cannot transfer an old request to an unrelated task");

        t=Model();t.Apply(Snap([a]));
        t.AddWindows(new("win:ask",Signal.Input,now,[a.Id]));
        var question=done with{Question="q:final",QuestionTime=now+20};
        t.Apply(Snap([question],now+600));
        expect(t.Requests.SingleOrDefault()?.Key=="q:final"&&t.Unread.Count==0,
            "an explicit final question supersedes the Windows input and remains actionable");
        t.Apply(Snap([question],now+700));
        expect(t.Requests.SingleOrDefault()?.Key=="q:final","repeated completed snapshots retain formal questions");

        const string family=CodexNotifications.Family;
        expect(CodexNotifications.Classify(family,["Approval required","Task completed"])==null&&
            CodexNotifications.Classify(family,["需要你的授权","已完成"])==null,
            "completion on a later notification line overrides an earlier request");
        expect(CodexNotifications.Classify(family,["No approval required"])==null&&
            CodexNotifications.Classify(family,["No longer needs your input"])==null,
            "negated English requests do not create reminders");
    }
}
