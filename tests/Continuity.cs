// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

internal static partial class Program
{
    [DllImport("user32.dll")] private static extern bool GetWindowRect(nint hwnd,out NativeRect rect);
    [DllImport("user32.dll")] private static extern nint WindowFromPoint(System.Drawing.Point pt);
    [StructLayout(LayoutKind.Sequential)] private struct NativeRect
    {
        public int Left,Top,Right,Bottom;
        public override string ToString()=>$"{Left},{Top} {Right-Left}x{Bottom-Top}";
    }
    private static void StepLoop(int ms)
    {
        var loop=new DispatcherFrame();
        var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromMilliseconds(ms)};
        timer.Tick+=(_,_)=>{timer.Stop();loop.Continue=false;};timer.Start();Dispatcher.PushFrame(loop);
    }
    private static void Continuity(bool baseline)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var m=Model();var opt=m.Options;
        opt.Left=false;opt.Position=.23;opt.Pinned=false;opt.Animation=MotionPreset.Silk;opt.Palette=SkinKind.Cloud;
        var chats=Enumerable.Range(0,4).Select(i=>TaskAt(i)).ToArray();
        m.Apply(Snap(chats));
        using var overlay=new Overlay(m,Skin.From(opt));
        overlay.Refresh();StepLoop(320);
        var win=app.Windows.OfType<Flyout>().Single();
        var handle=new WindowInteropHelper(win).Handle;
        var source=HwndSource.FromHwnd(handle)!;
        var dock=Nodes<DockSurface>(win).Single();
        NativeRect Bounds(){GetWindowRect(handle,out var rect);return rect;}
        Console.WriteLine($"ALsTaskPulse {typeof(Overlay).Assembly.GetName().Version} / native host coordinates in physical px");
        foreach(var preset in Enum.GetValues<MotionPreset>())
        {
            opt.Animation=preset;opt.Left=preset is MotionPreset.Ripple or MotionPreset.Funnel;
            opt.Palette=preset switch{MotionPreset.Jelly=>SkinKind.Carbon,MotionPreset.Ripple=>SkinKind.Silver,_=>SkinKind.Cloud};
            var work=Desktop.ScreenFor(opt).WorkingArea;
            opt.Position=System.Windows.Forms.Cursor.Position.Y<work.Top+work.Height/2?.77:.23;
            overlay.Theme(Skin.From(opt));StepLoop(100);
            var initial=Bounds();var pulse=dock.Logo;
            int changed=0,frames=0,misses=0;
            var anchor=dock.PointToScreen(new Point(dock.Outline.Left+21,dock.Outline.Top+dock.Outline.Height/2));
            var probe=new System.Drawing.Point((int)anchor.X,(int)anchor.Y);
            bool opaque=true,inside=true;
            double peak=0;
            nint Message(nint h,int msg,nint w,nint l,ref bool handled)
            {
                if(msg is 3 or 5)changed++; // WM_MOVE, WM_SIZE
                return 0;
            }
            void Frame(object? sender,EventArgs e)
            {
                frames++;
                if(WindowFromPoint(probe)!=handle)misses++;
                opaque&=win.IsVisible&&((Grid)win.Content).Opacity==1&&dock.Logo==pulse&&pulse.Opacity==1;
                var box=dock.Outline;
                var p=dock.TranslatePoint(box.TopLeft,win);
                inside&=p.X>=-.5&&p.Y>=-.5&&p.X+box.Width<=win.ActualWidth+.5&&p.Y+box.Height<=win.ActualHeight+.5;
                peak=Math.Max(peak,box.Width);
            }
            void Settle(bool expanded)
            {
                // Reveal is posted at input priority. Wait for the requested
                // endpoint, even if the first timer fires before dispatch.
                var watch=Stopwatch.StartNew();
                long nextPoll=100;
                do
                {
                    StepLoop(12);
                    // A real mouse crossing the drawer postpones auto-hide.
                    // The desktop polls every 100 ms, including after it leaves.
                    if(!expanded&&dock.Open&&watch.ElapsedMilliseconds>=nextPoll)
                    {
                        Console.WriteLine($"Delayed close: {preset}, mouse over={win.IsMouseOver}, cursor={System.Windows.Forms.Cursor.Position}");
                        overlay.Poll(Clock.Now+3000);nextPoll=watch.ElapsedMilliseconds+100;
                    }
                }
                while((dock.Open!=expanded||dock.Moving)&&watch.ElapsedMilliseconds<4400);
                if(dock.Open!=expanded||dock.Moving||dock.Outline.Width!=(expanded?300:BadgeWidth(dock)))
                    throw new TimeoutException($"{preset}: expected open={expanded}, actual open={dock.Open}, moving={dock.Moving}, width={dock.Outline.Width}");
                StepLoop(70);
            }
            source.AddHook(Message);CompositionTarget.Rendering+=Frame;
            NativeRect open;
            int changesOnOpen;
            try
            {
                overlay.Reveal();Settle(true);open=Bounds();changesOnOpen=changed;
                overlay.Poll(Clock.Now+3000);Settle(false);
            }
            finally{source.RemoveHook(Message);CompositionTarget.Rendering-=Frame;}
            Console.WriteLine($"{preset} / {opt.Palette}: {initial} -> {open} -> {Bounds()}; WM_MOVE + WM_SIZE on open {changesOnOpen}, on close {changed-changesOnOpen}; {frames} samples; {misses} anchor misses; max width {peak:F1} DIP");
            if(baseline)continue;
            Check(changed==0&&initial.Equals(open)&&initial.Equals(Bounds()),$"{preset}: native window stays fixed from the first to the last frame");
            Check(misses==0,$"{preset}: Windows resolves the shared anchor to the same layered window on every sampled frame");
            Check(opaque&&inside&&frames>0&&peak>=300&&!dock.Moving&&dock.Outline.Width==BadgeWidth(dock)&&overlay.PanelMode=="handle",
                $"{preset}: shell stays in bounds and pulse never disappears");
            nint Under(Point p)
            {
                var pt=dock.PointToScreen(p);
                return WindowFromPoint(new((int)pt.X,(int)pt.Y));
            }
            var r=dock.Outline;
            var live=new Point(r.X+r.Width/2,r.Y+r.Height/2);
            var blank=live+new Vector(opt.Left?140:-140,0);
            Check(Under(live)==handle&&Under(blank)!=handle,$"{preset}: badge receives input, transparent space passes clicks to the desktop");
            overlay.Reveal();StepLoop(64);
            overlay.Poll(Clock.Now+3000);StepLoop(48);
            var x=dock.Progress;var velocity=dock.Velocity;
            overlay.Reveal();overlay.Refresh(true);
            bool retained=x==dock.Progress&&velocity==dock.Velocity;
            StepLoop(75);overlay.Poll(Clock.Now+3000);Settle(false);
            Check((retained||!Motion.Enabled)&&Bounds().Equals(initial)&&dock.Outline.Width==BadgeWidth(dock)&&!dock.Moving,
                $"{preset}: two quick reversals preserve position and velocity and close at the same anchor");
        }
        Console.WriteLine("Total "+passed);
    }
}
