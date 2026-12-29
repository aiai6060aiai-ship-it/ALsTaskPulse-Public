// SPDX-License-Identifier: MPL-2.0
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace ALsTaskPulse;

// A visible skin (desktop, dialog or sample) owns one composition clock.
// The dock's separate spring must still settle and release its rendering hook.
internal sealed class IconMotion
{
    private readonly HashSet<PulseGlyph> visible=[];
    private readonly HashSet<TimedGlyph> symbols=[];
    private DispatcherTimer? wake;
    private long sleepingSince;
    private AnimationClock? clock;
    private IconCadence cadence;
    private FrameHealth health;
    private bool monitorClock;
    private DisplayTimer? sampler;
    internal bool UsingSampler=>sampler!=null;
    private bool active,enabled;
    internal bool Demo {get;set;}
    internal bool Running=>active&&Playing;
    private double last,offset;
    public int Fps {get;private set;}=Settings.DefaultFps;
    internal bool Resting=>wake?.IsEnabled==true;
    public bool Playing=>clock!=null||sampler!=null||Resting;
    public double Seconds {get;private set;}
    private PlumeClock wind;
    internal double PlumeSeconds=>wind.Seconds;
    public double RowTime {get;private set;}
    public double RowSpeed {get;set;}=1;
    internal long FrameCount {get;private set;}

    public void Configure(bool running,Settings options,int? screenHz=null)
    {
        bool play=running&&!options.IconsPaused;
        int hz=screenHz??DisplayRefresh.Read(Desktop.ScreenFor(options));
        int fps=options.TargetFps(hz);
        var plan=IconCadence.For(fps,hz);
        if(active==play&&enabled==!options.IconsPaused&&fps==Fps&&cadence==plan)return;
        if(plan!=cadence)Stop();
        cadence=plan;
        enabled=!options.IconsPaused;active=play;Fps=fps;
        Sync();
        Repaint();
    }
    public void SetVisible(PulseGlyph glyph,bool show)
    {
        if(show)
        {
            if(!visible.Add(glyph))return;
            if(visible.Count+symbols.Count==1)SystemParameters.StaticPropertyChanged+=SystemChanged;
            glyph.InvalidateVisual();
        }
        else
        {
            if(!visible.Remove(glyph))return;
            if(visible.Count+symbols.Count==0)SystemParameters.StaticPropertyChanged-=SystemChanged;
        }
        Sync();
    }
    public void SetVisible(TimedGlyph glyph,bool show)
    {
        if(symbols.Contains(glyph)==show)return;
        Wake();
        if(show)
        {
            if(!symbols.Add(glyph))return;
            if(visible.Count+symbols.Count==1)SystemParameters.StaticPropertyChanged+=SystemChanged;
        }
        else
        {
            if(!symbols.Remove(glyph))return;
            if(visible.Count+symbols.Count==0)SystemParameters.StaticPropertyChanged-=SystemChanged;
        }
        glyph.Reset(show);
        Sync();
    }
    internal void Replay(TimedGlyph glyph)
    {
        if(!enabled||!Motion.Enabled||!symbols.Contains(glyph))return;
        Wake();glyph.Restart();
        Sync();
    }
    private void SystemChanged(object? sender,PropertyChangedEventArgs e)
    {
        if(e.PropertyName==nameof(SystemParameters.ClientAreaAnimation))Sync();
    }
    private void Sync()
    {
        Wake();
        bool animate=enabled&&Motion.Enabled;
        if(!animate)foreach(var glyph in symbols)glyph.Reset();
        if(!animate||!(active&&visible.Count>0||symbols.Any(g=>g.Awake)))
        {
            bool wasPlaying=Playing;
            Stop();
            if(wasPlaying||Seconds!=0)
            {
                Seconds=RowTime=0;
                wind=default;
                Repaint();
            }
            return;
        }
        if(clock!=null||sampler!=null)return;
        offset=Seconds;last=0;
        if(cadence.HighRate&&cadence.ClockHz!=cadence.Target)UseSampler();
        else UseAnimationClock(cadence.HighRate);
    }
    private void UseSampler()
    {
        offset=Seconds;last=0;
        sampler=DisplayTimer.Start(cadence,Advance,ClockFallback);
        if(sampler!=null)Repaint();
        else ClockFallback();
    }
    private void ClockFallback()=>UseAnimationClock(false);
    private void UseAnimationClock(bool monitor)
    {
        monitorClock=monitor;health=default;
        sampler=null;offset=Seconds;last=0;
        // The WPF scheduler can sleep between samples even at very low FPS.
        // SetDesiredFrameRate applies only to this clock, not to the window.
        var timeline=new DoubleAnimation(0,1,Duration.Forever);
        Timeline.SetDesiredFrameRate(timeline,cadence.Target);
        clock=timeline.CreateClock();
        clock.CurrentTimeInvalidated+=Tick;
        clock.Controller!.Begin();
        Repaint();
    }
    private void Tick(object? sender,EventArgs e)
    {
        if(sender!=clock||clock?.CurrentTime is not TimeSpan t)return;
        Advance(t.TotalSeconds);
        if(sender==clock&&monitorClock&&health.Behind(t.TotalSeconds,cadence.Target))
        {
            // Do not restart the plume, row or reminder timeline. Stay on
            // this clock until the active view or display mode changes.
            Stop();
            UseSampler();
        }
    }
    private void Advance(double current)
    {
        if(current<=last)return;
        double dt=(current-last)*RowSpeed;
        Seconds=offset+current;
        wind.Advance(current-last,Fps);
        RowTime+=dt;
        last=current;FrameCount++;
        if(active)Repaint();
        double rest=double.PositiveInfinity;
        foreach(var glyph in symbols)
        {
            if(!glyph.Awake)continue;
            glyph.Advance(dt);
            if(glyph.Awake)rest=Math.Min(rest,glyph.Rest);
        }
        if(active&&visible.Count>0)return;
        if(double.IsPositiveInfinity(rest)){Sync();return;}
        // A pending-only drawer can sit open for hours. Sleep between gestures
        // instead of polling static pixels at the user's chosen rendering rate.
        if(rest/RowSpeed>.20)
        {
            Stop();
            if(wake==null)
            {
                wake=new DispatcherTimer(DispatcherPriority.Background);
                wake.Tick+=(_,_)=>Sync();
            }
            sleepingSince=Environment.TickCount64;
            wake.Interval=TimeSpan.FromSeconds(rest/RowSpeed);
            wake.Start();
        }
    }
    private void Wake()
    {
        if(!Resting)return;
        wake!.Stop();
        double dt=(Environment.TickCount64-sleepingSince)*.001*RowSpeed;
        foreach(var glyph in symbols)if(glyph.Awake)glyph.Advance(dt);
    }
    private void Repaint()
    {
        foreach(var glyph in visible)glyph.Repaint();
    }
    private void Stop()
    {
        sampler?.Dispose();sampler=null;
        if(clock==null)return;
        clock.CurrentTimeInvalidated-=Tick;
        clock.Controller!.Remove();
        clock=null;
    }
    public void Pause(){active=enabled=false;Sync();}
}

internal enum GlyphRole { Logo, Running, Complete, Equalizer, Underline }
internal sealed class PulseGlyph:FrameworkElement
{
    private readonly Skin skin;
    public readonly GlyphRole Role;
    internal bool Reversed {get;init;}
    // A gallery sample shares one skin and clock between two different marks.
    // Only the open header adds twinkling points. Reflections follow the clock in both.
    internal bool InHeader
    {
        get;
        set{if(field!=value){field=value;InvalidateVisual();}}
    }
    private int index;
    public int Index
    {
        get=>index;
        set{if(index!=value){index=value;InvalidateVisual();}}
    }
    internal PulseGlyph(Skin skin,GlyphRole role,double width,double height)
    {
        this.skin=skin;Role=role;Width=width;Height=height;IsHitTestVisible=false;
        VerticalAlignment=VerticalAlignment.Center;HorizontalAlignment=HorizontalAlignment.Center;
        if(skin.Story)RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
        if(role==GlyphRole.Complete)return;
        IsVisibleChanged+=(_,_)=>skin.Icons.SetVisible(this,IsVisible);
        Unloaded+=(_,_)=>skin.Icons.SetVisible(this,false);
        Loaded+=(_,_)=>skin.Icons.SetVisible(this,IsVisible);
    }
    private Skin.LivePlume? plume;
    private Skin.Spellbook.Sequence book;
    internal long PlumeUpdates {get;private set;}
    internal void Repaint()
    {
        if(plume!=null&&skin.Icons.Running)
        {
            if(plume.TryUpdate(skin.Icons.PlumeSeconds))PlumeUpdates++;
        }
        else InvalidateVisual();
    }
    protected override void OnRender(DrawingContext dc)
    {
        if(Role==GlyphRole.Logo&&skin.Kind==SkinKind.Knight&&skin.Icons.Running)
        {
            plume??=new Skin.LivePlume();
            plume.Update(skin.Icons.PlumeSeconds);
            plume.Draw(skin,dc,RenderSize);
            return;
        }
        plume=null;
        double time=Role==GlyphRole.Logo?skin.Icons.Seconds:skin.Icons.RowTime;
        if(!skin.Icons.Running)time=0;
        int row=Role==GlyphRole.Running&&skin.Kind==SkinKind.Wizard?book.RowAt(index,time):index;
        skin.DrawGlyph(dc,Role,RenderSize,row,time,skin.Icons.Running,Reversed,InHeader);
    }
}
