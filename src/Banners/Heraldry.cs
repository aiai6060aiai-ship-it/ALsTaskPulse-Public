// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 29 · 苍金狮鹫 / 翠藤酒庄 / 赤银剑盟 / 紫绶书院
    private static class Heraldry
    {
        static readonly Atlas Art=new(29);
        static readonly Brush Sun=Ink("#FFF3D3"),Glint=Ink("#FFE7A0"),Light=Ink("#FFF0BE"),Umber=Ink("#49270F");
        internal static void Draw(DrawingContext d,int i,int j,double p)
        {
            if(j<2)
            {
                const double size=73.8;
                At(d,0,-1.12*Sin(Tau*p+i*.61),1.68*Sin(Tau*p+.37*i),size/74);
                var shadow=PathOf("M-23 -18 Q0 -25 23 -18 L20 9 Q15 22 0 32 Q-17 21 -20 9Z");
                At(d,.6,1.65);d.DrawGeometry(Ink("#80311404"),Line(Ink("#5635160D"),2.23),shadow);d.Pop();
                Art.Tile(d,i,0,0,0,74);
                if(j==HeaderSlot)Shine(d,i,p);
                d.Pop();return;
            }
            if(j==5)
            {
                d.DrawImage(Skin.SkinArt($"Banners/G29-Success-{i}"),new Rect(-17,-20.75,34,38));return;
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
            if(i==0)GoldCourt(d,row,p);
            if(i==1)Harvest(d,row,p);
            if(i==2)Guard(d,row,p);
            if(i==3)Scriptorium(d,row,p);
        }
        static void GoldCourt(DrawingContext d,int row,double p)
        {
            double u=p*Tau;
            switch(row)
            {
                case 0:
                    At(d,.41*Sin(u),1.65*Sin(u),-3.5+7.8*Sin(u+.65));
                    Art.Tile(d,0,1,0,0,35.6);
                    double glitter=Bump(p,.465,.20);
                    Star(d,-9+22*Ease((p-.265)/.4),9-22*Ease((p-.265)/.4),3.15*glitter,Light,11);
                    d.Pop();break;
                case 1:
                    var turn=Bump(p,.36,.183);
                    At(d,0,-1.15*turn,1.18-6.7*turn);
                    Art.Tile(d,0,2,0,0,41.6);
                    Star(d,-3.74,-9.44,2.37*Bump(p,.415,.10),Glint,-6);
                    d.Pop();break;
                default:
                    var rise=Bump(p,.72,.24);
                    At(d,0,.98-3.62*rise);
                    Art.Tile(d,0,3,0,0,37.55);
                    Star(d,-14.62,-7.67,2.85*Bump(p,.59,.091),Sun);
                    Star(d,-.55,6.26,4.13*Bump(p,.72,.13),White,-9);
                    Star(d,13.27,-6.51,2.53*Bump(p,.85,.091),Light);
                    d.Pop();break;
            }
        }
        static void Harvest(DrawingContext d,int row,double p)
        {
            double u=Tau*p,t=Frac(p+.14);
            if(row==0)
            {
                At(d,.32,-16.5,4.45*Sin(u));
                Art.Tile(d,1,1,0,16.2,37.11);
                Star(d,-3.73,15,3.47*Bump(t,.15,.10),Sun);
                Star(d,5,21,2.96*Bump(t,.24,.085),Sun,11);
                d.Pop();return;
            }
            if(row==1)
            {
                Art.Tile(d,1,2,.25,-2.62,34.2);
                double w=Frac(2*p+.32);
                double size=Ease(w/.31)*(1-Ease((w-.65)/.145)),fall=Ease((w-.34)/.47);
                if(size>.05)
                {
                    At(d,-12.45,10.76+fall*9.55,0,size);
                    Curve(d,"M0 -2.98 Q2.08 -.64 2.03 .87 C2 3.39 -2 3.61 -2 .7 Q-2 -.58 0 -2.98Z",Shade("#B51930","#5E0610"),Umber,.73);
                    Slash(d,Glint,.78,-.83,.37,-.83,1.09);
                    d.Pop();
                }
                Star(d,9.24,-15.48,2.78*Bump(t,.56,.104),Sun);
                return;
            }
            var lift=Bump(t,.78,.19);
            At(d,0,1-3*lift,-2.7*Sin(u)*lift);
            Art.Tile(d,1,3,0,0,39.4);
            double ripple=Frac(2*p+.64);
            d.PushOpacity(.87*Sin(PI*ripple));
            d.DrawEllipse(null,Line(Ink("#FFB69D"),.81),new Point(.16,-13.35),7.9*ripple,2.32*ripple);
            d.Pop();
            Star(d,-.12,-5.25,3.24*Bump(t,.81,.094),White);
            Star(d,-9,-14.2,2.73*Bump(t,.708,.094),Sun);d.Pop();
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
        static readonly Brush Page=Motion.Freeze(new LinearGradientBrush(new GradientStopCollection{
            new(((SolidColorBrush)Ink("#A16F45")).Color,0),new(((SolidColorBrush)Ink("#FFEBCD")).Color,.333),
            new(((SolidColorBrush)Ink("#FFF4D8")).Color,.667),new(((SolidColorBrush)Ink("#EDCC97")).Color,1)},0));
        static void Scriptorium(DrawingContext d,int row,double p)
        {
            if(row==0)
            {
                At(d,.35,2.92);
                double t=Frac(2*p+.23),v=Ease(Min(1,t/.68));
                double x=-15.33+10.3*v,y=13.5-1.39*Sin(v*PI*3)-1.82*v;
                double back=Ease((t-.68)/.32);
                double amount=1-Ease((t-.66)/.23);
                if(amount>.002)
                {
                    d.PushOpacity(amount);
                    var path=new StreamGeometry();
                    using(var pen=path.Open()){
                        pen.BeginFigure(new Point(-15.33,13.5),false,false);
                        for(int k=1;k<=24;k++){
                            double w=v*k/24;
                            pen.LineTo(new Point(-15.33+10.3*w,13.5-1.39*Sin(w*PI*3)-1.82*w),true,true);
                        }
                    }
                    d.DrawGeometry(null,Line(Glint,.99),path);
                    d.Pop();
                }
                At(d,x-back*10.3,y+back*1.82-3.49*Bump(t,.84,.155),-4.0-14.9*v+18.9*back);
                Art.Tile(d,3,1,0,0,30.68,0,.008,.992);d.Pop();
                Star(d,x,y,1.97*Bump(t,.61,.106),Light);d.Pop();return;
            }
            if(row==1)
            {
                Art.Tile(d,3,2,0,.55,38.46);
                double t=Frac(p+.05);
                if(t<.18||t>.87)return;
                double a=Ease((t-.18)/.69)*PI,lift=Sin(a),length=17.16*Cos(a);
                At(d,0,0);
                d.PushOpacity(Ease((t-.18)/.038)*(1-Ease((t-.827)/.043)));
                d.PushTransform(new ScaleTransform(length>=0?1:-1,1));
                double x=Abs(length);
                if(x>.23){
                    var leaf=new StreamGeometry();
                    using(var page=leaf.Open()){
                        page.BeginFigure(new Point(0,-12.27),true,false);
                        page.BezierTo(new Point(x*.28,-16-6.63*lift),new Point(x*.57,-13.59-6.7*lift),new Point(x,-12.99-7.15*lift),true,true);
                        page.LineTo(new Point(x,8.17-5.9*lift),true,true);
                        page.BezierTo(new Point(x*.61,9.53-6*lift),new Point(x*.37,6.38-3.61*lift),new Point(0,10.69),true,true);
                        page.LineTo(new Point(0,-12.27),true,true);
                    }
                    d.DrawGeometry(Page,Line(Umber,.68),leaf);
                    if(x>4)for(int k=0;k<6;k++)
                    {
                        double j=-9.21+2.68*k;
                        Slash(d,Ink("#966C49"),.65,.23*x,j-1.2*lift,.83*x,j-.27-5.75*lift);
                    }
                }
                d.Pop();d.Pop();d.Pop();return;
            }
            var open=Bump(p,.8,.16);
            Art.Tile(d,3,3,0,.28-1.18*open,38.46,-3.18*open);
            Star(d,-1.9,-1.96,3.23*Bump(p,.808,.089),Sun,-12);
        }
    }
}
