// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

internal static partial class Program
{
    private static void NotificationMotionChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var model=Model();var opt=model.Options;
        opt.Pinned=false;opt.Palette=SkinKind.Knight;opt.Animation=MotionPreset.Silk;
        opt.Rows=12;opt.IconFps=120;opt.Position=AwayFromPointer(opt);
        var work=Desktop.ScreenFor(opt).WorkingArea;
        opt.Left=System.Windows.Forms.Cursor.Position.X>work.Left+work.Width/2;
        model.Apply(Snap(Enumerable.Range(0,120).Select(i=>TaskAt(i))
            .Concat(Enumerable.Range(120,48).Select(i=>TaskAt(i,Phase.Completed,false))).ToArray()));
        using var overlay=new Overlay(model,Skin.From(opt));
        overlay.Refresh(true);
        var win=app.Windows.OfType<Flyout>().Single(w=>w.Kind=="handle");
        IsolateSyntheticHover(win);StepLoop(800);
        var dock=Nodes<DockSurface>(win).Single();
        int ui=Environment.CurrentManagedThreadId;
        int calls=0,before=0,after=0;
        var notifications=new CodexNotifications(async since=>
        {
            Interlocked.Increment(ref calls);
            before=Environment.CurrentManagedThreadId;
            await Task.Delay(8);
            after=Environment.CurrentManagedThreadId;
            // WinRT returns asynchronously, followed by synchronous property
            // reads. Simulate the measured latency even on unpackaged CI.
            Thread.Sleep(180);
            return new("ok",[new("test",Signal.Approval,since,["fixture"])]);
        });
        void Pump(Task task)
        {
            var timeout=Stopwatch.StartNew();
            while(!task.IsCompleted&&timeout.ElapsedMilliseconds<2500)StepLoop(5);
            if(!task.IsCompleted)throw new TimeoutException("Notification scan did not finish");
            task.GetAwaiter().GetResult();
        }
        foreach(bool open in new[]{true,false})
        {
            if(open)overlay.Reveal();else overlay.Poll(Clock.Now+3000);
            StepLoop(55);
            var times=new List<double>();var sw=Stopwatch.StartNew();
            double height=dock.Outline.Height;
            dock.OutlineFrame=()=>times.Add(sw.Elapsed.TotalMilliseconds);
            int previous=calls,receiver=0;bool skipped=false;
            List<NotificationEvent>? batch=null;
            var task=win.Dispatcher.InvokeAsync(async ()=>
            {
                var pending=notifications.Poll(true,123);
                skipped=(await notifications.Poll(true,123)).Count==0;
                batch=await pending;
                receiver=Environment.CurrentManagedThreadId;
            }).Task.Unwrap();
            Pump(task);
            dock.OutlineFrame=null;
            string side=open?"opening":"closing";
            Check(before!=ui&&after!=ui&&receiver==ui,$"{side}: scan and continuation off UI, result on dispatcher");
            Check(skipped&&calls==previous+1&&batch is [{Key:"test",Time:123}]&&notifications.Status=="ok",
                $"{side}: single scan in flight, one event returned");
            if(Motion.Enabled)
            {
                times.Insert(0,0);times.Add(sw.Elapsed.TotalMilliseconds);
                double gap=times.Zip(times.Skip(1),(a,b)=>b-a).Max();
                Check(times.Count>6&&gap<90&&(dock.Outline.Height-height)*(open?1:-1)>0,
                    $"{side}: 168 tasks, {times.Count-2} motion updates during scan, longest interval {gap:F1} ms");
            }
            StepLoop(470);
            Check(dock.Open==open&&!dock.Moving&&!dock.Sampling,$"{side}: exact rest and clock released");
        }
        int count=calls;
        var disable=win.Dispatcher.InvokeAsync(async ()=>
        {
            var pending=notifications.Poll(true,456);
            await notifications.Poll(false,456);
            string disabled=notifications.Status;
            await pending;
            Check(notifications.Status==disabled&&calls==count+1,"disabled while scanning: late status discarded");
        }).Task.Unwrap();
        Pump(disable);
        Check((new CodexNotifications().Poll(false,0).GetAwaiter().GetResult()).Count==0,
            "disabled listener performs no scan");
    }
}
