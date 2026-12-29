// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 28 · 红顶王城 / 烈风狮鹫 / 吟游诗狐 / 蔷薇女王
    private static class Adventure
    {
        static readonly Atlas Art=new(28);
        static readonly Brush Brass=Shade("#FFF369","#F39109",75), Honey=Shade("#FFF080","#FFBE08",55),
            Scarlet=Shade("#FF5033","#CE001E"),Garnet=Shade("#FF558C","#BB0048"),Green=Shade("#2FD38E","#007B63",45);
        static void Rays(DrawingContext d,double x,double y,double angle,double n)
        {
            if(n<.03)return;
            At(d,x,y,angle);
            for(int k=-1;k<=1;k++){
                At(d,0,0,k*34);
                var r=1+1.4*n;
                Slash(d,Night,1.96*n,0,-r,0,-r-3.55*n);
                Slash(d,Light,1.22*n,0,-r,0,-r-3.55*n);
                d.Pop();
            }
            d.Pop();
        }
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2){Badge(d,i,p,slot==HeaderSlot);return;}
            if(slot==5){Check(d,i);return;}
            switch(i)
            {
                case 0: Castle(d,slot-2,p);break;
                case 1: Griffin(d,slot-2,p);break;
                case 2: Bard(d,slot-2,p);break;
                case 3: Queen(d,slot-2,p);break;
            }
        }
        // Header and folded tab display the same emblem at a common phase.
        static void Badge(DrawingContext d,int i,double p,bool highlights)
        {
            double u=Tau*p;
            double size=i switch{0=>50.4,1=>50.3,2=>49.9,_=>49.7};
            double angle=i switch{0=>0,1=>-2.4*Sin(u)+3*Bump(p,.62,.135),2=>3.8*Sin(2*u)-2*Cos(u),_=>2.6*Sin(u)};
            double lift=i switch{0=>0,1=>1.18*Cos(2*u),2=>.82*Cos(4*u),_=>.57*Sin(u)};
            At(d,0,-.25,0,size/50);
            At(d,0,lift,angle);
            Art.Tile(d,i,0,0,0,50);
            if(i==0)
            {
                // Keep a visible band of light in each narrow arch at small sizes.
                Window(d,-14.37,11.36,2.44,4.4,Bump(p,.215,.179));
                Window(d,.03,2.06,2.82,4.86,Bump(p,.328,.172));
                Window(d,14.14,11.36,2.44,4.4,Bump(p,.431,.175));
            }
            if(highlights)switch(i)
            {
                case 0:
                    Star(d,.15,-21.45,4.15*Bump(p,.68,.1));
                    Star(d,13.84,-4.68,2.7*Bump(p,.799,.077));
                    break;
                case 1:
                    Star(d,19,.4,3.1*Bump(p,.67,.11));
                    Star(d,-4.4,13.2,3.8*Bump(p,.31,.105));
                    break;
                case 2:
                    Star(d,-2.52,-8.16,3.5*Bump(p,.38,.115));
                    Star(d,9.45,21,3.5*Bump(p,.78,.1));
                    break;
                default:
                    Star(d,5.73,-16.28,3.85*Bump(p,.63,.1));
                    Star(d,5.45,20.56,2.6*Bump(p,.75,.07));
                    break;
            }
            d.Pop();d.Pop();
        }
        static void Tick(DrawingContext d,double x,double y,double size)
        {
            At(d,x,y,0,size);
            const string mark="M-6.5 -.5 L-1.9 4.2 6.4 -4.4";
            Curve(d,mark,null,Night,4.7);
            Curve(d,mark,null,White,3.25);
            d.Pop();
        }
        static void Check(DrawingContext d,int i)
        {
            switch(i)
            {
                case 0:
                    Art.Tile(d,0,3,0,0,33.7);break;
                case 1:
                    for(int k=-1;k<=1;k+=2)
                    {
                        d.PushTransform(new ScaleTransform(k,1));
                        Art.Tile(d,1,3,-8.6,-3.48,13.96,-13);
                        d.Pop();
                    }
                    Curve(d,"M0 -12 Q5 -9 10.5 -9 V0 Q10.5 9 0 14.4 Q-10.5 9 -10.5 0 V-9 Q-5 -9 0 -12 Z",Brass,Night,1.75);
                    Curve(d,"M0 -9 Q4 -6.75 8.3 -6.75 V0 Q8.3 7 0 11.5 Q-8.3 7 -8.3 0 V-6.75 Q-4 -6.75 0 -9Z",Scarlet,Night,1);
                    Tick(d,0,.8,.89);break;
                case 2:
                    Curve(d,"M-5 10 L-9 16 -1 14 3 17 5 10",Scarlet,Night,1.55);
                    d.DrawEllipse(Brass,Line(Night,1.65),new Point(-1.3,.4),12.7,12.7);
                    d.DrawEllipse(Green,Line(Night,1),new Point(-1.3,.4),10.2,10.2);
                    Tick(d,-1.5,.6,1);
                    At(d,2.7,-8,-4);
                    Curve(d,"M0 0 C1 -8 7 -5 13 -9 Q13 -5 11 -3 L12 -3 Q11 1 7 .5 L8 2 Q3 3 0 0Z",Scarlet,Night,1.36);
                    Curve(d,"M-2 2 Q1 -1 8 -3",null,Light,1.13);
                    d.Pop();break;
                case 3:
                    for(int k=-1;k<=1;k+=2)
                    {
                        d.PushTransform(new ScaleTransform(k,1));
                        Curve(d,"M4 9 Q9 0 16 1 Q16 7 12 7.4 L14 8.3 Q10 12.5 4 9Z",Green,Night,1.3);
                        d.Pop();
                    }
                    Curve(d,"M0 14.6 C-3 11.5 -14 5.2 -14 -2 A7.7 7.7 0 0 1 0 -6.7 A7.7 7.7 0 0 1 14 -2 C14 5.2 3 11.5 0 14.6Z",Honey,Night,1.7);
                    Curve(d,"M0 11.2 C-2 9.5 -11.3 4 -11.3 -2 C-11.3 -8.4 -4.6 -9.2 0 -3.5 C4.6 -9.2 11.3 -8.4 11.3 -2 C11.3 4 2 9.5 0 11.2Z",Garnet,Night,1);
                    Art.Tile(d,3,3,0,-11.4,14.5);
                    Tick(d,0,.7,.98); break;
            }
        }

        // Silent minstrel animation. The notes rise until they fade out.
        static void Quaver(DrawingContext d,double x,double y,double p,Brush color,double angle=0)
        {
            double w=Ease(p/.14)*(1-Ease((p-.60)/.34));
            if(w<.015)return;
            At(d,x+.77*Sin(Tau*p),y-6.1*p,angle-11*Sin(p*Tau),w);
            Curve(d,"M-1 .8 Q-3.7 .65 -3.55 2.95 C-3.35 5 -0.2 4.52 .34 2.7 L.45 -1.53 Q2.2 -1.2 3 -.1 L3.25 -2.44 Q.82 -2.97 -.88 -4.3 Z",color,Night,1.02);
            d.Pop();
        }
        static void Lute(DrawingContext d,double p)
        {
            double beat=Frac(2*p+.27);
            double pluck=Bump(beat,.19,.18)+.65*Bump(beat,.57,.16);
            At(d,.5,.62-pluck,4.7*Sin(Tau*beat)-4*pluck);
            Art.Tile(d,2,1,0,0,30.6);
            Star(d,-2.75,2.65,3.64*pluck,Light);
            d.Pop();
            Quaver(d,-10.95,-6,beat,Light,8);
            Quaver(d,10.38,12,Frac(beat-.36),Gold,-9);
        }
        static void Drum(DrawingContext d,double p)
        {
            double t=Frac(3*p+.277);
            double hit=Bump(t,.435,.092)+Bump(t,.935,.092);
            double squash=1-.057*hit;
            At(d,0,18.5);
            d.PushTransform(new ScaleTransform(1+.025*hit,squash));
            Art.Tile(d,2,2,0,0,27.7,0,.5,1);
            d.Pop();d.Pop();
            for(int k=-1;k<=1;k+=2)
            {
                double q=Frac(t+(k==1?.5:0));
                double swing=Ease((q-.249)/.185)*(1-Ease((q-.446)/.32));
                double a=(-39+83*swing+3*Sin(Tau*q))*PI/180;
                Point butt=new(12.82,-10.35),tip=butt+new Vector(-10.89*Cos(a),10.89*Sin(a));
                d.PushTransform(new ScaleTransform(k,1));
                Slash(d,Night,3.2,butt.X,butt.Y,tip.X,tip.Y);
                Slash(d,Brass,1.53,butt.X,butt.Y,tip.X,tip.Y);
                d.DrawEllipse(Honey,Line(Night,1.14),tip,2.49,2.49);
                d.DrawEllipse(White,null,tip+new Vector(k*-.68,-.83),.93,.69);
                Rays(d,tip.X-.57,tip.Y-2.2,-23,Bump(q,.442,.106));
                d.Pop();
            }
        }
        static void Harp(DrawingContext d,double p)
        {
            double q=Frac(2*p+.03);
            At(d,-.5,-.05,2.8*Sin(Tau*q));
            Art.Tile(d,2,3,0,0,32.9);
            // Each glint follows one of the instrument's four visible strings.
            double[] xs=[-4.45,-1.00,2.05,5.17];
            for(int i=0;i<4;i++)
            {
                double t=Frac(q-.115*i),bright=Bump(t,.17,.16);
                if(bright<.005)continue;
                var top=-7.7+i*.66;
                var bot=10.74-i*3.63;
                d.PushOpacity(bright*.9);
                Slash(d,White,1.37,xs[i],top,xs[i],bot);
                d.Pop();
                Star(d,xs[i],bot+(top-bot)*Ease((t-.025)/.30),2.47*bright,Light);
            }
            d.Pop();
            Quaver(d,11.35,12.72,Frac(q-.44),Gold,8);
        }
        static void Bard(DrawingContext d,int row,double p)
        {
            if(row==0)Lute(d,p);
            if(row==1)Drum(d,p);
            if(row==2)Harp(d,p);
        }

        // Coordinates expressed in the native layout units, not atlas pixels.
        static void Window(DrawingContext d,double x,double y,double w,double h,double light)
        {
            if(light<.005)return;
            d.PushOpacity(Clamp(light,0,1));
            At(d,x,y);
            d.PushTransform(new ScaleTransform(w/2,h));
            Curve(d,"M-1 .5 V-.12 C-1 -.63 1 -.63 1 -.12 V.5Z",Shade("#FF8F09","#FFFDC8"));
            d.Pop();d.Pop();
            d.Pop();
        }
        static void GlowTower(DrawingContext d,double t)
        {
            double light=Ease((t-.04)/.12)*(1-Ease((t-.7)/.22));
            Art.Tile(d,0,1,0,0,39.2);
            Window(d,-.32,4.73,2.65,5.03,light);
            Rays(d,-3.45,4.8,-90,Bump(t,.195,.116));
            Rays(d,2.6,4.8,90,Bump(t,.195,.116));
            Star(d,0,-16.8,2.95*Bump(t,.72,.130));
            Star(d,-6,-7.85,2.1*Bump(t,.86,.095));
        }
        static void Gate(DrawingContext d,double t)
        {
            double lift=Ease((t-.23)/.275)*(1-Ease((t-.77)/.17));
            double impact=Bump(t,.946,.049);
            At(d,0,.42*impact);
            Art.Tile(d,0,2,0,0,32.25);
            At(d,-.18,.05);
            d.PushClip(PathOf("M-7.8 14.05 V4.5 A7.8 7.8 0 0 1 7.8 4.5 V14.05 Z"));
            if(lift>.025)
            {
                d.PushOpacity(.98*lift);
                d.DrawRectangle(Shade("#0B1653","#FB7548",90),null,new Rect(-8,-4,16,18.1));
                d.DrawEllipse(Shade("#FFFF98","#FFAC18"),null,new Point(.25,10.47),3.85,3.85);
                Star(d,-3.62,4.55,1.39*lift);Star(d,4.52,2.72,.85*lift);
                Curve(d,"M-8 8.35 L-3 11 1 12.38 5 10 9 8.68 V15 H-8Z",Ink("#393467"));
                d.Pop();
            }
            At(d,0,-14.2*lift+.38*impact);
            for(int x=-6;x<=6;x+=4)
            {
                At(d,x,0);
                Curve(d,"M-1.05 -9 H1.05 V10.85 L0 13.75 -1.05 10.85 Z",Brass,Night,.58);
                Slash(d,Light,.54,-.34,-6,-.34,10.45);
                d.Pop();
            }
            for(int y=-2;y<=9;y+=5)
            {
                Slash(d,Night,2.89,-8,y,8,y);
                Slash(d,Brass,1.74,-8,y,8,y);
                for(int x=-6;x<=6;x+=4)d.DrawEllipse(Ink("#8B4221"),null,new Point(x,y),.49,.49);
            }
            d.Pop();d.Pop();d.Pop();
            Star(d,-6.1,-5.1,3*Bump(t,.49,.10));
            Star(d,7.8,-8.8,2.15*Bump(t,.56,.095));
            d.Pop();
        }
        static void Pennant(DrawingContext d,double t)
        {
            double u=t*Tau*2;
            At(d,-10.35,0,-4.8+2*Sin(Tau*t));
            Slash(d,Night,4.6,0,17,0,-13);
            Slash(d,Brass,1.98,0,16,0,-13);
            d.DrawEllipse(Honey,Line(Night,1.52),new Point(0,-15.7),2.7,2.7);
            d.DrawEllipse(White,null,new Point(-.81,-16.44),.9,.9);
            double shift=1.25*Sin(u);
            Point Cloth(double x,double y)=>new(x+shift*x/23,y+(1.25+.055*x)*Sin(x*.275-u)*Min(1,x*.18)-.50*Sin(x*.25));
            Geometry Shape(double pad)
            {
                double l=1+pad,r=23.5-2*pad,top=-12+pad,bot=6-pad;
                var flag=new StreamGeometry();
                using(var s=flag.Open())
                {
                    s.BeginFigure(Cloth(l,top),true,true);
                    for(double x=l+1;x<r;x+=.76)s.LineTo(Cloth(x,top),true,true);
                    s.LineTo(Cloth(r,top),true,true);
                    s.LineTo(Cloth(r-6.4,-3),true,true);
                    s.LineTo(Cloth(r,bot),true,true);
                    for(double x=r-1;x>l;x-=.76)s.LineTo(Cloth(x,bot),true,true);
                    s.LineTo(Cloth(l,bot),true,true);
                }
                return flag;
            }
            d.DrawGeometry(Honey,Line(Night,1.6),Shape(0));
            d.DrawGeometry(Shade("#FF4328","#BE001C",27),null,Shape(1.6));
            d.PushClip(Shape(1.62));
            d.PushOpacity(.19);
            var gleam=Cloth(9.3+6.8*Cos(u),-3);
            At(d,gleam.X,gleam.Y,14);
            d.DrawRectangle(White,null,new Rect(-1.4,-12,2.8,24));
            d.Pop();d.Pop();d.Pop();
            Point c=Cloth(9.8,-3.2);
            At(d,c.X,c.Y,3*Cos(u));
            Curve(d,"M-5 -2.27 L-2 -.4 0 -3.43 2 -.4 5 -2.27 3.76 2.36 H-3.76Z",Gold,Night,.74);
            Slash(d,Light,1.04,-3.14,3.35,3.14,3.35);
            d.Pop();d.Pop();
            Star(d,-11.65,-15,3*Bump(t,.74,.09));
        }
        static void Castle(DrawingContext d,int row,double p)
        {
            double t=Frac(p+.08);
            if(row==0) GlowTower(d,t);
            if(row==1) Gate(d,t);
            if(row==2) Pennant(d,t);
        }

        static void Quill(DrawingContext d,double p)
        {
            double u=Tau*2*p;
            At(d,1.25*Cos(u),-2.15*Sin(u),33+17*Sin(u+.39));
            Curve(d,"M0 -17 Q-11 -10 -8 1 L-5 -.3 -7.15 3.1 Q-6 8 -1.3 11 C2 10.5 6 5.7 6.5 3 L4.25 3.3 7 1 Q8 .2 8 -3 L5.2 -2 7.6 -5.72 Q6 -10 0 -17Z",Brass,Night,1.67);
            Curve(d,"M0 -15 Q-9 -6 -6.8 -1 L-2 -3.35 -5.4 3.85 Q-3 8 -1.5 8.9 Z",Light);
            Curve(d,"M-2 15 Q1 -3 .26 -10",null,Night,2.15);
            Curve(d,"M-2 15 Q1 -3 .26 -10",null,Honey,1.07);
            d.Pop();
            Star(d,-10,-8,2.4*Bump(Frac(2*p),.43,.12));
            Star(d,9.8,7,3.1*Bump(Frac(2*p),.76,.16));
        }
        static void SignalHorn(DrawingContext d,double p)
        {
            double q=Frac(2*p+.184);
            double call=Bump(q,.25,.245)+Bump(q,.60,.175)*.78;
            double sound=Bump(q,.293,.14)+Bump(q,.64,.105);
            At(d,-.66,1.62-1.77*call,1.5-9.2*call+.96*sound*Sin(9*Tau*q));
            Art.Tile(d,1,1,0,0,29.8);
            Rays(d,10.3,-11.7,33,sound);
            Star(d,-6,4.8,2.55*Bump(q,.854,.125),Light);
            d.Pop();
        }
        static void Flight(DrawingContext d,double p)
        {
            double t=Frac(4*p+.72),u=t*Tau;
            double fly=Sin(u-.45),sweep=1.75+26.5*Cos(u);
            At(d,.21*Sin(u),1.3+1.77*fly,2.4*Cos(u));
            Art.Tile(d,1,2,0,0,31.65);
            Art.Tile(d,1,3,.63,2.15,15.14,sweep,.87,.84);
            d.Pop();
            var speed=Bump(t,.68,.23);
            if(speed>.01){
                Slash(d,Light,1.09*speed,-14.8,-7.32,-14.8+5.2*speed,-8.44);
                Slash(d,Gold,.94*speed,-13.12,-5.5,-13.12+2.77*speed,-6);
            }
        }
        static void Griffin(DrawingContext d,int row,double p)
        {
            if(row==0)Quill(d,p);
            if(row==1)SignalHorn(d,p);
            if(row==2)Flight(d,p);
        }

        static void Mirror(DrawingContext d,double p)
        {
            double t=Frac(p+.335);
            double show=Ease((t-.18)/.15)*(1-Ease((t-.55)/.16));
            At(d,0,.38*Cos(Tau*t),-7*Cos(Tau*t));
            Art.Tile(d,3,1,0,0,34.2);
            At(d,1.1,-1.64,34);
            d.PushClip(new EllipseGeometry(new Point(),6.36,8.21));
            if(show>.004)
            {
                d.PushOpacity(show*.93);
                Art.Tile(d,3,2,0,1.18-show,9.58,-34);
                d.Pop();
            }
            double slide=-13+26*Ease(Frac(t*2+.035));
            At(d,slide,0,9);
            d.PushOpacity(.63);
            d.DrawRectangle(White,null,new Rect(-1.35,-10,2.7,20));
            d.DrawRectangle(White,null,new Rect(2.27,-10,.84,20));
            d.Pop();d.Pop();d.Pop();d.Pop();
            Star(d,5,-12.25,3.35*Bump(t,.189,.09));
            Star(d,-4,4.7,2.85*Bump(t,.73,.08));
            d.Pop();
        }
        static void Petal(DrawingContext d,int side,double t)
        {
            double z=Ease(t/.16)*(1-Ease((t-.73)/.255));
            if(z<.013)return;
            double drift=10.83*Ease(t/.51)-1.52*Sin(Tau*t*1.37);
            At(d,side*drift,-8.45-7*Sin(PI*2*t)+24.4*t*t,side*(-65+234*t),z*.89);
            Curve(d,"M-.3 -3.9 C-3 -3.8 -3.4 -.1 -1 3.37 Q3 1.74 2.59 -1.1 Q2.47 -3.35 1.31 -3Z",Garnet,Night,.82);
            Slash(d,White,.79,-1.52,-2.11,-1.3,-.57);
            d.Pop();
        }
        static void Rose(DrawingContext d,double p)
        {
            double t=Frac(p+.328);
            double open=Bump(t,.42,.35);
            At(d,0,1.52-2.1*open,4.7*Sin(Tau*t),.94+.071*open);
            Art.Tile(d,3,2,0,0,30.82);
            d.Pop();
            Petal(d,-1,Frac(t-.17));
            Petal(d,1,Frac(t-.51));
            Star(d,-3,-10.5,2.53*Bump(t,.31,.12));
        }
        static void Crown(DrawingContext d,double p)
        {
            double t=Frac(p+.26);
            double up=Ease((t-.39)/.205)*(1-Ease((t-.748)/.18));
            double hit=Bump(t,.94,.05);
            At(d,0,2.63-5.77*up+hit,3.65*Sin(Tau*t)*up);
            Art.Tile(d,3,3,0,0,31.34);
            Star(d,-10,-6,2.88*Bump(t,.56,.075),Light);
            Star(d,0,-1.51,4.4*Bump(t,.668,.088),White);
            Star(d,10,-6,2.94*Bump(t,.76,.077),Light);
            d.Pop();
            Rays(d,0,-15,0,.875*Bump(t,.66,.14));
        }
        static void Queen(DrawingContext d,int row,double p)
        {
            if(row==0)Mirror(d,p);
            if(row==1)Rose(d,p);
            if(row==2)Crown(d,p);
        }
    }
}
