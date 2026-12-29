// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static ALsTaskPulse.Skin;

internal static partial class Program
{
    // Regenerate with Pulse.Tests --bake-plume. Supersample the original
    // vector rig off the UI thread's playback path, without the helmet.
    private static class PlumeArt
    {
        private static Pen Stroke(Brush brush,double thickness)=>new(brush,thickness)
        {
            StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round
        };
        private static Brush Fade(string a,string b,double degrees)=>new LinearGradientBrush(
            ColorOf(a).Color,ColorOf(b).Color,degrees);
        private static double Osc(double p)=>Math.Sin(Math.Tau*p);

        private static readonly Brush Quill=ColorOf("#071329"),Under=Fade("#E82030","#8A0813",70),
            Scarlet=Fade("#FF6660","#CE0F1E",82),Barb=ColorOf("#970E1D"),Satin=ColorOf("#FF8F82");
        private static readonly Pen EdgeOfPlume=Stroke(Quill,9),Fork=Stroke(Barb,4.2),Luster=Stroke(Satin,3.8);

        private static void DrawPlume(DrawingContext d,double wind)
        {
            // The mount stays fixed. Bend from crown to tip, with a small
            // horizontal arc so the tip keeps moving as it changes direction.
            double a=4.6*Osc(wind);
            double b=12.4*Osc(wind-.123);
            double c=21.5*Osc(wind-.236)+1.05*Osc(2*wind-.36);
            double tx=11+3.2*Osc(wind-.486),ty=94+c;
            var plume=new StreamGeometry();
            using(var g=plume.Open())
            {
                g.BeginFigure(new(151,68),true,true);
                g.BezierTo(new(158,24+a),new(103,5+a),new(75,31+a),true,true);
                g.BezierTo(new(45,38+a),new(42,65+b),new(39,82+b),true,true);
                g.BezierTo(new(35,103+b),new(22,109+c),new(tx,ty),true,true);
                g.BezierTo(new(tx-11,144+c),new(55,156+b),new(78,119+.55*b),true,true);
                g.BezierTo(new(94,93+.5*a),new(91,78),new(147,79),true,true);
            }
            d.DrawGeometry(Under,EdgeOfPlume,plume);
            var upper=new StreamGeometry();
            using(var g=upper.Open())
            {
                g.BeginFigure(new(139,65),true,true);
                g.BezierTo(new(138,25+a),new(94,19+a),new(75,36+a),true,true);
                g.BezierTo(new(45,43+a),new(46,74+b),new(40,87+b),true,true);
                g.BezierTo(new(31,109+b),new(25,108+c),new(tx+3,ty+8),true,true);
                g.BezierTo(new(16,129+c),new(49,126+b),new(59,100+b),true,true);
                g.BezierTo(new(74,68+b),new(90,67+a),new(118,70),true,true);
                g.QuadraticBezierTo(new(115,48+a),new(91,42+a),true,true);
                g.QuadraticBezierTo(new(123,44+a),new(129,66),true,true);
            }
            d.PushClip(plume);d.DrawGeometry(Scarlet,null,upper);
            var shaft=new StreamGeometry();
            using(var g=shaft.Open())
            {
                g.BeginFigure(new(46,75+b),false,false);
                g.QuadraticBezierTo(new(57,53+b),new(80,47+a),true,false);
                g.BeginFigure(new(51,114+b),false,false);
                g.BezierTo(new(70,97+b),new(64,69+a),new(104,68+a),true,true);
                g.BeginFigure(new(92,43+a),false,false);
                g.QuadraticBezierTo(new(114,46+a),new(123,65),true,false);
            }
            d.DrawGeometry(null,Fork,shaft);
            var sheen=new StreamGeometry();
            using(var g=sheen.Open())
            {
                g.BeginFigure(new(87,31+a),false,false);
                g.QuadraticBezierTo(new(111,21+a),new(130,38+a),true,false);
                g.BeginFigure(new(16,106+c),false,false);
                g.QuadraticBezierTo(new(29,116+c),new(40,99+b),true,false);
            }
            d.DrawGeometry(null,Luster,sheen);d.Pop();
        }

        internal static void Bake()
        {
            const int columns=14,rows=8;
            const int w=80,h=88,scale=4;
            var board=new DrawingVisual();
            using(var d=board.RenderOpen())
            {
                d.PushTransform(new ScaleTransform(scale/2d,scale/2d));
                for(int i=0;i<columns*rows;i++)
                {
                    d.PushTransform(new TranslateTransform(i%columns*w*2,i/columns*h*2));
                    DrawPlume(d,(double)i/(columns*rows));
                    d.Pop();
                }
                d.Pop();
            }
            int width=w*columns,height=h*rows;
            var source=PaintEmblem(board,width*scale,height*scale);
            // Average premultiplied pixels so the red edge stays clean on
            // both white and dark surfaces, including between frames.
            var src=new byte[width*scale*4*scale];
            var dst=new byte[width*height*4];
            for(int y=0;y<height;y++)
            {
                source.CopyPixels(new Int32Rect(0,y*scale,width*scale,scale),src,width*scale*4,0);
                for(int j=0;j<width*4;j++)
                {
                    int sum=0;
                    for(int dy=0;dy<scale;dy++)for(int dx=0;dx<scale;dx++)
                        sum+=src[(dy*width*scale+j/4*scale+dx)*4+j%4];
                    dst[y*width*4+j]=(byte)((sum+scale*scale/2)/(scale*scale));
                }
            }
            var sheet=BitmapSource.Create(width,height,96,96,PixelFormats.Pbgra32,null,dst,width*4);
            EmblemPng(sheet,"KnightPlume");
        }
    }
}
