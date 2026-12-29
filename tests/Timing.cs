// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

internal static partial class Program
{
    // Measure the dispatcher work needed for a visible list change, excluding the
    // reader, tracker diff, composition, and the duration of any transition.
    static void Timing()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model();t.Options.Left=true;
        using var overlay=new Overlay(t,Skin.From(t.Options));
        Console.WriteLine($"UI thread / {typeof(Overlay).Assembly.GetName().Version} / animations {SystemParameters.ClientAreaAnimation}");
        foreach(int count in new[]{4,120})
        {
            var batch=Enumerable.Range(0,count).Select(i=>TaskAt(i,i<3?Phase.Running:Phase.Completed,false)).ToArray();
            t.Apply(Snap(batch));overlay.Refresh(true);
            var window=app.Windows.OfType<Flyout>().Single(w=>w.Kind=="drawer");
            var costs=new List<double>();
            var sizes=new List<double>();
            for(int i=0;i<28;i++)
            {
                batch[2]=batch[2] with {Name="页面排版 "+i};
                t.Apply(Snap(batch));
                long bytes=GC.GetAllocatedBytesForCurrentThread();
                long begin=Stopwatch.GetTimestamp();
                overlay.Refresh();window.UpdateLayout();
                double ms=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;
                bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
                if(i>=4){costs.Add(ms);sizes.Add(bytes/1024d);}
                window.Dispatcher.Invoke(()=>{},DispatcherPriority.ApplicationIdle);
            }
            costs.Sort();sizes.Sort();
            Console.WriteLine($"{count} tasks, 24 title updates: median {costs[12]:F2} ms, p95 {costs[22]:F2} ms, median allocations {sizes[12]:F0} KiB");
        }
    }
}
