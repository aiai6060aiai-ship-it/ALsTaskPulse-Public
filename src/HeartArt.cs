// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

// Vector parts from the two approved previews. Draw directly into the existing
// icon clock so the same pose follows the handle into the open panel.
internal static class HeartArt
{
    internal const double Period=2;
    private static readonly Brush Deep=Skin.ColorOf("#0D1D39"),Paper=Brushes.White,Yellow=Skin.ColorOf("#FFCA43"),
        Cobalt=Skin.ColorOf("#144ED6"),Rubine=Skin.ColorOf("#FF4944"),Azure=Skin.ColorOf("#0065FF"),Lining=Skin.ColorOf("#D3E4FF");
    private static Geometry Curve(string data)=>Freeze(Geometry.Parse(data));
    private static readonly Geometry Silhouette=Curve("M0 -19 C-14 -34 -31 -24 -31 -8 C-31 6 -16 18 0 28 C16 18 31 6 31 -8 C31 -24 14 -34 0 -19 Z");
    private static readonly Geometry WingCheck=Curve("M-14 0 L-3 10 15 -9");
    private static readonly Geometry Highlight=Curve("M-20 -12 Q-19 -16 -13 -17");
    private static readonly Geometry Pulse=Curve("M-22 1 H-12 L-9 -4 -5 7 0 -11 5 10 10 -3 13 1 H22");
    private static readonly Geometry Feathers=Curve("M-3 -3 Q4 -7 15 -13 C22 -17 24 -8 18 -3 C24 -4 24 6 14 7 C20 10 11 17 -2 11 Z");
    private static readonly Geometry Spark=Curve("M0 -9 Q1.8 -1.9 8.9 0 Q2 1.7 0 9 Q-2 1.7 -8.9 0 Q-1.8 -2 0 -9Z");
    private static readonly Geometry Tick=Curve("M-12 0 L-3 8.5 12 -7");
    private static readonly Geometry Star=Curve("M-2 -16 Q0 -19.6 2 -16 L6.5 -7.2 16 -5.8 Q20 -5.1 17 -2.1 L10.2 4.4 12.1 14.2 Q12.5 18.2 8.8 16.1 L0 11.7 -8.8 16.1 Q-12.5 18.2 -12.1 14.2 L-10.2 4.4 -17 -2.1 Q-20 -5.1 -16 -5.8 L-6.5 -7.2Z");
    private static readonly Geometry Flame=Curve("M-8 0 C-11 4 -13 11 -10 17 L-7.5 14 Q-7 20 0 26 Q6.6 20 7.4 14 L10 17 Q14 8 8 0Z");
    private static readonly Geometry Core=Curve("M-5 -1 Q-7 9 -4 11 L-3.4 9 Q-2.7 13 0 17 Q3 12 3 8 L5 11 Q7.1 5 5 -1 Z");
    private static readonly Geometry Fins=Curve("M-11 5 Q-28 8 -24.5 29 Q-17 23 -10 22 M11 5 Q28 8 24.5 29 Q17 23 10 22");
    private static readonly Geometry Nozzle=Curve("M-12 17 H12 L11 26 H-11Z");
    private static readonly Geometry Hull=Curve("M-11 22 C-17 2 -17 -22 -2 -35 Q0 -37 2 -35 C17 -22 17 2 11 22Z");
    private static readonly Geometry Nose=Curve("M-12.2 -17 Q-10.3 -27 -2 -35 Q0 -37 2 -35 Q10 -27 12.25 -17 Q0 -14 -12.2 -17Z");
    private static readonly Geometry HullShade=Curve("M7 -17 Q14 -4 4 22 H11 Q16 2 12 -17Z");
    private static readonly Geometry NoseGlint=Curve("M-6.2 -22 Q-5.2 -25 -3.2 -27");
    private static readonly Geometry Jet=Curve("M-3 2 Q-3.2 9 0 13 Q3.2 9 3 2Z");
    private const double FlightSlope=.12; // about seven degrees right of vertical
    private static readonly Drawing Wind=Freeze(new GeometryDrawing(null,Pen(Cobalt,3.15),
        new LineGeometry(new(8.5*FlightSlope,-8.5),new(-8.5*FlightSlope,8.5))));
    private static readonly Drawing Cloud=Freeze(new DrawingGroup{Children={
        new GeometryDrawing(null,Pen(Lining,5.2),new LineGeometry(new(-8,5.3),new(8,5.3))),
        new GeometryDrawing(Paper,null,Curve("M-9 6 C-16 6 -15 -3 -9 -3 C-7 -11 4 -11 6 -4 C15 -5 16 6 9 6Z"))
    }});
    private static readonly Geometry Envelope=Curve("M-31 0 Q-31 -3 -27 -5 L-5 -18 Q0 -21 5 -18 L27 -5 Q31 -3 31 0 V27 Q31 31 27 31 H-27 Q-31 31 -31 27Z");
    private static readonly Geometry Gloss=Curve("M-22 -8 Q-21 -17 -14 -17");
    private static readonly Geometry Pocket=Curve("M-30.6 -2 L0 20 30.6 -2 V27 Q30.6 31 26 31 H-26 Q-30.6 31 -30.6 27Z");
    private static readonly Geometry Fold=Curve("M-29.8 29 L-3 9 Q0 7 3 9 L29.8 29 Q29 31 25 31 H-25 Q-29 31 -29.8 29Z");
    private static readonly Geometry Seams=Curve("M-19.6 12.9 L-6 1 M19.6 12.9 L6 1");
    private static readonly Geometry Flap=Curve("M-20.6 -12.2 L-2 2.1 Q0 4 2 2.1 L20.6 -12.2");
    private static readonly Geometry Perforations=StampEdge();
    private static Geometry StampEdge()
    {
        var path=new StreamGeometry();
        using(var q=path.Open())
        {
            q.BeginFigure(new Point(-24,-28),true,true);
            for(int i=0;i<4;i++)
            {
                Point P(double x,double y)=>i switch{0=>new(x,y),1=>new(-y,x),2=>new(-x,-y),_=>new(y,-x)};
                for(int j=0;j<4;j++)
                {
                    double m=-18+12*j;
                    q.LineTo(P(m-3.6,-28),true,false);
                    q.BezierTo(P(m-3,-23.2),P(m+3,-23.2),P(m+3.6,-28),true,false);
                }
                q.LineTo(P(24,-28),true,false);q.QuadraticBezierTo(P(28,-28),P(28,-24),true,false);
            }
        }
        return Freeze(path);
    }
    private static Pen Pen(Brush ink,double width)=>Freeze(new Pen(ink,width)
    {
        StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round
    });
    private static readonly Pen HeartRim=Pen(Deep,4.5),SmallRim=Pen(Deep,5.4),WindowRim=Pen(Deep,7.7),
        SealRim=Pen(Deep,9.8),PulsePen=Pen(Paper,3.8),Shine=Pen(Paper,3.5),CheckBlue=Pen(Cobalt,7.15),
        FeathersPen=Pen(Deep,3.2),ShortTrail=Pen(Cobalt,4),LongTrail=Pen(Deep,3.65),
        Rays=Pen(Deep,3.45),MailRays=Pen(Deep,3.45*.945),SparkPen=Pen(Deep,2.45),
        StarRim=Pen(Deep,2.7),CheckAzure=Pen(Azure,5.75),CheckWhite=Pen(Paper,5.75),
        FlamePen=Pen(Deep,3.1),FinsPen=Pen(Deep,3.25),ShellPen=Pen(Deep,3.3),HullPen=Pen(Deep,3.5),
        NosePen=Pen(Deep,3.35),CometBlue=Pen(Azure,6.8),CometWhite=Pen(Paper,5.6),
        CometInk=Pen(Deep,3.9),CometTail=Pen(Deep,4),StampPen=Pen(Deep,2.6),
        EnvelopePen=Pen(Deep,3.75),LetterHeart=Pen(Deep,5.1),GlossPen=Pen(Paper,4.3),
        PocketPen=Pen(Deep,3.55),MailFast=Pen(Azure,4.35),MailSlow=Pen(Cobalt,4.45),
        LetterPen=Pen(Deep,3.7),SeamPen=Pen(Deep,1.7),FlapPen=Pen(Deep,2.85);

    internal static void Draw(DrawingContext d,SkinKind kind,GlyphRole role,int index,double seconds,bool highlights=false)
    {
        double t=seconds%Period;
        bool logo=role==GlyphRole.Logo;
        bool done=role==GlyphRole.Complete;
        // A little extra space above the heart leaves room for the three rays.
        double y=logo&&kind!=SkinKind.HeartRocket?18.4:16;
        double scale=logo?(kind==SkinKind.HeartRocket?.35:.41):(done?.49:.54);
        At(d,16,y,scale);
        switch(kind)
        {
            case SkinKind.WingedHeart:
                if(logo||done)Angel(d,t,done);else Flyer(d,t,index);
                break;
            case SkinKind.HeartRocket:
                if(logo||done)Rocket(d,t,done,highlights);else Comet(d,t,index);
                break;
            case SkinKind.LoveLetter:
                if(done)Stamp(d);else if(logo)Mailbox(d,t);else Letter(d,t,index);
                break;
        }
        d.Pop();
    }
    private static void At(DrawingContext d,double x,double y,double k=1,double angle=0)
    {
        var m=new Matrix(k,0,0,k,x,y);
        if(angle!=0)m.RotateAt(angle,x,y);
        d.PushTransform(new MatrixTransform(m));
    }
    private static double Bell(double phase,double peak,double spread)
    {
        double delta=phase-peak;
        delta=(delta-Round(delta))/spread;
        return Exp(-.5*delta*delta);
    }
    private static double Beat(double t)=>Bell(t,.145,.043)-.22*Bell(t,.235,.039)+.63*Bell(t,.346,.053)-.07*Bell(t,.515,.08);
    private static void RaysAt(DrawingContext d,double x,double y,double k,double t,Pen pen)
    {
        for(int i=0;i<3;i++)
        {
            double a=.1+i*.47,b=Bell(t,.19+.03*i,.07)+.46*Bell(t,.42+.03*i,.055);
            var dir=new Vector(Sin(a),-Cos(a));
            Point p=new Point(x,y)+dir*((8+1.9*b)*k);
            d.DrawLine(pen,p,p+dir*((5.5+3.4*b)*k));
        }
    }
    private static void Wing(DrawingContext d,double x,double y,int sign,double angle,double k)
    {
        var m=Matrix.Identity;
        m.Rotate(angle);m.Scale(k*sign,k);m.Translate(x,y);
        d.PushTransform(new MatrixTransform(m));
        d.DrawGeometry(Paper,FeathersPen,Feathers);
        d.Pop();
    }
    private static void Angel(DrawingContext d,double t,bool done)
    {
        double b=done?0:Beat(t),flap=done?0:Sin(Tau*t*1.5);
        At(d,0,done?1:1.7-2.1*flap-1.6*b,done?.93:1);
        for(int j=-1;j<=1;j+=2)Wing(d,14.1*j,-2,j,done?-4:5-24*flap,.935);
        At(d,0,0,.745+.063*b);
        d.DrawGeometry(done?Paper:Rubine,HeartRim,Silhouette);
        if(done)d.DrawGeometry(null,CheckBlue,WingCheck);
        else
        {
            d.DrawGeometry(null,Shine,Highlight);
            d.DrawGeometry(null,PulsePen,Pulse);
        }
        d.Pop();
        if(!done)RaysAt(d,3,-24.2,1,t,Rays);
        d.Pop();
    }
    private static void Flyer(DrawingContext d,double t,int row)
    {
        double s=1.5*t-.223*row+.09,flap=Sin(Tau*s),b=Beat(t-.09*row);
        At(d,0,1.1);
        d.DrawLine(ShortTrail,new(-33.3+1.4*flap,7),new(-22.3-.65*flap,7));
        d.DrawLine(LongTrail,new(-27+1.7*flap,13.7),new(-14+flap,13.7));
        At(d,13+2*Cos(Tau*s),-2.8*Sin(Tau*(s-.15)),1,-10-4*flap);
        Wing(d,-10,-7,-1,-26-29*flap,.97);
        At(d,0,0,.52+.044*b);
        d.DrawGeometry(Rubine,SmallRim,Silhouette);
        d.Pop();d.Pop();d.Pop();
    }
    private static void Twinkle(DrawingContext d,double x,double y,double k)
    {
        At(d,x,y,k);
        d.DrawGeometry(Yellow,SparkPen,Spark);
        d.Pop();
    }
    // Track the rocket at a fixed height. Only the scenery wraps, fading out
    // at the ends of each pass so the camera never appears to drop back.
    private static void FlyPast(DrawingContext d,Drawing part,double phase,double x,double top,double bottom,double scale)
    {
        double p=phase-Floor(phase);
        double y=top+(bottom-top)*p;
        double opacity=RevealMotion.Smooth(0,.18,Min(p,1-p));
        if(opacity<1)d.PushOpacity(opacity);
        At(d,x-FlightSlope*y,y,scale);
        d.DrawDrawing(part);
        d.Pop();
        if(opacity<1)d.Pop();
    }
    private static void Rocket(DrawingContext d,double t,bool done,bool highlights)
    {
        if(done)
        {
            At(d,-1,1,1.54);
            d.DrawGeometry(Paper,StarRim,Star);d.Pop();
            At(d,-1,2,.84);
            d.DrawGeometry(null,CheckAzure,Tick);d.Pop();
            Twinkle(d,24,-23,.87);
            return;
        }
        // Stagger the near and far layers. Whole passes per period keep both
        // the folded badge and the open header on the same flight path.
        double p=t/Period,u=Tau*p;
        FlyPast(d,Wind,4*p+.83,-34,-33,34,1.06);
        FlyPast(d,Wind,5*p+.32,33,-16,35,.94);
        FlyPast(d,Cloud,p+.24,-29,-36,37,.87);
        FlyPast(d,Cloud,2*p+.28,30,-20,37,1.04);

        double drift=1.85*Sin(u)+.45*Sin(2*u);
        At(d,drift,-6,1,7+2.1*Cos(u)+.6*Cos(2*u));
        double thrust=.88+.095*Sin(6*u)+.046*Sin(10*u+.7);
        d.PushTransform(new MatrixTransform(1+.05*Cos(6*u),0,.066*Sin(8*u),thrust,0,22));
        d.DrawGeometry(Rubine,FlamePen,Flame);
        d.DrawGeometry(Yellow,null,Core);
        d.DrawGeometry(Paper,null,Jet);
        d.Pop();
        d.DrawGeometry(Azure,FinsPen,Fins);
        d.DrawGeometry(Cobalt,ShellPen,Nozzle);
        d.DrawGeometry(Paper,null,Hull);
        d.DrawGeometry(Lining,null,HullShade);
        d.DrawGeometry(null,HullPen,Hull);
        d.DrawGeometry(Rubine,NosePen,Nose);
        d.DrawGeometry(null,Shine,NoseGlint);
        At(d,0,1,.303+.019*Beat(t));
        d.DrawGeometry(Rubine,WindowRim,Silhouette);
        d.Pop();d.Pop();
        Twinkle(d,30.3,-32.6,highlights?.63+.265*Bell(t,.25,.095)+.158*Bell(t,.57,.08):.63);
    }
    private static void Comet(DrawingContext d,double t,int row)
    {
        double u=Tau*(t-.185*row);
        At(d,0,2.5*Sin(u),1,-4+6*Sin(u-.47));
        d.DrawLine(CometBlue,new(-25+3.8*Cos(2*u),-6),new(9,-6));
        d.DrawLine(CometWhite,new(-11+2.7*Cos(u),3),new(12,3));
        d.DrawLine(CometInk,new(-31+3*Sin(2*u),3),new(-19+2.2*Sin(2*u),3));
        d.DrawLine(CometTail,new(-21+3.7*Cos(2*u),12),new(-5+2.4*Cos(2*u),12));
        At(d,14+2*Sin(u+.4),0,.955+.032*Cos(2*u),7*Cos(u));
        d.DrawGeometry(Rubine,NosePen,Star);
        d.Pop();d.Pop();
    }
    private static void Stamp(DrawingContext d)
    {
        d.DrawGeometry(Paper,ShellPen,Perforations);
        d.DrawRoundedRectangle(Azure,StampPen,new Rect(-19,-19,38,38),2,2);
        At(d,0,.5);
        d.DrawGeometry(null,CheckWhite,Tick);
        d.Pop();
    }
    private static void Mailbox(DrawingContext d,double t)
    {
        double b=Beat(t),rise=.5+.5*Cos(Tau*(t-.16));
        At(d,0,1.6,1,1.9*Sin(t*PI));
        d.DrawGeometry(Lining,EnvelopePen,Envelope);
        At(d,0,-3-5*rise-1.4*b,.676+.062*b,2.8*Sin(Tau*t));
        d.DrawGeometry(Rubine,LetterHeart,Silhouette);
        d.DrawGeometry(null,GlossPen,Gloss);
        d.Pop();
        d.DrawGeometry(Azure,PocketPen,Pocket);
        d.DrawGeometry(Paper,Rays,Fold);
        RaysAt(d,18,-22-3*rise,.945,t,MailRays);
        d.Pop();
    }
    private static void Letter(DrawingContext d,double t,int row)
    {
        double u=Tau*(t-.39*row);
        At(d,-.6,3*Sin(u-.4),1,-2-9.5*Cos(u));
        d.DrawLine(MailFast,new(-29+2.6*Cos(2*u),-4),new(-20,-4));
        d.DrawLine(MailSlow,new(-33+2.3*Sin(2*u),4.85),new(-21,4.85));
        At(d,9+1.85*Cos(u+.3),0);
        d.DrawRoundedRectangle(Paper,LetterPen,new Rect(-21.6,-14.8,43.2,29.6),3.8,3.8);
        d.DrawGeometry(null,SeamPen,Seams);
        d.DrawGeometry(Paper,FlapPen,Flap);
        At(d,0,1.2,.248+.023*Beat(t-.39*row));
        d.DrawGeometry(Rubine,SealRim,Silhouette);
        d.Pop();d.Pop();d.Pop();
    }
}
