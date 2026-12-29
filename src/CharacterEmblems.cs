// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Motion;
using static System.Math;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    private static partial class Emblem
    {
        internal static void Projector(DrawingContext d,ImageSource art,double p)
        {
            d.DrawImage(art,Tile);
            void Reel(double x,double y,double r,double turns)
            {
                d.DrawEllipse(ReelPaper,null,new(x,y),r,r);
                for(int j=0;j<4;j++)
                {
                    double phi=(turns+.25*j)*Tau;
                    d.DrawEllipse(Night,null,new(x+r*.56*Cos(phi),y+r*.56*Sin(phi)),r*.263,r*.263);
                }
            }
            // The take-up reel is smaller, so completes more turns.
            double drift=.055*Osc(p);
            Reel(45,96,34,4*p+drift);Reel(122,77,37.6,3*p-drift);
        }
        private static readonly Geometry Windshield=Freeze(new RectangleGeometry(new Rect(55,68,113,54),11,11));
        private static readonly Brush WindowBlue=Fade("#0F2441","#163F66",65);
        private static readonly Pen ReflectionBar=Stroke(ColorOf("#5F94BC"),22),Sliver=Stroke(ColorOf("#83ADC9"),8);
        internal static void Train(DrawingContext d,ImageSource art,double p)
        {
            double rail=Cycle(8*p);
            double jolt=Peak(rail,.26,.21)-.52*Peak(rail,.47,.22);
            d.PushTransform(new TranslateTransform(1.9*Osc(3*p),-2.6*jolt));
            d.DrawImage(art,Tile);
            d.PushClip(Windshield);d.DrawGeometry(WindowBlue,null,Windshield);
            // Continuous reflections of passing station columns.
            double x=26+172*Cycle(4*p+.34);
            for(int j=-1;j<=1;j++)
            {
                double a=x+172*j;
                d.DrawLine(ReflectionBar,new(a+34,55),new(a-38,136));
                d.DrawLine(Sliver,new(a+67,55),new(a-5,136));
            }
            d.Pop();
            d.Pop();
        }

        private static readonly Geometry Cheeks=Art("M0,0 H224 V149 Q188,140 159,150 H62 Q36,140 0,149Z");
        private static readonly Pen CatRim=Stroke(ColorOf("#350D20"),7.6),
            CatToe=Stroke(ColorOf("#350D20"),4.4);
        private static readonly Brush Pads=ColorOf("#FF8BA4");
        internal static void Kitten(DrawingContext d,ImageSource art,double p)
        {
            double u=Cycle(2*p);
            double blink=Max(Peak(u,.45,.047),Peak(p,.775,.018));
            Layer(d,art,Cheeks);
            void Eye(double x)
            {
                d.DrawEllipse(Brushes.White,null,new(x,122),12.4,12.6);
                d.DrawEllipse(BlackCherry,null,new(x,122),10.4,10.4-8*blink);
            }
            Eye(73);Eye(152);
            // Knead with alternate paws. Show the pads on the upstroke.
            void Paw(double x,double phase,double side)
            {
                double lift=Peak(u,phase,.19);
                double squish=Peak(u,phase+.18,.085);
                d.PushTransform(new TranslateTransform(x+side*6*lift,169-28*lift+4*squish));
                d.PushTransform(new RotateTransform(side*20*lift));
                d.DrawEllipse(Brushes.White,CatRim,new(),29+3*squish,19+6*lift-4*squish);
                d.PushOpacity(1-lift);
                d.DrawLine(CatToe,new(-8,9),new(-8,17));d.DrawLine(CatToe,new(8,9),new(8,17));d.Pop();
                if(lift>.1)
                {
                    d.PushOpacity(RevealMotion.Smooth(.1,.7,lift));
                    d.DrawEllipse(Pads,null,new(0,6),11.5,8.5);
                    for(int i=-1;i<=1;i++)d.DrawEllipse(Pads,null,new(13*i,-11+3*Abs(i)),4.6,4.9);
                    d.Pop();
                }
                d.Pop();d.Pop();
            }
            Paw(34,.225,1);Paw(190,.72,-1);
        }

        private static readonly Geometry BeeBody=Art("M152,0 H224 V224 H0 V176 H55 V128 L81,119 116,105 135,87 148,70Z");
        private static readonly Geometry Forewing=Art("M129,100 C103,44 43,47 43,88 C43,122 104,128 129,100 Z");
        private static readonly Geometry Hindwing=Art("M129,98 C81,95 69,27 112,29 C143,30 161,75 129,98Z");
        private static readonly Pen BeeEdge=Stroke(ColorOf("#0A0B0B"),9),WindLine=Stroke(ColorOf("#0A0B0B"),8),
            WingShine=Stroke(Brushes.White,8);
        private static readonly Brush WingGlass=Fade("#DDF6FF","#9FDCFF",107);
        internal static void Bee(DrawingContext d,ImageSource art,double p)
        {
            double flap=24*p+.115*Osc(3*p);
            double y=-3+8.2*Osc(4*p)+1.2*Osc(flap);
            for(int j=0;j<2;j++)
            {
                double u=Cycle(9*p+.46*j);
                d.PushOpacity(Sin(PI*u));
                d.DrawLine(WindLine,new(24-19*u,137+24*j+y),new(54-21*u,137+24*j+y));
                d.Pop();
            }
            d.PushTransform(new TranslateTransform(-1+4*Osc(2*p),y));
            d.PushTransform(new RotateTransform(3*Osc(4*p+.2),132,125));
            Layer(d,art,BeeBody);
            d.PushTransform(new RotateTransform(18*Osc(flap-.09),128,97));
            d.PushTransform(new ScaleTransform(1,.87+.13*Osc(flap-.24),128,97));
            d.DrawGeometry(WingGlass,BeeEdge,Hindwing);d.Pop();d.Pop();
            d.PushTransform(new RotateTransform(23*Osc(flap),128,98));
            d.PushTransform(new ScaleTransform(1,.86+.14*Osc(flap+.15),128,98));
            d.DrawGeometry(WingGlass,BeeEdge,Forewing);
            d.DrawLine(WingShine,new(63,80),new(73,74));d.Pop();d.Pop();
            d.Pop();d.Pop();
        }

        private static readonly Geometry Post=Art("M0,0 H224 V224 H42 V150 L61,131 88,133 65,101 58,94 H0Z");
        private static readonly Brush Scarf=Fade("#FF4238","#EA001C",94);
        private static readonly Pen Wool=Stroke(ColorOf("#041937"),9.2);
        internal static void Postman(DrawingContext d,ImageSource art,double p)
        {
            double step=8*p;
            double glide=step+.18*Osc(2*p);
            d.PushTransform(new TranslateTransform(2*Osc(4*p),-4*(1-Cos(Tau*step))));
            d.PushTransform(new RotateTransform(4.3*Osc(4*p),136,194));
            Layer(d,art,Post);
            // Two tails of the scarf catch the slipstream in opposite phases.
            double a=10*Osc(glide),b=15*Osc(glide-.31)+6*Osc(3*p);
            var cloth=new StreamGeometry();
            using(var g=cloth.Open())
            {
                g.BeginFigure(new(91,133),true,true);
                g.BezierTo(new(56,85),new(54,114+a),new(12,105+b),true,true);
                g.QuadraticBezierTo(new(4,107+b),new(15,125+b),true,true);
                g.QuadraticBezierTo(new(-1,137+b),new(17,144+b),true,true);
                g.BezierTo(new(51,161+a),new(54,119),new(84,140),true,true);
            }
            d.DrawGeometry(Scarf,Wool,cloth);
            d.Pop();d.Pop();
        }
    }
}
