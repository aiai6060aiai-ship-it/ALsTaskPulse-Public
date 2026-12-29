// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 31 · 银翼飞马 / 炉火矮人 / 绿林兔侠 / 星月法师
    private static class Legends
    {
        static readonly Atlas Art=new(31);
        static void Tick(DrawingContext d,double x,double y,double size=1)
        {
            At(d,x,y,0,size);
            const string mark="M-6.9 -.85 L-1.9 4.21 6.59 -4.75";
            Curve(d,mark,null,Night,5.02);
            Curve(d,mark,null,White,3.31);
            d.Pop();
        }
        static void Diamond(DrawingContext d,double x,double y,double z,Brush color)
        {
            At(d,x,y,0,z);
            Curve(d,"M0 -4.6 L3.9 0 0 4.6 -3.9 0Z",color,Night,1.02);
            Curve(d,"M0 -3.33 L0 -.55 -2.66 0Z",White);d.Pop();
        }
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2){Emblem(d,i,slot==HeaderSlot,p);return;}
            if(slot==5){Complete(d,i);return;}
            switch(i)
            {
                case 0: Pegasus(d,slot-2,p);break;
                case 1: Smith(d,slot-2,p);break;
                case 2: Ranger(d,slot-2,p);break;
                case 3: Wizard(d,slot-2,p);break;
            }
        }
        static void Complete(DrawingContext d,int i)
        {
            switch(i)
            {
                case 0:
                    for(int k=-1;k<=1;k+=2){
                        d.PushTransform(new ScaleTransform(k,1));
                        Art.Tile(d,0,2,-8.95,-3.45,14.13,-8);
                        d.Pop();
                    }
                    Shield(d,Sky,Honey,.94);
                    break;
                case 1:
                    for(int k=-1;k<=1;k+=2){
                        d.PushTransform(new ScaleTransform(k,1));
                        Curve(d,"M6 -4 Q11 -7 15.41 -10 L14.45 -5.4 15.85 -5.8 14.72 -2.41 Q13 2 6 5Z",Honey,Night,1.3);
                        d.Pop();
                    }
                    Curve(d,"M-11.53 -8 L-8.25 -12 H8.25 L11.53 -8 V1 C11 8 5 12 0 15 C-5 12 -11 8 -11.53 1Z",Steel,Night,1.78);
                    Curve(d,"M-9 -6.75 L-7 -9 H7 L9 -6.75 V1 Q9 6 .1 11.7 Q-9 6 -9 1Z",Scarlet,Night,1.19);
                    Diamond(d,0,-11.45,.88,Honey);
                    Tick(d,0,1.6,.94); break;
                case 2:
                    for(int k=-1;k<=1;k+=2){
                        d.PushTransform(new ScaleTransform(k,1));
                        Curve(d,"M4 -5 C4 -12 8 -13 10.74 -15 Q13 -10 8 -7 Q12 -12 15.43 -11.2 Q15 -4 9 -3Z",Emerald,Night,1.53);
                        d.Pop();
                    }
                    d.DrawEllipse(Honey,Line(Night,1.64),new Point(0,1.6),12.87,12.87);
                    d.DrawEllipse(Emerald,Line(Night,1.08),new Point(0,1.6),10.48,10.48);
                    Curve(d,"M-7 -3 Q-5 -6 -1 -6.42",null,Light,1.28);
                    Tick(d,0,1.95,1.06); break;
                case 3:
                    Curve(d,"M0 -16 L4.88 -7.3 15.68 -4.9 8.55 3.7 9.4 13.95 0 9.76 -9.54 13.95 -8.61 3.7 -15.72 -4.9 -4.9 -7.3Z",Honey,Night,1.55);
                    d.DrawEllipse(Violet,Line(Night,1.28),new Point(),9.92,9.92);
                    Tick(d,0,.54,.99);break;
            }
        }
        static void Shield(DrawingContext d,Brush color,Brush rim,double size)
        {
            At(d,0,0,0,size);
            Curve(d,"M0 -13 Q6 -10 11.79 -10 V-1 Q12 9 0 15 Q-12 9 -11.79 -1 V-10 Q-6 -10 0 -13Z",rim,Night,1.7);
            Curve(d,"M0 -10 Q5 -7.61 9.17 -7.61 V-1 Q9 5.8 0 11.77 Q-9 5.8 -9.17 -1 V-7.61 Q-5 -7.61 0 -10Z",color,Night,1.09);
            Tick(d,0,.45,.946);d.Pop();
        }

        static void Emblem(DrawingContext d,int i,bool highlights,double p)
        {
            double u=Tau*p, size=i switch{0=>50.1,1=>50.79,2=>51.6,_=>51.14};
            double angle=i switch{
                0=>-2.86*Sin(u)+1.62*Sin(2*u),
                1=>3.74*Bump(Frac(2*p),.123,.17)-1.4,
                2=>3.45*Sin(u)-2.18*Bump(p,.213,.137),
                _=>2.95*Sin(u)};
            double shift=i switch{
                0=>.76*Cos(2*u),1=>1.29*Bump(Frac(2*p),.14,.14)-.65,2=>-.95*Bump(p,.32,.146),_=>.68*Sin(u)};
            At(d,0,-.31,0,size/50);
            At(d,0,shift,angle);
            Art.Tile(d,i,0,0,0,50);
            if(highlights)switch(i){
                case 0:
                    Star(d,11.16,-11.64,3.88*Bump(p,.265,.096),White,9);
                    Star(d,5.48,19.7,3.65*Bump(p,.674,.108),White,-5);break;
                case 1:
                    Star(d,4.06,-14.27,3.51*Bump(p,.554,.11),Sunray,9);
                    Star(d,-5.3,-17.4,2.84*Bump(p,.679,.098),White);break;
                case 2:
                    Star(d,6.51,19.74,3.63*Bump(p,.396,.124),Sunray,-12);break;
                case 3:
                    Star(d,-3.88,-16.4,3.64*Bump(p,.457,.125),Sunray,17);
                    Star(d,5.46,-10.7,3.28*Bump(p,.593,.093),White,12);break;
            }
            d.Pop();d.Pop();
        }

        static void Pegasus(DrawingContext d,int row,double p)
        {
            double t=Frac(p*2+.06),u=t*Tau;
            if(row==0)
            {
                double lift=Bump(t,.39,.235);
                At(d,0,.7-2.14*lift,5.4*Sin(u));
                Art.Tile(d,0,1,0,0,31.92);
                Star(d,-10.5,-12.5,2.72*Bump(t,.254,.136),Sunray);
                Star(d,.0,9.64,3.74*Bump(t,.47,.146),White,-12);
                d.Pop();
                return;
            }
            if(row==1)
            {
                double a=3*p*Tau;
                At(d,0,.45+1.81*Sin(a));
                d.PushTransform(new ScaleTransform(1.032,1.243));
                for(int k=-1;k<=1;k+=2)
                {
                    d.PushTransform(new ScaleTransform(k,1));
                    Art.Tile(d,0,2,-4.65,3.2,11.42,4+21*Cos(a),.873,.857);
                    d.Pop();
                }
                Curve(d,"M-6.1 5.1 L-8.1 -4.43 -3 -1.91 0 -8.18 3 -1.91 8.1 -4.43 6.1 5.1Z",Honey,Night,1.54);
                d.DrawRoundedRectangle(Amber,Line(Night,1.29),new Rect(-6.9,4.4,13.8,3.2),1.61,1.61);
                Slash(d,Light,1.15,-5,5.53,2.6,5.53);
                Diamond(d,0,1.26,.71,Sky);
                Star(d,0,-8.1,2.87*Bump(t,.647,.137),Light);
                d.Pop();d.Pop();return;
            }
            var v=Frac(4*p+.708)*Tau;
            var sweep=6.55+24*Cos(v);
            At(d,.25*Cos(v),.8+1.76*Sin(v-.42),2.86*Sin(v+.8));
            Art.Tile(d,0,3,0,0,31.92);
            Art.Tile(d,0,2,1.04,4.31,16.66,sweep,.873,.854);
            d.Pop();
            Star(d,-11.8,12.82,2.09*Bump(t,.27,.17),Light);
            Star(d,-8.04,15.93,1.56*Bump(t,.365,.14),White);
        }
        static readonly Brush Sunray=Ink("#FFFAD9");

        static void Ranger(DrawingContext d,int row,double p)
        {
            double t=Frac(2*p+.56);
            if(row==0)
            {
                double hop=Bump(t,.13,.149);
                At(d,-.1,.48-2.05*hop,-4.84*hop+2.09*Sin(Tau*t));
                Art.Tile(d,2,1,0,0,34.3);
                Star(d,-4.5,6.82,3.53*Bump(t,.19,.124),White,13);
                Star(d,1.61,-2.5,2.81*Bump(t,.27,.125),Light);
                d.Pop();
                return;
            }
            if(row==1)
            {
                double pull=Ease((t-.146)/.181)*(1-Ease((t-.33)/.079));
                double snap=Bump(t,.422,.081);
                At(d,-.35-1.1*pull+.82*snap,1.18*pull-1.07*snap,-7.41*pull+4.82*snap);
                Art.Tile(d,2,2,0,0,34.22);
                Star(d,11.79,-8.73,3.14*Bump(t,.315,.108),White,13);
                d.Pop();
                return;
            }
            double fly=Ease((t-.388)/.105);
            double hit=Bump(t,.523,.055);
            double fade=1-Ease((t-.868)/.114);
            double swing=hit-.56*Bump(t,.604,.066);
            At(d,.86*swing,-2.08-.67*swing,-2.55*swing,1-.05*hit);
            Art.Tile(d,2,3,0,0,29.08);
            if(fly*fade>.012)
            {
                d.PushOpacity(fade*Min(1,fly*2.37));
                At(d,-9*(1-fly),6.45*(1-fly),37.8+3.44*swing,.364+.636*fly);
                Slash(d,Night,3.75,0,0,0,19.6);
                Slash(d,Honey,1.84,0,0,0,19.6);
                Curve(d,"M0 11.5 L-3.5 14.85 -3.5 20.6 0 18.97 3.5 20.6 3.5 14.85Z",Scarlet,Night,1.23);
                Slash(d,Night,.82,0,12.25,0,19.1);
                d.Pop();d.Pop();
            }
            d.Pop();
            double flash=Bump(t,.537,.104);
            Star(d,0,-2.34,4.18*flash,Light,9);
            Star(d,10.8,-11.56,3.69*flash,White,16);
            Star(d,-10.91,-12.4,2.37*Bump(t,.59,.087),Sunray,-7);
        }

        static readonly Brush Coal=Ink("#4D1B2C"),Ash=Shade("#C5D0EC","#616583"),
            Flame=Shade("#FF5417","#FFCB11"),Glow=Shade("#FFCA2E","#FFFAB0");
        static void Forge(DrawingContext d,double p)
        {
            double t=Tau*p;
            Curve(d,"M-13 12 V-1 C-13 -17 13 -17 13 -1 V12Z",Ash,Night,1.8);
            Curve(d,"M-12.1 -3 C-9 -14 8 -14 12 -3",null,White,1.26);
            Curve(d,"M-9.09 12.23 V-.5 C-9.09 -11 9.09 -11 9.09 -.5 V12.23Z",Coal,Night,1.43);
            for(int k=-1;k<=1;k+=2)
            {
                d.PushTransform(new ScaleTransform(k,1));
                Slash(d,Night,1.12,9,1.24,12.6,1.24);Slash(d,Night,1.03,8.4,-4.2,11.6,-5.87);
                Slash(d,Night,1.14,9.06,7.64,12.66,7.64);
                d.Pop();
            }
            Curve(d,"M-3.8 -14.61 H3.8 L2.5 -7.66 H-2.5Z",Honey,Night,1.46);
            Slash(d,White,1.11,-2.18,-13.18,.8,-13.18);
            At(d,0,10.5);
            d.PushTransform(new ScaleTransform(1+.04*Cos(4*t),.91+.127*Sin(4*t)+.043*Cos(9*t)));
            Curve(d,"M-6.96 -7.8 Q-4.8 -6.06 -4.49 -5.16 C-3.55 -10 .08 -10.4 -1.45 -15.9 Q4.64 -13 3 -6.3 Q5.64 -7.71 5.92 -11 C12.6 3.27 -10.34 5.71 -6.96 -7.8Z",Flame,Ink("#AF1D19"),.65);
            At(d,0,0,5.8*Cos(t*3));
            Curve(d,"M0 -10 C1.7 -5.45 6 -1.7 0 1 C-4.46 1 -4.9 -3.5 0 -10Z",Glow);
            Curve(d,"M0 -5 Q-3 -.5 0 1 Q2 -.5 0 -5Z",White);
            d.Pop();d.Pop();d.Pop();
            d.DrawRoundedRectangle(Ash,Line(Night,1.7),new Rect(-14.6,10.54,29.2,5.4),1.81,1.81);
            Slash(d,White,1.04,-11.9,11.94,8.61,11.94);
            for(int i=0;i<3;i++)
            {
                double v=Frac(3*p+i*.341);
                double r=Sin(v*PI);var x=-5.47+i*5.75+1.31*Sin(v*Tau);
                d.DrawEllipse(Gold,null,new Point(x,4.1-9.4*v),.72*r,1.23*r);
            }
        }
        static void Smith(DrawingContext d,int row,double p)
        {
            double t=Frac(2*p+.236);
            if(row==0){Forge(d,p);return;}
            if(row==1)
            {
                double down=Ease((t-.186)/.184)*(1-Ease((t-.421)/.352));
                double impact=Bump(t,.39,.115);
                At(d,0,.64*impact);
                Art.Tile(d,1,2,0,9.6,28.24);
                // Pivot the hammer at the centre of its head. One flat face meets the anvil.
                Art.Tile(d,1,1,3.75,-6.05-6.15*(1-down),19.83,90-21.6*(1-down),.5,.245);
                d.Pop();
                if(impact>.023)
                {
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int j=-1;j<=1;j++){
                            double a=PI/180*(44+31*j);
                            double x=3.65+s*(5.7+.98*impact),y=-.42;
                            double dx=Cos(a)*s,dy=-Sin(a);
                            double k=4.36*impact;
                            Slash(d,Gold,1.96*impact,x,y,x+dx*k,y+dy*k);
                            Slash(d,Sunray,1.06*impact,x,y,x+dx*k,y+dy*k);
                        }
                    }
                    Star(d,3.7,.086,3.9*impact,Sunray);
                }
                return;
            }
            var rise=Bump(t,.76,.19);
            At(d,0,1-2.1*rise,5.7+5.71*Sin(Tau*t));
            Art.Tile(d,1,3,0,0,39.38);
            double glint=Ease((t-.49)/.39);
            Star(d,-2.54,-1.2-15.56*glint,3.44*Bump(t,.682,.201),White,17);
            Star(d,.09,4.63,2.49*Bump(t,.89,.102),Sunray);
            d.Pop();
        }

        static void Charm(DrawingContext d,double x,double y,double r,double a)
        {
            if(r<.2)return;
            At(d,x,y,a,r/6.33);
            Curve(d,"M0 -6.33 L1.95 -1.96 6.27 0 1.94 1.94 0 6.33 -1.97 1.96 -6.26 0 -1.93 -1.94Z",Honey,Night,1.14);
            Curve(d,"M0 -5 L0 .02 -4.73 .04 -1.6 -1.38Z",White);
            d.Pop();
        }
        static void Wizard(DrawingContext d,int row,double p)
        {
            double q=Frac(p+.175),u=Tau*p;
            if(row==0)
            {
                var wave=Ease((q-.045)/.179)*(1-Ease((q-.257)/.257));
                At(d,-.17,.7-wave,5.64-14.18*wave);
                Art.Tile(d,3,1,0,0,31.65);
                double power=Bump(q,.246,.136);
                Star(d,7.54,-8.25,5.04*power,White,9);
                d.Pop();
                var t=Ease((q-.193)/.215);
                Star(d,-7.61-4.4*t,-8.26-6.31*t,2.89*Bump(q,.297,.132),Sunray);
                Star(d,11.24,1.84+4.88*t,2.25*Bump(q,.37,.124),Gold);
                return;
            }
            if(row==1)
            {
                double s=Ease((q-.243)/.34);
                double glow=Ease((q-.211)/.179)*(1-Ease((q-.54)/.14));
                Art.Tile(d,3,2,0,3.28+1.14*Sin(2*u),31.67,2.92*Sin(2*u+.6));
                double y=-1.09-15.39*s;
                if(glow>.017){
                    d.PushOpacity(glow*.85);
                    var g=new RadialGradientBrush(Hex("#FEFFDD"),Hex("#00F6CA39"));
                    d.DrawEllipse(g,null,new Point(0,y+1),8.77,7.21);
                    d.Pop();
                }
                Charm(d,-4.74+5.6*s,y,5.16*glow,33*(s-1));
                Star(d,9.7,-10.86-4*s,2.43*Bump(q,.433,.119),White,12);
                Star(d,-10.57,-8-2.9*s,2.05*Bump(q,.51,.135),Light);
                return;
            }
            Art.Tile(d,3,3,0,.21,37.77);
            double pulse=Bump(q,.738,.193);
            var a=u*2-.67;
            var xx=8.01*Cos(a);
            var yy=4.27*Sin(a)-4.63;
            Star(d,xx,yy,1.76+.44*Cos(a),Sunray,12);
            Star(d,-xx,2.1*Sin(a+.67)-6.27,1.25,White,-7);
            Charm(d,.2,-4.21+1.1*Sin(2*u),4.01+2.9*pulse,18*Sin(u));
            Star(d,-7.13,-12.7,3.15*Bump(q,.773,.106),White);
            Star(d,-.3,11.12,2.41*Bump(q,.88,.088),White,13);
        }
    }
}
