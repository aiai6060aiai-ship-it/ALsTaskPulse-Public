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
        private static readonly Brush Fur=ColorOf("#120D25"),Iris=Fade("#FFF27B","#FFB006",90);
        private static readonly Geometry Familiar=Art("M0,0 H224 V179 L190,172 145,171 132,199 H99 L81,167 42,177 0,186Z");
        private static readonly Brush Velvet=Fade("#68518D","#251D3A",70);
        private static readonly Pen SoftFur=Stroke(Fur,8);
        internal static void Wizard(DrawingContext d,ImageSource art,double p)
        {
            // Peer over two stationary paws, glance aside and blink.
            double u=Cycle(2*p);
            double look=Peak(u,.34,.24)-.82*Peak(u,.72,.17);
            double blink=Max(Peak(u,.90,.043),Peak(p,.474,.018));
            double lift=9*Peak(u,.32,.29)-5*Peak(u,.91,.08);
            d.DrawEllipse(Fur,null,new(122,179),71,21);
            d.PushTransform(new TranslateTransform(3*look,-lift));
            d.PushTransform(new RotateTransform(3.6*look,116,176));
            Layer(d,art,Familiar);
            void Eye(double x)
            {
                d.DrawEllipse(Fur,null,new(x,142),24.6,23.6);
                d.DrawEllipse(Iris,null,new(x,142),20.9,20-18*blink);
                if(blink<.91)
                {
                    d.DrawEllipse(Fur,null,new(x+6.2*look,141-2*look),9-1.5*look,13*(1-blink));
                    d.DrawEllipse(Brushes.White,null,new(x-2+6.2*look,134+8*blink),3.6,3.6*(1-blink));
                }
            }
            Eye(89);Eye(164);
            d.Pop();d.Pop();
            void Foot(double x)
            {
                d.DrawEllipse(Velvet,SoftFur,new(x,195),29,20);
                d.DrawLine(SoftFur,new(x-9,198),new(x-10,211));
                d.DrawLine(SoftFur,new(x+9,198),new(x+10,211));
            }
            Foot(70);Foot(179);
        }

        private static readonly Geometry Specter=Art("M0,0 H166 V136 Q159,155 143,157 L127,173 111,208 H0Z");
        private static readonly Geometry Holder=Art("M168,116 H224 V224 H120 L127,168 Q139,146 167,150Z");
        private static readonly Brush Fire=Fade("#FFDE59","#FF8404",90);
        internal static void Ghost(DrawingContext d,ImageSource art,double p)
        {
            d.PushTransform(new TranslateTransform(3.9*Osc(p*2),-6-10*Osc(p*3)));
            d.PushTransform(new RotateTransform(3.5*Osc(2*p+.21),95,118));
            Layer(d,art,Specter);d.Pop();d.Pop();
            // Keep wick and base planted. Two eddies pull in opposite
            // directions near the wick and the much lighter flame tip.
            double lean=10*Osc(6*p)+6*Osc(13*p+.1)+3*Osc(23*p);
            double stem=4.5*Osc(7*p+.4)-3*Osc(11*p);
            double height=10*Osc(9*p)+6*Osc(17*p);
            var fire=new StreamGeometry();
            using(var g=fire.Open())
            {
                g.BeginFigure(new(191,117),true,true);
                g.BezierTo(new(151+stem,96),new(201+lean,84-height),new(189+lean,59-height),true,true);
                g.BezierTo(new(222+lean,77-height),new(225+stem,110),new(191,117),true,true);
            }
            d.DrawGeometry(Fire,null,fire);
            d.PushTransform(new RotateTransform(lean*.83,192,112));
            d.DrawEllipse(FlameCore,null,new(193,101),9.2,14+height*.2);d.Pop();
            Layer(d,art,Holder);
        }

        private static readonly Geometry Wax=Art("M0,0 H224 V224 H99 L76,186 47,167 29,144 0,136Z");
        private static readonly Geometry RibbonEnd=Art("M0,143 L44,137 103,180 90,224 H0Z");
        internal static void Seal(DrawingContext d,ImageSource art,double p)
        {
            double u=Cycle(2*p);
            double press=Peak(u,.24,.085),lift=Peak(u,.134,.127);
            double bounce=Peak(u,.33,.067);
            d.PushTransform(new TranslateTransform(0,5*press-6*lift-2*bounce));
            d.PushTransform(new ScaleTransform(1+.046*lift+.029*press,1+.046*lift-.055*press,113,118));
            d.PushTransform(new RotateTransform(8*Osc(4*p)+13*Peak(u,.30,.16),65,159));
            Layer(d,art,RibbonEnd);d.Pop();
            Layer(d,art,Wax);
            d.Pop();d.Pop();
        }
    }
}
