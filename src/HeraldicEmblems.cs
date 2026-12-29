// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Motion;
using static System.Math;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    // One continuous time source for the mark in the dock and its larger
    // title slot. All local motions meet at the ends of the recording loop.
    internal const double EmblemPeriod=7.2;
    private void DrawEmblem(DrawingContext d,ImageSource still,double t)
    {
        double p=Cycle(t/EmblemPeriod);
        d.PushTransform(Emblem.Grid);
        switch(Kind)
        {
            case SkinKind.Knight:Emblem.Knight(d,still,FeatherFrame(p));break;
            case SkinKind.Jester:Emblem.Jester(d,still,p);break;
            case SkinKind.Lion:Emblem.Lion(d,still,p);break;
            case SkinKind.Wizard:Emblem.Wizard(d,still,p);break;
            case SkinKind.Ghost:Emblem.Ghost(d,still,p);break;
            case SkinKind.RoyalSeal:Emblem.Seal(d,still,p);break;
            case SkinKind.Cinema:Emblem.Projector(d,still,p);break;
            case SkinKind.Express:Emblem.Train(d,still,p);break;
            case SkinKind.Calico:Emblem.Kitten(d,still,p);break;
            case SkinKind.Honey:Emblem.Bee(d,still,p);break;
            case SkinKind.Polar:Emblem.Postman(d,still,p);break;
            default:d.DrawImage(still,new Rect(0,0,224,224));break;
        }
        d.Pop();
    }

    // Coordinates are in the original emblem cell. Frozen stencils keep the
    // stationary parts of the artwork intact. Free ends use articulated paths.
    private static partial class Emblem
    {
        internal static readonly ScaleTransform Grid=Freeze(new ScaleTransform(1d/7,1d/7));
        internal static readonly Geometry HelmCrop=Art("M0,0 H32 V28.7 H23.85 V29.6 H0Z");
        private static readonly Rect Tile=new(0,0,224,224);
        private static void Layer(DrawingContext d,ImageSource art,Geometry mask)
        {
            d.PushClip(mask);d.DrawImage(art,Tile);d.Pop();
        }
        private static double Osc(double p)=>Sin(Tau*p);
        private static double Peak(double p,double at,double radius)
        {
            double f=Abs(Cycle(p-at+.5)-.5)/radius;
            return f>=1?0:1-f*f*(3-2*f);
        }
        private static readonly Geometry Steel=Art("M151,62 C118,57 93,75 82,109 Q68,118 74,142 L40,207 167,207 167,201 H224 V50 H160 Z");
        internal static void Knight(DrawingContext d,ImageSource steel,ImageSource feather)
        {
            d.DrawImage(feather,FeatherBounds);
            Layer(d,steel,Steel);
        }

        private static readonly Geometry Cap=Art("M0,0 H179 V46 Q165,49 163,72 V88 L213,97 217,137 Q193,133 174,144 L170,205 H50 V125 Q27,121 0,127Z");
        private static readonly Brush BellInk=ColorOf("#1D0A32"),Brass=Fade("#FFDF32","#EB8807",72);
        private static readonly Pen BellRim=Stroke(BellInk,7.6),Cord=Stroke(BellInk,14);
        internal static void Jester(DrawingContext d,ImageSource art,double p)
        {
            // Three weighted bells respond in succession to each flex of the brim.
            double u=Cycle(2*p);
            double flick=Peak(u,.18,.14)-.52*Peak(u,.32,.12);
            d.PushTransform(new RotateTransform(-3.5*flick,113,170));
            Layer(d,art,Cap);
            void Bell(double x,double y,double rest,double phase)
            {
                double v=Cycle(u-phase);
                double strike=Peak(v,.23,.12)-.68*Peak(v,.37,.12)+.32*Peak(v,.51,.13);
                double a=(rest+36*strike+7*Osc(v))*PI/180;
                Point center=new(x+27*Sin(a),y+27*Cos(a));
                d.DrawLine(Cord,new(x,y),center);
                d.DrawEllipse(Brass,BellRim,center,17.7,17.7);
                d.DrawEllipse(Brushes.White,null,new(center.X-5,center.Y-5),5.7,4.5);
            }
            Bell(28,119,-7,.01);Bell(164,49,46,.135);Bell(196,133,10,.28);
            d.Pop();
        }

        private static readonly Geometry LionHead=Art("M65,0 H224 V219 H111 Q92,168 107,110 L103,78 118,75 110,62 92,58 63,55Z");
        private static readonly Brush Auburn=ColorOf("#320D08"),Mane=Fade("#FFDF45","#FFBC17",105);
        private static readonly Pen ManeEdge=Stroke(Auburn,7.1),Strand=Stroke(ColorOf("#FFF18A"),4.3);
        internal static void Lion(DrawingContext d,ImageSource art,double p)
        {
            // One unbroken contour, with a delayed gust in each tapered lock.
            double gust=.8+.2*Osc(2*p);
            double Swell(double phase)=>gust*(Osc(3*p-phase+.05*Osc(p))+.35*Osc(5*p-phase*2));
            double a=12*Swell(0),b=14*Swell(.105),c=13*Swell(.22),e=10*Swell(.33);
            var mane=new StreamGeometry();
            using(var g=mane.Open())
            {
                g.BeginFigure(new(125,68),true,true);
                g.BezierTo(new(96,38),new(66,78+a),new(33,56+a),true,true);
                g.BezierTo(new(32,78+a),new(56,97+.55*a),new(88,79+.2*a),true,true);
                g.BezierTo(new(62,103+b),new(-8,67+b),new(12,136+b),true,true);
                g.BezierTo(new(19,100+b),new(58,117+b),new(79,101+.3*b),true,true);
                g.BezierTo(new(59,121+c),new(9+c*.4,118+c),new(34+c*.65,174+c),true,true);
                g.BezierTo(new(38+c,145+c),new(62,146+.5*c),new(80,128),true,true);
                g.QuadraticBezierTo(new(59+e,178),new(98+e,190+.42*e),true,true);
                g.QuadraticBezierTo(new(92+e,164),new(99,149),true,true);
                g.QuadraticBezierTo(new(119,170),new(146,146),true,true);
            }
            d.DrawGeometry(Mane,ManeEdge,mane);
            var highlights=new StreamGeometry();
            using(var g=highlights.Open())
            {
                g.BeginFigure(new(47,72+a),false,false);
                g.QuadraticBezierTo(new(61,76+a),new(87,65),true,false);
                g.BeginFigure(new(15,113+b),false,false);
                g.QuadraticBezierTo(new(21,94+b),new(51,99+.7*b),true,false);
                g.BeginFigure(new(34+.6*c,146+c),false,false);
                g.QuadraticBezierTo(new(38+c*.45,130+c),new(61,123+.54*c),true,false);
            }
            d.DrawGeometry(null,Strand,highlights);Layer(d,art,LionHead);
        }
    }
}
