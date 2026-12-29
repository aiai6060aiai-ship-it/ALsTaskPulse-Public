// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static void AttentionChecks(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        AlertEvents();
        AlertPixels();
        AlertTransitions();
        AlertOverlay(app);
        if(preview&&Motion.Enabled)AttentionMovie();
        app.Shutdown();
        Console.WriteLine("Total "+passed);
    }
    private static void AttentionMovie()
    {
        const int width=692,height=272;
        var host=new Grid();
        var settings=new Settings{Palette=SkinKind.SilverSteed,Pinned=false,Left=true,Position=.5,IconFps=120,Rows=3};
        var models=Enumerable.Range(0,4).Select(_=>new Tracker(settings,new Journal{FirstSeen=now-60000})).ToArray();
        var skins=models.Select(_=>Skin.From(settings)).ToArray();
        var monitors=models.Select(t=>new AttentionEvents(t)).ToArray();
        var docks=skins.Select(s=>new DockSurface(null,s)).ToArray();
        var a=TaskAt(2) with{Name="确认展示尺寸",Project="简报"};
        var b=TaskAt(3) with{Name="检查布局",Project="简报"};
        var result=b with{Phase=Phase.Completed,Read=false,End=Clock.Now};
        void Set(int i,params Chat[] tasks)
        {
            var dock=docks[i];var t=models[i];var s=skins[i];
            t.Apply(Snap(tasks,Clock.Now));
            var reason=monitors[i].Observe();
            s.Icons.Configure(t.Running.Count>0,settings);
            var ui=new Views(t,s);
            bool open=t.Requests.Any();
            if(!open)dock.SetBadge(ui.Handle(true),t.Running.Count>0);
            var list=ui.CreateDrawer(true);list.Update(false,210);dock.SetList(list,s);
            dock.Present(new(0,0,DockSurface.Span,216),1,settings,open,open);
            if(reason is {} r)dock.Notify(r);
        }
        Set(0,a,result);Set(1,a,b);Set(2,b);Set(3,a,b);
        foreach(var dock in docks)host.Children.Add(dock);
        var window=new Window{ShowActivated=false,ShowInTaskbar=false,Opacity=0,WindowStyle=WindowStyle.None,
            AllowsTransparency=true,SizeToContent=SizeToContent.WidthAndHeight,Content=host};
        window.Show();window.UpdateLayout();StepLoop(100);
        var board=new DrawingVisual();
        using(var d=board.RenderOpen())
        {
            d.DrawRectangle(Skin.ColorOf("#E7EDF6"),null,new Rect(0,0,width,height));
            var names=new[]{"已有未读","新完成一项","最后一项完成","新问题自动展开"};
            for(int i=0;i<4;i++)
            {
                double x=62+i*111;
                var rect=i<3?new Rect(0,40,70,136):new Rect(0,0,DockSurface.Span,216);
                var brush=new VisualBrush(docks[i]){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=rect,
                    Stretch=Stretch.Fill,AutoLayoutContent=false};
                d.DrawRectangle(brush,null,i<3?new Rect(x-52.5,38,105,204):new Rect(344,32,348,216));
                var text=new FormattedText(names[i],CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,
                    new Typeface(Skin.Font,FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal),15,
                    Skin.ColorOf("#1B3453"),1);
                d.DrawText(text,new Point((i<3?x:518)-text.Width/2,18));
            }
            d.DrawRectangle(Skin.ColorOf("#C9D5E7"),null,new Rect(340,25,1,218));
        }
        var frames=new List<(BitmapSource image,double ms)>();
        var watch=Stopwatch.StartNew();
        double last=0;
        bool complete=false,question=false;
        var lit=new bool[4];
        while(watch.Elapsed.TotalSeconds<7.2)
        {
            double stamp=watch.Elapsed.TotalMilliseconds;
            if(!complete&&stamp>790){Set(1,a,result);Set(2,result);complete=true;}
            if(!question&&stamp>3100)
            {
                Set(3,a with{Question="q:demo",QuestionTime=Clock.Now},b);question=true;
            }
            if(frames.Count>0)frames[^1]=(frames[^1].image,stamp-last);
            var frame=PaintEmblem(board,width,height);
            frames.Add((frame,40));last=stamp;
            for(int i=0;i<4;i++)lit[i]|=docks[i].Cue.Phase>0;
            if(frames.Count%15==5)EmblemPng(frame,"attention-"+frames.Count);
            StepLoop(Math.Max(5,40-(int)(watch.Elapsed.TotalMilliseconds-stamp)));
        }
        frames[^1]=(frames[^1].image,7200-last);
        Check(!lit[0]&&!lit[1]&&!lit[2]&&lit[3]&&docks.All(d=>!d.Cue.Awake),
            "only the question gets a cue, history and both result badges stay quiet");
        window.Close();
        foreach(var dock in docks)dock.Dispose();
        SaveAnimation(frames,"attention.gif");
    }
    private static void AlertEvents()
    {
        var t=Model();var events=new AttentionEvents(t);
        Chat a=TaskAt(1),b=TaskAt(2),c=TaskAt(3),old=TaskAt(5,Phase.Completed,false);
        Chat Done(Chat item)=>item with{Phase=Phase.Completed,Read=false,End=Clock.Now};
        Signal? Update(params Chat[] batch){t.Apply(Snap(batch,Clock.Now));return events.Observe();}
        Check(Update(a,b,c,old)==null&&!events.Outstanding,"initial unread backlog is silent");
        Check(Update(c,b,a,old)==null&&!events.Outstanding,"reordering only is silent");
        Check(Update(a,Done(b),c)==Signal.Success&&t.Unread.Count==1,"same unread count, different completion still cues");
        Check(events.Observe()==null&&events.Outstanding,"no replay during repeated refresh");
        t.Acknowledge(t.Unread[b.Id]);
        Check(events.Observe()==null&&!events.Outstanding,"acknowledgement clears the cue");
        Check(Update(a,c,old with{Read=true})==null,"read receipts do not prompt");
        Check(Update(a,c,old)==null,"mark unread without a new completion is silent");
        t.AddWindows(new("first",Signal.Input,Clock.Now,[a.Id]));
        Check(events.Observe()==Signal.Input,"fresh Windows input");
        var question=a with{Question="q:first",QuestionTime=Clock.Now};
        Check(Update(question,c)==null&&events.Outstanding,"matching formal question keeps one reminder");
        Check(Update(question with{Question="q:next",QuestionTime=Clock.Now},c)==Signal.Input,
            "a second question on the same turn is a fresh reminder");
        t.Dismiss(t.Requests.Single(),Clock.Now);
        Check(events.Observe()==null&&!events.Outstanding,"dismissed question stops attention");
        var request=new NotificationEvent("consent",Signal.Approval,Clock.Now,[c.Id]);
        t.AddWindows(request);
        Check(events.Observe()==Signal.Approval,"approval cues separately");
        t.AddWindows(request);
        Check(events.Observe()==null,"duplicate approval is silent");
        Check(Update(a,c with{Phase=Phase.Failed,End=Clock.Now})==Signal.Error,"failed task overrides the old request");
        Check(Update(a with{Phase=Phase.Stopped})==null&&!events.Outstanding,"stopping without error produces no cue");

        t=Model();events=new(t);
        var tasks=Enumerable.Range(1,6).Select(i=>TaskAt(i)).ToArray();
        Update(tasks);
        var results=tasks.Select(Done).ToArray();
        results[5]=results[5] with{Phase=Phase.Failed};
        Check(Update(results)==Signal.Error&&t.Visible.Count==3&&t.Waiting.Count==3&&events.Observe()==null,
            "coalesced batch, error priority, one cue covering queued cards");
        t.Tick(Clock.Now+20000);
        Check(t.Waiting.Count==0&&events.Observe()==null,"promoting the next cards does not glint again");
        t.Tick(Clock.Now+40000);
        Check(t.Visible.Count==0&&events.Observe()==null&&!events.Outstanding,"old unread counts stay quiet");

        t=Model();events=new(t);
        Check(Update(question,old)==null&&!events.Outstanding,"initial saved questions and offline results do not replay");
        Check(Update(question,a with{Id=Id(9),Turn="turn9"})==null,"another live task starts quietly");
        Check(Update(question,TaskAt(9,Phase.Completed,false))==Signal.Success,"new result with existing pending request");
    }

    private static void AlertPixels()
    {
        foreach(var kind in SkinCatalog.All)
        {
            var skin=new Skin(kind);
            byte[] Draw(double t,double phase=0,Signal state=Signal.Success)
            {
                var v=new DrawingVisual();
                using(var d=v.RenderOpen())
                {
                    d.PushTransform(new ScaleTransform(2,2));
                    skin.DrawGlyph(d,GlyphRole.Logo,new(32,32),0,t,true,inHeader:true);
                    skin.DrawAttention(d,state,phase);
                    d.Pop();
                }
                var b=PaintEmblem(v,64,64);
                var bytes=new byte[64*64*4];b.CopyPixels(bytes,256,0);
                return bytes;
            }
            var plain=Draw(1.5);
            var peak=Draw(1.5,.34);
            var failure=Draw(1.5,.34,Signal.Error);
            var input=Draw(1.5,.34,Signal.Input);
            Check(!plain.SequenceEqual(peak)&&!peak.SequenceEqual(failure)&&!failure.SequenceEqual(input)&&
                !input.SequenceEqual(peak)&&!plain.SequenceEqual(Draw(1.5,.72,Signal.Approval)),
                kind+" completion, failure and action highlights");
            Check(plain.SequenceEqual(Draw(1.5,1))&&plain.SequenceEqual(Draw(1.5,.05)),
                kind+" artwork unaffected before and after the cue");
            if(kind!=SkinKind.Knight)continue;
            byte[] Hardware(byte[] frame)=>Enumerable.Range(34,8).SelectMany(row=>frame.Skip((row*64+24)*4).Take(8*4)).ToArray();
            var still=Hardware(plain);
            Check(Enumerable.Range(0,90).All(i=>still.SequenceEqual(Hardware(Draw(i*.08))))&&
                !still.SequenceEqual(Hardware(peak)),"knight rivet stays steady for a full wind cycle and lights on demand");
        }
    }

    private static void AlertTransitions()
    {
        var t=Model();var opt=t.Options;opt.Palette=SkinKind.SilverSteed;
        t.Apply(Snap([TaskAt(1),TaskAt(2)]));
        var skin=Skin.From(opt);
        var ui=new Views(t,skin);
        using var dock=new DockSurface(null,skin);
        dock.SetBadge(ui.Handle(true),true);
        var list=ui.CreateDrawer(true);list.Update(false,320);dock.SetList(list,skin);
        var window=new Window{Opacity=0,ShowInTaskbar=false,ShowActivated=false,WindowStyle=WindowStyle.None,
            AllowsTransparency=true,SizeToContent=SizeToContent.WidthAndHeight,Content=dock};
        var area=new System.Drawing.Rectangle(0,0,DockSurface.Span,360);
        dock.Present(area,1,opt,false,false);
        window.Show();window.UpdateLayout();skin.Icons.Configure(true,opt);
        var mark=Nodes<PulseGlyph>(dock.Logo).Single();
        void Settle()
        {
            for(int i=0;dock.Moving&&i<500;i++)dock.Advance(.01);
            if(dock.Moving)throw new TimeoutException("badge attention transition");
        }
        foreach(var motion in Enum.GetValues<MotionPreset>())
        {
            opt.Animation=motion;
            dock.Present(area,1,opt,true,true);
            dock.Notify(Signal.Success);
            dock.Advance(.06);
            bool quiet=!dock.Moving||!mark.InHeader&&!dock.Cue.Awake;
            dock.Present(area,1,opt,false,true);
            Settle();
            dock.Notify(Signal.Error);
            Check(quiet&&!mark.InHeader&&!dock.Cue.Awake,motion+" reversal drops queued light and folded error");
            dock.Present(area,1,opt,true,true);
            Settle();
            Check(mark.InHeader&&!dock.Cue.Awake,motion+" only the fully open title has decorations, no stale signal");
            dock.Notify(Signal.Input);
            bool request=dock.Cue.Awake==Motion.Enabled;
            dock.Present(area,1,opt,false,true);
            Check(request&&!mark.InHeader&&!dock.Cue.Awake,motion+" collapse stops active lights immediately");
            Settle();
        }
        window.Close();
    }

    private static void AlertOverlay(Application app)
    {
        var t=Model();var opt=t.Options;
        opt.Palette=SkinKind.SilverSteed;opt.IconFps=60;opt.Pinned=false;opt.Position=AwayFromPointer(opt);
        opt.Left=System.Windows.Forms.Cursor.Position.X>Desktop.ScreenFor(opt).WorkingArea.Left+Desktop.ScreenFor(opt).WorkingArea.Width/2;
        opt.Seconds=6;opt.Animation=MotionPreset.Funnel;
        var a=TaskAt(1);var b=TaskAt(2);var c=TaskAt(3);
        using var live=new Overlay(t,Skin.From(opt));
        void Change(params Chat[] chats)
        {
            t.Apply(Snap(chats,Clock.Now));live.Refresh();StepLoop(60);
        }
        void Settle(DockSurface d)
        {
            var timer=Stopwatch.StartNew();
            while(d.Moving&&timer.ElapsedMilliseconds<3500)StepLoop(16);
            if(d.Moving)throw new TimeoutException("automatic reveal");
        }
        void TraceDock(string step,DockSurface d)
        {
            Console.WriteLine($"{step} {live.PanelMode}, open={d.Open}, moving={d.Moving}, over={d.IsMouseOver}, "+
                $"height={d.Outline.Height}, logo={d.Logo.Opacity}, unreadOnly={t.ResultsOnly}, header={d.HeaderVisible}, "+
                $"awake={d.Cue.Awake}, phase={d.Cue.Phase:F3}, signal={d.Cue.Reason}, clock={d.Icons.Playing}, visible={d.Cue.IsVisible}");
        }
        live.CheckDisplay();
        Change();
        Change(a with{Question="q:idle",QuestionTime=Clock.Now});
        var dock=app.Windows.OfType<Flyout>().SelectMany(w=>Nodes<DockSurface>(w)).Single();
        Settle(dock);StepLoop(240);
        Check(dock.Open&&(!Motion.Enabled||dock.Cue is {Awake:true,Reason:Signal.Input,Phase:>0}),
            "first live question following idle startup");
        Change(a,b);
        Settle(dock);
        Check(!dock.Cue.Awake&&dock.Icons.Running==Motion.Enabled,"normal operation on the desktop has no glint");
        var done=b with{Phase=Phase.Completed,Read=false,End=Clock.Now};
        Change(a,done);Settle(dock);StepLoop(320);
        IEnumerable<StatusGlyph> Toasts()=>app.Windows.OfType<Flyout>().Where(w=>w.Kind=="toast")
            .SelectMany(w=>Nodes<StatusGlyph>(w));
        Check(!dock.Cue.Awake&&dock.Cue.Phase==0&&dock.Icons.Running==Motion.Enabled&&
            live.PanelMode=="handle"&&t.Unread.Count==1&&Toasts().Any(g=>g.State==Signal.Success&&!g.Announce()),
            "a result updates the count and toast without flashing or stopping the running emblem");
        live.Reveal();StepLoop(80);Settle(dock);
        Check(!dock.Cue.Awake&&dock.Open&&!Toasts().Any(g=>g.Announce()),"manual reveal does not replay old results");
        Change(a,c,done);Settle(dock);
        Change(a,c with{Phase=Phase.Completed,Read=false,End=Clock.Now},done);Settle(dock);StepLoop(240);
        Check(!Motion.Enabled||dock.Cue is {Awake:true,Reason:Signal.Success,Phase:>0}&&Toasts().Any(g=>g.Announce()),
            "a new completion can light the expanded header and arriving card");
        double phase=dock.Cue.Phase;live.Refresh(true);live.CheckDisplay();StepLoop(90);
        Check(!Motion.Enabled||dock.Cue.Phase>phase,"refresh does not restart the active cue");
        live.Poll(Clock.Now+1500);StepLoop(60);Settle(dock);
        TraceDock("leave",dock);
        Check(!dock.Open&&!dock.Cue.Awake&&!Toasts().Any(g=>g.Announce()),"closing cancels even an active cue");
        Change(a with{Question="q:new",QuestionTime=Clock.Now},done);
        Settle(dock);StepLoop(340);
        Check(dock.Open&&!dock.Icons.Running&&
            (!Motion.Enabled||dock.Cue is {Awake:true,Reason:Signal.Input,Phase:>0}),"pending-only automatic reveal lights a resting title");
        t.Dismiss(t.Requests.Single(),Clock.Now);live.Refresh();StepLoop(60);Settle(dock);
        Check(!dock.Cue.Awake,"handling the question ends its cue");
        t.AddWindows(new("approval",Signal.Approval,Clock.Now,[a.Id]));live.Refresh();StepLoop(50);Settle(dock);
        Check(dock.Open&&(!Motion.Enabled||dock.Cue is {Awake:true,Reason:Signal.Approval}),"automatic consent prompt");
        Change(a with{Phase=Phase.Completed,End=Clock.Now,Read=false},done);
        TraceDock("finish",dock);
        Check(!dock.Cue.Awake,"the resolved approval cannot flash during collapse");
        Settle(dock);StepLoop(420);
        TraceDock("settled",dock);
        Check(t.ResultsOnly&&!dock.Open&&dock.Outline.Height==40&&dock.Logo.Opacity==0&&!dock.Cue.Awake,
            "the final count stays still when the last task ends");
        live.Reveal();StepLoop(80);Settle(dock);dock.Notify(Signal.Success);StepLoop(75);
        Check(!Motion.Enabled||dock.Cue.Awake,"open results can still show a cue");
        opt.IconsPaused=true;live.Theme(Skin.From(opt));StepLoop(75);
        Check(!dock.Icons.Playing&&!dock.Cue.Awake,"pause drops the current glint immediately");
        live.Poll(Clock.Now+1500);Settle(dock);
        Change(c);Change(c with{Phase=Phase.Completed,Read=false,End=Clock.Now});
        opt.IconsPaused=false;live.Theme(Skin.From(opt));StepLoop(100);
        Check(!dock.Cue.Awake,"resuming does not replay notifications received while paused");
        opt.Palette=SkinKind.Honey;live.Theme(Skin.From(opt));StepLoop(90);
        Check(!dock.Cue.Awake,"changing theme is silent");
        Change(a,b);
        Change(a,b with{Phase=Phase.Failed,End=Clock.Now});Settle(dock);
        Check(!dock.Cue.Awake&&t.Failed.Count==1,"failure while another task runs stays quiet");
        Change(a with{Phase=Phase.Failed,End=Clock.Now});StepLoop(240);
        Check(live.PanelMode=="handle"&&t.ResultsOnly&&t.Failed.Count==1&&!dock.Cue.Awake&&
            Toasts().Any(g=>g.State==Signal.Error&&!g.Announce()),"last failure keeps a steady badge and its notification card");
        Change();StepLoop(240);
        Check(!live.PanelVisible&&!dock.Cue.Awake,"empty desktop remains silent");
    }
}
