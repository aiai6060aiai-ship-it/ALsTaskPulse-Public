// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 33 · 蓝蜡星驹 / 赤蜡狮王 / 翠蜡金龙 / 紫蜡雪鸮
    private static class Seals
    {
        static readonly Atlas Art=new(33);
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2){Emblem(d,i,slot==HeaderSlot,p);return;}
            if(slot==5){Medal(d,i);return;}
            switch(i)
            {
                case 0: Courier(d,slot-2,p);break;
                case 1: Lion(d,slot-2,p);break;
                case 2: Dragon(d,slot-2,p);break;
                case 3: Owl(d,slot-2,p);break;
            }
        }
        static void Medal(DrawingContext d,int i)=>Art.Tile(d,i,3,0,-.66,Art.WidthAt(i,3,32.8,35.1));


        static void InkLine(DrawingContext d,double t)
        {
            double s=Ease((t-.057)/.403),retreat=Ease((t-.572)/.337);
            double x=-12.06+10.24*(s-retreat);
            double y=11.41+1.46*Sin(5*PI*s)-2.67*Bump(t,.671,.214);
            if(s>0&&retreat<1)
            {
                d.PushOpacity(1-retreat);
                d.PushClip(new RectangleGeometry(new Rect(-14,7,x+14+.4,11)));
                const string trace="M-12.1 11.39 Q-11.08 14.34 -10.03 11.39 Q-8.98 8.5 -7.94 11.39 Q-6.93 14.36 -5.9 11.39 Q-4.93 8.47 -3.89 11.39 Q-2.84 14.36 -1.8 11.39";
                Curve(d,trace,null,Night,2.66);
                Curve(d,trace,null,Gold,1.29);
                d.Pop();
                if(s>.657)
                {
                    double rule=Ease((s-.657)/.343);
                    Slash(d,Glint,1.34,-11.61,15.48,-11.61+19.6*rule,15.48);
                }
                d.Pop();
            }
            Art.Tile(d,4,0,x,y,26.62,-3.1-15.78*(s-retreat),.021,.978);
            Gleam(d,x+.12,y-.27,Bump(t,.502,.118),3.34,12);
        }
        static void WaxPress(DrawingContext d,double p)
        {
            double q=Frac(p+.307);
            double press=Ease((q-.179)/.165)*(1-Ease((q-.389)/.273));
            double hit=Bump(q,.365,.119);
            double pause=Bump(q,.086,.142);
            At(d,0,13.04+.4*hit,0,1+.092*hit);
            Curve(d,"M-13.44 .55 Q-13.3 -2.21 -8.33 -2.41 Q-6.15 -4.22 -3.73 -3.44 Q.15 -4.37 3.14 -3.83 Q8.09 -4.4 9.56 -2.21 Q14.46 -1.47 13.15 1.57 Q11.13 4.65 7.15 3.27 Q4.16 5.94 -.44 4.61 Q-4.81 5.37 -8.39 3.54 Q-14.22 4.35 -13.44 .55Z",China,Night,1.62);
            Curve(d,"M-11.03 .69 Q-10.6 -.87 -7.45 -.68 Q-6.5 -1.92 -4.71 -1.63",null,White,1.3);
            Curve(d,"M5.74 2.17 Q7.46 1.52 9.23 1.76",null,Sky,1.12);
            if(q>.35&&q<.994)
            {
                d.PushOpacity(Ease((q-.37)/.096)*(1-Ease((q-.82)/.168)));
                Curve(d,"M0 -2.82 L1.55 -.95 5.24 -.56 2.55 1.23 3.35 3.81 0 2.47 -3.35 3.81 -2.55 1.23 -5.24 -.56 -1.55 -.95Z",Honey,Night,.68);
                d.Pop();
            }
            d.Pop();
            At(d,0,11.13-7.65*(1-press)+.65*hit-1.02*pause,7.36*(1-press)+1.34*pause);
            Curve(d,"M-3.18 -6 C-2.01 -10.2 -7.11 -12.51 -7.11 -17.07 C-7.11 -26.6 7.11 -26.6 7.11 -17.07 C7.11 -12.51 2.01 -10.2 3.18 -6Z",China,Night,1.65);
            Curve(d,"M-4.72 -17.07 Q-4.66 -20.68 -1.62 -21.58",null,White,1.92);
            Curve(d,"M-1.49 -10.85 Q0 -12.05 1.39 -11.04",null,Sky,1.15);
            d.DrawRoundedRectangle(Honey,Line(Night,1.26),new Rect(-4.99,-9.28,9.98,3.21),1.49,1.49);
            Curve(d,"M-9.68 .86 Q-10.31 -6.77 -3.11 -6.77 H3.11 Q10.34 -6.77 9.68 .86Z",Brass,Night,1.58);
            d.DrawRoundedRectangle(Honey,Line(Night,1.29),new Rect(-10.15,-1.05,20.3,3.08),1.11,1.11);
            Slash(d,White,1.37,-6.78,-3.06,-5.39,-4.55);
            d.Pop();
            Rays(d,-10,10.42,-34,hit,2.8);Rays(d,10,10.42,34,hit,2.8);
            Gleam(d,-.3,12.9,Bump(q,.818,.126),3.8,-9);
        }
        static void Courier(DrawingContext d,int row,double p)
        {
            if(row==0){InkLine(d,Frac(p+.23));return;}
            if(row==1){WaxPress(d,p);return;}
            var a=Tau*(3*p+.658);
            At(d,-.16*Sin(a),.56+2.27*Sin(a),3.17*Sin(a+.65));
            for(int k=-1;k<=1;k+=2)
            {
                d.PushTransform(new ScaleTransform(k,1));
                Art.Tile(d,0,2,-5.51,-.61,12.77,19.41+24.63*Cos(a),.805,.841);
                d.Pop();
            }
            Art.Tile(d,0,1,0,4.69,26.15);
            Gleam(d,.23,5.11,Bump(Frac(2*p),.357,.139),2.82,8);
            d.Pop();
        }

        static void Ducat(DrawingContext d,double t,double offset,double height,double spin)
        {
            if(t<=0||t>=1)return;
            double x=offset*(.48+.52*t),y=2.1-height*4*t*(1-t);
            double size=Ease(t/.126)*(1-Ease((t-.846)/.154));
            if(size<.033)return;
            At(d,x,y,15*Sin(Tau*t),size);
            double w=.24+.76*Abs(Cos(Tau*spin*t));
            d.DrawEllipse(Brass,Line(Night,.92),new Point(),3.92*w,4.18);
            d.DrawEllipse(Amber,Line(Ink("#E78500"),.51),new Point(),2.94*w,3.08);
            Slash(d,Glint,1.16,-1.85*w,-1.45,-.32*w,-2.04);
            if(w>.47){
                d.PushTransform(new ScaleTransform(w,1));
                Curve(d,"M0 -1.59 L1.27 0 0 1.59 -1.27 0Z",Honey,Ink("#B86808"),.56);
                d.Pop();
            }
            d.Pop();
        }
        static void Treasure(DrawingContext d,double t)
        {
            double pop=Bump(t,.433,.09),jump=Bump(t,.542,.113);
            At(d,0,3.64+.87*pop-1.86*jump,1.23*Sin(Tau*t*3));
            Art.Tile(d,2,2,0,0,31.22);
            d.PushClip(new RectangleGeometry(new Rect(-16.48,-25.6,32.96,26.01)));
            Ducat(d,(t-.415)/.314,-8.9,20.45,1.24);
            Ducat(d,(t-.487)/.356,.34,23.24,1.62);
            Ducat(d,(t-.562)/.292,8.29,19.28,1.13);
            d.Pop();
            Gleam(d,.18,-10.77,Bump(t,.378,.129),3.74,13);
            Gleam(d,9.42,-.51,Bump(t,.874,.087),3.45,-6);
            d.Pop();
        }
        static void Dragon(DrawingContext d,int row,double p)
        {
            double t=Frac(p+.547);
            if(row==0)
            {
                double plug=Ease((t-.086)/.12)*(1-Ease((t-.315)/.207));
                double twist=Bump(t,.264,.137);
                At(d,-.49*plug,-1.03+1.68*plug,-4.22-17.57*twist+1.96*Sin(Tau*t));
                Art.Tile(d,2,1,0,0,31.62);
                Gleam(d,5.5,-8.38,Bump(t,.271,.113),3.77,11);
                d.Pop();
                Rays(d,-8.21,10.94,-146.8,Bump(t,.346,.092),2.79);
                return;
            }
            if(row==1){Treasure(d,t);return;}
            double a=4*PI*t;
            double rise=Bump(t,.889,.183);
            double y=-1.66+1.38*Sin(a)-2.57*rise;
            double w=10.73-.45*Sin(a)-2.73*rise;
            At(d,0,14.31);
            d.PushTransform(new ScaleTransform(1.11-.018*(10.73-w),1));
            Curve(d,"M-9.94 -1.58 C-9.89 -5.08 9.89 -5.08 9.94 -1.58 V.96 C9.25 5.44 -9.25 5.44 -9.94 .96Z",Brass,Night,1.11);
            d.DrawEllipse(Ink("#074038"),Line(Glint,.81),new Point(0,-1.45),8.73,1.91);
            Gem(d,0,2.05,1.54,Emerald,.69);
            Slash(d,White,.82,-6.87,1.3,-4.03,1.84);
            d.Pop();d.Pop();
            At(d,0,y,4.01*Sin(Tau*t));
            Art.Tile(d,4,2,0,0,Art.WidthAt(4,2,29.49,24.05));
            Gleam(d,-6.47,-6.72,Bump(Frac(2*t),.727,.193),4.18,-3);
            d.Pop();
            Star(d,11.3,4.38-5.83*rise,2.89*Bump(t,.931,.139),White);
            Star(d,-11.31,5.22-2.85*rise,2.24*Bump(t,.806,.114),Glint);
        }

        static void Emblem(DrawingContext d,int i,bool highlights,double p)
        {
            double u=Tau*p;
            double size=Art.WidthAt(i,0,50.43,50.74);
            double angle=i switch{
                0=>-2.46*Sin(u)+1.11*Sin(2*u),
                1=>2.74*Sin(u+.35)-1.18*Sin(2*u),
                2=>3.75*Bump(p,.249,.262)-2.07*Bump(p,.769,.224),
                _=>-3.85*Sin(u+.28)};
            double shift=i switch{
                0=>.67*Sin(2*u+.16),1=>.66*Cos(2*u),2=>-.79*Bump(p,.31,.171),_=>.7*Sin(2*u+.1)};
            At(d,0,-.26,0,size/50);
            At(d,0,shift,angle);
            Art.Tile(d,i,0,0,0,50);
            if(highlights)
            {
                Gleam(d,-11,-18.73,Bump(p,.283,.098),3.87,-4);
                switch(i)
                {
                    case 0: Gleam(d,2.73,-3.3,Bump(p,.736,.094),3.16,8);break;
                    case 1: Gleam(d,1.06,-13.21,Bump(p,.706,.114),3.47,-11);break;
                    case 2: Gleam(d,-6.13,-8.82,Bump(p,.677,.115),3.54,7);break;
                    case 3: Gleam(d,4.55,-2.37,Bump(p,.674,.093),3.44,9);break;
                }
            }
            d.Pop();d.Pop();
        }

        static void Note(DrawingContext d,double x,double y,double a,double r)
        {
            if(r<.087)return;
            At(d,x,y,a,r);
            Curve(d,"M-1 .72 V-5.77 Q-.2 -6.36 .48 -5.44 Q2.4 -3.86 3.78 -3.24 V-.96 Q1.82 -1.38 .79 -2.41 V2 C.66 4.41 -4.37 5.69 -4.39 2.98 Q-4.44 .82 -1 .72Z",Honey,Night,1.16);
            d.Pop();
        }
        static void Fanfare(DrawingContext d,double p)
        {
            double v=Frac(2*p+.232);
            double call=Bump(v,.24,.207)+.41*Bump(v,.528,.132);
            At(d,-.56,.6+.94*Cos(v*Tau),.71-9.5*call);
            Art.Tile(d,1,1,0,0,29.1+1.49*call);
            Gleam(d,1.43,-3.18,Bump(v,.613,.172),2.51,17);
            d.Pop();
            double l=Ease((v-.139)/.547);
            Note(d,-5.46-6.49*l,-6.61-10.15*l,6.39+11.97*l,.899*Bump(v,.394,.285));
            Note(d,-12.1+9.17*l,-4.33-10.46*l,-16.25,.764*Bump(v,.622,.206));
            Star(d,12.96,.19,2.67*Bump(v,.236,.117),Light);
        }
        static void RoyalSeat(DrawingContext d,double sink)
        {
            At(d,0,10.35+.86*sink);
            d.PushTransform(new ScaleTransform(.974,.99-.22*sink));
            Curve(d,"M-14.81 -3.8 Q-10.57 -3.1 -6.93 -4.41 Q0 -6.42 7.19 -4.41 Q11.2 -3.37 14.74 -3.83 Q12.73 .22 14.81 3.52 Q9.48 3.23 7.7 4.08 Q-.11 6.53 -8.19 4.14 Q-12.14 3.06 -14.81 3.62 Q-12.11 -.53 -14.81 -3.8Z",Shade("#FF5A53","#920F35"),Night,1.52);
            Curve(d,"M-13.63 .59 Q-1.57 4.55 13.77 .42",null,Honey,1.57);
            for(int k=-1;k<=1;k+=2)
            {
                d.PushTransform(new ScaleTransform(k,1));
                At(d,12.38,1.55,-7.66+12.65*sink);
                Curve(d,"M0 .13 Q2.23 2.12 2.33 6.04 H-2.26 Q-2.1 2.19 0 .13Z",Brass,Night,1.13);
                Gem(d,0,0,1.77,Honey);d.Pop();d.Pop();
            }
            d.Pop();d.Pop();
        }
        static void Lion(DrawingContext d,int row,double p)
        {
            if(row==0){Fanfare(d,p);return;}
            if(row==1)
            {
                double t=Frac(p+.378);
                double turn=Bump(t,.516,.336);
                At(d,.05,1.01-2.39*turn,1.42-12.19*turn+.79*Sin(Tau*t));
                Art.Tile(d,1,2,0,0,31.85);
                Gleam(d,2.52,-.83,Bump(t,.548,.142),4.45,-11);
                d.Pop();
                var pulse=Bump(t,.406,.157);
                Rays(d,-8.21,-7.31,-33.1,pulse);
                return;
            }
            double z=Frac(p+.848);
            double settle=Bump(z,.653,.071);
            double lift=Ease((z-.185)/.207)*(1-Ease((z-.423)/.225))+.187*Bump(z,.716,.053);
            RoyalSeat(d,settle);
            var h=Art.WidthAt(4,1,26.77,21.72);
            Art.Tile(d,4,1,0,7.92-6.07*lift+1.18*settle,h,4.2*lift,.5,.969);
            Gleam(d,-7.39,-6.83-6.03*lift, Bump(z,.39,.163),3.28,0);
            Gleam(d,.16,3.68,Bump(z,.882,.105),3.61,11);
            Star(d,12.29,-11.55,2.01*Bump(z,.688,.109),White,17);
        }

        static void Lantern(DrawingContext d,double p)
        {
            double a=Tau*p,s=Sin(2*a),pulse=.51+.24*Sin(5*a)+.11*Sin(8*a+.67)+.116*Cos(13*a);
            At(d,0,-14.86,10.57*s);
            Art.Tile(d,3,1,0,0,37.47,0,.5,.107);
            At(d,0,18.83,-9.62*s+5.5*Sin(a*6));
            var light=new RadialGradientBrush(Hex("#FFFFF9C0"),Hex("#00FFBD34"));
            d.PushOpacity(.39+.46*pulse);
            d.DrawEllipse(light,null,new Point(0,-2.24),6.3+3*pulse,6.29+2.67*pulse);
            d.Pop();
            d.PushTransform(new ScaleTransform(.83+.28*pulse,.7+.58*pulse));
            Curve(d,"M0 .32 C-2.78 -.48 -1.23 -2.36 .01 -4.95 Q3 -.69 0 .32Z",White);
            d.Pop();d.Pop();
            Gleam(d,-4.08,12.48,Bump(Frac(2*p),.293,.105),2.86,-15);
            d.Pop();
        }
        static void LeafTurn(DrawingContext d,double turn)
        {
            if(turn<=0||turn>=1)return;
            double q=Ease(turn);
            var side=Cos(PI*q);
            var lift=Sin(PI*q);
            Point PagePoint(double u,double v)
            {
                // u is the position between spine and free edge. Each strip of
                // paper follows a slightly different angle around the binding.
                double angle=q*PI+.57*lift*Sin(PI*u);
                double r=u*(9.37+2.16*v);
                double x=r*Cos(angle);
                double arch=(2.07+1.55*Sin(u*PI))*u+1.56*Sin(PI*u);
                double y=-8.18+12.4*v-arch*(1-.83*lift)-r*Sin(angle)*.772;
                return new Point(x,y);
            }
            d.PushOpacity(Ease(turn/.085)*Ease((1-turn)/.11));
            var sheet=new StreamGeometry();
            using(var s=sheet.Open())
            {
                s.BeginFigure(PagePoint(0,0),true,true);
                for(int j=1;j<=20;j++)s.LineTo(PagePoint(j/20d,0),true,true);
                for(int j=20;j>=0;j--)s.LineTo(PagePoint(j/20d,1),true,true);
            }
            d.DrawGeometry(side>0?Shade("#FFFDFA","#EFDDBF",76):Shade("#FFF4DF","#FFFFFF",153),Line(Ink("#713F3A"),.63),sheet);
            if(Abs(side)>.29){
                for(int i=0;i<3;i++)
                {
                    var lines=new StreamGeometry();
                    using(var s=lines.Open())
                    {
                        double v=.255+i*.219;
                        s.BeginFigure(PagePoint(.18,v),false,false);
                        for(int j=4;j<17;j++)s.LineTo(PagePoint(j*.05,v),true,true);
                    }
                    d.DrawGeometry(null,Line(Ink("#DBB985"),.71),lines);
                }
            }
            d.Pop();
        }
        static void Owl(DrawingContext d,int row,double p)
        {
            if(row==0)
            {
                var a=Tau*p;
                At(d,-1.43,.22+1.03*Cos(2*a),4.75*Sin(a));
                Art.Tile(d,4,3,0,0,Art.WidthAt(4,3,26.39,31.09));
                Gleam(d,-8,-7.41,Bump(p,.645,.107),2.86,7);
                d.Pop();
                double t=2*a+.15;
                At(d,7.17+1.72*Cos(t),-3.46+4.14*Sin(t),12.32*Sin(t),1+.12*Cos(t));
                Curve(d,"M0 -6 L1.62 -1.83 5.96 -1.79 2.66 1.13 3.69 5.26 0 2.94 -3.69 5.26 -2.66 1.13 -5.96 -1.79 -1.62 -1.83Z",Honey,Night,1.16);
                Curve(d,"M0 -4.17 V0 L-3.65 -1.08 -1.13 -1.21Z",White);
                d.Pop();
                Star(d,10.52,-11.83,1.77+.43*Cos(a),White);
                return;
            }
            if(row==1){Lantern(d,p);return;}
            var u=Frac(p+.17);
            At(d,0,1.95+.85*Sin(2*p*Tau),1.26*Cos(Tau*p));
            Art.Tile(d,3,2,0,0,31.65);
            LeafTurn(d,(u-.115)/.391);
            LeafTurn(d,(u-.374)/.378);
            var s=Ease((u-.585)/.391);
            Star(d,2.67-6.1*s,-6.52-13.14*s,3.41*Bump(u,.779,.169),Light);
            Star(d,-9.43,-9.63-4.34*s,1.94*Bump(u,.866,.133),White);
            Gleam(d,11.96,-7.54,Bump(u,.918,.074),2.44,5);
            d.Pop();
        }
    }
}
