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

internal static partial class Program
{
    private static void ToastMotion(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model();var opt=t.Options;
        opt.Pinned=false;opt.Position=.22;opt.Left=false;opt.Palette=SkinKind.Cloud;opt.Animation=MotionPreset.Silk;
        var running=TaskAt(3) with{Name="整理读书会笔记",Project="DemoNotes"};
        var overlay=new Overlay(t,Skin.From(opt));
        Flyout[] Windows()=>app.Windows.OfType<Flyout>().Where(w=>w.Kind=="toast").ToArray();
        ToastSurface Card(Flyout w)=>Nodes<ToastSurface>(w).Single();
        void Apply(params Chat[] list){t.Apply(Snap(list,Clock.Now));overlay.Refresh();}
        void Wait()
        {
            var watch=Stopwatch.StartNew();
            while(Windows().Any(w=>Card(w).Moving)&&watch.ElapsedMilliseconds<5500)StepLoop(9);
            StepLoop(25);
            if(Windows().Any(w=>Card(w).Moving))throw new TimeoutException("Toast did not settle");
        }
        void Expire(){t.Tick(Clock.Now+99000);overlay.Refresh();}
        List<(BitmapSource image,double ms)> frames=[];
        List<BitmapSource> stills=[];
        foreach(var preset in Enum.GetValues<MotionPreset>())
        {
            opt.Animation=preset;opt.Left=preset is MotionPreset.Jelly or MotionPreset.Ripple or MotionPreset.Pixel;
            opt.Palette=preset switch{MotionPreset.Jelly=>SkinKind.Carbon,MotionPreset.Ripple=>SkinKind.Silver,
                MotionPreset.Pixel=>SkinKind.Sand,MotionPreset.Funnel=>SkinKind.Vinyl,_=>SkinKind.Cloud};
            overlay.Theme(Skin.From(opt));
            Apply(running);StepLoop(100);
            bool error=preset==MotionPreset.Jelly;
            Apply(running with{Phase=error?Phase.Failed:Phase.Completed,End=Clock.Now,Read=false});
            var w=Windows().Single();var card=Card(w);
            var hwnd=new WindowInteropHelper(w).Handle;
            // Other desktop windows can legitimately switch foreground
            // during the test. Check this HWND at show and on every frame.
            bool activated=w.IsActive||GetForegroundWindow()==hwnd;
            w.Activated+=(_,_)=>activated=true;
            var host=(Grid)w.Content;
            GetWindowRect(hwnd,out var start);
            var monitor=Desktop.ScreenFor(opt);
            var area=monitor.WorkingArea;
            double dpi=Desktop.Scale(monitor);
            bool stable=true,rigid=true,clean=true,opening=true;
            double outside=0;
            List<double> offsets=[];
            var face=card.Children.Cast<Border>().Single();
            double Direction()=>opt.Left?card.Landing-card.Outline.Left:card.Outline.Left-card.Landing;
            bool Hidden()=>opt.Left?card.Outline.Right<=-9:card.Outline.Left>=card.Width+9;
            Console.WriteLine($"{preset}: work {area}, window {start}, card {card.Outline} / width {card.Width}, p={card.Progress:F3}");
            Check((opt.Left?start.Left==area.Left:start.Right==area.Right)&&(!Motion.Enabled||Hidden()),
                $"{preset} both the card and its shadow begin beyond the monitor edge");
            int shown=0;
            var clock=Stopwatch.StartNew();
            double last=0;
            BitmapSource Shot()=>CaptureWindow(w,dpi,opt.Left?start.Left+(int)Math.Round(384*dpi):start.Right,(start.Top+start.Bottom)/2d,384,110);
            void Observe(object? sender,EventArgs e)
            {
                if(!w.IsVisible)return;
                activated|=w.IsActive||GetForegroundWindow()==hwnd;
                GetWindowRect(hwnd,out var rect);
                stable&=rect.Equals(start)&&new WindowInteropHelper(w).Handle==hwnd&&host.Opacity==1&&
                    ((TranslateTransform)host.RenderTransform).X==0;
                var box=card.Outline;
                var bounds=face.TransformToAncestor(card).TransformBounds(new Rect(face.RenderSize));
                rigid&=Math.Abs(bounds.X-box.X)<.01&&Math.Abs(bounds.Width-Views.Width)<1&&Math.Abs(bounds.Height-Views.ToastHeight)<1&&
                    card.Opacity==1&&face.Opacity==1&&card.Children.Count==1&&face.OpacityMask==null;
                double x=Direction();
                if(opening)offsets.Add(x);
                else {clean&=x>=outside-.001;outside=x;}
                if(!preview)return;
                if(preset==MotionPreset.Silk)
                {
                    double ms=clock.Elapsed.TotalMilliseconds;
                    if(last>0)frames[^1]=(frames[^1].image,ms-last);
                    frames.Add((Shot(),opening?1180:480));last=ms;
                }
                if(opening&&shown<3&&card.Progress>=(shown switch{0=>.1,1=>.46,_=>.77}))
                {
                    stills.Add(Shot());shown++;
                }
            }
            CompositionTarget.Rendering+=Observe;
            Wait();
            CompositionTarget.Rendering-=Observe;
            if(preview){while(shown++<4)stills.Add(Shot());}
            Check(stable&&rigid&&card.Preset==preset&&card.Palette==opt.Palette&&card.Rate==1,
                $"{preset} translates one full-size opaque card inside a fixed native window");
            var origin=card.PointToScreen(card.Outline.TopLeft);
            double gap=opt.Left?origin.X-area.Left:area.Right-origin.X-Views.Width*dpi;
            Check(Math.Abs(gap-10*dpi)<2&&Direction()==0&&!card.Listening,
                $"{preset} settled at {gap:F1} px, offset {Direction():F2}, listening {card.Listening}");
            Check(!activated&&!w.ShowActivated&&(Desktop.GetWindowLongW(hwnd,-20)&0x08000000)!=0,
                $"{preset} no activation at show or during the animation");
            if(Motion.Enabled)
            {
                Console.WriteLine($"{preset} 1x, {offsets.Count} frames, {(opt.Left?"left":"right")}, rebound {-offsets.Min():F1} DIP");
                Check(offsets.Any(v=>v>40&&v<280)&&offsets.Min() is >=-18.001 and <-1,
                    $"{preset} crosses the screen edge and lands with bounded spring overshoot");
            }
            var b=Nodes<Button>(w).Single();
            var point=b.TranslatePoint(new Point(32,23),w);
            Notice? opened=null;overlay.OpenNotice=n=>opened=n;
            b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            Check(w.InputHitTest(point) is DependencyObject hit&&(b==hit||b.IsAncestorOf(hit))&&
                opened?.ChatId==running.Id&&opened.Type==(error?Signal.Error:Signal.Success),
                $"{preset} correct result and click target");
            opening=false;last=0;
            CompositionTarget.Rendering+=Observe;
            Expire();Wait();
            CompositionTarget.Rendering-=Observe;
            Check(!activated&&clean&&stable&&rigid&&Hidden()&&!card.Listening&&!card.IsHitTestVisible&&Windows().Length==0&&t.Unread.Count==(error?0:1),
                $"{preset} slides back out of sight without flashing or changing unread state");
        }
        if(preview)
        {
            SaveAnimation(frames,"toast.gif");
            var strip=Skin.Stack();
            for(int i=0;i<stills.Count;i+=4)strip.Children.Add(Skin.Line(stills.Skip(i).Take(4).Select(b=>
                (UIElement)new Image{Source=b,Width=307.2,Height=88}).ToArray()));
            SaveImage(strip,"toast-strip.png");
        }

        // Mousing over the handle during a notification must not send the
        // notification directly to the far end of the drawer's trajectory.
        opt.Left=false;opt.Animation=MotionPreset.Silk;opt.Palette=SkinKind.Cloud;
        overlay.Theme(Skin.From(opt));Apply(running);StepLoop(100);
        Apply(running with{Phase=Phase.Completed,End=Clock.Now,Read=false});Wait();
        var note=Windows().Single();
        var dock=app.Windows.OfType<Flyout>().SelectMany(Nodes<DockSurface>).Single();
        double scale=Desktop.Scale(Desktop.ScreenFor(opt));
        bool coupled=true;int tracking=0;
        void FollowEdge(object? sender,EventArgs e)
        {
            if(!dock.Moving)return;
            double top=note.PointToScreen(new Point(Flyout.Gutter,Flyout.Gutter)).Y;
            double edge=dock.FrameTop+(dock.Outline.Height+10)*scale;
            coupled&=Math.Abs(top-edge)<2;
            tracking++;
        }
        overlay.Reveal();StepLoop(32);
        CompositionTarget.Rendering+=FollowEdge;
        StepLoop(180);
        CompositionTarget.Rendering-=FollowEdge;
        overlay.Poll(Clock.Now+3000);
        CompositionTarget.Rendering+=FollowEdge;
        StepLoop(760);
        CompositionTarget.Rendering-=FollowEdge;
        Check(!Motion.Enabled||coupled&&tracking>2&&!dock.Moving&&dock.OutlineFrame==null,
            "notification follows the moving edge throughout the drawer's open and close");
        Expire();Wait();

        opt.Animation=MotionPreset.Silk;opt.Palette=SkinKind.Cloud;opt.Left=false;opt.SetRate(.25);
        overlay.Theme(Skin.From(opt));Apply(running);StepLoop(55);
        Apply(running with{Phase=Phase.Completed,End=Clock.Now,Read=false});
        var active=Windows().Single();var surface=Card(active);StepLoop(125);
        var motion=(surface.Progress,surface.Velocity);
        Check(!Motion.Enabled||surface.Progress is >0 and <.8&&surface.Listening&&surface.Rate==.25,"quarter speed retains intermediate frames");
        opt.SetRate(2);opt.Animation=MotionPreset.Jelly;opt.Palette=SkinKind.Carbon;
        overlay.Theme(Skin.From(opt));
        Check(motion==(surface.Progress,surface.Velocity)&&surface.Rate==2&&surface.Palette==SkinKind.Carbon&&
            surface.Preset==MotionPreset.Jelly&&Windows().Single()==active,"palette and speed change preserve the in-flight trajectory");
        // Before landing, a user can open the result from the list but the
        // reading timer cannot dismiss it yet.
        if(Motion.Enabled)
        {
            t.Tick(Clock.Now+99000);
            Check(t.Visible.Count==1,"entry is protected from timeout until the card lands");
        }
        t.Opened(t.Visible.Single().Event);overlay.Refresh();
        Check(!Motion.Enabled||motion==(surface.Progress,surface.Velocity)&&!surface.IsHitTestVisible,"exit in mid-entry preserves position and velocity and releases input");
        Wait();
        Check(Windows().Length==0&&!surface.Listening&&t.Unread.Count==1,"interrupted result closes cleanly");

        var batch=Enumerable.Range(3,4).Select(i=>TaskAt(i)).ToArray();
        Apply(batch);StepLoop(100);
        Apply(batch.Select((chat,i)=>chat with{End=Clock.Now+i,Phase=Phase.Completed,Read=false}).ToArray());
        Wait();
        var stack=Windows().OrderBy(w=>Card(w).Offset).ToArray();
        Check(stack.Length==3&&t.Waiting.Count==1&&t.Visible.All(r=>r.Until-r.Since==opt.Seconds*1000),
            "three visible results retain the configured timeout at double speed");
        var replacement=t.Waiting.Single();
        var middle=Card(stack[1]);var oldFace=middle.Children[0];
        bool swapped=false,offscreen=false;
        void WatchSwap(object? sender,EventArgs e)
        {
            if(swapped||middle.Children[0]==oldFace)return;
            swapped=true;
            offscreen=middle.Outline.Left>=middle.Width+9&&!middle.IsHitTestVisible;
        }
        t.Opened(t.Visible[1].Event);overlay.Refresh();
        Check(Windows().Length==3&&Windows().Contains(stack[1])&&(!Motion.Enabled||!Card(stack[1]).IsHitTestVisible),
            "a queued result reuses its vacated window with no competing hit targets");
        CompositionTarget.Rendering+=WatchSwap;
        Wait();
        CompositionTarget.Rendering-=WatchSwap;
        Check(!Motion.Enabled||swapped&&offscreen,"the next message replaces the old one only outside the monitor");
        Notice? next=null;overlay.OpenNotice=n=>next=n;
        Nodes<Button>(stack[1]).Single().RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Check(next==replacement&&t.Unread.Count==4,"after handoff only the new result can be opened");
        bool moved=false;
        void Watch(object? sender,EventArgs e){moved|=Card(stack[1]).Offset is >0 and <72;}
        CompositionTarget.Rendering+=Watch;
        t.Opened(t.Visible[0].Event);overlay.Refresh();Wait();
        CompositionTarget.Rendering-=Watch;
        Check(Windows().Length==2&&Card(stack[1]).Offset==0&&Card(stack[2]).Offset==72&&(!Motion.Enabled||moved),
            "survivors settle one pitch higher without replaying their entry");
        Expire();Wait();
        Check(Windows().Length==0&&t.Unread.Count==4&&overlay.ToastCount==0,"burst leaves no visible window or lost receipt");
        opt.Position=.5;opt.Rows=12;opt.Pinned=true;opt.SetRate(1);
        var tall=Enumerable.Range(10,13).Select(i=>TaskAt(i)).ToArray();
        Apply(tall);StepLoop(350);
        tall[^1]=tall[^1] with{Phase=Phase.Completed,End=Clock.Now,Read=false};
        Apply(tall);
        var side=Card(Windows().Single());
        bool beganOutside=side.Outline.Left>=side.Width+9;
        Wait();
        var display=Desktop.ScreenFor(opt).WorkingArea;
        double sideGap=(display.Right-side.PointToScreen(side.Outline.TopRight).X)/scale;
        Check((beganOutside||!Motion.Enabled)&&Math.Abs(sideGap-(side.Width>600?322:10))<2&&side.Outline.X==side.Landing,
            $"tall drawer still slides in from the monitor, landing {sideGap:F1} DIP inside");
        Expire();Wait();
        Apply(running);
        Apply(running with{Phase=Phase.Completed,End=Clock.Now,Read=false});
        var final=Card(Windows().Single());StepLoop(30);
        overlay.Dispose();
        Check(!final.Listening&&Windows().Length==0,"shutting down mid-entry detaches the renderer");
        ReadWindows(app);
        Console.WriteLine($"Total {passed}");
    }
}
