// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ALsTaskPulse;

// The strip ends at the monitor edge (or the edge of the settings stage).
// Only the whole card's translation changes. Its shadow, text and live hit
// area all move with it, with no bitmap, opacity animation or per-frame layout.
internal sealed class ToastSurface:Canvas,IDisposable
{
    internal const int Inset=10;
    private const int Bounce=18,Room=Bounce+Flyout.Gutter+2;
    private readonly TranslateTransform slide=new();
    private FrameClock clock;
    private DockSpring travel,slot;
    private bool subscribed,left,placed,disposed;
    private Border? pending;
    private double inset;
    internal Action? Settled,Reposition;
    internal double Rate {get;private set;}=1;
    internal double Progress=>travel.Position;
    internal double Velocity=>travel.Velocity;
    internal MotionPreset Preset {get;private set;}=Settings.DefaultAnimation;
    internal SkinKind Palette {get;private set;}=Settings.DefaultPalette;
    internal double Offset=>slot.Position;
    internal double Landing=>left?inset:Width-Views.Width-inset;
    internal Rect Outline=>new(slide.X,0,Views.Width,Views.ToastHeight);
    internal bool Moving=>travel.Moving||slot.Moving;
    internal bool Open=>travel.Open||pending!=null;
    internal bool Replacing=>pending!=null;
    internal bool Listening=>subscribed;
    private double Distance=>Views.Width+inset+Flyout.Gutter;

    public ToastSurface(double? previewWidth=null)
    {
        Height=Views.ToastHeight;
        IsHitTestVisible=false;
        if(previewWidth is double width)
        {
            Width=width;inset=(width-Views.Width)/2;
        }
        else SetInset(Inset);
        Paint();
    }
    // When there is no room above or below the drawer the resting slot is
    // another panel width inland. Still enter from the same physical edge.
    public bool SetInset(double value)
    {
        if(inset==value)return false;
        inset=value;Width=Views.Width+inset+Room;
        Paint();
        return true;
    }
    public void SetView(Border card,bool replace=false)
    {
        // Reuse the window for a queued result, but change its contents
        // only once the previous card and its shadow have cleared the edge.
        if((replace||pending!=null)&&Progress>0&&Motion.Enabled){pending=card;return;}
        pending=null;
        card.RenderTransform=slide;
        Children.Clear();Children.Add(card);
    }
    public void Present(bool open,Settings options,bool animate=true,double offset=0)
    {
        if(disposed)return;
        Rate=options.Rate;left=options.Left;
        Palette=options.Palette;Preset=options.Animation;
        bool play=animate&&Motion.Enabled;
        if(!open)pending=null;
        if(!play&&pending!=null){var ready=pending;pending=null;SetView(ready);}
        Aim(open&&pending==null,play);
        slot.Aim(offset,play&&placed,4);placed=true;
        Paint();
        if(Moving&&!subscribed)
        {
            clock.Start();CompositionTarget.Rendering+=RenderFrame;subscribed=true;
        }
        if(!Moving)Unsubscribe();
    }
    private void Aim(bool open,bool play)=>travel.Aim(open?1:0,play,Bounce/Distance);
    private void RenderFrame(object? sender,EventArgs args)
    {
        if(!clock.Step(args,Rate,out double dt))return;
        bool reposition=slot.Moving;
        if(Motion.Enabled)
        {
            travel.Advance(dt,Preset,Axis.Slide);
            slot.Advance(dt,Preset);
        }
        else
        {
            Aim(travel.Open,false);
            slot.Aim(slot.Target,false);
        }
        if(!travel.Open&&Progress<=0)
        {
            // Stop at the first outward crossing, before the spring can
            // rebound onto the monitor. A replacement starts fully outside.
            Aim(false,false);
            if(pending!=null)
            {
                SetView(pending);
                Aim(true,Motion.Enabled);
                reposition=true;
            }
        }
        Paint();
        if(reposition)Reposition?.Invoke();
        if(!Moving){Unsubscribe();Settled?.Invoke();}
    }
    private void Paint()
    {
        slide.X=Landing+(left?-1:1)*(1-Progress)*Distance;
        IsHitTestVisible=travel.Open&&Progress>=.92;
    }
    private void Unsubscribe()
    {
        if(!subscribed)return;
        CompositionTarget.Rendering-=RenderFrame;subscribed=false;
    }
    public void Dispose()
    {
        disposed=true;Unsubscribe();Settled=Reposition=null;pending=null;
        Aim(false,false);slot.Aim(slot.Target,false);
    }
}
