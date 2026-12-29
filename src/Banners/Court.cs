// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 27 · 赤蜡王冠 / 蓝蜡银驹 / 翡翠幼龙 / 紫翼圣骑
    private static class Court
    {
        static readonly Atlas Art=new(27);
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2)
            {
                // The emblem rides the same time line on the two native anchors.
                double u=Tau*p;
                double size=i switch{3=>53.5,2=>50,_=>49};
                At(d,0,i==3?.25:-.25,0,size/50);
                double bounce=Bump(p,.22,.13),angle=i switch{0=>-3.5*Sin(u),1=>-3*Sin(u),2=>-5*bounce+2*Sin(u),_=>-3.8*Sin(u)};
                At(d,0,.72*Sin(u),angle);
                Art.Tile(d,i,0,0,0,50);
                if(slot==HeaderSlot)switch(i)
                {
                    case 0:Star(d,-9,-7,4.1*Bump(p,.61,.095)+1.9*Bump(p,.74,.055));break;
                    case 1:Star(d,3,2,3.5*Bump(p,.44,.12));Star(d,-9.6,4.5,2.6*Bump(p,.56,.08));break;
                    case 2:Star(d,5,-15,3.8*Bump(p,.36,.10));Star(d,-6.2,15.5,3.2*Bump(p,.82,.13));break;
                    case 3:Star(d,3.9,5.3,3.4*Bump(p,.67,.12));Star(d,8.5,-7,3.5*Bump(p,.23,.12));break;
                }
                d.Pop();d.Pop();
            }
            else if(slot==5)
            {
                if(i==2){ At(d,0,-.25,0,.91);DrakeShield(d);d.Pop(); }
                else Art.Tile(d,i,3,0,-.35,i==3?32.6:34.4);
            }
            else switch(i)
            {
                case 0:Seal(d,slot-2,p);break;
                case 1:Post(d,slot-2,p);break;
                case 2:Drake(d,slot-2,p);break;
                case 3:Knight(d,slot-2,p);break;
            }
        }
        static void Rays(DrawingContext d,double x,double y,double angle,double n)
        {
            if(n<.02)return;
            At(d,x,y,angle);
            for(int j=-1;j<=1;j++){
                At(d,0,0,j*36);
                double r=1+1.4*n;
                Slash(d,Night,1.85*n,0,-r,0,-r-3.3*n);
                Slash(d,Light,1.17*n,0,-r,0,-r-3.3*n);
                d.Pop();
            }
            d.Pop();
        }
        static readonly Brush Brass=Shade("#FFF57A","#E98A09",78),Honey=Shade("#FFF3A7","#FFAA05",50),
            Lacquer=Shade("#FF6766","#D00021"),Wine=Ink("#890428");
        static void Curve(DrawingContext dc,string points,Brush? fill,Brush? rim=null,double width=1.5)
            =>dc.DrawGeometry(fill,rim==null?null:Line(rim,width),PathOf(points));
        static void Pool(DrawingContext dc,double x,double y,double w,double h)
        {
            At(dc,x,y);
            dc.PushTransform(new ScaleTransform(w/13,h/3.6));
            Curve(dc,"M-12 -1 Q-10.8 -3.2 -6 -3 Q-3 -4.9 2 -3.5 Q9 -4.4 11 -2 Q15 0 11 2 Q6 4.5 2 3 Q-1 4.9 -6 3 Q-15 4 -12 -1Z",Lacquer,Night,1.45);
            Curve(dc,"M-9 0 Q-7 -2 -3 -1.6",null,Light,1.25);
            dc.Pop();dc.Pop();
        }
        static void Ladle(DrawingContext d,double t)
        {
            double pour=Ease(Clamp((t-.08)/.23,0,1))*(1-Ease((t-.48)/.3));
            double fall=Clamp((t-.31)/.28,0,1),splash=Bump(t,.60,.1);
            Pool(d,7,14.2,7.5+1.25*splash,2.6+.6*splash);
            At(d,3.0,-6.6,5+13*pour);
            Slash(d,Night,5,-16,-8,-3,-1);Slash(d,Gold,2.4,-16,-8,-3,-1);
            Slash(d,Night,6.6,-16,-8,-10,-4.8);Slash(d,Wine,3.9,-16,-8,-10,-4.8);
            Slash(d,White,1.1,-16.4,-9,-12.3,-6.8);
            Curve(d,"M-10 0 C-10 11 6 11 8 2 L11 -.5 Q7 -2.6 7 -2.6 Q-6 -6 -10 0Z",Brass,Night,1.8);
            Curve(d,"M-10 0 C-10 -5 3 -7 8 -2 L10 -1 C7 4 -8 5 -10 0Z",Gold,Night,1.3);
            Curve(d,"M-8.5 -.2 C-5 -4.8 4 -3 6 -1.8 L9.5 -.65 Q7.4 1.7 6 4 Q5.4 4.8 4.1 2 Q-6 3.4 -8.5 -.2Z",Lacquer,Wine,.75);
            Slash(d,White,1.45,-5.7,-.5,-2.6,-1.25);
            d.Pop();
            double drop=Ease(t/.19)*(1-Ease((t-.56)/.08));
            if(drop>.05){
                At(d,7.6,-.6+2.1*pour+11.8*fall*fall,0,drop);
                Curve(d,"M0 -4 C-.4 -2.7 -2.65 -.5 -2.65 1 A2.65 2.65 0 0 0 2.65 1 Q2.7 -.3 0 -4Z",Red,Night,1.14);
                Slash(d,White,1.08,-1.1,.5,-1.35,1.3);d.Pop();
            }
            Star(d,-4,-8,2.4*Bump(t,.80,.13));
            if(splash>.03){Star(d,13,9,2.25*splash,Light);Star(d,.8,10,1.85*splash,Light);}
        }
        static void Seal(DrawingContext d,int row,double p)
        {
            double t=Frac(2*p+.29);
            if(row==0){Ladle(d,t);return;}
            if(row==1)
            {
                double q=Frac(t-.22),press=Ease((q-.19)/.20)*(1-Ease((q-.49)/.28));
                double impact=Bump(q,.412,.095),angles=11*Sin(Tau*(q+.06))*(1-press);
                Pool(d,0,14.3,11.5+1.6*press+impact,3.8-1.1*press);
                Art.Tile(d,0,1,0,7.8+6.4*press,26.8,angles,.5,1);
                Rays(d,-9,9,-43,impact);Rays(d,9,9,43,impact);
                Star(d,-5,6*press+2,2.55*Bump(q,.75,.12));
                return;
            }
            double rise=Bump(t,.84,.21);
            Art.Tile(d,0,2,0,.62-1.66*rise,31.8,3*Sin(Tau*t)-6*rise);
            Star(d,9,-10,3.35*Bump(t,.83,.16));Star(d,13,-4,1.95*Bump(t,.93,.12));
        }
        static void Post(DrawingContext d,int row,double p)
        {
            double t=Frac(3*p-row*.31+.09),u=Tau*t;
            At(d,-.45*Sin(u+.75),1.3+2.2*Sin(u),3.8*Sin(u+.75));
            double sweep=18+24*Cos(u-.38);
            for(int s=-1;s<=1;s+=2)
            {
                d.PushTransform(new ScaleTransform(s,1));
                Art.Tile(d,1,2,-5.2,-.75,12.85,sweep,.79,.82);
                d.Pop();
            }
            Art.Tile(d,1,1,0,3.4,25.8);
            Star(d,1.2,2.6,2.42*Bump(Frac(p-.13*row),.29,.09));
            d.Pop();
        }

        static readonly Brush ScaleGreen=Shade("#38F792","#00844C",65),Emerald=Shade("#42EBAB","#008966",100),
            Leaf=Ink("#004532");
        static void DrakeShield(DrawingContext d)
        {
            for(int side=-1;side<=1;side+=2)
            {
                d.PushTransform(new ScaleTransform(side,1));
                Curve(d,"M5 -7 Q16 -8 12 -17 C8 -12 2 -17 3 -7Z",Honey,Night,1.4);
                Curve(d,"M8 -5 Q12 -7 17 -6 L14 -2 Q17 -1 17 3 L11 2 11 7 6 2Z",ScaleGreen,Night,1.4);
                Curve(d,"M9 -2 Q12 -4 15 -5",null,Light,1.1);
                d.Pop();
            }
            Curve(d,"M0 -13 Q6 -10.3 11.8 -10 V-1 C12 8 5.6 12.8 0 15 C-5.6 12.8 -12 8 -11.8 -1 V-10 Q-6 -10.3 0 -13Z",Brass,Night,1.75);
            Curve(d,"M0 -10 Q5 -7.5 9 -7.5 V-1 C9 5 5.7 9.4 0 12 C-5.7 9.4 -9 5 -9 -1 V-7.5 Q-5 -7.5 0 -10Z",Emerald,Leaf,.9);
            Curve(d,"M-6.8 -1 L-1.7 4.4 6.5 -4",null,Leaf,4.1);
            Curve(d,"M-6.8 -1 L-1.7 4.4 6.5 -4",null,White,2.95);
        }
        static void Drake(DrawingContext d,int row,double p)
        {
            double q=Frac(p+.24),u=Tau*q;
            if(row==0)
            {
                double rock=Bump(q,.22,.23)+.55*Bump(q,.61,.15);
                Art.Tile(d,2,1,0,16,32,10.7*rock*Sin(3*u),.5,.98);
                Star(d,1,-3,2.6*Bump(q,.82,.09));Star(d,2,-7,1.6*Bump(q,.9,.07));
                return;
            }
            if(row==1)
            {
                double crack=Bump(q,.46,.12)+.67*Bump(q,.68,.1);
                At(d,crack*Sin(13*u)*.8,-crack*1.35,3.5*crack*Sin(9*u));
                Art.Tile(d,2,2,0,0,33.1);
                if(crack>.015)
                {
                    d.PushOpacity(crack*.83);
                    Curve(d,"M-11.25 2.3 L-6.1 -1.45 -1.9 2.7 3.4 -1.85 6.5 .85 9.75 -1.6 11.6 .5",null,Light,1.7);
                    d.Pop();
                    Star(d,11,-4,3*crack,Light);Star(d,-12,1.2,2*crack);
                }
                d.Pop();
                return;
            }
            double jump=Bump(q,.8,.17),dip=Bump(q,.62,.055)+Bump(q,.96,.04);
            At(d,0,.36-3.0*jump+1.2*dip,-4*Sin(u*2)*jump);
            Art.Tile(d,2,3,0,0,35.8);
            Star(d,-13.7,-9,2.25*jump,Gold);Star(d,13.3,-11.9,2.65*jump,Light);
            Star(d,10.8,-14.6,1.4*Bump(q,.86,.07));
            d.Pop();
        }
        static void Knight(DrawingContext d,int row,double p)
        {
            double q=Frac(p*2+.18);
            if(row==0)
            {
                double raise=Ease((q-.22)/.40)*(1-Ease((q-.73)/.19)), hit=Bump(q,.925,.065);
                // The moving blade disappears below the slit in the fixed rock.
                At(d,0,.42*hit);
                Art.Tile(d,3,2,0,10,28.8);
                d.PushClip(new RectangleGeometry(new Rect(-17,-23,34,29.2)));
                Art.Tile(d,3,1,.25,13.6-5.5*raise,28,2.3*Sin(q*Tau*2)*(1-raise),.5,1);
                d.Pop();
                Rays(d,-5,6,-60,hit);Rays(d,5,6,60,hit);
                Star(d,1,4,2.8*Bump(q,.6,.14));d.Pop();
            }
            else if(row==1)
            {
                double a=Frac(q-.15),stroke=Bump(a,.43,.25);
                At(d,-1+stroke,1-1.4*stroke,-137+11*Sin(Tau*a)+6*stroke);
                Art.Tile(d,3,1,0,0,34.5);
                double light=Ease((a-.24)/.33);
                Star(d,1,-1.8+14.5*light,3*stroke,Light);
                d.Pop();
                Star(d,11,-8,2.4*Bump(a,.66,.12));Star(d,8,-13,1.35*Bump(a,.73,.08));
            }
            else
            {
                double a=Frac(q-.36),strike=Ease((a-.14)/.165)*(1-Ease((a-.37)/.35));
                double clang=Bump(a,.32,.13);
                double theta=41+9*strike+2*clang;
                for(int dir=-1;dir<=1;dir+=2)
                    Art.Tile(d,3,1,dir*9.70,6.65,33.5,dir*(180-theta),.5,.23);
                Star(d,0,6.65-9.70*Cos(theta*PI/180)/Sin(theta*PI/180),5.1*clang,Light,15);
                Rays(d,0,-3.2,0,clang);
            }
        }
    }
}
