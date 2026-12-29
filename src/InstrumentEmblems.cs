// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    private static readonly Brush Frost=ColorOf("#6BFFFFFF"),GhostTrace=ColorOf("#56DC5722");
    private static readonly Geometry Porcelain=Freeze(new RectangleGeometry(new Rect(0,0,32,32),10.3,10.3));
    private static readonly Point[] Stylus=[new(4.35,16),new(10.35,16),new(13,7.7),new(18.3,24.3),new(21.4,16),new(27.65,16)];

    private void DrawInstrument(DrawingContext d,double p,bool moving)
    {
        if(Kind==SkinKind.Silver)
        {
            if(moving)Scope(d,Cycle(3*p));
            else PulseLine(d,Vermilion,2.35,1,0,false,1.12);
            return;
        }
        if(Kind==SkinKind.Carbon){Watch(d,p,moving);return;}
        if(moving&&Kind==SkinKind.Ink){Stamp(d,Cycle(2*p));return;}
        double radius=Kind==SkinKind.Ink?4.4:10.3;
        d.DrawRoundedRectangle(MarkFill,null,new Rect(0,0,32,32),radius,radius);
        if(!moving)
        {
            PulseLine(d,Kind==SkinKind.Jade?JadeInk:Brushes.White,2.32,1,0,false,.96);
            return;
        }
        if(Kind==SkinKind.Jade)
        {
            // An asymmetric VU ladder with peak indicators on the downstroke.
            for(int i=0;i<5;i++)
            {
                double x=6.4+i*4.8;
                double Level(double t)=>.5+.31*Sin(Tau*(5*t-i*.17))+.18*Sin(Tau*(9*t+.22*i));
                double a=Level(p),top=21-15*a;
                double cap=Max(4,Min(top,21-15*Level(p-.038))-3.5);
                d.DrawLine(PenFor(JadeInk,2.9),new(x,top),new(x,24.2));
                d.DrawLine(PenFor(JadeInk,1.7),new(x-.55,cap),new(x+.55,cap));
            }
            return;
        }
        // Move the two peaks in sequence, keeping the tile lighting steady.
        double u=Cycle(4*p);
        double beat=Beat(u),echo=Beat(Cycle(u-.073));
        d.PushClip(Porcelain);
        d.DrawEllipse(Frost,null,new(8,1),12,5.2);d.Pop();
        Span<Point> points=stackalloc Point[]{new(4.6,16),new(10,16),new(13,9.5-4.45*beat),
            new(18.4,22.5+4.3*echo),new(21.5,16),new(27.4,16)};
        for(int i=1;i<points.Length;i++)d.DrawLine(PenFor(Brushes.White,2.55),points[i-1],points[i]);
    }

    private void Stamp(DrawingContext d,double u)
    {
        // A short downward press seats the red seal. A narrow brush follows
        // the dry underprint from left to right and lifts off at the end.
        double press=Beat(Cycle(u+.17));
        d.PushTransform(new ScaleTransform(.955+.045*press,.955-.057*press,16,29));
        d.DrawRoundedRectangle(InkMark,null,new Rect(0,0,32,32),4.4,4.4);
        d.PushOpacity(.52);
        d.DrawRoundedRectangle(null,PenFor(Brushes.White,1.05),new Rect(2.65,2.65,26.7,26.7),2.2,2.2);d.Pop();
        PulseLine(d,Frost,2.06,.965,0,false,.96);
        double ink=5*RevealMotion.Smooth(.19,.80,u);
        d.PushOpacity(1-RevealMotion.Smooth(.85,1,u));
        for(int i=0;i<5&&i<ink;i++)
        {
            var start=Stylus[i];
            var tip=start+(Stylus[i+1]-start)*Min(1,ink-i);
            d.DrawLine(PenFor(Brushes.White,i==2?2.94:2.08),start,tip);
            if(i+1>ink)d.DrawEllipse(Brushes.White,null,tip,1.8,1.8);
        }
        d.Pop();d.Pop();
    }

    private void Scope(DrawingContext d,double u)
    {
        for(int i=0;i<7;i++)
        {
            double x=3+i*4.33;
            d.DrawLine(PenFor(Edge,1.35),new(x,27),new(x,i%3==0?24:25.7));
        }
        // The writing spot travels at an even horizontal sweep speed. The
        // phosphor trace behind it fades back to a fine orange hairline.
        Span<Point> points=stackalloc Point[]{new(2.6,16),new(9.1,16),new(12.7,5),new(18.7,23),new(22.2,16),new(29.4,16)};
        double lead=2.6+26.8*u;
        for(int i=0;i<5;i++)
        {
            var a=points[i];var b=points[i+1];
            d.DrawLine(PenFor(GhostTrace,1.95),a,b);
            double mix=(lead-a.X)/(b.X-a.X);
            if(mix>0)
            {
                var end=a+(b-a)*Min(mix,1);
                d.PushOpacity(Max(.12,1-(lead-(end.X+a.X)*.5)/26.8));
                d.DrawLine(PenFor(Vermilion,2.46),a,end);d.Pop();
                if(mix<=1)
                {
                    d.PushOpacity(Min(1,Min(u,1-u)*18));
                    d.DrawEllipse(Vermilion,null,end,2.68,2.68);
                    d.DrawEllipse(Brushes.White,null,end,1.18,1.18);d.Pop();
                }
            }
            if(mix<1)
            {
                var start=a+(b-a)*Max(mix,0);
                d.PushOpacity(Max(.12,((start.X+b.X)*.5-lead)/26.8));
                d.DrawLine(PenFor(Vermilion,2.46),start,b);d.Pop();
            }
        }
    }

    private void Watch(DrawingContext d,double p,bool moving)
    {
        d.DrawEllipse(null,PenFor(Blue,1.2),new(16,16),14,14);
        if(!moving){PulseLine(d,Blue,1.72,.85,0,false,.85);return;}
        for(int j=0;j<12;j++)
        {
            var (sin,cos)=SinCos(Tau*j/12);
            double r=j%3==0?10.65:12.35;
            d.DrawLine(PenFor(Blue,1.05),new(16+r*cos,16+r*sin),new(16+14*cos,16+14*sin));
        }
        // A twelve-step escapement with a small mechanical recoil.
        double ticks=12*p,phase=Cycle(ticks);
        double click=RevealMotion.Smooth(.02,.37,phase)+.095*Sin(PI*RevealMotion.Smooth(.37,.58,phase));
        double a=Tau*(Floor(ticks)+click)/12-PI/2;
        PulseLine(d,Blue,1.78,.74+.13*Beat(phase),phase,false,.74);
        var jewel=new Point(16+13.45*Cos(a),16+13.45*Sin(a));
        d.DrawEllipse(Blue,PenFor(Paper,.85),jewel,2.65,2.65);
        d.DrawEllipse(Brushes.White,null,new(jewel.X-.52,jewel.Y-.52),.92,.92);
    }
}
