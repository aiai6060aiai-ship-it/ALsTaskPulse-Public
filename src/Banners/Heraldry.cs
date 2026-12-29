// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 29 · 赤银剑盟
    private static class Heraldry
    {
        static readonly Atlas Art=new(29);
        static readonly Brush Sun=Ink("#FFF3D3"),Light=Ink("#FFF0BE");
        internal static void Draw(DrawingContext d,int i,int j,double p)
        {
            if(j<2)
            {
                const double size=73.8;
                At(d,0,-1.12*Sin(Tau*p+i*.61),1.68*Sin(Tau*p+.37*i),size/74);
                var shadow=PathOf("M-23 -18 Q0 -25 23 -18 L20 9 Q15 22 0 32 Q-17 21 -20 9Z");
                At(d,.6,1.65);d.DrawGeometry(Ink("#80311404"),Line(Ink("#5635160D"),2.23),shadow);d.Pop();
                Art.Tile(d,i,0,0,0,74);
                if(j==HeaderSlot)Shine(d,p);
                d.Pop();return;
            }
            if(j==5)
            {
                d.DrawImage(Skin.SkinArt($"Banners/G29-Success-{i}"),new Rect(-17,-20.75,34,38));return;
            }
            Guard(d,j-2,p);
        }
        static void Shine(DrawingContext d,double p)
        {
            // Reflections are tied to specific points of the carved frames.
            double gleam=Bump(p,.143,.093),edge=Bump(p,.25,.064),last=Bump(p,.74,.12);
            Star(d,-12.6,-16.7,3.51*gleam,White,10);
            Star(d,5.7,2.0,3.33*edge,Sun,-7);
            Star(d,6,-30.4,3.56*last,Light,18);
        }
        static void Guard(DrawingContext d,int row,double p)
        {
            var v=Frac(p+.078);
            if(row==0)
            {
                var bow=Bump(v,.28,.185);
                At(d,-1.1,-.38+bow,6.5*bow-1.2);
                Art.Tile(d,2,1,0,0,41.36);
                Star(d,7,-4.2,3*Bump(v,.32,.15),Sun,12);
                d.Pop();return;
            }
            if(row==1)
            {
                double t=Frac(p*2+.18);
                double touch=Ease((t-.13)/.24)*(1-Ease((t-.47)/.39)),hit=Bump(t,.386,.12);
                double angle=-26+27*touch+2.18*hit;
                At(d,0,2.46);
                for(int i=-1;i<=1;i+=2)
                {
                    d.PushTransform(new ScaleTransform(i,1));
                    Art.Tile(d,2,2,-13.7,14.5,31.68,angle,.061,.942);
                    d.Pop();
                }
                Star(d,0,.29,5.09*hit,Sun,14);
                Star(d,-4.5,-4.8,2.03*hit,Light,-4);
                Star(d,4.6,-4.6,1.85*hit,Light,-10);d.Pop();return;
            }
            var bump=Bump(v,.78,.144);
            At(d,0,-.96*bump,0,1+.041*bump);
            Art.Tile(d,2,3,0,0,40.9);
            Star(d,1.08,-12.4,3.56*Bump(v,.83,.124),Sun);
            d.Pop();
        }
    }
}
