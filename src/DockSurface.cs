// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static ALsTaskPulse.RevealMotion;
using Drawing=System.Drawing;

namespace ALsTaskPulse;

// Both endpoints and every intermediate frame use one HWND and one set of
// live controls. Projected transitions sample those same controls.
internal sealed class DockSurface:Canvas,IDisposable
{
    // Reserve a narrow strip on the current display. Moving/resizing a
    // layered HWND at either end can expose one stale DWM frame.
    internal const int Span=Views.Width+48;
    internal const int PreviewMargin=7;
    private readonly Flyout? window;
    private readonly Canvas layer=new();
    private readonly RectangleGeometry mask=new();
    private readonly RectangleGeometry bodyClip=new();
    private readonly DrawingGroup shell=new();
    private DockTransition? transition;
    private readonly TranslateTransform smallOffset=new(),largeOffset=new();
    private readonly MatrixTransform logoOffset=new();
    private AttentionGlyph cue;
    private Signal? waitingCue;
    internal AttentionGlyph Cue=>cue;
    private Border logo;
    private Border? badge;
    private RunningWheel? count;
    private bool canRoll;
    internal bool Rolling=>count?.Active==true;
    private Views.DrawerView? list;
    private Skin skin;
    private bool badgeLogo,left,subscribed;
    private readonly RevealMotion reveal=new();
    private DockSpring entry;
    private double travel;
    private bool animateMark;
    private MotionPreset effect=>reveal.Preset;
    private bool Morphing=>reveal.Moving;
    private FrameClock clock;
    private DisplayTimer? displayTimer;
    private double lastSample;
    private int sampleHz;
    internal int ScreenHz {get;set;}
    internal bool Sampling=>displayTimer!=null;
    private double rate=1;
    private int smallX,smallY,largeX,hostX,hostY;
    private double scale=1;
    private double minY,maxY,anchorY,reserved;
    private readonly LinearGradientBrush across=new(Colors.Black,Colors.Transparent,0){MappingMode=BrushMappingMode.Absolute};
    private readonly LinearGradientBrush down=new(Colors.Black,Colors.Transparent,90){MappingMode=BrushMappingMode.Absolute};
    private Rect slot,large;
    internal bool Sizing=>list?.Body.Moving==true;
    internal bool Reshaping=>Morphing||Sizing;
    internal bool Moving=>Reshaping||entry.Moving;
    internal double Progress=>reveal.Progress;
    internal double Velocity=>reveal.Velocity;
    internal Rect Outline=>mask.Rect;
    internal bool ContainsScreenPoint(Drawing.Point point)=>
        mask.Rect.Contains((point.X-hostX)/scale,(point.Y-hostY)/scale);
    internal FrameworkElement Logo=>logo;
    internal double BadgeWidth=>badge?.DesiredSize.Width??skin.HandleWidth;
    internal double BadgeHeight=>badge?.DesiredSize.Height??40;
    internal double PanelHeight=>list?.Root.Height??BadgeHeight;
    internal double DisplayHeight=>list?.DisplayHeight??PanelHeight;
    internal double HeightVelocity=>list?.Body.HeightVelocity??0;
    internal double FrameTop=>hostY+mask.Rect.Y*scale;
    internal double ReservedTop=>Top(reserved);
    internal double ReservedHeight=>reserved;
    internal Action? OutlineFrame;
    internal Action? Settled;
    internal MotionPreset Preset=>effect;
    internal double Rate=>rate;
    internal SkinKind Palette=>skin.Kind;
    internal IconMotion Icons=>skin.Icons;
    internal bool Open=>reveal.Open;
    internal bool HeaderVisible=>Open&&!Morphing;

    public DockSurface(Flyout? window,Skin skin)
    {
        this.window=window;this.skin=skin;
        layer.Clip=mask;
        Children.Add(layer);
        logo=skin.Mark(30);logo.RenderTransform=logoOffset;logo.IsHitTestVisible=false;
        layer.Children.Add(logo);
        cue=new(skin);layer.Children.Add(cue);
    }
    internal void Notify(Signal reason)
    {
        if(!Motion.Enabled||!animateMark)return;
        // Results still update the badge and toast. Don't queue a light to
        // replay on the next hover. Requests can announce themselves directly.
        if(!Open&&reason is not (Signal.Input or Signal.Approval))return;
        // A reply can finish a task before its request animation ends. Do
        // not carry the obsolete light through the closing transition.
        ClearNotification();
        waitingCue=reason;
        PlayWaiting();
    }
    private void PlayWaiting()
    {
        // In particular, wait for pixel/funnel projection to hand the live
        // controls back before spending the short notification interval.
        if(Moving||waitingCue is not {} reason)return;
        waitingCue=null;
        if(animateMark)cue.Play(reason);
    }
    internal void ClearNotification()
    {
        waitingCue=null;
        if(cue.Awake)cue.Reset();
    }
    public void Restyle(Skin next)
    {
        transition=null;
        skin.Icons.Pause();
        // An embedded preview swaps only the visuals during a skin change.
        if(window!=null)Stop();
        if(list!=null)layer.Children.Remove(list.Root);
        list=null;
        if(badge!=null)layer.Children.Remove(badge);
        badge=null;count=null;canRoll=false;skin=next;
        ClearNotification();
        layer.Children.Remove(cue);
        layer.Children.Remove(logo);
        logo=skin.Mark(30);logo.RenderTransform=logoOffset;logo.IsHitTestVisible=false;
        layer.Children.Add(logo);
        cue=new(skin);layer.Children.Add(cue);
    }
    public void SetBadge(Border next,bool showLogo)
    {
        transition=null;
        var incoming=next.Child as RunningWheel;
        if(canRoll&&count!=null)incoming?.ContinueFrom(count);
        count=incoming;
        // An unread count may already occupy this spot when work starts.
        // Introduce only the new mark, keeping the existing badge on screen.
        if(badge!=null&&!badgeLogo&&showLogo&&!Moving&&window?.Kind=="handle")
        {
            travel=0;
            entry.Aim(1,false);
        }
        if(badge!=null)layer.Children.Remove(badge);
        badge=next;badgeLogo=showLogo;
        badge.RenderTransform=smallOffset;
        // Match the host's pixel rounding even on the initial measure,
        // before the surface has been attached to the native window.
        badge.UseLayoutRounding=true;
        layer.Children.Insert(0,badge);
        badge.Measure(new Size(100,double.PositiveInfinity));
    }
    public void SetList(Views.DrawerView view,Skin skin)
    {
        if(list==view)return;
        transition=null;
        if(list!=null)layer.Children.Remove(list.Root);
        skin.PrepareShellArt();
        list=view;this.skin=skin;
        list.Root.RenderTransform=largeOffset;
        list.Root.Visibility=Visibility.Hidden;
        layer.Children.Insert(0,list.Root);
    }

    public (int top,double height) Present(Drawing.Rectangle work,double dpi,Settings options,bool open,bool animate,bool replayEntry=false)
    {
        left=options.Left;scale=dpi;rate=options.Rate;
        bool embedded=window==null;
        int inset=embedded?10:1;
        (smallX,smallY)=Desktop.Place(work,left,options.Position,dpi,BadgeWidth,BadgeHeight,inset);
        var target=Desktop.Place(work,left,options.Position,dpi,Views.Width,PanelHeight,embedded?24:10);
        largeX=target.x;anchorY=work.Top+options.Position*work.Height;
        minY=work.Top;maxY=work.Bottom;
        hostX=left?work.Left:work.Right-(int)Math.Round(Span*dpi);
        hostY=work.Top;
        Width=Span;Height=work.Height/dpi;
        bool play=animate&&Motion.Enabled;
        bool first=replayEntry||window is {IsVisible:false};
        if(first)
        {
            // Park the shell, its shadow and the live controls past the edge
            // before Show() can paint. The preview has an extra outer margin.
            travel=BadgeWidth+inset+Flyout.Gutter+(embedded?PreviewMargin:0);
            entry.Aim(open?0:1,false);
        }
        animateMark=!options.IconsPaused;
        if(!animateMark||!Motion.Enabled||(Open&&!open))ClearNotification();
        entry.Aim(0,play&&(travel>0||animateMark),.115);
        bool canMove=play&&!first&&(window==null||window.Kind is "drawer" or "handle");
        if(!canMove)list?.Body.Finish();
        bool morph=canMove&&badge!=null&&list!=null;
        reveal.Aim(open,morph,options.Animation,PanelHeight-BadgeHeight);
        // The first visible count establishes a baseline. Never replay a
        // change that was made while expanded, withdrawn or switching skins.
        if(!canMove||open||Morphing||!animateMark)count?.Finish();
        canRoll=!open&&badgeLogo;
        LayoutHost(animate);
        if(Moving||Rolling)RunClock();
        if(!Moving)
        {
            if(!Rolling)Unsubscribe();
            PlayWaiting();
        }
        return open?(target.y,PanelHeight):(smallY,BadgeHeight);
    }
    private double Top(double height)=>Math.Clamp(anchorY-height*scale/2,minY+4*scale,Math.Max(minY+4*scale,maxY-(height+4)*scale));
    private void LayoutHost(bool animate)
    {
        bool full=reveal.Open||Morphing;
        if(!full)list?.Body.Finish();
        // Keep completion cards clear of the panel's entire trajectory.
        reserved=!full?0:Sizing?Math.Max(reserved,Math.Max(DisplayHeight,PanelHeight)):PanelHeight;
        slot=new((smallX-hostX)/scale,(smallY-hostY)/scale,BadgeWidth,BadgeHeight);
        large=new((largeX-hostX)/scale,0,Views.Width,PanelHeight);
        if(list!=null)list.Root.Visibility=full?Visibility.Visible:Visibility.Hidden;
        if(badge!=null)badge.Visibility=!reveal.Open||Morphing?Visibility.Visible:Visibility.Hidden;
        PaintFrame();
        window?.Fill(this);
        window?.At(hostX,hostY,scale,left,reveal.Open?"drawer":"handle",animate);
    }
    private void RunClock()
    {
        // A tall transparent window can make WPF alternate between one and
        // several refresh periods. Sample from a fixed epoch on high-refresh
        // displays. The icon FPS setting never limits the drawer.
        int hz=window!=null&&Morphing&&effect==MotionPreset.Silk&&ScreenHz>=120
            ?Math.Min(ScreenHz,Settings.MaxFps):0;
        if(subscribed&&sampleHz==hz)return;
        Unsubscribe();
        subscribed=true;
        sampleHz=hz;
        if(hz>0)
        {
            lastSample=0;
            displayTimer=DisplayTimer.Start(new(hz,hz),Sample,UseComposition);
            if(displayTimer!=null)return;
        }
        UseComposition();
    }
    private void UseComposition()
    {
        displayTimer=null;
        clock.Start();
        CompositionTarget.Rendering+=RenderFrame;
    }
    private void Sample(double seconds)
    {
        // Drop excess time after a blocked dispatcher rather than taking a
        // large catch-up step. At normal load samples stay on display slots.
        double dt=Math.Min(seconds-lastSample,Math.Max(.010,2d/sampleHz));
        lastSample=seconds;
        Advance(dt*rate);
    }
    private void RenderFrame(object? sender,EventArgs args)
    {
        if(!subscribed||displayTimer!=null)return;
        int hz=window!=null&&Morphing&&effect==MotionPreset.Silk&&ScreenHz is >=50 and <120?ScreenHz:0;
        if(clock.Step(args,rate,out var dt,hz))Advance(dt);
    }
    internal void Advance(double dt)
    {
        // A digit animation must not move the window, reposition toasts,
        // postpone a notification or keep the drawer spring alive.
        if(Rolling)
        {
            if(Motion.Enabled)count!.Advance(dt);
            else count!.Finish();
        }
        if(!Moving){if(!Rolling)Unsubscribe();return;}
        bool sizing=Sizing;
        if(Motion.Enabled)
        {
            entry.Advance(dt,effect,Axis.Badge);
            reveal.Advance(dt);
            if(sizing)list!.Body.Advance(dt);
        }
        else Stop();
        if(!reveal.Open&&!Morphing)list?.Body.Finish();
        if(Moving)PaintFrame();
        else
        {
            if(!Rolling)Unsubscribe();
            LayoutHost(false);
            PlayWaiting();
            Settled?.Invoke();
        }
        OutlineFrame?.Invoke();
    }
    private void Unsubscribe()
    {
        if(!subscribed)return;
        if(displayTimer!=null){displayTimer.Dispose();displayTimer=null;}
        else CompositionTarget.Rendering-=RenderFrame;
        sampleHz=0;
        subscribed=false;
    }
    public void Stop(bool withdrawing=false)
    {
        Unsubscribe();
        canRoll=false;count?.Finish();
        // If the last task disappears mid-entry, fade out the current frame.
        // A new task interrupting that fade can continue from the same spot.
        entry.Aim(withdrawing?entry.Position:0,false);
        reveal.Aim(Open,false,effect);
        list?.Body.Finish();
    }
    public void Dispose()
    {
        Settled=null;OutlineFrame=null;skin.Icons.Pause();Stop();
        transition=null;shell.Children.Clear();
    }

    internal static Rect Contour(Rect from,Rect to,bool left,double p,double py,MotionPreset motion,double velocity)
    {
        bool jelly=motion==MotionPreset.Jelly;
        double u=Stretch(p,to.Width-from.Width,jelly?6:5,jelly?19:11);
        double v=Stretch(py,to.Height-from.Height,jelly?5:4,jelly?19:9);
        double width=from.Width+(to.Width-from.Width)*u;
        if(jelly)width=Math.Min(to.Width+19,width+Math.Clamp(-.31*velocity/TaskRows.Pitch,-9,9)*Smooth(.65,1,p));
        double height=from.Height+(to.Height-from.Height)*v;
        double a=Smooth(0,1,p);
        double x=left?from.Left+(to.Left-from.Left)*a:from.Right+(to.Right-from.Right)*a-width;
        double y=from.Top+(to.Top-from.Top)*v;
        return new Rect(x,y,width,height);
    }
    private void PaintFrame()
    {
        var small=slot;
        small.X+=(left?-1:1)*travel*entry.Position;
        double p=reveal.Progress,vertical=reveal.Vertical;
        large.Height=DisplayHeight;
        double y=Top(large.Height);
        // Ease into the final pixel grid instead of rounding in the last frame.
        double snap=1-Smooth(0,60,Math.Abs(HeightVelocity));
        large.Y=(y+(Math.Round(y)-y)*snap-hostY)/scale;
        bool project=false;
        if(effect.Continuous())
        {
            project=Morphing&&list!=null&&badge!=null&&p>.004&&p<.96;
            p=vertical=project||p>=.96?1:0;
        }
        else if(effect is MotionPreset.Pixel or MotionPreset.Funnel)
        {
            project=Morphing&&list!=null&&badge!=null&&p>(effect==MotionPreset.Pixel?.026:.03)&&p<.98;
            p=vertical=project||p>=.98?1:0;
        }
        var box=Contour(small,large,left,p,vertical,effect,HeightVelocity);
        double top=(minY-hostY)/scale;
        double bottom=(maxY-hostY)/scale;
        box.Height=Math.Min(box.Height,bottom-top);
        box.Y=Math.Clamp(box.Y,top,Math.Max(top,bottom-box.Height));
        double f=Smooth(0,1,p);
        double arc=Math.Sin(Math.PI*f);
        double radius=15+(skin.Radius-15)*f+(effect switch
        {
            MotionPreset.Jelly=>23*arc,MotionPreset.Ripple=>34*arc,MotionPreset.Silk=>5*arc,_=>4*arc*arc
        });
        mask.Rect=box;mask.RadiusX=mask.RadiusY=radius;
        // Keep the small mark and digits centered through compression and
        // the last few pixels of rebound, on either side of the screen.
        static double CenterOffset(double delta)=>delta<0?delta*.5:delta*.5*Math.Exp(-delta/6);
        double compressX=CenterOffset(box.Width-small.Width);
        double compressY=CenterOffset(box.Height-small.Height);
        if(badge!=null)
        {
            smallOffset.X=box.Left+9*f+compressX;
            smallOffset.Y=box.Top+6*f+compressY;
            badge.Opacity=BadgeOpacity(p);
            badge.IsHitTestVisible=!reveal.Open&&p<.45;
        }
        if(list!=null)
        {
            largeOffset.X=box.Left;
            // Keep the title, divider and list on one grid even when the
            // handle is taller than the title. Reveal tools in their slots.
            largeOffset.Y=box.Top;
            bool silk=effect==MotionPreset.Silk;
            list.Header.Opacity=silk?Smooth(.57,.79,p):Smooth(.43,.72,p);
            list.Actions.Opacity=Smooth(285,Views.Width,box.Width);
            list.Body.Opacity=Smooth(.24,.88,Math.Min(p,vertical+.1));
            // Keep rows above the moving scroll cap and stone arcade.
            if(list.Body.Opacity>0&&box.Height<large.Height&&skin.Kind is (SkinKind.RoyalSeal or SkinKind.Ghost))
            {
                double visible=box.Height-skin.BodyTop-skin.BottomInset;
                bodyClip.Rect=new Rect(-8,0,Views.Width,Math.Max(0,visible));
                list.Body.Clip=bodyClip;
            }
            else list.Body.Clip=null;
            if(!project||!effect.Continuous())
            {
                if(list.Counter(false) is {Opacity:<1} live)live.Opacity=1;
                if(list.Counter(true) is {Opacity:<1} done)done.Opacity=1;
            }
            list.Body.ApplyReveal(effect==MotionPreset.Ripple?reveal.Wave:null,left,effect);
            // Silk uses the existing rounded clip and section opacity. Avoid
            // two extra full-list mask passes on every high-refresh sample.
            double progress=Math.Min(p,vertical);
            if(!silk&&progress is >.18 and <.999)
            {
                double fade=1-Smooth(.80,1,progress);
                across.StartPoint=new(box.Width-36*fade,0);across.EndPoint=new(box.Width,0);
                double end=box.Height-skin.BodyTop;
                down.StartPoint=new(0,end-25*fade);down.EndPoint=new(0,end);
                list.Root.OpacityMask=across;list.Body.OpacityMask=down;
            }
            else
            {
                list.Root.OpacityMask=null;list.Body.OpacityMask=null;
            }
            list.Root.IsHitTestVisible=reveal.Open&&progress>=.9;
        }
        // One normalized 30-unit source travels between the two anchors.
        double s=(skin.BadgeMarkSize+(skin.HeaderMarkSize-skin.BadgeMarkSize)*f)/30+
            (effect==MotionPreset.Jelly?.16:.05)*arc;
        if(animateMark)s*=1-.72*entry.Position*(1-f);
        double cx=box.Left+small.Width/2+(skin.HeaderMarkX-small.Width/2)*f+compressX;
        double cy=box.Top+skin.BadgeMarkY+(skin.HeaderMarkY-skin.BadgeMarkY)*f+compressY;
        logoOffset.Matrix=new(s,0,0,s,cx-15*s,cy-15*s);
        logo.Opacity=badgeLogo?1:Smooth(.16,.54,p);
        ((PulseGlyph)logo.Child).InHeader=HeaderVisible;
        cue.RenderTransform=logoOffset;
        cue.Opacity=logo.Opacity;
        // Update the drawing and its clip in the same composition callback.
        // A deferred OnRender could otherwise show the previous frame's halo.
        using var dc=shell.Open();
        layer.Opacity=project?0:1;
        layer.IsHitTestVisible=!project;
        if(project)
        {
            // Keep the sources arranged at their natural size. They return to
            // direct rendering and native hit testing as soon as the page lands.
            largeOffset.X=largeOffset.Y=smallOffset.X=smallOffset.Y=0;
            logoOffset.Matrix=Matrix.Identity;
            badge!.Opacity=1;
            transition??=new(skin,list!,badge,logo);
            mask.Rect=transition.Draw(dc,effect,small,large,Math.Clamp(reveal.Progress,0,1),left,badgeLogo,Height);
            return;
        }
        transition=null;
        Skin.DrawHalo(dc,box,mask.RadiusX,skin);
        skin.DrawShell(dc,mask,badgeLogo,small.Size);
    }
    protected override void OnRender(DrawingContext dc)=>dc.DrawDrawing(shell);
    protected override HitTestResult? HitTestCore(PointHitTestParameters hit)=>
        mask.FillContains(hit.HitPoint)?new PointHitTestResult(this,hit.HitPoint):null;
}
