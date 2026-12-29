// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;

namespace ALsTaskPulse;

internal abstract class TimedGlyph:FrameworkElement
{
    protected readonly Skin skin;
    internal bool Awake {get;private protected set;}
    internal double Phase {get;private set;}
    internal double Rest {get;private protected set;}
    protected double elapsed;
    protected TimedGlyph(Skin skin,double size)
    {
        this.skin=skin;Width=Height=size;IsHitTestVisible=false;
        VerticalAlignment=VerticalAlignment.Center;HorizontalAlignment=HorizontalAlignment.Center;
        if(skin.Story)RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
        void Visible(bool show)=>skin.Icons.SetVisible(this,show);
        IsVisibleChanged+=(_,_)=>Visible(IsVisible);
        Loaded+=(_,_)=>Visible(IsVisible);
        Unloaded+=(_,_)=>Visible(false);
    }
    internal virtual void Reset(bool entering=false)
    {
        Awake=false;elapsed=Rest=0;SetPhase(0);
    }
    internal virtual void Restart()
    {
        Awake=true;elapsed=Rest=0;SetPhase(0);
    }
    protected void SetPhase(double phase)
    {
        if(Phase==phase)return;
        Phase=phase;InvalidateVisual();
    }
    internal abstract void Advance(double dt);
}

// The host keeps its layout size and hit target. Only artwork inside it moves.
// Pending actions call attention to themselves occasionally. Results play on
// arrival in a notification, or on demand in the list, never in a mass replay.
internal sealed class StatusGlyph:TimedGlyph
{
    private readonly bool toast,reverse;
    private readonly double stagger;
    private readonly TaskArt.Rig? rig;
    private bool onDemand;
    internal readonly Signal State;
    internal Func<bool> Announce {get;set;}=static ()=>true;
    internal DrawingImage? Artwork=>rig?.Source;
    internal StatusGlyph(Skin skin,Signal signal,int size,bool toast=false,bool reverse=false,double stagger=0)
        :base(skin,size)
    {
        this.toast=toast;this.reverse=reverse;this.stagger=stagger;State=signal;
        if(signal!=Signal.Success||!(skin.Illustrated||skin.Kind==SkinKind.Vinyl))
            rig=new TaskArt.Rig(skin.Kind,signal);
        Reset(true);
    }
    internal override void Reset(bool entering=false)
    {
        base.Reset(entering);onDemand=false;
        Awake=skin.Icons.Demo||entering&&toast||State is Signal.Input or Signal.Approval;
    }
    internal override void Restart()
    {
        base.Restart();onDemand=true;
    }
    internal override void Advance(double dt)
    {
        if(!Awake)return;
        elapsed+=dt;
        bool pending=State is Signal.Input or Signal.Approval;
        double duration=TaskArt.Duration(skin.Kind,State);
        double t;
        if(skin.Icons.Demo)
        {
            // Keep one clear focal point at a time in the small gallery.
            double start=State switch{Signal.Input=>0,Signal.Approval=>1.76,Signal.Success=>3.22,_=>4.50};
            t=elapsed%6.1-start;
        }
        else if(pending)
        {
            double delay=onDemand?0:.16+stagger*.70+(State==Signal.Approval?.34:0);
            double cycle=duration+3.1+stagger*.86;
            t=(elapsed-delay)%cycle;
            Rest=t>=duration?cycle-t:t<0?-t:0;
        }
        else
        {
            t=elapsed-(onDemand?0:.34);
            if(t>=duration)Awake=false;
        }
        SetPhase(t>0&&t<duration?t/duration:0);
    }
    protected override void OnRender(DrawingContext dc)=>Paint(dc,RenderSize,Phase);
    internal void Paint(DrawingContext dc,Size size,double phase)
    {
        dc.PushTransform(new ScaleTransform(size.Width/32,size.Height/32));
        var pose=TaskArt.Animate(skin.Kind,State,phase);
        dc.PushTransform(new MatrixTransform(pose.Body));
        if(rig!=null)rig.Draw(dc,pose);
        else skin.DrawGlyph(dc,GlyphRole.Complete,new Size(32,32),0,0,false,reverse);
        dc.Pop();
        // Row gestures can repeat, but decorative glints belong to an
        // arriving card or an explicit demonstration, never a hover replay.
        if(skin.Icons.Demo||toast&&!onDemand&&Announce())pose.Accents(dc);
        dc.Pop();
    }
}

internal sealed partial class TaskArt
{
    // Copy only the branches requiring transforms. The rest of each frozen
    // drawing stays shared with static thumbnails and other task rows.
    internal sealed class Rig
    {
        internal readonly DrawingImage Source;
        private readonly MatrixTransform?[] joints=new MatrixTransform?[3];
        private readonly Drawing drawing;
        private readonly Rect bounds;
        internal Rig(SkinKind kind,Signal state)
        {
            Source=Get(kind,For(state));
            drawing=Bind(Source.Drawing);bounds=Source.Drawing.Bounds;
        }
        private Drawing Bind(Drawing source)
        {
            if(source is not DrawingGroup group)return source;
            if(parts.TryGetValue(group,out int id))
                return new DrawingGroup{Transform=joints[id-1]??=new MatrixTransform(),Children={group}};
            DrawingGroup? copy=null;
            for(int i=0;i<group.Children.Count;i++)
            {
                var item=group.Children[i];var child=Bind(item);
                if(child==item&&copy==null)continue;
                if(copy==null)
                {
                    copy=new DrawingGroup{Transform=group.Transform};
                    for(int j=0;j<i;j++)copy.Children.Add(group.Children[j]);
                }
                copy.Children.Add(child);
            }
            return copy??group;
        }
        internal void Draw(DrawingContext dc,Pose pose)
        {
            double scale=32/Math.Max(bounds.Width,bounds.Height);
            dc.PushTransform(new MatrixTransform(scale,0,0,scale,
                16-(bounds.Left+bounds.Width/2)*scale,16-(bounds.Top+bounds.Height/2)*scale));
            if(joints[0] is {} first)first.Matrix=pose.A;
            if(joints[1] is {} second)second.Matrix=pose.B;
            if(joints[2] is {} third)third.Matrix=pose.C;
            dc.DrawDrawing(drawing);
            dc.Pop();
        }
    }
}
