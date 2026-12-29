// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

internal static partial class Program
{
    private static void HeightMotion(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model();t.Options.Pinned=true;t.Options.Left=false;t.Options.Rows=3;
        t.Options.Position=.45;
        t.Options.Animation=MotionPreset.Ripple;
        using var overlay=new Overlay(t,Skin.From(t.Options));
        var examples=StudioTasks();
        var a=examples[0];var b=examples[1];
        var c=TaskAt(7) with{Name="校对目录页",Project="开发者手册",Start=now-114000};
        var d=TaskAt(8) with{Name="整理会议纪要",Project="团队日历",Start=now-94000};
        var e=TaskAt(9) with{Name="检查页面布局",Project="每周简报",Start=now-37000};
        var done=examples[3] with{End=now-43000};
        void Apply(params Chat[] chats){t.Apply(Snap(chats,Clock.Now));overlay.Refresh();}
        void Pump(int ms)
        {
            var frame=new DispatcherFrame();
            var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromMilliseconds(ms)};
            timer.Tick+=(_,_)=>{timer.Stop();frame.Continue=false;};timer.Start();Dispatcher.PushFrame(frame);
        }
        Apply(a,b,done);Pump(310);
        var win=app.Windows.OfType<Flyout>().Single();
        var handle=new WindowInteropHelper(win).Handle;
        var dock=Nodes<DockSurface>(win).Single();
        var screen=Desktop.ScreenFor(t.Options);var scale=Desktop.Scale(screen);
        var area=screen.WorkingArea;
        var anchor=area.Top+t.Options.Position*area.Height;
        var unread=Nodes<Button>(win).Single(b=>b.Tag is Notice);
        var retained=Nodes<Button>(win).Single(b=>Equals(b.Tag,a.Id));
        var fold=Nodes<Button>(win).Single(b=>Equals(b.ToolTip,"展开或收起运行任务"));
        void Toggle()=>fold.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        void Wait()
        {
            for(int i=0;i<80&&dock.Moving;i++)Pump(18);
            if(dock.Moving)throw new TimeoutException("Height spring did not settle");
            Pump(35);
        }
        double Gap(FrameworkElement child)=>dock.Outline.Bottom-child.TranslatePoint(new Point(),dock).Y;
        bool Inside(Button row)
        {
            var hit=win.InputHitTest(row.TranslatePoint(new Point(25,20),win)) as DependencyObject;
            return hit!=null&&(hit==row||row.IsAncestorOf(hit));
        }
        const int width=360,height=558;
        BitmapSource Capture()=>CaptureWindow(win,scale,area.Right,anchor,width,height);
        var frames=new List<(BitmapSource image,double ms)>();
        var strips=Skin.Stack();
        var gap=Gap(unread);
        if(preview)frames.Add((Capture(),580));
        void MotionCheck(string name,Action change,double delta,bool toggle=false)
        {
            var start=dock.Outline.Height;
            var top=dock.FrameTop;
            var previousGap=toggle?Gap(fold):0;
            var clock=Stopwatch.StartNew();
            change();
            var target=dock.PanelHeight;
            Check(Math.Abs(target-start-delta)<.01&&(!Motion.Enabled||
                dock.Sizing&&Math.Abs(dock.Outline.Height-start)<.01&&Math.Abs(top-dock.FrameTop)<1),
                $"{name}: retains the current geometry on the triggering frame");
            var loop=new DispatcherFrame();
            var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromSeconds(4)};
            timer.Tick+=(_,_)=>loop.Continue=false;
            List<double> positions=[];
            List<BitmapSource> stills=[];
            bool continuous=true,hits=true;
            double spread=0,foldSpread=0,last=0,arrived=0,landed=0;
            int marker=0;
            double[] points=[.05,.34,.65,.92,1.012];
            void Frame(object? sender,EventArgs args)
            {
                var ms=clock.Elapsed.TotalMilliseconds;
                continuous&=new WindowInteropHelper(win).Handle==handle&&win.IsVisible&&((Grid)win.Content).Opacity==1&&
                    dock.Outline.Width==Views.Width&&dock.FrameTop>=area.Top-1&&
                    dock.FrameTop+dock.Outline.Height*scale<=area.Bottom+1&&unread.IsVisible;
                positions.Add(dock.Outline.Height);
                if(arrived==0&&(dock.Outline.Height-start)/delta>=1)arrived=ms;
                landed=ms;
                spread=Math.Max(spread,Math.Abs(Gap(unread)-gap));
                if(toggle)
                {
                    foldSpread=Math.Max(foldSpread,Math.Abs(Gap(fold)-previousGap));
                    bool foldHit=Inside(fold),unreadHit=Inside(unread);
                    if(hits&&(!foldHit||!unreadHit))
                        Console.WriteLine($"Miss at {ms:F2} ms, fold {foldHit}, unread {unreadHit}, height {dock.Outline.Height}, cursor over={win.IsMouseOver}");
                    hits&=foldHit&&unreadHit;
                }
                if(preview)
                {
                    var shot=Capture();
                    if(last>0)frames[^1]=(frames[^1].image,ms-last);
                    frames.Add((shot,toggle?630:480));last=ms;
                    if(marker<points.Length&&(dock.Outline.Height-start)/delta>=points[marker])
                    {
                        stills.Add(shot);marker++;
                    }
                }
                if(!dock.Moving)loop.Continue=false;
            }
            CompositionTarget.Rendering+=Frame;timer.Start();
            try{Dispatcher.PushFrame(loop);}
            finally{timer.Stop();CompositionTarget.Rendering-=Frame;}
            Wait();
            double peak=delta>0?positions.Max()-target:target-positions.Min();
            Console.WriteLine($"{name}: {positions.Count} frames, {start:F1} -> {target:F1} DIP, rebound {peak:F2}, first crossing {arrived:F1} ms, settled {landed:F1} ms, unread drift {spread:F2}, fold drift {foldSpread:F2}");
            Check(continuous&&spread<1.5&&foldSpread<1.5&&hits,$"{name}: one window, moving controls and unread row remain aligned (continuous={continuous}, hits={hits})");
            if(Motion.Enabled)
                Check(positions.Any(h=>(h-start)/delta is >.001 and <.999)&&peak is >.15 and <=10.01,
                    $"{name}: passes through intermediate heights and returns from bounded overshoot");
            Check(Math.Abs(win.ActualHeight*scale-area.Height)<2&&dock.Outline.Height==target&&Inside(unread),
                $"{name}: stable viewport, exact visible height and last row accepts input");
            if(preview)
            {
                stills.Add(Capture());
                var strip=Skin.Line(stills.Select(b=>(UIElement)new Image{Source=b,Width=180,Height=279}).ToArray());
                strips.Children.Add(strip);
            }
        }
        MotionCheck("insert",()=>Apply(a,b,c,done),54);
        Check(Inside(retained),"existing row moved down by one slot with its hit target");
        MotionCheck("cross fold threshold",()=>Apply(a,b,c,d,e,done),34);
        MotionCheck("unfold",Toggle,108,true);
        var tail=Nodes<Button>(win).Single(v=>Equals(v.Tag,a.Id));
        MotionCheck("fold",Toggle,-108,true);
        Check(!Nodes<Button>(win).Contains(tail),"retired rows are released after the fold");
        MotionCheck("remove two",()=>Apply(a,b,c,done),-34);
        MotionCheck("remove one",()=>Apply(a,b,done),-54);
        Check(Inside(Nodes<Button>(win).Single(v=>Equals(v.Tag,a.Id)))&&!fold.IsVisible,"removing several tasks restores the compact list and releases fold control");
        if(preview)
        {
            SaveAnimation(frames,"height.gif");
            SaveImage(strips,"height-strip.png");
        }
        Apply(a,b,c,d,e,done);Wait();
        Toggle();Pump(51);
        var pos=dock.Outline.Height;var speed=dock.HeightVelocity;
        Toggle();
        Check(!Motion.Enabled||speed!=0&&dock.Outline.Height==pos&&dock.HeightVelocity==speed,
            "fold reversal retains the current height and velocity");
        Pump(43);Toggle();Wait();
        Check(dock.Outline.Height==503&&Inside(fold)&&Inside(unread),"quick fold/unfold reversal settles without a stale clip");
        Apply(a,b,done);Pump(48);
        var y=dock.FrameTop;speed=dock.HeightVelocity;
        Apply(a,b,c,done);
        Check(!Motion.Enabled||Math.Abs(y-dock.FrameTop)<.01&&speed==dock.HeightVelocity,"add while shrinking preserves anchor and velocity");
        Wait();
        Check(dock.Outline.Height==361&&Nodes<Button>(win).Count(v=>v.Tag is string)==3,"reinsert reuses exiting rows with no duplicates");
        b=b with{Name="完善周报统计表"};Apply(a,b,c,done);
        Check(!dock.Moving&&Nodes<Button>(win).Single(v=>Equals(v.Tag,b.Id)).Opacity==1,
            "a title-only refresh does not restart the entrance animation");
        var result=c with{Phase=Phase.Completed,End=Clock.Now,Read=false};
        Apply(a,b,result,done);
        Check((!Motion.Enabled||dock.Sizing)&&dock.PanelHeight==361&&dock.DisplayHeight==361,
            "internal boundaries animate even if a completion leaves total height unchanged");
        Wait();
        Check(Inside(unread)&&Nodes<Button>(win).Count(v=>v.Tag is Notice&&Inside(v))==2&&
            Nodes<Button>(win).Count(v=>v.Tag is string&&Inside(v))==2,
            "completion replaces its live row with a clickable unread result");
        Apply(a,b,result with{Read=true},done);Wait();
        Check(dock.DisplayHeight==307&&Inside(unread)&&overlay.ToastCount==0,"reading one result contracts only the unread list");
        Apply(a,b,done with{Read=true});Wait();
        Check(dock.DisplayHeight==211&&!Nodes<Button>(win).Any(v=>v.Tag is Notice)&&Inside(Nodes<Button>(win).Last(v=>v.Tag is string)),
            "last read receipt retracts the section, title and divider");
        t.Options.Position=.1;overlay.Refresh(true);
        Apply(a,b,done,TaskAt(19,Phase.Completed,false) with{End=Clock.Now});
        Pump(55);
        var card=app.Windows.OfType<Flyout>().First(w=>w.Kind=="toast");
        var cardAt=card.PointToScreen(new Point(Flyout.Gutter,Flyout.Gutter));
        Check(cardAt.X+Views.Width*scale<area.Right-Views.Width*scale||
            Math.Abs(cardAt.Y-dock.FrameTop-(dock.Outline.Height+10)*scale)<2,
            "a completion card stays clear of the moving panel");
        Wait();
        Check(dock.DisplayHeight==361&&Nodes<Button>(win).Count(v=>v.Tag is Notice&&Inside(v))==2,
            "unread rows and their viewport reopen together");
        unread=Nodes<Button>(win).Single(v=>v.Tag is Notice n&&n.ChatId==done.Id);
        t.Options.Left=true;t.Options.Position=.99;overlay.Refresh(true);
        var many=Enumerable.Range(20,140).Select(i=>TaskAt(i)).Append(done).ToArray();
        Apply(many);Wait();Toggle();Wait();
        var upper=Nodes<ScrollViewer>(win).First();
        Check(upper.ScrollableHeight>0&&Nodes<Button>(upper).Count()<40&&dock.FrameTop+dock.Outline.Height*scale<=area.Bottom+1,
            "large list near the bottom edge stays bounded and virtualized");
        upper.ScrollToBottom();Pump(110);Toggle();Wait();
        Check(upper.VerticalOffset==0&&Nodes<Button>(upper).Count()==3&&Inside(fold)&&Inside(unread),
            "folding a scrolled list restores the first page without stale rows");
        Toggle();Pump(42);overlay.SwitchPin();overlay.Poll(Clock.Now+4000);Pump(50);overlay.Reveal();Wait();
        Check(overlay.PanelMode=="drawer"&&dock.Progress==1&&Inside(fold)&&Inside(unread),
            "edge spring and list spring can reverse together");
        Apply(a,b,done);Pump(45);Apply();Pump(320);
        Check(!win.IsVisible&&!dock.Moving,"height animation releases its frame callback when the last task leaves");
        Console.WriteLine($"Total {passed}");
    }
}
