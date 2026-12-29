// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    private static readonly Geometry HoneyCell=Art("M16,2 L28,9 V23 L16,30 4,23 V9Z");
    private static readonly Brush HoneyGold=ColorOf("#FFBC08"),ReelPaper=ColorOf("#FFF6DF");
    private static readonly Brush FlameCore=ColorOf("#FFFBBA");

    private static void Glimmer(DrawingContext d,double x,double y,double size,Brush color)
    {
        if(size<=.025)return;
        d.PushTransform(new MatrixTransform(size,0,0,size,x,y));
        d.DrawGeometry(color,null,Glint);d.Pop();
    }

    // The mast is anchored. The cloth and its stripe follow the same moving seam.
    private static readonly Lazy<Drawing[]> flags=new(()=>Enumerable.Range(0,48).Select(i=>
    {
        double a=Math.Tau*i/48;
        double Rise(double x)=>x*(1.95*Math.Sin(a-x*4.4)+.64*Math.Sin(2*a-5.1*x));
        var art=new DrawingGroup();
        using(var d=art.Open())
        {
            void Fabric(double top,double height,Brush fabric,Pen? pen)
            {
                Point PointAt(int j,double y)
                {
                    double f=j/18d;
                    double notch=Math.Max(0,1-Math.Abs(y-14)/9);
                    return new(5+(24-5*notch)*f,y+Rise(f)-.85*Math.Sin(f*Math.Tau));
                }
                var path=new StreamGeometry();
                using(var c=path.Open())
                {
                    c.BeginFigure(PointAt(0,top),true,true);
                    for(int j=1;j<=18;j++)c.LineTo(PointAt(j,top),true,true);
                    c.LineTo(PointAt(18,14),true,false);
                    for(int j=18;j>=0;j--)c.LineTo(PointAt(j,top+height),true,true);
                }
                d.DrawGeometry(fabric,pen,path);
            }
            var ink=ColorOf("#381621");var outline=Stroke(ink,1.95);
            Fabric(5.8,16.4,ColorOf("#B51026"),outline);
            Fabric(11.3,5.4,ColorOf("#FFCE39"),null);
            d.DrawLine(Stroke(ink,4.3),new(4,4),new(4,29));
            d.DrawLine(Stroke(ColorOf("#DA982B"),1.5),new(4,4),new(4,29));
            d.DrawEllipse(ColorOf("#FFD44B"),outline,new(4,4),2.95,2.95);
            d.DrawEllipse(Brushes.White,null,new(3.4,3.2),.85,.85);
        }
        return Freeze<Drawing>(art);
    }).ToArray());

    private bool StoryAction(DrawingContext d,int frame,double t,double size)
    {
        double origin=(32-size)/2;
        var rect=new Rect(origin,origin,size,size);
        ImageSource Sprite(int index)=>sprites[index]??=SkinArt(Kind.ToString(),index);
        switch(Kind)
        {
            case SkinKind.Lion:
                var silk=flags.Value;
                d.DrawDrawing(silk[(int)(Cycle(t/2.05)*silk.Length)]);return true;
            case SkinKind.Ghost:
                // Clip just above the wax. The candle and its holder never sway with the fire.
                double split=frame switch{1=>9.5,2=>10.7,_=>12.7};
                var image=Sprite(frame);
                d.PushClip(new RectangleGeometry(new Rect(-3,split,38,36-split)));
                d.DrawImage(image,rect);d.Pop();
                double flame=Math.Sin(7*t)+.54*Math.Cos(15*t);
                d.PushTransform(new RotateTransform(6*flame,16,split));
                d.PushTransform(new ScaleTransform(1-.08*flame,1+.14*flame,16,split));
                d.PushClip(new RectangleGeometry(new Rect(-3,-3,38,split+3)));
                d.DrawImage(image,rect);d.Pop();d.Pop();d.Pop();return true;
            case SkinKind.Honey:
                double level=21-13*(.5-.5*Math.Cos(Math.Tau*t/4.3));
                d.DrawImage(Sprite(1),rect);
                d.PushClip(HoneyCell);
                d.DrawRectangle(Brushes.White,null,new Rect(2,1,28,30));
                d.PushTransform(new RotateTransform(4*Math.Sin(t*4),16,level));
                d.DrawRectangle(HoneyGold,null,new Rect(1,level,30,29));
                d.DrawLine(PenFor(Brushes.White,1.65),new(9,level+3),new(14,level+3));
                d.Pop();
                double rise=Cycle(t*.61);
                d.DrawEllipse(FlameCore,null,new(21+1.5*Math.Sin(t*5),27-(26-level)*rise),1.15,1.15);
                d.Pop();return true;
            case SkinKind.Polar:
                double cycle=Cycle(t/3.95);
                double page=2*Math.Clamp((.39-Math.Abs(cycle-.50))/.29,0,1);
                int index=1+(int)page;
                double mix=page-Math.Floor(page);
                double turn=4*mix*(1-mix);
                d.PushTransform(new TranslateTransform(0,-1.8*turn));
                d.PushTransform(new RotateTransform(3*turn,16,26));
                d.DrawImage(Sprite(index+(mix>=.5?1:0)),rect);
                d.Pop();d.Pop();
                return true;
            default:return false;
        }
    }
}
