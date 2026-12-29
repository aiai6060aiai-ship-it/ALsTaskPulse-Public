// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 30 · 霜狼北境 / 天鹅王庭 / 翠蛇药坊 / 金日圣堂
    private static class Northern
    {
        static readonly Atlas Art=new(30);
        static readonly Brush Sun=Ink("#FFF3D3"),Glint=Ink("#FFE7A0"),Light=Ink("#FFF0BE"),Umber=Ink("#49270F");
        internal static void Draw(DrawingContext d,int i,int j,double p)
        {
            if(j<2)
            {
                const double size=73.8;
                At(d,0,-1.05*Sin(Tau*p+i*.51),-1.89*Sin(Tau*p+.68*i),size/74);
                var shadow=PathOf("M-23 -18 Q0 -25 23 -18 L20 9 Q15 22 0 32 Q-17 21 -20 9Z");
                At(d,.6,1.65);d.DrawGeometry(Ink("#80311404"),Line(Ink("#5635160D"),2.23),shadow);d.Pop();
                Art.Tile(d,i,0,0,0,74);
                if(j==HeaderSlot)Shine(d,i,p);
                d.Pop();return;
            }
            if(j==5)
            {
                d.DrawImage(Skin.SkinArt($"Banners/G30-Success-{i}"),new Rect(-17,-20.75,34,38));return;
            }
            ActionArt(d,i,j-2,p);
        }
        static void Shine(DrawingContext d,int i,double p)
        {
            // Reflections are tied to specific points of the carved frames.
            double gleam=Bump(p,.143,.093),edge=Bump(p,.25,.064),last=Bump(p,.74,.12);
            if(i<2)
            {
                Star(d,-13.3,-30.9,3.88*gleam,Sun,11);
                Star(d,1,-33.6,2.7*edge,Light,-4);
                if(i==0)Star(d,16.1,-14,3.52*last,Light,-11);
                else Star(d,-3.8,2.75,3.75*last,Sun,8);
            }
            else if(i==2)
            {
                Star(d,-12.6,-16.7,3.51*gleam,White,10);
                Star(d,5.7,2.0,3.33*edge,Sun,-7);
                Star(d,6,-30.4,3.56*last,Light,18);
            }
            else
            {
                Star(d,-22,-24,3.63*gleam,Light,7);
                Star(d,-12.5,7.3,2.98*edge,Sun,-14);
                Star(d,20.1,-18.35,3.75*last,White,-3);
            }
        }
        static void ActionArt(DrawingContext d,int i,int row,double p)
        {
            double t=Frac(p-row*.21),a=t*Tau;
            double lift=Bump(t,.45,.25),sway=Sin(a);
            switch(i,row)
            {
                case (0,0): // Snow-covered fir
                    Art.Tile(d,0,1,0,18,36,4.2*sway,.5,1);
                    for(int k=0;k<3;k++)
                    {
                        double q=Frac(1.0*t+k*.334);
                        Star(d,(k==0?-13:12)+2*Sin(Tau*q),-17+30*q,1.8*Sin(PI*q),White);
                    }
                    break;
                case (0,1): // Axe
                    Art.Tile(d,0,2,-.72,.24,35.1,13.67*Cos(a)-28*Bump(t,.66,.109));
                    Gleam(d,9,-7,Bump(t,.66,.13),3.83);break;
                case (0,2):
                    Art.Tile(d,0,3,0,.78-2.79*lift,36.19,-4*lift);
                    Gleam(d,6.3,-4.04,Bump(t,.49,.16),3.49);break;
                case (1,0):
                    Art.Tile(d,1,1,0,0,31+2.82*lift,8*sway);Gleam(d,0,0,lift,3);break;
                case (1,1):
                    Art.Tile(d,1,2,0,0,37,4.86*sway);
                    for(int k=0;k<3;k++)Gleam(d,k*3.6-4,-3+2*k,Bump(t,.35+.12*k,.14),3.14);break;
                case (1,2):
                    Art.Tile(d,1,3,0,1.27-3*lift,34.83,6.68*sway);
                    Gleam(d,0,-12.3,lift,4.37);break;
                case (2,0):
                    Art.Tile(d,2,1,0,0,34.25,6.24*sway);Gleam(d,5,-8,lift,3.85);break;
                case (2,1):
                    Art.Tile(d,2,2,0,1+1.26*Sin(2*a),32.25,4.8*Cos(2*a));break;
                case (2,2):
                    Art.Tile(d,2,3,0,1+1.4*sway,35.63,3.34*sway);
                    for(int k=0;k<3;k++)
                    {
                        double q=Frac(2*t+.31*k);
                        d.DrawEllipse(null,Line(White,.76*Sin(PI*q)),new(-2.83+3.1*k,10.21-10.42*q),1.38,1.38);
                    }
                    break;
                case (3,0):
                    Art.Tile(d,3,1,0,.65,36.3,2.73*sway);Star(d,-2,-10,2.25+1.43*Sin(3*a),Sun);break;
                case (3,1):
                    Art.Tile(d,3,2,0,0,34.95,360*t);Gleam(d,0,0,lift,3.92);break;
                case (3,2):
                    Art.Tile(d,3,3,0,-8.17,32.51,14.24*Sin(a*3)*(.43+.57*lift),.5,.25);
                    Gleam(d,-8.4,8.28,lift,3.4);break;
            }
        }
    }
}
