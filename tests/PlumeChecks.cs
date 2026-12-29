// SPDX-License-Identifier: MPL-2.0
using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using ALsTaskPulse;

internal static partial class Program
{
    private static void PlumeChecks(bool preview)
    {
        var app=new Application {ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var wind=new PlumeClock();
        double min=1,max=0;
        for(int i=1;i<=720;i++)
        {
            double before=wind.Seconds;
            wind.Advance((i%5==0?2:1)/120d,120);
            if(i<=50)continue;
            min=Math.Min(min,wind.Seconds-before);
            max=Math.Max(max,wind.Seconds-before);
        }
        Check(min>.0094&&max<.0106&&Math.Abs(wind.Seconds-7.2)<.025,
            $"120 fps on 100 Hz keeps steady speed ({min*1000:F2} to {max*1000:F2} ms) over a full cycle");
        double last=wind.Seconds;wind.Advance(.4,120);
        Check(wind.Seconds>last&&wind.Seconds-last<.014,"no large jump after a blocked frame");
        wind.Advance(1,1);last=wind.Seconds;wind.Advance(.01,120);
        Check(Math.Abs(wind.Seconds-last-.01)<1e-6,"switching from 1 to 120 fps does not carry a slow step forward");
        foreach(int fps in new[]{1,24,30,60,120,240,300,360})
        {
            var regular=new PlumeClock();
            for(int i=0;i<fps*2;i++)regular.Advance(1d/fps,fps);
            Check(Math.Abs(regular.Seconds-2)<1e-6,$"{fps} fps preserves plume period");
        }
        var model=Model();var opt=model.Options;
        opt.Palette=SkinKind.Knight;opt.IconFps=120;opt.Pinned=false;opt.Position=AwayFromPointer(opt);
        opt.Left=true;
        var skin=Skin.From(opt);
        var cold=new DrawingVisual();
        using(var d=cold.RenderOpen())skin.DrawGlyph(d,GlyphRole.Logo,new(38,38),0,0,false);
        var first=Stopwatch.StartNew();
        using(var d=cold.RenderOpen())skin.DrawGlyph(d,GlyphRole.Logo,new(38,38),0,0,true);
        Console.WriteLine($"First plume prep {first.Elapsed.TotalMilliseconds:F2} ms");
        model.Apply(Snap([TaskAt(1),TaskAt(2)]));
        using(var view=new Overlay(model,skin))
        {
            view.Refresh();StepLoop(850);
            var marks=new List<(double at,double phase)>();
            long previous=skin.Icons.FrameCount;
            var watch=Stopwatch.StartNew();
            void Sample(object sender,DispatcherHookEventArgs args)
            {
                if(previous==skin.Icons.FrameCount)return;
                previous=skin.Icons.FrameCount;
                marks.Add((watch.Elapsed.TotalMilliseconds,skin.Icons.PlumeSeconds*1000));
            }
            var hooks=app.Dispatcher.Hooks;
            var process=Process.GetCurrentProcess();
            var cpu=process.TotalProcessorTime;
            long alloc=GC.GetAllocatedBytesForCurrentThread();
            hooks.OperationCompleted+=Sample;
            StepLoop(4200);
            hooks.OperationCompleted-=Sample;
            double cost=(process.TotalProcessorTime-cpu).TotalMilliseconds;
            Console.WriteLine($"Window {view.PanelMode} / {marks.Count} updates in {watch.ElapsedMilliseconds} ms, {cost:F1} ms CPU, {GC.GetAllocatedBytesForCurrentThread()-alloc} bytes allocated on dispatcher");
            Check(!Motion.Enabled||marks.Count>20&&marks.Zip(marks.Skip(1),(a,b)=>a.phase<b.phase).All(x=>x),
                "live badge advances monotonically");
            if(marks.Count>1)
            {
                var dt=marks.Zip(marks.Skip(1),(a,b)=>b.at-a.at).Order().ToArray();
                var dp=marks.Zip(marks.Skip(1),(a,b)=>b.phase-a.phase).Order().ToArray();
                Console.WriteLine($"Update intervals ms, p50={dt[dt.Length/2]:F2} p95={dt[dt.Length*95/100]:F2} max={dt[^1]:F2} phase p50={dp[dp.Length/2]:F2} p95={dp[dp.Length*95/100]:F2} max={dp[^1]:F2}");
                File.WriteAllLines(Path.Combine(Dir,"plume-clock.csv"),marks.Select(m=>$"{m.at:F4},{m.phase:F4}"));
            }
        }
        var layer=new Skin.LivePlume();
        var test=new DrawingVisual();
        using(var d=test.RenderOpen())layer.Draw(skin,d,new(38,38));
        byte[] Capture(double time)
        {
            layer.Update(time);
            var pixels=new byte[38*38*4];
            PaintEmblem(test,38,38).CopyPixels(pixels,38*4,0);
            return pixels;
        }
        var start=Capture(0);var opposite=Capture(1.15);
        Check(!start.SequenceEqual(opposite)&&start.SequenceEqual(Capture(Skin.EmblemPeriod)),
            "retained plume changes without layout and loops to the same frame");
        Check(Enumerable.Range(0,38).All(y=>start.AsSpan((y*38+28)*4,40).SequenceEqual(opposite.AsSpan((y*38+28)*4,40))),
            "retained plume leaves visor untouched");
        foreach(int n in new[]{38,59})PlumeScan(n,120,preview);
        app.Shutdown();
        Console.WriteLine("Total "+passed);
    }
    private static void PlumeScan(int n,int fps,bool preview)
    {
        var skin=new Skin(SkinKind.Knight);
        int ticks=(int)Math.Round(Skin.EmblemPeriod*fps);
        int columns=24;
        int w=n*columns,h=n*(ticks/columns);
        var v=new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.HighQuality);
        using(var d=v.RenderOpen())
        {
            for(int i=0;i<ticks;i++)
            {
                d.PushTransform(new TranslateTransform(n*(i%columns),n*(i/columns)));
                skin.DrawGlyph(d,GlyphRole.Logo,new(n,n),0,i/(double)fps,true);
                d.Pop();
            }
        }
        var image=PaintEmblem(v,w,h);
        if(preview)EmblemPng(image,"plume-scan-"+n);
        var frames=Enumerable.Range(0,ticks).Select(i=>{
            var frame=new byte[n*n*4];
            image.CopyPixels(new Int32Rect(n*(i%columns),n*(i/columns),n,n),frame,n*4,0);return frame;
        }).ToArray();
        var travel=new List<double>();
        var speed=new List<double>();var jerk=new List<double>();
        var peaks=new List<double>();var rough=new List<double>();
        for(int i=0;i<ticks;i++)
        {
            var a=frames[(i+ticks-1)%ticks];var b=frames[i];var c=frames[(i+1)%ticks];
            double distance=0,chatter=0,total=0,yc=0,maximum=0;
            for(int j=0;j<b.Length;j++)
            {
                double delta=b[j]-a[j];
                distance+=Math.Abs(delta);chatter+=Math.Abs(c[j]-b[j]-delta);
                maximum=Math.Max(maximum,Math.Abs(delta));
                if(j%4==3&&j/4%n<n*.23){yc+=b[j]*(j/4/n);total+=b[j];}
            }
            travel.Add(yc/total);speed.Add(distance);jerk.Add(chatter);peaks.Add(maximum);
        }
        for(int i=0;i<ticks;i++)rough.Add(Math.Abs(travel[(i+1)%ticks]+travel[(i+ticks-1)%ticks]-2*travel[i]));
        Check(travel.Max()-travel.Min()>n*.085&&travel.Max()-travel.Min()<n*.145,
            $"{n}px plume bends visibly without whipping");
        Check(Math.Sqrt(rough.Average(a=>a*a))<.008&&rough.Max()<.04,
            $"{n}px tip follows a smooth path including the loop seam");
        Check(speed.Min()>0&&jerk.Sum()/speed.Sum()<.85,$"{n}px no frozen frames or raster crawl");
        Console.WriteLine($"{n}px {fps} FPS | travel {travel.Max()-travel.Min():F2}px | speed {speed.Min():F0} / {speed.Average():F0} / {speed.Max():F0} | max channel step {peaks.Max():F0} | chatter {jerk.Sum()/speed.Sum():F3} | centroid acceleration rms {Math.Sqrt(rough.Average(a=>a*a)):F4}px/frame² max {rough.Max():F4}");
        File.WriteAllLines(Path.Combine(Dir,"plume-steps-"+n+".csv"),Enumerable.Range(0,ticks).Select(i=>$"{i},{travel[i]:F5},{speed[i]},{peaks[i]},{jerk[i]},{rough[i]:F6}"));
    }
}
