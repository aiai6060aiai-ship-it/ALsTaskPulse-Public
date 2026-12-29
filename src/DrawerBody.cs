// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ALsTaskPulse;

// Keep both captions measured. Their baselines pass through the same slot
// in opposite directions without remeasuring the button during a reversal.
internal sealed class FoldCaption:Grid
{
    private readonly RotateTransform arrow=new();
    private readonly TranslateTransform moreOffset=new(),lessOffset=new();
    private readonly FrameworkElement more,less;
    public readonly TextBlock Label;
    public FoldCaption(Skin skin)
    {
        ClipToBounds=true;Height=24;
        FrameworkElement Add(TextBlock label,TranslateTransform slide)
        {
            var icon=skin.Icon("\uE70D",skin.Blue,11);
            icon.RenderTransformOrigin=new(.5,.5);icon.RenderTransform=arrow;
            var line=Skin.Line(label,Skin.Gap(icon,left:6));
            line.HorizontalAlignment=HorizontalAlignment.Center;
            line.RenderTransform=slide;
            Children.Add(line);
            return line;
        }
        double size=skin.Kind==SkinKind.RoyalSeal?14:skin.NewSkin?12.5:12;
        Label=skin.Label("",size,skin.FoldText,true);
        more=Add(Label,moreOffset);
        less=Add(skin.Label("收起列表",size,skin.FoldText,true),lessOffset);
    }
    public void SetProgress(double progress)
    {
        arrow.Angle=180*progress;
        moreOffset.Y=-24*progress;
        lessOffset.Y=24*(1-progress);
        double k=Math.Clamp(progress,0,1);
        more.Opacity=1-k;less.Opacity=k;
    }
}

// Each boundary is shared by the section above and the section below. Heights
// come from the gaps between boundaries, never from scaling text or reflowing
// the scroll viewers at the display's refresh rate.
internal sealed class DrawerBody:Canvas
{
    private sealed class Section
    {
        public readonly Grid Host;
        public readonly TranslateTransform Move=new();
        public readonly RectangleGeometry Clip=new();
        private readonly LinearGradientBrush? feather;
        public DockSpring Bottom;
        public double Extent;
        public double VisibleHeight;
        public Section(FrameworkElement child)
        {
            Host=new Grid{Width=Views.Width-16,RenderTransform=Move,Children={child}};
            if(child is SmoothScroll)
                feather=new LinearGradientBrush(new GradientStopCollection
                {
                    new(Colors.Black,0),new(Colors.Black,0),new(Colors.Black,1),new(Colors.Transparent,1)
                },90){MappingMode=BrushMappingMode.Absolute};
        }
        public void Place(double top,double bottom,bool clipping,bool sliding)
        {
            double height=bottom-top;
            VisibleHeight=height;
            Move.Y=top;
            Host.Visibility=height<=.01?Visibility.Collapsed:Visibility.Visible;
            Host.IsHitTestVisible=Extent>0&&height>3;
            if(clipping)
            {
                Clip.Rect=new Rect(0,0,Host.Width,height);
                Host.Clip=Clip;
                // Soften the cut through partially exposed text, then remove
                // the alpha mask entirely when the whole row is in view.
                if(feather!=null&&height>0&&(sliding||height<Host.Height-.5))
                {
                    double depth=sliding?11:Math.Min(18,(Host.Height-height)*2);
                    feather.StartPoint=new(0,0);feather.EndPoint=new(0,height);
                    var stops=feather.GradientStops;
                    stops[0].Color=sliding?Colors.Transparent:Colors.Black;
                    stops[1].Offset=sliding?Math.Min(.45,11/height):0;
                    stops[2].Offset=1-Math.Min(.45,depth/height);
                    Host.OpacityMask=feather;
                }
                else Host.OpacityMask=null;
                double k=Math.Clamp((height-12)/16,0,1);
                Host.Opacity=feather!=null||Host.DesiredSize.Height<=14?1:k*k*(3-2*k);
            }
            else {Host.Clip=null;Host.OpacityMask=null;Host.Opacity=1;}
        }
    }
    private readonly Section[] sections;
    private readonly TaskRows live,done;
    private readonly Settings options;
    private readonly DrawingGroup? backdrop;
    private readonly SkinKind palette;
    private readonly Skin style;
    private static readonly Brush CarbonPanel=Skin.ColorOf("#202023");
    private static readonly Brush CloudPanel=Skin.ColorOf("#E5FFFFFF");
    private static readonly Pen CloudEdge=Motion.Freeze(new Pen(Brushes.White,1));
    private bool revealed;
    private readonly FoldCaption caption;
    private DockSpring angle;
    public double DisplayHeight {get;private set;}
    public bool Moving {get;private set;}
    public double HeightVelocity=>sections[^1].Bottom.Velocity;
    public DrawerBody(FrameworkElement liveTitle,TaskRows upper,FrameworkElement fold,FoldCaption caption,
        FrameworkElement divider,FrameworkElement doneTitle,TaskRows lower,Settings options,Skin skin)
    {
        this.options=options;
        palette=skin.Kind;style=skin;
        if(style.Story||palette is SkinKind.Cloud or SkinKind.Carbon or SkinKind.Vinyl)backdrop=new DrawingGroup();
        Width=Views.Width-16;live=upper;done=lower;
        this.caption=caption;
        sections=[new(liveTitle),new(upper.Scroll),new(fold),new(divider),new(doneTitle),new(lower.Scroll)];
        foreach(var section in sections)Children.Add(section.Host);
    }
    public void Set(bool hasTop,bool hasBottom,bool canFold,bool expanded,bool animate)
    {
        double y=0;
        void SetExtent(int index,double extent)
        {
            var section=sections[index];
            section.Extent=extent;
            y+=extent;
            section.Bottom.Aim(y,animate,options.Animation==MotionPreset.Jelly?17:10);
        }
        SetExtent(0,hasTop?29:0);
        SetExtent(1,live.TargetHeight);
        SetExtent(2,canFold?34:0);
        SetExtent(3,hasTop&&hasBottom?style.DividerHeight:0);
        SetExtent(4,hasBottom?29:0);
        SetExtent(5,done.TargetHeight);
        sections[1].Host.Height=live.Scroll.Height;
        sections[5].Host.Height=done.Scroll.Height;
        // Keep the outgoing caption until the button has folded out of view.
        angle.Aim(canFold?expanded:animate&&angle.Open,animate);
        Height=y;
        Advance(0);
    }
    public void Advance(double dt)
    {
        var effect=options.Animation;
        angle.Advance(dt,effect);
        caption.SetProgress(angle.Position);
        bool moving=angle.Moving;
        foreach(var section in sections)
        {
            section.Bottom.Advance(dt,effect);
            moving|=section.Bottom.Moving;
        }
        bool shiftingLive=live.Advance(dt,effect),shiftingDone=done.Advance(dt,effect);
        moving|=shiftingLive||shiftingDone;
        Moving=moving;
        if(!moving)
        {
            if(sections[2].Extent==0){angle.Aim(false,false);caption.SetProgress(0);}
            live.Settle();done.Settle();
            sections[1].Host.Height=live.TargetHeight;
            sections[5].Host.Height=done.TargetHeight;
        }
        DisplayHeight=Math.Max(0,sections[^1].Bottom.Position);
        using var dc=backdrop?.Open();
        double top=0;
        for(int i=0;i<sections.Length;i++)
        {
            var section=sections[i];
            double bottom=Math.Clamp(section.Bottom.Position,top,DisplayHeight);
            section.Place(top,bottom,moving,i==1&&shiftingLive||i==5&&shiftingDone);
            if(palette==SkinKind.Carbon&&i==4&&DisplayHeight>top+1)
                dc!.DrawRoundedRectangle(CarbonPanel,null,new Rect(0,top,Width,DisplayHeight-top+2),12,12);
            if(palette==SkinKind.RoyalSeal&&i is 0 or 4&&bottom-top>24)
                dc!.DrawLine(Skin.Royal.Rule,new(9,bottom+1),new(Width-9,bottom+1));
            if(style.Story&&i==4&&DisplayHeight>top+.01)
                style.StoryFooter(dc!,top,DisplayHeight,Width,top>1);
            if(palette==SkinKind.Vinyl&&i==4&&DisplayHeight>top+.01)
                Skin.DrawRecordFooter(dc!,top,DisplayHeight,Width);
            if(palette==SkinKind.Cloud&&i is 1 or 5&&bottom-top>1)
                dc!.DrawRoundedRectangle(CloudPanel,CloudEdge,new Rect(2,top,Width-4,bottom-top),16,16);
            top=bottom;
        }
    }
    protected override void OnRender(DrawingContext dc)
    {
        if(backdrop!=null)dc.DrawDrawing(backdrop);
    }
    public void ApplyReveal(DockSpring[]? wave,bool left,MotionPreset effect)
    {
        bool active=wave!=null||Moving&&(effect.Continuous()||effect is MotionPreset.Pixel or MotionPreset.Funnel);
        if(!revealed&&!active)return;
        revealed=active;
        void Reveal(int index,int step)
        {
            var host=sections[index].Host;
            double x=Math.Clamp(((wave?[step].Position??1)-.05)/.78,0,1);
            host.Children[0].Opacity=x*x*(3-2*x);
            host.Children[0].IsHitTestVisible=x>.65;
        }
        Reveal(0,0);Reveal(2,4);Reveal(3,4);Reveal(4,5);
        live.Reveal(wave,left,sections[1].VisibleHeight,1,effect);
        done.Reveal(wave,left,sections[5].VisibleHeight,5,effect);
    }
    public void Finish()
    {
        if(!Moving)return;
        foreach(var section in sections)section.Bottom.Aim(section.Bottom.Target,false);
        angle.Aim(angle.Open,false);
        live.Settle();done.Settle();
        Advance(0);
    }
    // A palette change replaces the brushes and template tree but the
    // sample data, section boundaries and active trajectories are identical.
    public void ContinueFrom(DrawerBody previous)
    {
        if(!previous.Moving||style.DividerHeight!=previous.style.DividerHeight)return;
        for(int i=0;i<sections.Length;i++)sections[i].Bottom=previous.sections[i].Bottom;
        angle=previous.angle;
        caption.Label.Text=previous.caption.Label.Text;
        live.ContinueFrom(previous.live);done.ContinueFrom(previous.done);
        sections[1].Host.Height=live.Scroll.Height;
        sections[5].Host.Height=done.Scroll.Height;
        Advance(0);
    }
}
