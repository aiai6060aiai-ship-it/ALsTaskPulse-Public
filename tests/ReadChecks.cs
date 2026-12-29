// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

internal static partial class Program
{
    private static void RightClick(UIElement target)
    {
        target.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Right)
            {RoutedEvent=Mouse.MouseUpEvent});
    }

    private static void ReadChecks()
    {
        var t=Model();
        var live=Enumerable.Range(0,5).Select(i=>TaskAt(i)).ToArray();
        var done=live.Select((c,i)=>c with{Phase=Phase.Completed,End=now+i,Read=false}).ToArray();
        t.Apply(Snap(live));
        Check(!t.Acknowledge(live[0])&&t.Running.Count==5,"active tasks cannot be acknowledged");
        t.Apply(Snap(done));
        var target=done[1];
        var before=t.ContentRevision;
        Check(t.Acknowledge(target)&&t.ContentRevision>before&&t.Chats[target.Id].Read==true&&
            t.Unread.Count==4&&!t.Unread.ContainsKey(target.Id)&&!t.Log.Unread.Contains(target.Key)&&
            !t.Log.Observed.ContainsKey(target.Key)&&!t.Log.ReadTurns.ContainsKey(target.Id),
            "manual read removes the result from all unread counts without forging a Codex receipt");
        Check(t.Visible.Select(c=>c.Event.ChatId).SequenceEqual(new[]{Id(0),Id(2),Id(3)})&&
            t.Waiting.Single().ChatId==Id(4)&&!t.Acknowledge(target),"one replacement, no repeat action");
        Check(t.Acknowledge(done[4])&&t.Waiting.Count==0&&t.Visible.Count==3,"queued result is cancelled independently");
        var path=Path.Combine(Dir,Guid.NewGuid().ToString("N"));
        var store=new Store(path);
        store.Save("settings.json",new Settings{KeepCodexUnread=true});store.Flush();
        Check(new Store(path).Load<Settings>("settings.json").KeepCodexUnread,"the local-only choice survives restart");
        store.Save("settings.json",new Settings());store.Flush();
        Check(!File.ReadAllText(Path.Combine(path,"settings.json")).Contains("KeepCodexUnread")&&
            !new Store(path).Load<Settings>("settings.json").KeepCodexUnread,"legacy settings keep the sync default");
        store.Save("tracking.json",t.Log);store.Flush();
        t=new(new(),new Store(path).Load<Journal>("tracking.json"));
        t.Apply(Snap(done));
        Check(t.Unread.Count==3&&!t.Unread.ContainsKey(target.Id)&&!t.Unread.ContainsKey(Id(4))&&t.Visible.Count==0,
            "manual read survives a restart with explicit unread receipts");
        t.Apply(Snap([]));t.Apply(Snap([target with{Read=null}]));t.Apply(Snap([target]));
        Check(t.Unread.Count==0&&t.Visible.Count==0,"missing history or delayed Codex publication cannot revive a manual read");
        var question=target with{Question="q:late",QuestionTime=now};
        t.Apply(Snap([question]));
        Check(t.Requests.Single().Key==question.Question&&!t.Acknowledge(question),"late questions remain actionable");
        var next=target with{Turn="next",Read=null};
        t.Apply(Snap([next]));
        Check(!t.Acknowledge(target)&&t.Unread.Single().Value==next&&t.Visible.Single().Event.Key==next.Key,
            "a stale button cannot acknowledge the next result in that chat");
        t.Tick(Clock.Now+60000);
        Check(t.Visible.Count==0&&t.Unread.Count==1&&t.Acknowledge(next)&&t.Unread.Count==0&&
            t.Log.ManualReadTurns[target.Id]==next.Turn,"a timed-out notification can still be read from the list");
        t.Apply(Snap([next with{Read=true}]));
        Check(!t.Log.ManualReadTurns.ContainsKey(next.Id)&&t.Log.ReadTurns[next.Id]==next.Turn,
            "a confirmed Codex read supersedes the temporary local mark");
        var remarked=next with{Read=false,ReadRevision="changed"};
        t.Apply(Snap([remarked]));
        Check(t.Unread.Count==1&&!t.Acknowledge(next)&&t.Acknowledge(remarked),
            "an explicit later mark-unread is honored and only its current button can acknowledge it");
    }

    private static void DrawerRightClicks(Application app)
    {
        var model=Model();var opt=model.Options;
        opt.Palette=SkinKind.HeartRocket;opt.Animation=MotionPreset.Funnel;
        opt.Pinned=false;opt.Position=AwayFromPointer(opt);opt.KeepCodexUnread=true;
        var a=TaskAt(0);var b=TaskAt(1);var done=TaskAt(2,Phase.Completed,false);
        int saves=0,opens=0,syncs=0;
        using var overlay=new Overlay(model,Skin.From(opt)){
            Save=()=>saves++,Open=_=>opens++,OpenNotice=_=>opens++,SyncRead=_=>syncs++
        };
        model.Apply(Snap([a,b,done]));overlay.Refresh(true);
        var window=app.Windows.OfType<Flyout>().Single(w=>w.Kind=="handle");
        IsolateSyntheticHover(window);
        var dock=Nodes<DockSurface>(window).Single();
        void Settle()
        {
            var limit=Stopwatch.StartNew();
            do{StepLoop(20);}while(dock.Moving&&limit.ElapsedMilliseconds<4000);
            if(dock.Moving)throw new TimeoutException("Manual collapse did not settle");
        }
        void Hover()
        {
            overlay.Poll(Clock.Now);
            var badge=Nodes<Border>(dock).Single(b=>b.ToolTip is string text&&text.Contains("悬停"));
            badge.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice,Environment.TickCount){RoutedEvent=UIElement.MouseEnterEvent});
            Settle();
        }
        Settle();Hover();
        var heading=Nodes<TextBlock>(dock).First(x=>x.Text=="ALsTaskPulse");
        RightClick(heading);overlay.Reveal();Settle();
        Check(!dock.Open&&overlay.PanelMode=="handle"&&model.Unread.Count==1&&model.Running.Count==2&&saves+opens+syncs==0,
            "retracting by the title ignores immediate hover without acknowledging any messages");
        Hover();
        Check(dock.Open&&overlay.PanelMode=="drawer","the next hover expands the manually closed drawer");
        var blank=(UIElement)dock.InputHitTest(new Point(dock.Outline.Left+2,dock.Outline.Top+70));
        RightClick(blank);Settle();
        Check(!dock.Open&&saves+opens+syncs==0,"the painted margin also retracts the entire drawer");
        Hover();
        var result=Nodes<Views.CompletedRow>(dock).Single();
        Check(AutomationProperties.GetHelpText(result).Contains("右键仅收起，保留未读"),"local-only result shortcut on drawer");
        RightClick(result.Time);Settle();
        Check(dock.Open&&model.Unread.Count==0&&model.Running.Count==2&&saves==1&&syncs+opens==0,
            "a nested result click dismisses only that result and consumes the drawer gesture");
        var question=a with{Question="q:right",QuestionTime=now};
        model.Apply(Snap([question]));overlay.Refresh();Settle();
        var prompt=Nodes<Button>(dock).Single(x=>AutomationProperties.GetName(x)==a.Name);
        RightClick(prompt);Settle();overlay.Poll(Clock.Now);overlay.Refresh(true);Settle();
        Check(!dock.Open&&Nodes<Border>(dock).Any(x=>x.ToolTip is string text&&text.Contains("1 待处理"))&&
            model.Requests.Single().Key==question.Question&&model.Log.Dismissed.Count==0&&saves==1&&syncs+opens==0,
            "collapsing a lone prompt leaves a nonempty badge and keeps the request pending across refresh");
        model.AddWindows(new("win:right",Signal.Approval,Clock.Now,[a.Id]));overlay.Refresh();Settle();
        Check(dock.Open&&model.Requests.Count()==2&&saves==1&&syncs+opens==0,
            "a fresh approval still automatically opens a manually closed panel");
    }

    private static void ReadWindows(Application app)
    {
        var model=Model();
        var opt=model.Options;
        opt.Palette=SkinKind.Orbit;opt.Seconds=30;opt.Position=.23;opt.Letters=18;
        int saves=0,opens=0;
        Chat? sync=null;
        using var overlay=new Overlay(model,Skin.From(opt)){
            Save=()=>saves++,OpenNotice=_=>opens++,Open=_=>opens++,SyncRead=item=>sync=item
        };
        ToastSurface[] Cards()=>app.Windows.OfType<Flyout>().SelectMany(Nodes<ToastSurface>).OrderBy(s=>s.Offset).ToArray();
        void Settle()
        {
            var watch=Stopwatch.StartNew();
            while(Cards().Any(c=>c.Moving)||app.Windows.OfType<Flyout>().SelectMany(Nodes<DockSurface>).Any(d=>d.Moving))
            {
                if(watch.ElapsedMilliseconds>5000)throw new TimeoutException("Read action did not settle");
                StepLoop(10);
            }
            StepLoop(40);
        }
        void Apply(params Chat[] chats){model.Apply(Snap(chats,Clock.Now));overlay.Refresh();Settle();}
        foreach(int count in new[]{1,2,4,0})
        {
            bool error=count==0;
            opt.Left=count is 0 or 2;opt.Pinned=count>1;
            var batch=Enumerable.Range(0,Math.Max(count,1)).Select(i=>TaskAt(i) with{Turn=$"batch-{count}-{i}"}).ToArray();
            var done=batch.Select((c,i)=>c with{Phase=error?Phase.Failed:Phase.Completed,Read=false,End=now+i}).ToArray();
            var keep=TaskAt(9);
            Apply([keep,..batch]);
            Apply(count<=1?done:[keep,..done]);
            var card=Cards().First();
            var body=card.Children[0];
            var button=Nodes<Button>(card).Single();
            Check(AutomationProperties.GetHelpText(button).Contains(error?"右键收起通知":"右键同步 Codex 已读"),
                $"batch {count}: right-click instruction matches the result type");
            var top=card.PointToScreen(card.Outline.TopLeft).Y;
            var clickPoint=new Point(card.Outline.Left+(count==2?2:100),Views.ToastHeight/2);
            var hit=(UIElement)card.InputHitTest(clickPoint);
            int oldSaves=saves;
            bool horizontal=true,outward=true,partial=false;
            double last=card.Progress;
            void Frame(object? sender,EventArgs args)
            {
                if(card.Children[0]!=body||!card.IsVisible)return;
                horizontal&=Math.Abs(card.PointToScreen(card.Outline.TopLeft).Y-top)<1;
                outward&=card.Progress<=last+.001;
                partial|=card.Progress is >0 and <.95;
                last=card.Progress;
            }
            sync=null;RightClick(hit);
            Check(sync==(error?null:done[0]),$"batch {count}: only success schedules the exact clicked turn for sync");
            Check(saves==oldSaves+(error?0:1)&&opens==0&&(!card.IsHitTestVisible||card.Children[0]!=body)&&model.Unread.Count==Math.Max(count-1,0)&&
                !model.Unread.ContainsKey(batch[0].Id)&&app.Windows.Cast<Window>().All(w=>w is Flyout),
                $"batch {count}: one right-click immediately releases the card without navigation or dialog");
            CompositionTarget.Rendering+=Frame;
            try{Settle();}finally{CompositionTarget.Rendering-=Frame;}
            Check(!Motion.Enabled||horizontal&&partial&&outward,
                $"batch {count}: the entire card returns horizontally to the {(opt.Left?"left":"right")} edge");
            Check(Cards().Length==Math.Min(3,Math.Max(0,count-1))&&model.Waiting.Count==0&&
                (error?overlay.PanelVisible&&model.Failed.Single().Value==done[0]:count>1||!overlay.PanelVisible)&&
                (!error||!model.Log.ManualReadTurns.ContainsValue(batch[0].Turn)),
                $"batch {count}: a failure survives toast dismissal without creating a success receipt");
            if(count==4)
            {
                var stack=Cards();
                double Y(ToastSurface s)=>s.PointToScreen(s.Outline.TopLeft).Y;
                Check(stack[0]==card&&AutomationProperties.GetName(Nodes<Button>(card).Single())==done[3].Name&&
                    stack.All(c=>c.IsHitTestVisible)&&Math.Abs(Y(stack[2])-2*Y(stack[1])+Y(stack[0]))<2,
                    "queued notification takes its new slot after the outgoing card clears the screen");
            }
            Apply();
        }
    }
}
