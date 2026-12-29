// SPDX-License-Identifier: MPL-2.0
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;
using System.Windows.Threading;
using Microsoft.Win32.SafeHandles;
using Forms=System.Windows.Forms;

namespace ALsTaskPulse;

internal static class DisplayRefresh
{
    // DEVMODEW, current settings for the dock's adapter rather than the
    // primary monitor. A frequency of 0 or 1 means the driver default.
    [StructLayout(LayoutKind.Explicit,Size=220)]
    private struct Mode
    {
        [FieldOffset(68)] public ushort Size;
        [FieldOffset(184)] public uint Frequency;
    }
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    private static extern bool EnumDisplaySettings(string device,int index,ref Mode mode);

    internal static int Read(Forms.Screen screen)
    {
        var mode=new Mode{Size=(ushort)Marshal.SizeOf<Mode>()};
        return EnumDisplaySettings(screen.DeviceName,-1,ref mode)&&mode.Frequency is >1 and <=int.MaxValue
            ?(int)mode.Frequency:0;
    }
}

// Schedule high-rate icons independently of the WPF animation tick. Each
// sample lands on the closest refresh relative to the start of the animation.
internal readonly record struct IconCadence(int ClockHz,int Target,bool HighRate=false)
{
    internal static IconCadence For(int fps,int hz)
    {
        if(hz>=240&&fps>=90)
            return new(Math.Min(hz,Settings.MaxFps),Math.Min(fps,hz),true);
        if(hz>1&&fps>240&&fps>hz)return new(hz,hz);
        return new(fps,fps);
    }
    internal long Due(long slot)=>((slot*ClockHz+Target/2)/Target)*TimeSpan.TicksPerSecond/ClockHz;
    internal long Slot(double elapsed)=>((long)Math.Round(elapsed*ClockHz)*Target+ClockHz/2)/ClockHz;
}

// A full-rate WPF clock normally has the best phase alignment. Give it a
// short measurement window before switching to an independent deadline.
internal struct FrameHealth
{
    private double start;
    private int samples,late;
    private double previous;
    internal bool Behind(double seconds,int target)
    {
        if(seconds<=previous)return false;
        if((seconds-previous)*target>1.65)late++;
        previous=seconds;
        samples++;
        double elapsed=seconds-start;
        if(elapsed<.32)return false;
        bool behind=samples<elapsed*target*.92||late>samples*.08;
        samples=late=0;start=seconds;
        return behind;
    }
}

// One outstanding wake per visible clock. Arm from the original epoch,
// skip missed slots, and never spin or change the system timer resolution.
internal sealed class DisplayTimer:WaitHandle
{
    [DllImport("kernel32.dll")]
    private static extern SafeWaitHandle CreateWaitableTimerExW(nint attributes,nint name,uint flags,uint access);
    [DllImport("kernel32.dll")]
    private static extern bool SetWaitableTimer(SafeWaitHandle timer,ref long due,int period,nint callback,nint state,bool resume);
    private readonly Dispatcher dispatcher=Dispatcher.CurrentDispatcher;
    private readonly IconCadence cadence;
    private readonly Action<double> advance;
    private readonly Action dispatchTick;
    private readonly Action fallback;
    private readonly long start=Stopwatch.GetTimestamp();
    private RegisteredWaitHandle? pending;
    private long next=1;
    private DisplayTimer(IconCadence plan,Action<double> tick,Action failed)
    {
        cadence=plan;advance=tick;fallback=failed;dispatchTick=Tick;
        const uint highResolution=2,modifyAndSync=0x100002;
        SafeWaitHandle=CreateWaitableTimerExW(0,0,highResolution,modifyAndSync);
    }
    internal static DisplayTimer? Start(IconCadence plan,Action<double> tick,Action failed)
    {
        var timer=new DisplayTimer(plan,tick,failed);
        if(!timer.SafeWaitHandle.IsInvalid&&timer.Arm())
        {
            timer.pending=ThreadPool.UnsafeRegisterWaitForSingleObject(timer,timer.Signal,null,Timeout.Infinite,false);
            return timer;
        }
        timer.Dispose();
        return null;
    }
    private bool Arm()
    {
        long delay=Math.Min(-1,Stopwatch.GetElapsedTime(start).Ticks-cadence.Due(next));
        return SetWaitableTimer(SafeWaitHandle,ref delay,0,0,0,false);
    }
    private void Signal(object? state,bool timedOut)
    {
        if(!dispatcher.HasShutdownStarted)dispatcher.BeginInvoke(DispatcherPriority.Render,dispatchTick);
    }
    private void Tick()
    {
        if(pending==null)return;
        long slot=Math.Max(next,cadence.Slot(Stopwatch.GetElapsedTime(start).TotalSeconds));
        next=slot+1;
        // Reserve the next wake before doing any drawing. Only the UI thread
        // re-arms this one-shot timer so an expensive frame cannot flood it.
        bool armed=Arm();
        advance(slot/(double)cadence.Target);
        if(pending!=null&&!armed){Dispose();fallback();}
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing){pending?.Unregister(null);pending=null;}
        base.Dispose(disposing);
    }
}
