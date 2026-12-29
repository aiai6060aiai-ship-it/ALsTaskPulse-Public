// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 34 · 红鼻团长 / 月泪小丑 / 花牌弄臣 / 星帽魔术
    private static class Theatre
    {
        static readonly Atlas Art=new(34);
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2){Emblem(d,i,slot==HeaderSlot,p);return;}
            if(slot==5){Medal(d,i);return;}
            switch(i)
            {
                case 0: Circus(d,slot-2,p);break;
                case 1: Pierrot(d,slot-2,p);break;
                case 2: Harlequin(d,slot-2,p);break;
                case 3: Magic(d,slot-2,p);break;
            }
        }
        static void Medal(DrawingContext d,int i)=>Art.Tile(d,i,3,0,-.66,Art.WidthAt(i,3,32.8,35.1));


        static void BigTop(DrawingContext d,double p)
        {
            var a=2*p*Tau;
            double t=Frac(2*p+.124);
            At(d,.05,.71+.54*Sin(a),1.96*Cos(a));
            Art.Tile(d,0,1,0,0,31.21);
            // The warm light stays in the small trapezoid between the curtains.
            var light=new RadialGradientBrush(Hex("#FFFFE478"),Hex("#00FF9B34"));
            d.PushClip(PathOf("M0 1 Q.83 4.8 3.88 8.43 L5.52 12.48 H-5.37 L-3.81 8.37 Q-1.39 5.19 0 1Z"));
            d.PushOpacity(.38+.58*Bump(t,.22,.214));
            d.DrawEllipse(light,null,new Point(.82*Sin(a),12.48),7.8,10.36);
            d.Pop();d.Pop();
            Gleam(d,.13,.32,Bump(t,.27,.138),3.64,12);
            for(int k=-1;k<=1;k+=2){
                d.PushTransform(new ScaleTransform(k,1));
                double q=Frac(t+.083*k);
                Star(d,10.25+1.27*Sin(PI*q),-6.24-8.32*q,2.64*Bump(q,.39,.267),Glint,18);
                Star(d,6.37,-9.62-8.42*q,1.71*Bump(q,.53,.207),White);
                d.Pop();
            }
            d.Pop();
        }
        static void Honk(DrawingContext d,double p)
        {
            double t=Frac(2*p+.211);
            double h=Bump(t,.265,.143)+.73*Bump(t,.534,.111);
            At(d,-1.88,1.24,50.78-7.83*h+.75*Sin(Tau*t));
            // Align the horn with the Y-axis so the rubber bulb can contract
            // from its base while the brass tube stays rigid.
            void Part()=>Art.Tile(d,0,2,0,0,29.56,-49.6,.441,.532);
            d.PushClip(new RectangleGeometry(new Rect(-19,-25,38,27.45)));
            Part();d.Pop();
            At(d,0,2.32);
            d.PushTransform(new ScaleTransform(1+.101*h,1-.247*h));
            d.PushClip(new RectangleGeometry(new Rect(-14,0,28,23)));
            At(d,0,-2.32);Part();d.Pop();d.Pop();d.Pop();d.Pop();
            Rays(d,0,-15.36,0,h,3.52);
            d.Pop();
            Gleam(d,6.81,-2.33,Bump(t,.803,.143),2.87,14);
        }
        static void Bounce(DrawingContext d,double p)
        {
            double t=Frac(3*p+.283);
            const double flight=.84;
            var f=Min(1,t/flight);
            double lift=4*f*(1-f);
            double squash=t>flight?Pow(Sin(PI*(t-flight)/(1-flight)),2):0;
            double floor=9.82+1.32*squash;
            At(d,0,floor);
            d.PushTransform(new ScaleTransform(1+.022*squash,1-.142*squash));
            Curve(d,"M-13.63 .17 Q0 -2.19 13.63 .17 L12.38 7.89 Q0 11.18 -12.38 7.89Z",China,Night,1.34);
            for(int k=-1;k<=1;k+=2){
                d.PushTransform(new ScaleTransform(k,1));
                Curve(d,"M.21 1.45 L4.16 7.68 8.59 1.02 12.66 6.95",null,Gold,1.39);
                d.Pop();
            }
            Curve(d,"M-12.04 7.97 Q0 10.79 12.04 7.97",null,Brass,1.58);
            d.DrawEllipse(Honey,Line(Night,1.29),new Point(0,.04),14.02,2.07);
            Slash(d,White,1.04,-9.32,-.31,4.68,-.62);
            d.Pop();d.Pop();
            At(d,1.78*Sin(2*p*Tau),floor-11.47*lift);
            d.PushTransform(new ScaleTransform(1+squash*.142,1-squash*.207));
            At(d,0,-9.57,360*p);
            Art.Tile(d,4,0,0,0,19.86);
            d.Pop();d.Pop();d.Pop();
            if(squash>.014){
                for(int s=-1;s<=1;s+=2)Rays(d,10.61*s,6.95,32.14*s,squash,2.63);
            }
        }
        static void Circus(DrawingContext d,int row,double p)
        {
            if(row==0)BigTop(d,p);
            else if(row==1)Honk(d,p);
            else Bounce(d,p);
        }

        static void Emblem(DrawingContext d,int i,bool highlights,double p)
        {
            double u=Tau*p;
            double size=Art.WidthAt(i,0,50.43,50.74);
            double angle=i switch{
                0=>2.89*Sin(2*u+.16)+1.28*Sin(3*u),
                1=>2.53*Cos(u+.25)-1.44*Sin(u),
                2=>-3.91*Sin(2*u)+.87*Cos(5*u),
                _=>-3.08*Sin(u+.95)+1.28*Sin(2*u)};
            double shift=i switch{
                0=>.86*Cos(3*u),1=>.63*Cos(u+.12),2=>-.84*Cos(4*u+.4),_=>.77*Sin(2*u+.27)};
            At(d,0,-.26,0,size/50);
            At(d,0,shift,angle);
            Art.Tile(d,i,0,0,0,50);
            if(highlights)
            {
                Gleam(d,-11,-18.73,Bump(Frac(p+.159*i),.283,.098),3.87,-4);
                switch(i)
                {
                    case 0: Gleam(d,1.26,-2.64,Bump(p,.736,.094),3.16,8);break;
                    case 1: Gleam(d,3.58,.49,Bump(p,.706,.114),3.47,-11);break;
                    case 2: Gleam(d,.71,-10.87,Bump(p,.677,.115),3.54,7);break;
                    case 3: Gleam(d,6.96,-3.54,Bump(p,.674,.093),3.44,9);break;
                }
            }
            d.Pop();d.Pop();
        }

        static void FoolCap(DrawingContext d,double p)
        {
            double t=Frac(2*p+.124),a=Tau*t;
            double roll=11.21*Sin(a)+2.77*Sin(2*a);
            At(d,0,1.16*Cos(2*a),roll);
            Art.Tile(d,2,1,0,0,30.19);
            for(int k=-1;k<=1;k+=2)
            {
                double bell=Bump(t,k<0?.216:.781,.166);
                Gleam(d,k*12.12,2.39,bell,2.81,-13*k);
                if(bell>.04)
                {
                    At(d,k*10.94,8.41,9.98*k,bell);
                    Curve(d,"M-2.2 .09 Q-.75 1.86 1.65 1.38 M-2.56 2.77 Q-.84 4.72 1.02 4",null,Glint,1.1);
                    d.Pop();
                }
            }
            Gleam(d,.01,-.84,Bump(t,.492,.137),3.02,7);
            d.Pop();
        }
        static void PlayingCard(DrawingContext d,double p)
        {
            double t=Frac(p+.015);
            double phi=PI*(Ease((t-.166)/.271)+Ease((t-.664)/.277));
            double front=Cos(phi);
            double edge=Abs(Sin(phi));
            double side=Art.WidthAt(4,2,22.76,31.61);
            double height=side*Art[4,2].PixelHeight/Max(Art[4,2].PixelHeight,Art[4,2].PixelWidth);
            double width=side*Art[4,2].PixelWidth/Max(Art[4,2].PixelHeight,Art[4,2].PixelWidth);
            double hw=width*.5,hh=height*.5;
            // Orthographic turn around the card's vertical axis, including the cut edge.
            At(d,0,.93-3.27*edge,-8.31*Cos(Tau*t)+4.28*Sin(phi));
            double fw=Abs(front)*hw,lip=.74*edge;
            if(edge>.06)
            {
                var face=front<0?Honey:Steel;
                d.DrawRoundedRectangle(face,Line(Night,.79),new Rect(-fw-lip,-hh+.42,2*(fw+lip),height-.86),1.41,1.41);
            }
            if(fw>.15)
            {
                d.PushTransform(new ScaleTransform(Abs(front),1));
                if(front>0) Art.Tile(d,4,2,0,0,side);
                else
                {
                    d.DrawRoundedRectangle(White,Line(Night,1.32),new Rect(-hw,-hh,width,height),2.56,2.56);
                    d.DrawRoundedRectangle(Emerald,Line(Night,.89),new Rect(-hw+1.82,-hh+1.77,width-3.64,height-3.54),1.37,1.37);
                    Curve(d,"M-6.72 0 L0 -10.65 6.72 0 0 10.65Z",Brass,Night,1.02);
                    Curve(d,"M-4.25 0 L0 -7.35 4.25 0 0 7.35Z",Scarlet,Night,.89);
                    Curve(d,"M-3.25 -.23 L-.41 -5.29 -.44 -.95Z",White);
                    Gem(d,0,-12.08,1.18,Honey,.59);
                    Gem(d,0,12.08,1.18,Honey,.59);
                }
                d.Pop();
            }
            d.Pop();
            Star(d,11.28,-9.02,2.49*Bump(t,.912,.093),Glint);
            Star(d,-10.78,7.2,2.21*Bump(t,.428,.126),White);
        }
        static void RedDie(DrawingContext d,double p)
        {
            double q=Frac(2*p+.43);
            double takeoff=Min(q/.675,1);
            double flight=4*takeoff*(1-takeoff);
            double rebound=q>.675&&q<.882?Sin((q-.675)/.207*PI):0;
            double elevation=10.74*flight+2.25*rebound;
            d.DrawEllipse(Ink("#003D35"),null,new Point(0,16.15),10.08-3.84*flight,1.73-.54*flight);
            Art.Tile(d,2,2,.86*Sin(Tau*takeoff),3.46-elevation,26.01,360*takeoff+8.03*rebound);
            double hit=Bump(q,.692,.097);
            if(hit>.033)
            {
                Rays(d,-10.42,13.34,-38,hit,2.07);Rays(d,10.42,13.34,38,hit,2.07);
            }
            Gleam(d,-6.15,-5.04,Bump(q,.918,.088),2.73,6);
        }
        static void Harlequin(DrawingContext d,int row,double p)
        {
            if(row==0)FoolCap(d,p);
            else if(row==1)PlayingCard(d,p);
            else RedDie(d,p);
        }

        static void MagicFlash(DrawingContext d,double x,double y,double radius,double angle=0)
        {
            if(radius<.12)return;
            At(d,x,y,angle,radius/5);
            Curve(d,"M0 -5.66 L1.44 -1.93 5.52 -.99 2.44 1.82 3.39 5.14 0 3.08 -3.6 5.07 -2.46 1.36 -5.64 -.92 -1.65 -1.87Z",Honey,Night,1.04);
            Curve(d,"M0 -4.63 L1.03 -1.45 0 .72 -4.27 -.57 -1.25 -1.34Z",Glint);
            d.Pop();
        }
        static void Wand(DrawingContext d,double p)
        {
            double t=Frac(2*p+.133);
            double wave=Ease((t-.049)/.195)*(1-Ease((t-.323)/.381));
            double power=Bump(t,.326,.175);
            At(d,-4.19,4.08,41.52-13.58*wave+2.54*Cos(Tau*t));
            d.DrawRoundedRectangle(Shade("#47458F","#17132F",23),Line(Night,1.68),new Rect(-2.8,-18.94,5.6,33.21),1.34,1.34);
            Slash(d,Ink("#989BFF"),.99,-1.42,-9.42,-1.42,5.83);
            d.DrawRoundedRectangle(Steel,Line(Night,1.33),new Rect(-2.86,7.02,5.72,7.69),1.22,1.22);
            d.DrawRoundedRectangle(Steel,Line(Night,1.34),new Rect(-2.86,-19.68,5.72,8.8),1.22,1.22);
            foreach(double y in new[]{6.42,-12.82})
                d.DrawRoundedRectangle(Brass,Line(Night,1.04),new Rect(-3.18,y,6.36,2.45),.59,.59);
            MagicFlash(d,.04,-19.4,3.31+2.16*power,-21);
            d.Pop();
            double q=Ease((t-.191)/.382);
            Star(d,10.73+2.17*q,-5.21+3.68*q,2.71*Bump(t,.393,.212),White,17);
            Star(d,-3.11-7.11*q,-10.46-3.63*q,2.92*Bump(t,.346,.188),Glint,11);
            Star(d,2.76+2.14*q,-5.77+5.98*q,1.87*Bump(t,.49,.179),White);
        }
        static void MagicHat(DrawingContext d,double p)
        {
            double t=Frac(p+.497);
            double rise=Ease((t-.234)/.206)*(1-Ease((t-.732)/.201));
            double hop=Bump(t,.452,.057)-.58*Bump(t,.514,.048);
            double tip=3.07*Sin(2*Tau*t)*(1-rise);
            At(d,0,-4.5*(1-rise),tip);
            Art.Tile(d,3,1,0,9.44,26.22);
            // Follow the inside of the brim. The ears clear the front rim before
            // the head reaches its full size. The hat remains in front of the chin.
            d.PushClip(PathOf("M-12.36 -25 H12.36 V-8.2 L7.87 2.58 C7.7 5.55 -7.45 5.55 -7.87 2.58 L-12.36 -8.2Z"));
            if(rise>.008)
            {
                double angle=4.83*Sin(4*Tau*t)*rise;
                Art.Tile(d,3,2,0,23.03-17.61*rise-1.53*hop,16.16+8.81*rise,angle,.5,1);
            }
            d.Pop();
            Gleam(d,-.71,13.02,Bump(t,.704,.114),3.39,8);
            for(int k=-1;k<=1;k+=2)
            {
                double f=Ease((t-.299)/.33);
                double c=Bump(t,(k<0?.459:.533),.17);
                Star(d,k*(9.81+2.41*f),-1.72-8.24*f,2.87*c,Glint,14*k);
            }
            d.Pop();
        }
        static void BalloonPup(DrawingContext d,double p)
        {
            double t=Frac(2*p+.247);
            double f=Min(t/.689,1),lift=4*f*(1-f);
            var push=t<.689?0:Pow(Sin(PI*(t-.689)/.311),2);
            d.DrawEllipse(Ink("#371250"),null,new Point(0,15.68),10.44-3.59*lift,1.65-.52*lift);
            Art.Tile(d,4,3,.73*Cos(Tau*t),14.95-7.21*lift+push,Art.WidthAt(4,3,27.6,27.82),4.6*Sin(Tau*f),.5,.983);
            Star(d,-9.76,9.71,2.6*Bump(t,.257,.154),White);
            Star(d,8.69,-12.45,2.66*Bump(t,.516,.183),Glint,15);
        }
        static void Magic(DrawingContext d,int row,double p)
        {
            if(row==0)Wand(d,p);
            else if(row==1)MagicHat(d,p);
            else BalloonPup(d,p);
        }

        static void Drop(DrawingContext d,double x,double y,double size,double angle=0)
        {
            if(size<.04)return;
            At(d,x,y,angle,size);
            Curve(d,"M0 -4.92 C.67 -2.67 3.08 -.56 3 1.62 C2.94 5.28 -3.12 5.16 -3 1.42 C-2.9 -.56 -.5 -3.05 0 -4.92Z",Shade("#A2F7FF","#00ACEF"),Night,1.21);
            Curve(d,"M-1.11 1.34 Q-1.28 .49 -.49 -.41",null,White,1.23);
            d.Pop();
        }
        static void Nocturne(DrawingContext d,double p)
        {
            double a=Tau*p;
            Art.Tile(d,4,1,-1.04,-2.18+1.36*Sin(a),Art.WidthAt(4,1,27.66,30.41),4.64*Sin(a+.6));
            Star(d,10.09,-4.7+1.79*Cos(a*2.0),3.33+.78*Sin(3*a),Glint,7);
            Star(d,6.41,-9.83+1.36*Cos(a*2.0),1.47+.25*Cos(3*a),White,13);
            At(d,3.22+2.06*Sin(a+.47),11.14+.3*Sin(2*a),0,.86);
            Curve(d,"M-8.71 4.57 C-14.58 4.57 -13.93 -3.04 -8.53 -2.1 C-7.21 -7.21 -.48 -8.33 2.64 -3.04 C7.59 -5.94 9.74 -.58 8.91 -.39 C13.02 -.33 12.51 4.47 8.08 4.47Z",Steel,Night,1.41);
            Curve(d,"M-10.13 1.32 Q-9.74 -.64 -7.28 .16 C-6.92 -3.15 -3.62 -5.18 -1.48 -3.91",null,White,1.74);
            d.Pop();
        }
        static void Drizzle(DrawingContext d,double p)
        {
            double a=Tau*p;
            double lean=6.18*Sin(a*2-.2);
            At(d,-.23*Sin(a),2.27+.78*Sin(2*a),lean);
            Art.Tile(d,1,1,0,0,30.14);
            for(int j=0;j<4;j++)
            {
                double f=Frac(2*p+.25*j);
                double x=(j-1.5)*6.31;
                double y=j==0||j==3?-7.66:-10.63;
                if(f<.75)
                {
                    double t=f/.75;
                    double size=.544*Ease(t/.32)*(1-Ease((t-.883)/.117));
                    Drop(d,x+1.7*(1-t),-20.54+(y+20.54)*(.44*t+.56*t*t),size,10);
                }
                else
                {
                    double t=(f-.75)*4,r=Sin(PI*t);
                    for(int k=-1;k<=1;k+=2)
                    {
                        d.DrawEllipse(Glint,null,new Point(x+k*(.27+2.49*t),y-2.24*r),.79*r,1.09*r);
                    }
                }
            }
            d.Pop();
        }
        static void Rose(DrawingContext d,double p)
        {
            double q=Frac(p+.41);
            double breeze=4.31*Sin(Tau*q);
            At(d,.02,-1.04+.73*Sin(Tau*2*q),breeze);
            Art.Tile(d,1,2,0,0,31.04);
            Gleam(d,1.66,-11.82,Bump(q,.369,.144),3.19,-11);
            d.Pop();
            double slide=Ease((q-.262)/.263);
            double fall=Clamp((q-.524)/.193,0,1);
            double radius=Ease((q-.149)/.172)*(1-Ease((q-.664)/.069));
            Drop(d,10.18-3.22*slide,1.41+4.12*slide+11.64*fall*fall,.876*radius,4.06*Sin(PI*slide));
            double ripple=Clamp((q-.676)/.25,0,1);
            if(ripple>.01&&ripple<1)
            {
                double wave=Sin(PI*ripple);
                d.DrawEllipse(null,Line(White,1.06*wave),new Point(7.13,17.11),1.7+6.28*ripple,1.08+1.29*ripple);
                for(int k=-1;k<=1;k+=2)Drop(d,7.14+k*(1.44+4.62*ripple),16.21-4.53*wave,.32*wave,27.43*k);
            }
        }
        static void Pierrot(DrawingContext d,int row,double p)
        {
            if(row==0)Nocturne(d,p);
            else if(row==1)Drizzle(d,p);
            else Rose(d,p);
        }
    }
}
