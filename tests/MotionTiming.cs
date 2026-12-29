// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

// Count to the first frame at the destination and also to the end of the rebound.
internal static partial class Program
{
    private static void MotionTiming()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        if(!SystemParameters.ClientAreaAnimation){Console.WriteLine("System animations disabled");return;}
        var t=Model();t.Options.Pinned=false;
        // A real hover intentionally cancels collapse. Keep this timing
        // fixture clear of the pointer without moving the user's mouse.
        var area=Desktop.ScreenFor(t.Options).WorkingArea;
        var cursor=System.Windows.Forms.Cursor.Position;
        t.Options.Left=cursor.X>area.Left+area.Width/2;
        t.Options.Position=cursor.Y>area.Top+area.Height/2 ? .2 : .8;
        using var overlay=new Overlay(t,Skin.From(t.Options));
        t.Apply(Snap([TaskAt(0),TaskAt(1),TaskAt(2)]));
        Console.WriteLine($"WPF / {typeof(Overlay).Assembly.GetName().Version} / 3 running / animations enabled");
        double Measure(string kind,Action act,out double landed)
        {
            var frame=new DispatcherFrame();
            var stopwatch=new Stopwatch();
            bool observed=false;
            double elapsed=0,arrival=0;
            var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromSeconds(4)};
            timer.Tick+=(_,_)=>frame.Continue=false;
            void OnRender(object? sender,EventArgs args)
            {
                var visible=app.Windows.OfType<Flyout>().Where(f=>f.IsVisible).ToArray();
                var target=visible.FirstOrDefault(f=>f.Kind==kind);
                if(target?.Content is not FrameworkElement host||host.RenderTransform is not TranslateTransform move)return;
                if(move.X!=0||host.Opacity!=1){observed=true;return;}
                var dock=Nodes<DockSurface>(host).Single();
                if(arrival==0&&(kind=="drawer"?dock.Progress>=1:dock.Progress<=0))arrival=stopwatch.Elapsed.TotalMilliseconds;
                if(dock.Moving){observed=true;return;}
                if(!observed||visible.Length!=1)return;
                elapsed=stopwatch.Elapsed.TotalMilliseconds;
                frame.Continue=false;
            }
            CompositionTarget.Rendering+=OnRender;timer.Start();
            try
            {
                stopwatch.Start();act();Dispatcher.PushFrame(frame);
            }
            finally{timer.Stop();CompositionTarget.Rendering-=OnRender;}
            if(elapsed==0)throw new InvalidOperationException($"No settled frame: target {kind}, mode {overlay.PanelMode}, moving {observed}");
            landed=arrival;
            return elapsed;
        }
        Measure("handle",()=>overlay.Refresh(true),out _);
        double[] open=new double[6],close=new double[6],arrive=new double[6],returning=new double[6];
        for(int i=0;i<open.Length;i++)
        {
            open[i]=Measure("drawer",overlay.Reveal,out arrive[i]);
            // Bypass only the intentional pointer-leave grace period for both builds.
            close[i]=Measure("handle",()=>overlay.Poll(Clock.Now+3000),out returning[i]);
            Console.WriteLine($"{(i==0?"warm-up":"sample "+i)}: open {arrive[i]:F1} / {open[i]:F1} ms, close {returning[i]:F1} / {close[i]:F1} ms");
        }
        static double Median(double[] values)=>values.Skip(1).Order().ElementAt(2);
        Console.WriteLine($"Median of 5: arrival / settle, open {Median(arrive):F1} / {Median(open):F1} ms, close {Median(returning):F1} / {Median(close):F1} ms (excludes pointer-leave grace period)");
    }
}
