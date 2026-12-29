// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    // All brand artwork uses a 32-unit artboard. It is drawn directly at
    // the current WPF scale, including during travel between the two slots.
    private static readonly Brush Navy=ColorOf("#10233A"),SpaceInk=ColorOf("#101433"),RobotBlue=ColorOf("#2271EB"),
        Ice=ColorOf("#70CDFF"),Tangerine=ColorOf("#FF852C"),Vermilion=ColorOf("#FA5017"),
        Cobalt=ColorOf("#2459D8"),Coral=ColorOf("#FF865B"),Butter=ColorOf("#FFE696"),
        PlanetLight=ColorOf("#72ABFF");
    private static readonly Geometry TickMark=Freeze(Geometry.Parse("M9,16 L14,21 23.5,11.5"));
    private static readonly Geometry StarSeal=Freeze(Geometry.Parse(
        "M13.5,3 Q16,-.7 18.5,3 L22.5,9.5 29,13.5 Q32.7,16 29,18.5 L22.5,22.5 18.5,29 Q16,32.7 13.5,29 L9.5,22.5 3,18.5 Q-.7,16 3,13.5 L9.5,9.5 Z"));
    private static readonly Geometry Glint=Freeze(Geometry.Parse(
        "M0,-3.1 Q.4,-.65 2.85,0 Q.45,.5 0,3.1 Q-.45,.5 -2.85,0 Q-.4,-.6 0,-3.1 Z"));
    private static readonly Geometry RingFront=Freeze(Geometry.Parse("M-15,0 A15,4.4 0 0 0 15,0"));
    private static readonly Geometry FacePulse=Freeze(Geometry.Parse("M8,15 L11,15 13.2,10.8 15.8,18.7 18,14.6 21,14.6"));
    private static readonly Geometry Dial=BuildDial();
    private static readonly Pen InkPen=Stroke(Navy,1.65),OrbitPen=Stroke(SpaceInk,1.6);
    private static Pen Stroke(Brush brush,double thickness)=>Freeze(new Pen(brush,thickness)
    {
        StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round
    });
    private readonly Dictionary<(Brush,double),Pen> strokes=[];
    private Pen PenFor(Brush color,double width)
    {
        if(!strokes.TryGetValue((color,width),out var pen))strokes[(color,width)]=pen=Stroke(color,width);
        return pen;
    }
    private static Geometry BuildDial()
    {
        var ticks=new StreamGeometry();
        using var path=ticks.Open();
        for(int i=0;i<20;i++)
        {
            (double y,double x)=Math.SinCos(Math.Tau*i/20);
            path.BeginFigure(new(16+12*x,16+12*y),false,false);
            path.LineTo(new(16+14.6*x,16+14.6*y),true,false);
        }
        path.Close();
        return Freeze(ticks);
    }
    private static double Cycle(double t)=>t-Math.Floor(t);
    private static double Beat(double phase)
    {
        // One prominent systolic beat and a smaller rebound, with a quiet gap.
        static double Hit(double u)=>Math.Exp(-u*u);
        return Hit((phase-.32)/.09)+.48*Hit((phase-.53)/.10);
    }
    // Fraction of the original square occupied by the longer visible edge.
    // Measured at alpha >= 96 on the resting pose and over a complete loop
    // (see --icon-size). A single scale for the loop preserves natural motion.
    private double LogoCoverage(bool moving)=>Kind switch
    {
        SkinKind.Cloud or SkinKind.Jade=>1,
        SkinKind.Ink=>moving?.97:1,
        SkinKind.Orbit=>moving?1:1.02,
        SkinKind.Silver=>moving?.90:.91,
        SkinKind.Carbon=>moving?.94:.91,
        SkinKind.Mango=>moving?.95:.92,
        SkinKind.Sand=>moving?1.04:1.03,
        SkinKind.Vinyl=>.97,
        SkinKind.Honey=>moving?.95:.98,
        SkinKind.Knight=>moving?.93:.95,
        SkinKind.Lion=>moving?.97:.98,
        SkinKind.RoyalSeal=>moving?.97:.95,
        SkinKind.WingedHeart=>moving?.95:.94,
        SkinKind.HeartRocket=>moving?.93:.92,
        SkinKind.LoveLetter=>moving?.93:.91,
        SkinKind.WingedAce=>moving?.95:.89,
        SkinKind.CrownWax or SkinKind.SilverSteed or SkinKind.RoseQueen=>.83,
        SkinKind.EmeraldDrake or SkinKind.FoxBard or SkinKind.SilverPegasus=>.84,
        SkinKind.VioletKnight=>moving?.90:.91,
        SkinKind.RedCastle=>.85,
        SkinKind.RabbitRanger=>.87,
        _ when Journey!=null=>JourneyCatalog.Coverage(Kind,moving),
        _ when Gilded=>.99,
        _ when banner!=null=>.855,
        _=>.98
    };
    internal MatrixTransform LogoTransform(Size size,bool moving,double source=32)
    {
        double side=Math.Min(size.Width,size.Height)/LogoCoverage(moving);
        // The envelope sits below the heart and has more headroom than tailroom.
        double center=Kind==SkinKind.LoveLetter?.53:.5;
        return new(side/source,0,0,side/source,(size.Width-side)*.5,size.Height*.5-side*center);
    }
    internal void DrawGlyph(DrawingContext d,GlyphRole role,Size size,int index,double t,bool moving,bool reversed=false,bool inHeader=false)
    {
        if(role==GlyphRole.Underline)
        {
            if(!moving)return;
            double p=Cycle(t/3.6-index*.19);
            double q=Math.Min(1,p*2.3);
            d.PushOpacity(Math.Min(1,Math.Min(p*9,(1-p)*3.8)));
            d.DrawLine(PenFor(Blue,1.55),new(1,1.8),new(1+22*q,1.8-.85*q));
            d.DrawEllipse(Blue,null,new(1+22*q,1.8-.85*q),1.3,1.1);
            d.Pop();return;
        }
        if(role==GlyphRole.Running&&Kind==SkinKind.Cloud)
        {
            double phase=Cycle(t/1.9+index*.23);
            d.PushTransform(new ScaleTransform(size.Width/32,size.Height/32));
            PulseLine(d,Blue,3.1,1.08+.19*Beat(phase),phase,moving,1.10);
            d.Pop();return;
        }
        if(role==GlyphRole.Equalizer||role==GlyphRole.Running&&!NewSkin)
        {
            int n=role==GlyphRole.Equalizer?6:Kind==SkinKind.Jade?5:4;
            var stroke=PenFor(Blue,2.4);
            for(int i=0;i<n;i++)
            {
                double x=size.Width/2+(i-(n-1)*.5)*4.25;
                double a=2.4+4.7*Math.Pow(Math.Sin(i*.91+index*1.45+.22+t*2.81),2);
                d.DrawLine(stroke,new(x,10-a),new(x,10+a));
            }
            return;
        }
        d.PushTransform(role==GlyphRole.Logo?LogoTransform(size,moving):new ScaleTransform(size.Width/32,size.Height/32));
        bool twinkle=inHeader&&moving;
        if(banner!=null)banner.Draw(d,role,index,moving?t:0,twinkle);
        else if(Kind.IsHeart())HeartArt.Draw(d,Kind,role,index,moving?t:0,twinkle);
        else if(Kind==SkinKind.WingedAce)WingedAceArt.Draw(d,role,index,moving?t:0,twinkle);
        else if(Journey!=null)Journey.Draw(d,role,index,moving?t:0,twinkle);
        else if(Story)StoryGlyph(d,role,index,t,moving);
        else if(role==GlyphRole.Logo)DrawLogo(d,t,moving);
        else if(role==GlyphRole.Complete)DrawCheck(d,reversed);
        else DrawRunning(d,index,t,moving);
        d.Pop();
    }
    private void DrawLogo(DrawingContext d,double t,bool moving)
    {
        double p=moving?Cycle(t/EmblemPeriod):0;
        switch(Kind)
        {
            case SkinKind.Robot:DrawRobot(d,p,moving);break;
            case SkinKind.Orbit:DrawPlanet(d,p,moving);break;
            case SkinKind.Mango:DrawPlane(d,p,moving);break;
            case SkinKind.Sand:DrawGlass(d,p,moving);break;
            case SkinKind.Vinyl:DrawRecord(d,p,moving);break;
            default:DrawInstrument(d,p,moving);break;
        }
    }
    private void PulseLine(DrawingContext d,Brush color,double width,double gain,double phase,bool trace,double span)
    {
        Span<Point> p=stackalloc Point[] {new(16-12*span,16),new(16-6*span,16),new(16-3*span,16-8.6*gain),
            new(16+2.4*span,16+8.6*gain),new(16+5.5*span,16),new(16+12*span,16)};
        var pen=PenFor(color,width);
        for(int i=1;i<p.Length;i++)d.DrawLine(pen,p[i-1],p[i]);
        if(!trace)return;
        double u=phase*5;
        int k=(int)u;
        var dot=p[k]+(p[k+1]-p[k])*(u-k);
        d.PushOpacity(Math.Min(1,Math.Min(phase,1-phase)*14));
        d.DrawEllipse(color,null,dot,2.65,2.65);
        d.Pop();
    }
    private void DrawRobot(DrawingContext d,double p,bool moving)
    {
        double u=Cycle(p*3);
        double signal=moving?Beat(u):0;
        double lean=moving?Math.Sin(Math.Tau*2*p)*3.7:0;
        var beacon=new Point(16+lean,3.45+.06*lean*lean);
        d.DrawLine(InkPen,beacon,new(16,10));
        d.DrawEllipse(Tangerine,InkPen,beacon,2,2);
        d.DrawRoundedRectangle(RobotBlue,InkPen,new(1.2,13,29.6,10.5),2.2,2.2);
        d.DrawRoundedRectangle(Navy,null,new(6.4,25,5.4,5.4),1.6,1.6);
        d.DrawRoundedRectangle(Navy,null,new(20.2,25,5.4,5.4),1.6,1.6);
        d.DrawRoundedRectangle(Brushes.White,InkPen,new(4.1,8.25,23.8,19.25),5.2,5.2);
        d.DrawRoundedRectangle(Navy,null,new(6.2,10.5,19.6,14.7),3.35,3.35);
        double a=moving?Math.Sin(Math.Tau*p*6):0;
        Span<Point> pts=stackalloc Point[]{new(8.3,18.2),new(10.2,18.2),new(12.3,14.4-1.6*a),
            new(15,21.3+signal),new(17,17.9),new(18.3,19.2),new(20.2,15.9+1.8*a),new(22.1,18.2),new(23.8,18.2)};
        for(int i=1;i<pts.Length;i++)d.DrawLine(PenFor(i<=4?Tangerine:Ice,1.85),pts[i-1],pts[i]);
    }

    private void DrawPlanet(DrawingContext d,double p,bool moving)
    {
        double tilt=-26+5.5*Math.Sin(Math.Tau*p);
        double a=.08+Math.Tau*p*2;
        void Satellites(bool back)
        {
            for(int i=moving?3:0;i>=0;i--)
            {
                double theta=a-.155*i;
                double depth=Math.Sin(theta);
                if((depth<0)!=back)continue;
                var pt=new Point(15*Math.Cos(theta),4.4*depth);
                if(i>0)
                {
                    double r=1.56-.29*i;
                    d.DrawEllipse(Coral,null,pt,r,r);
                }
                else
                {
                    double r=moving?2.75+.82*depth:2.65;
                    d.DrawEllipse(Coral,OrbitPen,pt,r,r);
                    if(moving)d.DrawEllipse(Butter,null,new(pt.X-.81,pt.Y-.8),.93,.93);
                }
            }
        }
        d.PushTransform(new TranslateTransform(16,16.5));
        d.PushTransform(new RotateTransform(tilt));
        d.DrawEllipse(null,PenFor(SpaceInk,4.45),new(),15,4.4);
        d.DrawEllipse(null,PenFor(Brushes.White,1.9),new(),15,4.4);
        Satellites(true);d.Pop();
        d.DrawEllipse(Cobalt,OrbitPen,new(),11.9,11.9);
        d.DrawEllipse(PlanetLight,null,new(-3.2,-7.8),5.4,1.15);
        d.PushTransform(new TranslateTransform(-15,-16.5));
        d.DrawGeometry(null,PenFor(Brushes.White,1.85),FacePulse);
        d.Pop();
        d.PushTransform(new RotateTransform(tilt));
        d.DrawGeometry(null,PenFor(SpaceInk,4.45),RingFront);
        d.DrawGeometry(null,PenFor(Brushes.White,1.9),RingFront);
        Satellites(false);d.Pop();d.Pop();
        d.PushTransform(new TranslateTransform(4.5,5.6));
        d.PushTransform(new ScaleTransform(.9,.9));
        d.DrawGeometry(Butter,PenFor(SpaceInk,1.22),Glint);
        d.Pop();d.Pop();
    }
    private void DrawRunning(DrawingContext d,int index,double time,bool moving)
    {
        switch(Kind)
        {
            case SkinKind.Mango: DrawSpeed(d,index,time,moving);break;
            case SkinKind.Sand: DrawTimer(d,index,time,moving);break;
            case SkinKind.Vinyl: DrawLevels(d,index,time);break;
            case SkinKind.Robot:
                d.DrawRoundedRectangle(Cover,InkPen,new Rect(1.4,1.4,29.2,29.2),7,7);
                for(int i=0;i<4;i++)
                {
                    double level=2.0+4.6*Math.Pow(Math.Sin(i*.83+time*3.12+index*1.2),2);
                    d.DrawLine(PenFor(i==2-index%2?Tangerine:Navy,3.05),new(8.4+i*5.05,16-level),new(8.4+i*5.05,16+level));
                }
                break;
            case SkinKind.Orbit:
                d.DrawEllipse(Cobalt,null,new(16,16),4.85,4.85);
                d.PushTransform(new RotateTransform(-28,16,16));
                d.DrawEllipse(null,OrbitPen,new(16,16),15,8.6);
                double angle=Math.Tau*time/3.2-.37-index*2.18;
                d.DrawEllipse(Coral,OrbitPen,new(16+15*Math.Cos(angle),16+8.6*Math.Sin(angle)),3.35,3.35);
                d.Pop();
                break;
            case SkinKind.Silver:
                double r=moving?6.8+2.9*Beat(Cycle(time/1.6+index*.16)):8;
                d.DrawEllipse(Vermilion,null,new(16,16),r,r);
                if(moving)
                {
                    double phase=Cycle(time/1.6+index*.16-.3);
                    d.PushOpacity(.72*(1-phase));
                    d.DrawEllipse(null,PenFor(Vermilion,1.9),new(16,16),9+6*phase,9+6*phase);
                    d.Pop();
                }
                break;
            case SkinKind.Carbon:
                d.DrawGeometry(null,PenFor(Sub,1.25),Dial);
                double a=Math.Tau*time/3.2-.94-index*1.8;
                d.DrawEllipse(Blue,PenFor(Paper,.9),new(16+13.4*Math.Cos(a),16+13.4*Math.Sin(a)),2.45,2.45);
                break;
        }
    }
    private void DrawCheck(DrawingContext d,bool reversed)
    {
        if(Kind is SkinKind.Mango or SkinKind.Sand or SkinKind.Vinyl)
        {
            DrawResult(d,reversed);
            return;
        }
        if(Kind==SkinKind.Robot)
        {
            d.DrawLine(InkPen,new(16,4),new(16,9));
            d.DrawEllipse(Tangerine,InkPen,new(16,3.4),2,2);
            d.DrawRoundedRectangle(RobotBlue,InkPen,new Rect(1.2,13,29.6,10.5),2,2);
            d.DrawRoundedRectangle(Mint,InkPen,new Rect(4,7,24,21),6,6);
            d.PushTransform(new TranslateTransform(0,1.5));
            d.DrawGeometry(null,PenFor(Text,2.7),TickMark);d.Pop();return;
        }
        else if(Kind==SkinKind.Orbit)d.DrawGeometry(Butter,OrbitPen,StarSeal);
        else d.DrawEllipse(null,PenFor(Green,Kind==SkinKind.Silver?2:1.55),new(16,16),13,13);
        d.DrawGeometry(null,PenFor(Illustrated?Text:Green,Illustrated||Kind==SkinKind.Silver?2.6:1.9),TickMark);
    }
}
