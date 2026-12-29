// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

internal static partial class Program
{
    private static void PlumeSamples(Skin skin,int hz)
    {
        // Inspect the same retained image that WPF uses on the desktop.
        // Sampling its pixels offline works even without a 360 Hz monitor.
        var layer=new Skin.LivePlume();
        var drawing=new DrawingGroup();
        using(var dc=drawing.Open())layer.Draw(skin,dc,new(38,38));
        static IEnumerable<WriteableBitmap> Surfaces(Drawing d)
        {
            if(d is ImageDrawing {ImageSource:WriteableBitmap surface})yield return surface;
            if(d is DrawingGroup group)
                foreach(var child in group.Children)
                    foreach(var raster in Surfaces(child))yield return raster;
        }
        var surface=Surfaces(drawing).Single();
        int stride=surface.PixelWidth*4;
        var first=new byte[stride*surface.PixelHeight];
        var previous=new byte[first.Length];var current=new byte[first.Length];
        layer.Update(0);surface.CopyPixels(first,stride,0);first.CopyTo(previous,0);
        int steps=(int)Math.Round(Skin.EmblemPeriod*hz),changed=0;
        for(int i=1;i<=steps;i++)
        {
            layer.Update(i/(double)hz);
            surface.CopyPixels(current,stride,0);
            if(!previous.AsSpan().SequenceEqual(current))changed++;
            (previous,current)=(current,previous);
        }
        Check(changed==steps&&previous.AsSpan().SequenceEqual(first),
            $"{hz} Hz: {changed}/{steps} adjacent plume buffers changed and the full cycle closed exactly");
    }

    private static void RateTimings(Skin skin)
    {
        Check(!RateHealthy(300,130,7.7,.1)&&!RateHealthy(300,299,13,0)&&!RateHealthy(300,290,4,.08)&&
            RateHealthy(300,296,4.1,.003),"catch low throughput, long p95 and repeated missed refreshes");
        Check(!IconCadence.For(360,0).HighRate&&!IconCadence.For(60,300).HighRate&&
            IconCadence.For(300,300).HighRate&&IconCadence.For(360,360).HighRate,"monitor full-rate high-refresh displays only when supported");
        var options=new Settings{IconFps=120,FollowScreenRate=true};
        Check(options.TargetFps(0)==120&&options.TargetFps(1)==120&&options.TargetFps(480)==360,
            "unknown modes fall back to the stored manual rate, fast panels cap at 360");
        foreach(int hz in new[]{300,360})
        {
            Check(options.TargetFps(hz)==hz&&options.IconFps==120,"follow "+hz+" without changing manual rate");
            var health=new FrameHealth();
            bool switchClock=false;
            for(int i=1;i<=hz;i++)
                if(i!=5&&i!=6)switchClock|=health.Behind(i/(double)hz,hz);
            Check(!switchClock,$"{hz} Hz retains the animation clock after a single short stall");
            for(int i=2;i<=hz;i+=2)switchClock|=health.Behind(1+i/(double)hz,hz);
            Check(switchClock,$"{hz} Hz recognizes sustained half-rate updates");
            foreach(int fps in new[]{120,240,300,360})
            {
                var plan=IconCadence.For(fps,hz);
                int target=Math.Min(fps,hz);
                bool valid=plan.ClockHz==hz&&plan.Target==target;
                long previous=0;
                for(int i=1;i<=target*10;i++)
                {
                    long due=plan.Due(i);
                    double seconds=due/(double)TimeSpan.TicksPerSecond;
                    valid&=due>previous&&plan.Slot(seconds)==i&&Math.Abs(seconds-i/(double)target)<=.5/hz+1e-7;
                    previous=due;
                }
                Check(valid&&previous==10*TimeSpan.TicksPerSecond,$"{fps} on {hz} Hz: nearest refresh, no duplicates or accumulated drift over 10 s");
            }
            var plume=new PlumeClock();
            var cue=new AttentionGlyph(skin);
            cue.Restart();
            int end=0;
            for(int i=1;i<=hz*7.2;i++)
            {
                plume.Advance(1d/hz,hz);
                if(cue.Awake){cue.Advance(1d/hz);end=i;}
            }
            Check(Math.Abs(plume.Seconds-7.2)<1e-6&&Math.Abs(end/(double)hz-1.72)<=1d/hz&&!cue.Awake&&cue.Phase==0,
                $"{hz} Hz preserves the plume cycle and one-shot reminder duration");
            PlumeSamples(skin,hz);
        }
    }
    private static void RateSettings(Application app)
    {
        var tracker=Model();var opt=tracker.Options;
        opt.IconFps=120;opt.Palette=SkinKind.Knight;opt.Left=false;opt.Pinned=false;
        var dialogs=new Dialogs(tracker,new()){Status=()=>"已连接本机 Codex"};
        Window Open()
        {
            dialogs.Settings();var window=ParkSettings(app);StepLoop(260);return window;
        }
        var win=Open();
        Button Choice(string label)=>Nodes<Button>(win).Single(b=>AutomationProperties.GetName(b)==label);
        void Press(string label)=>Choice(label).RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        IconRateControl Rate()=>Nodes<IconRateControl>(win).Single();
        IconMotion Preview()=>Nodes<DockSurface>(win).Single().Icons;
        bool Selected(string label)=>AutomationProperties.GetItemStatus(Choice(label))=="已选中";
        var unchanged=JsonSerializer.Serialize(opt);
        Check(Selected("120 FPS")&&!Rate().Follow&&Preview().Fps==120,"existing 120 FPS remains manual");
        SaveImageClone(win,"settings-refresh.png");
        foreach(int value in new[]{240,300,360})
        {
            Press(value+" FPS");StepLoop(85);
            Check(Selected(value+" FPS")&&!Rate().Follow&&Rate().Value==value&&Preview().Fps==value&&opt.IconFps==120,
                "preset previews in isolation at "+value);
        }
        SaveImageClone(win,"settings-360.png");
        Press("取消");StepLoop(80);
        Check(unchanged==JsonSerializer.Serialize(opt),"cancel restores all options");
        win=Open();Press("跟随屏幕");
        foreach(int hz in new[]{300,360,0,480,60})
        {
            Rate().RefreshDisplay(hz);
            int expected=hz==0?120:Math.Min(hz,360);
            Check(Selected("跟随屏幕")&&Rate().Follow&&Rate().ManualFps==120&&Rate().Value==expected&&Preview().Fps==expected,
                "display change updates only the follow preview at "+hz+" Hz");
        }
        Rate().RefreshDisplay(DisplayRefresh.Read(Desktop.ScreenFor(opt)));
        Press("保存设置");StepLoop(80);
        var saved=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(opt))!;
        Check(saved.FollowScreenRate&&saved.IconFps==120&&saved.TargetFps(360)==360,"follow mode and previous manual rate round trip");
        win=Open();Press("跟随屏幕");
        Check(!Rate().Follow&&Selected("120 FPS")&&Preview().Fps==120,"leaving follow restores manual 120 FPS");
        Press("跟随屏幕");
        foreach(int value in new[]{241,300,359,360})
        {
            Nodes<TextBox>(Rate()).Single().Text=value.ToString();
            Check(!Rate().Follow&&Rate().ManualFps==value&&Preview().Fps==value,"custom rate "+value+" overrides follow");
        }
        Press("保存设置");StepLoop(80);
        Check(!opt.FollowScreenRate&&opt.IconFps==360,"manual 360 can be saved in the isolated profile");
    }

    private static bool RateHealthy(int expected,double rate,double p95,double longFraction)=>
        rate>=expected*.90&&rate<=expected*1.1&&p95<=2100d/expected&&longFraction<=.035;

    // This fixture also runs against the previous release. Use its public test
    // counters so the same workload can be replayed without altering that DLL.
    private static void BusyFrameChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model();var o=t.Options;
        o.Left=true;o.Pinned=false;o.Position=AwayFromPointer(o);
        o.Palette=SkinKind.Knight;o.IconFps=120;
        t.Apply(Snap([TaskAt(1),TaskAt(2)]));
        int hz=DisplayRefresh.Read(Desktop.ScreenFor(o));
        var skin=Skin.From(o);
        Console.WriteLine($"Version {typeof(Skin).Assembly.GetName().Version}, screen {hz} Hz");
        using(var view=new Overlay(t,skin))
        {
            view.Refresh();StepLoop(900);
            foreach(int target in new[]{120,300,360})
            {
                if(hz<240||!Motion.Enabled)break;
                int expected=Math.Min(target,hz);
                o.IconFps=target;view.Refresh(true);StepLoop(400);
                long frame=skin.Icons.FrameCount;
                double phase=skin.Icons.Seconds;
                var samples=new List<double>();
                var interruptions=new List<double>();
                var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromMilliseconds(320)};
                var watch=Stopwatch.StartNew();
                void Record(object sender,DispatcherHookEventArgs e)
                {
                    if(frame==skin.Icons.FrameCount)return;
                    frame=skin.Icons.FrameCount;samples.Add(watch.Elapsed.TotalMilliseconds);
                }
                timer.Tick+=(_,_)=>
                {
                    // Sleep(10) can block for 15.6 ms or more depending on the
                    // system timer resolution. Give each version the same load.
                    var start=Stopwatch.GetTimestamp();
                    while(Stopwatch.GetElapsedTime(start).TotalMilliseconds<10)System.Threading.Thread.SpinWait(64);
                    interruptions.Add(watch.Elapsed.TotalMilliseconds);
                };
                app.Dispatcher.Hooks.OperationCompleted+=Record;
                timer.Start();
                try{StepLoop(3180);}
                finally{timer.Stop();app.Dispatcher.Hooks.OperationCompleted-=Record;watch.Stop();}
                double ms=watch.Elapsed.TotalMilliseconds;
                var gaps=samples.Prepend(0d).Zip(samples.Append(ms),(a,b)=>b-a).Order().ToArray();
                var delays=interruptions.Where(at=>at<ms-40).Select(at=>samples.FirstOrDefault(s=>s>=at,ms)-at).ToArray();
                double actual=samples.Count*1000/ms,p95=gaps[gaps.Length*95/100];
                double late=gaps.Count(dt=>dt>2000d/expected)/(double)gaps.Length;
                double drift=Math.Abs((skin.Icons.Seconds-phase)*1000-ms);
                var sampler=typeof(IconMotion).GetProperty("UsingSampler",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                Console.WriteLine($"independent timer in use: {sampler?.GetValue(skin.Icons)??"not instrumented"}");
                Console.WriteLine($"requested={target}, effective={expected}, actual={actual:F1}, p95={p95:F2} ms, gaps={late:P2}, interruptions={delays.Length}, max recovery={delays.DefaultIfEmpty(ms).Max():F2} ms, drift={drift:F2} ms");
                Check(delays.Length>=8&&delays.Max()<2000d/expected+3&&drift<2000d/expected+5,
                    "deadline and clock recover after dispatcher stalls at "+target);
                Check(RateHealthy(expected,actual,p95,late),"busy dispatcher cadence at "+target);
            }
        }
        app.Shutdown();Console.WriteLine("Total "+passed);
    }

    private static void RefreshRateChecks(bool measure)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var tracker=Model();var settings=tracker.Options;
        settings.Left=true;settings.Pinned=false;settings.Position=AwayFromPointer(settings);
        settings.Palette=SkinKind.Knight;settings.IconFps=120;
        tracker.Apply(Snap([TaskAt(1),TaskAt(2)]));
        var skin=Skin.From(settings);
        RateTimings(skin);
        int hz=DisplayRefresh.Read(Desktop.ScreenFor(settings));
        Console.WriteLine("Panel rate "+hz+" Hz");
        using(var view=new Overlay(tracker,skin))
        {
            view.Refresh();StepLoop(800);
            var logo=app.Windows.OfType<Flyout>().SelectMany(w=>Nodes<PulseGlyph>(w)).Single(g=>g.IsVisible&&g.Role==GlyphRole.Logo);
            int sample=0;
            foreach(int target in new[]{120,300,360,120})
            {
                settings.IconFps=target;view.Refresh(true);StepLoop(300);
                Check(skin.Icons.Fps==target,"actual dock requests "+target);
                if(!Motion.Enabled)continue;
                var data=new List<(double at,double clock,double plume)>();
                long frame=skin.Icons.FrameCount,uploaded=logo.PlumeUpdates;
                var writes=new List<double>();
                var watch=Stopwatch.StartNew();
                void Record(object sender,DispatcherHookEventArgs e)
                {
                    if(frame==skin.Icons.FrameCount)return;
                    frame=skin.Icons.FrameCount;
                    data.Add((watch.Elapsed.TotalMilliseconds,skin.Icons.Seconds*1000,skin.Icons.PlumeSeconds*1000));
                    if(logo.PlumeUpdates!=uploaded){writes.Add(data[^1].at);uploaded=logo.PlumeUpdates;}
                }
                using var proc=Process.GetCurrentProcess();
                var before=proc.TotalProcessorTime;
                app.Dispatcher.Hooks.OperationCompleted+=Record;
                StepLoop(measure?2400:780);
                watch.Stop();
                app.Dispatcher.Hooks.OperationCompleted-=Record;
                var cpu=(proc.TotalProcessorTime-before).TotalMilliseconds;
                Check(data.Count>4&&data.Zip(data.Skip(1),(a,b)=>b.clock>a.clock&&b.plume>a.plume).All(ok=>ok),
                    "shared time and plume progress without reversal");
                var diff=data.Zip(data.Skip(1),(a,b)=>b.at-a.at).Order().ToArray();
                double ms=data[^1].at-data[0].at;
                Console.WriteLine($"target={target} actual={diff.Length*1000/ms:F1} Hz | callbacks={data.Count}, median={diff[diff.Length/2]:F2}, p95={diff[diff.Length*95/100]:F2}, max={diff[^1]:F2} ms | elapsed={ms:F1} clock={data[^1].clock-data[0].clock:F1} plume={data[^1].plume-data[0].plume:F1} cpu={cpu:F1} ms");
                File.WriteAllLines(Path.Combine(Dir,$"hz-{++sample}-{target}.csv"),data.Select(s=>$"{s.at:F5},{s.clock:F5},{s.plume:F5}"));
                if(hz>=240)
                {
                    int expected=Math.Min(target,hz);
                    var intervals=writes.Prepend(0d).Zip(writes.Append(watch.Elapsed.TotalMilliseconds),(a,b)=>b-a).Order().ToArray();
                    double actual=writes.Count*1000/watch.Elapsed.TotalMilliseconds;
                    double p95=intervals[intervals.Length*95/100];
                    double gaps=intervals.Count(v=>v>2000d/expected)/(double)intervals.Length;
                    string result=$"plume writes: target={expected} Hz, actual={actual:F1} Hz, p95={p95:F2} ms, gaps={gaps:P2}, busy={data.Count-writes.Count}";
                    Console.WriteLine(result);
                    Check(RateHealthy(expected,actual,p95,gaps),"visible plume buffer meets rate and spacing limits");
                }
            }
            if(hz is >=240 and <=360&&Motion.Enabled)
            {
                settings.IconFps=hz;view.Refresh(true);
                var deadline=Stopwatch.StartNew();
                double before=skin.Icons.Seconds,wind=skin.Icons.PlumeSeconds;
                while(!skin.Icons.UsingSampler&&deadline.ElapsedMilliseconds<1500)
                {
                    StepLoop(5);
                    System.Threading.Thread.Sleep(14);
                }
                Check(skin.Icons.UsingSampler,"persistent dispatcher stalls switch to the independent clock");
                long resumed=skin.Icons.FrameCount;
                StepLoop(200);
                Check(skin.Icons.FrameCount>resumed&&skin.Icons.Seconds>before&&skin.Icons.PlumeSeconds>wind,
                    "switching clocks preserves the time and direction of the plume");
                settings.IconFps=120;view.Refresh(true);
            }
            settings.IconsPaused=true;view.Refresh(true);
            long stopped=skin.Icons.FrameCount;StepLoop(140);
            Check(!skin.Icons.Playing&&skin.Icons.FrameCount==stopped,"disabling cancels pending samples");
            settings.IconsPaused=false;view.Refresh(true);StepLoop(160);
            Check(!Motion.Enabled||skin.Icons.FrameCount>stopped,"manual playback resumes after rapid rate changes");
        }
        RateSettings(app);
        app.Shutdown();Console.WriteLine("Total "+passed);
    }
}
