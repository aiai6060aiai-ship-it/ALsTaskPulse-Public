// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Motion;
using static System.Math;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    internal static class Spellbook
    {
        internal const double Slot=.96,Turn=.88,Period=3*Slot;
        private const double Lead=(Slot-Turn)/2;

        // A task can move to another row while its page is in the air.
        // Adopt the new order in the gap between turns. Newly inserted
        // books wait for a full turn instead of joining halfway through.
        internal struct Sequence
        {
            private long nextSlot;
            private int row;
            internal int RowAt(int index,double time)
            {
                long slot=(long)(time/Slot);
                if(nextSlot!=slot+1||time==0)
                {
                    row=nextSlot==0&&time%Slot>Lead?-1:index;
                    nextSlot=slot+1;
                }
                return row;
            }
        }

        // Work in the 224 px coordinates of the open illustration. The cut
        // between the star and the spine runs entirely through transparency.
        private static readonly Transform ToGlyph=Freeze(new MatrixTransform(36d/224,0,0,36d/224,-2,-3.5));
        private static readonly ImageDrawing Open=Freeze(new ImageDrawing(SkinArt(nameof(SkinKind.Wizard),3),new(0,0,224,224)));
        private static readonly Geometry Cover=Art("M0,70 H80 L112,102 145,70 H224 V224 H0Z");
        private static readonly Geometry Star=Art("M80,70 L112,102 145,70 V20 H80Z");
        private static readonly Geometry Spread=Art("M112.5,119 Q137,86 181,86 L191,145 Q141,143 112.5,172 Q84,143 34,145 L44,86 Q88,86 112.5,119Z");
        private static readonly Brush Front=Fade("#F5DCA6","#FFFAE8",0),Back=Fade("#FFF9DF","#F6DBA4",0);
        private static readonly Brush Shade=Freeze(new RadialGradientBrush(Color.FromArgb(113,83,43,85),Color.FromArgb(0,83,43,85)));
        private static readonly Pen Edge=Stroke(ColorOf("#110E26"),5.3),Rim=Stroke(ColorOf("#FFF5C9"),3.8);

        internal static void Draw(DrawingContext dc,int row,double seconds)
        {
            // The next row starts only after the previous leaf has landed.
            double t=(seconds%Period-row%3*Slot-Lead)/Turn;
            dc.PushTransform(ToGlyph);
            if(row<0||t is <=0 or >=1)dc.DrawDrawing(Open);
            else
            {
                double angle=PI*t-.16*Sin(Tau*t);
                var (lift,side)=SinCos(angle);
                dc.PushClip(Cover);
                dc.DrawDrawing(Open);
                dc.Pop();
                double rise=lift*lift,scale=1-.8*rise;
                dc.PushTransform(new MatrixTransform(scale,0,0,scale,113*(1-scale),64*(1-scale)-32*rise));
                dc.PushClip(Star);
                dc.DrawDrawing(Open);
                dc.Pop();dc.Pop();

                dc.PushOpacity(lift);
                dc.PushClip(Spread);
                dc.DrawEllipse(Shade,null,new(112.5+68*side,131),81,74);
                dc.Pop();
                dc.Pop();
                double blend=Min(1,Min(t,1-t)*10);
                dc.PushOpacity(blend*blend*(3-2*blend));
                Leaf(dc,lift,side);
                dc.Pop();
            }
            dc.Pop();
        }

        private static void Leaf(DrawingContext dc,double lift,double side)
        {
            // Both margins pivot on the same binding. The inner curve leads
            // the free edge, leaving a visible curl even when viewed edge-on.
            double bend=.32*side-.39*lift;
            Point a=new(112.5,118),b=new(112.5,174);
            Point topControl=new(a.X+71*bend,84-6*lift),top=new(a.X+71*side,83-40*lift);
            Point bottomControl=new(b.X+81*bend,145-12*lift),bottom=new(b.X+81*side,148-50*lift);

            void Face(Point start,Point upper,Point tip,Point corner,Point lower,Point end,Brush fill)
            {
                var sheet=new StreamGeometry();
                using(var c=sheet.Open())
                {
                    c.BeginFigure(start,true,true);
                    c.QuadraticBezierTo(upper,tip,true,false);
                    c.LineTo(corner,true,false);
                    c.QuadraticBezierTo(lower,end,true,false);
                }
                dc.DrawGeometry(fill,Edge,sheet);
            }
            if(bend*(side-bend)>=0)
            {
                Face(a,topControl,top,bottom,bottomControl,b,side>0?Front:Back);
            }
            else
            {
                // Split at the horizontal extremum of the quadratic and paint
                // the nearer part last. A single outline would cross itself.
                double u=bend/(2*bend-side);
                Point Mix(Point p,Point q)=>p+u*(q-p);
                Point t0=Mix(a,topControl),t1=Mix(topControl,top),foldTop=Mix(t0,t1);
                Point b0=Mix(b,bottomControl),b1=Mix(bottomControl,bottom),foldBottom=Mix(b0,b1);
                Face(a,t0,foldTop,foldBottom,b0,b,Back);
                Face(foldTop,t1,top,bottom,b1,foldBottom,Front);
            }
            // Keep the thin outer edge legible until the far face is broad
            // enough to catch the light again.
            double light=Clamp((lift-.31)/.43,0,1);
            dc.PushOpacity(light*light*(3-2*light));
            dc.DrawLine(Rim,top,bottom);
            dc.Pop();
        }
    }
}
