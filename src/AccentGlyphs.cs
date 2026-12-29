// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    private static Geometry Art(string path)=>Freeze(Geometry.Parse(path));
    private static readonly Geometry Plane=Art("M4,14 L29,8 Q30.6,7.7 30,9.3 L23,26 Q22.6,27 21.5,26.3 L16.4,23 10.6,28.7 Q9.5,29.8 9.6,28 L10.5,19.5 3.5,15.8 Q2,14.7 4,14 Z"),
        Wing=Art("M3.1,15 L29,8.6 10,19 Z"),Crease=Art("M10.1,19 L29,8.7 14,21.2 10.1,28 Z"),
        Tail=Art("M10.2,28.6 L14,21 17,23 Z"),FoldLine=Art("M10,27.5 L14,21 29,8.7 10.4,19.3 3.5,15 M14,21 L22.6,26.2"),
        Chevron=Art("M0,10 Q-1.1,8.9 0,7.8 Q1.4,6.2 2.8,7.6 L10,14.8 Q11.2,16 10,17.2 L2.8,24.4 Q1.4,25.8 0,24.4 Q-1.1,23.1 0,22 L5.6,16 Z");
    private static readonly Brush Sail=ColorOf("#1556DD"),WingBlue=ColorOf("#4684EF"),
        BlackCherry=ColorOf("#401221"),Carmine=ColorOf("#D82843"),Reflection=ColorOf("#AA5469");
    private static readonly Geometry Glare=Art("M20,10.5 L25.1,4.2 A15,15 0 0 1 29.8,10.1 L22.2,13.4 Z");
    private static readonly Pen TrackLine=Stroke(ColorOf("#894259"),.32);

    private void Spark(DrawingContext d,double x,double y,double size)
    {
        d.PushTransform(new TranslateTransform(x,y));
        d.PushTransform(new ScaleTransform(size,size));
        d.DrawGeometry(Brushes.White,PenFor(Text,1.12),Glint);
        d.Pop();d.Pop();
    }
    private void DrawPlane(DrawingContext d,double p,bool moving)
    {
        double phase=p*Math.Tau*3;
        double lift=moving?Math.Sin(phase):0;
        double bank=moving?Math.Cos(phase):0;
        Spark(d,25.7,4.2,.86);
        for(int i=0;i<2;i++)
        {
            double u=moving?Cycle(p*8+i*.45):.46;
            d.PushOpacity(moving?Math.Sin(u*Math.PI):1);
            double x=4-3*u,y=20.4+i*4.1+1.2*u-1.8*lift;
            d.DrawLine(PenFor(i==0?Text:Brushes.White,1.45),new(x,y),new(x+4.8+1.9*lift,y-1.2));
            d.Pop();
        }
        // Pitch up ahead of the climb, roll the folded wing on the return.
        d.PushTransform(new TranslateTransform(1.4*lift-.45*bank,.45-2.12*lift));
        d.PushTransform(new RotateTransform(-8.5*bank+2*lift,16,17));
        if(moving)d.PushTransform(new ScaleTransform(.94+.05*lift,.90+.1*bank,16,17));
        d.DrawGeometry(Sail,null,Plane);
        d.DrawGeometry(Brushes.White,null,Wing);
        d.DrawGeometry(WingBlue,null,Crease);
        d.DrawGeometry(Text,null,Tail);
        d.DrawGeometry(null,PenFor(Text,1.22),FoldLine);
        d.DrawGeometry(null,PenFor(Text,1.78),Plane);
        if(moving)d.Pop();
        d.Pop();d.Pop();
    }
    private void DrawSpeed(DrawingContext d,int index,double t,bool moving)
    {
        double a=Math.Tau*(t*.88-index*.16),pulse=moving?Math.Sin(a):0;
        d.DrawLine(PenFor(Text,1.65),new(2+pulse,14),new(9,14));
        d.DrawLine(PenFor(Text,1.65),new(1,18),new(7-pulse,18));
        d.PushTransform(new TranslateTransform(12+1.1*pulse,0));
        d.DrawGeometry(moving&&pulse>0?Sail:WingBlue,InkPen,Chevron);
        d.PushTransform(new TranslateTransform(7.2,0));
        d.DrawGeometry(moving&&pulse<=0?Sail:WingBlue,InkPen,Chevron);
        d.Pop();d.Pop();
    }
    private static readonly Pen Pickup=Stroke(ColorOf("#FCDEE0"),1.64),Mount=Stroke(BlackCherry,3.5);
    private static void DrawRecord(DrawingContext d,double p,bool moving)
    {
        var center=new Point(16,16);
        d.DrawEllipse(BlackCherry,null,center,15.5,15.5);
        for(int i=8;i<15;i+=2)d.DrawEllipse(null,TrackLine,center,i,i);
        // Reflections turn slowly, the label moves with the faster platter.
        d.PushTransform(new RotateTransform(360*p,16,16));
        d.DrawGeometry(Reflection,null,Glare);
        d.PushTransform(new RotateTransform(180,16,16));
        d.DrawGeometry(Reflection,null,Glare);
        d.Pop();d.Pop();
        d.DrawEllipse(Carmine,null,center,6.4,6.4);
        d.DrawEllipse(Ivory,null,center,1.45,1.45);
        if(!moving)return;
        double a=Math.Tau*p*3;
        d.DrawEllipse(Ivory,null,new(16+4.1*Math.Cos(a),16+4.1*Math.Sin(a)),1.15,1.15);
        double u=Cycle(p*2);
        double seek=RevealMotion.Smooth(.04,.75,u)-RevealMotion.Smooth(.79,.985,u);
        d.PushTransform(new RotateTransform(21*seek,28,5.2));
        var pivot=new Point(28,5.2);var joint=new Point(28,15.8);var needle=new Point(25,19.5);
        d.DrawLine(Mount,pivot,joint);d.DrawLine(Mount,joint,needle);
        d.DrawLine(Pickup,pivot,joint);d.DrawLine(Pickup,joint,needle);
        d.DrawEllipse(Ivory,Mount,pivot,1.86,1.86);
        d.DrawEllipse(Carmine,Pickup,needle,1.48,1.48);d.Pop();
    }
    private void DrawLevels(DrawingContext d,int index,double t)
    {
        for(int i=0;i<4;i++)
        {
            double h=7+15*Math.Pow(Math.Sin(t*3.6+.47*i+index*1.24),2);
            d.DrawRoundedRectangle(Blue,null,new Rect(1+i*8,27-h,4.8,h),.75,.75);
        }
    }

    private static readonly Geometry Glass=Art("M7,5 H25 C25,12 20,13.4 18,16 C20,18.6 25,20 25,27 H7 C7,20 12,18.6 14,16 C12,13.4 7,12 7,5 Z"),
        PixelGlass=Art("M4,1 H28 V6 H26 V10 H24 V12 H22 V14 H19 V18 H22 V20 H24 V22 H26 V26 H28 V31 H4 V26 H6 V22 H8 V20 H10 V18 H13 V14 H10 V12 H8 V10 H6 V6 H4 Z"),
        Chamber=Art("M8,6 H24 V9 H22 V11 H20 V13 H17 V19 H20 V21 H22 V23 H24 V26 H8 V23 H10 V21 H12 V19 H15 V13 H12 V11 H10 V9 H8 Z"),
        PixelCheck=Art("M3,15 H6 V18 H9 V21 H12 V18 H15 V15 H18 V12 H21 V9 H24 V6 H28 V11 H25 V14 H22 V17 H19 V20 H16 V23 H13 V26 H9 V23 H6 V20 H3 Z");
    private static readonly Brush Lime=ColorOf("#59ED9F"),Grains=ColorOf("#FF831B");
    private void DrawGlass(DrawingContext d,double p,bool moving)
    {
        double phase=Cycle(2*p);
        double turn=RevealMotion.Smooth(.758,.967,phase);
        double tilt=moving?12+180*turn-5*Beat(Cycle(phase+.42)):12;
        Spark(d,3.4,12.1,.77);
        Spark(d,28.1,18.8,.84);
        d.PushTransform(new RotateTransform(tilt,16,16));
        d.DrawGeometry(Brushes.White,null,Glass);
        d.PushClip(Glass);
        if(moving)
        {
            // The full lower bulb at the end of a turn is the reflected
            // upper bulb of the next pass, down to its fill line.
            double f=Math.Clamp((phase-.04)/.69,0,1);
            double depth=9*Math.Sqrt(1-f);
            if(depth>0)d.DrawRectangle(Grains,null,new Rect(7,15-depth,18,depth));
            if(f>0)
            {
                double pile=9*f;
                double crest=2.7*Math.Sin(Math.PI*f);
                d.DrawRectangle(Grains,null,new Rect(7,26-pile,18,pile));
                for(int j=1;j<=3&&crest>.04;j++)
                    d.DrawRectangle(Grains,null,new Rect(7+2.5*j,26-pile-crest*j/3,18-5*j,crest));
                if(f<.994)
                    for(int j=0;j<2;j++)d.DrawRectangle(Grains,null,new Rect(15,14+10*Cycle(f*5+j*.5),2,1.72));
            }
        }
        else DrawSand(d,.42,0,false);
        d.Pop();
        d.DrawGeometry(null,InkPen,Glass);
        for(int i=0;i<2;i++)
        {
            double y=2+i*23;
            d.DrawRoundedRectangle(Cobalt,InkPen,new Rect(5,y,22,5),1.2,1.2);
            if(moving&&i==1)d.DrawLine(PenFor(Ice,.8),new(20,y+3.3),new(25,y+3.3));
            else d.DrawLine(PenFor(Ice,.8),new(7,y+1.7),new(12,y+1.7));
        }
        d.Pop();
    }
    private void DrawTimer(DrawingContext d,int index,double time,bool moving)
    {
        double phase=Cycle(time/3.2+.31*index);
        d.PushTransform(new RotateTransform(180*RevealMotion.Smooth(.86,1,phase),16,16));
        d.DrawGeometry(Text,null,PixelGlass);
        d.DrawGeometry(Brushes.White,null,Chamber);
        d.PushClip(Chamber);
        DrawSand(d,moving?Math.Min(1,phase/.86):.08+.42*(index%3),time,moving);
        d.Pop();
        for(int i=0;i<2;i++)
            d.DrawRectangle(RobotBlue,null,new Rect(6,3+i*24,20,2));
        d.Pop();
    }
    private static void DrawSand(DrawingContext d,double fallen,double time,bool moving)
    {
        // Similar triangles: the remaining area is proportional to depth squared.
        double depth=9*Math.Sqrt(1-fallen);
        if(depth>0)d.DrawRectangle(Grains,null,new Rect(8,15-depth,16,depth));
        for(int i=0;i<4;i++)
        {
            double h=Math.Clamp(14*fallen-1.35*(3-i),0,5+1.25*i);
            if(h>0)d.DrawRectangle(Grains,null,new Rect(8+i*2,26-h,16-4*i,h));
        }
        if(fallen is >0 and <.99)
        {
            for(int i=0;i<2;i++)
                d.DrawRectangle(Grains,null,new Rect(15,14+10*Cycle(time*1.9+i*.5),2,moving?1.7:2));
        }
    }
    private void DrawResult(DrawingContext d,bool reversed)
    {
        if(Kind==SkinKind.Sand)
        {
            d.DrawGeometry(Lime,PenFor(Text,1.7),PixelCheck);
            return;
        }
        if(Kind==SkinKind.Mango)
        {
            d.DrawEllipse(Brushes.White,PenFor(Text,2),new(17.5,16),12,12);
            d.DrawLine(PenFor(Text,2),new(2,11),new(7,11));
            d.DrawLine(PenFor(Blue,2.5),new(1.5,16),new(8,16));
            d.DrawLine(PenFor(Text,2),new(3,21),new(7,21));
            d.PushTransform(new TranslateTransform(1.5,0));
            d.DrawGeometry(null,PenFor(Blue,3),TickMark);d.Pop();return;
        }
        var label=reversed?Ivory:Paper;
        d.DrawEllipse(Wine,PenFor(label,1.6),new(16,16),14.5,14.5);
        d.DrawEllipse(null,Grooves,new(16,16),12.1,12.1);
        d.DrawEllipse(label,null,new(16,16),10,10);
        d.DrawGeometry(null,PenFor(Wine,2.55),TickMark);
    }
}
