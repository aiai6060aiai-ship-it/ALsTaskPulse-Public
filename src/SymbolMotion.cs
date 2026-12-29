// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;

namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    // All pivots are specified in the source illustration's 32-unit canvas.
    private static Matrix Move(double x=0,double y=0,double angle=0,double sx=1,double sy=1,
        double cx=16,double cy=16,double skew=0)
    {
        Matrix m=Matrix.Identity;
        if(sx!=1||sy!=1)m.ScaleAt(sx,sy,cx,cy);
        if(skew!=0){m.Translate(-cx,-cy);m.Skew(0,skew);m.Translate(cx,cy);}
        if(angle!=0)m.RotateAt(angle,cx,cy);
        m.Translate(x,y);return m;
    }
    private static Matrix Zoom(double scale,double x=16,double y=16)=>Move(sx:scale,sy:scale,cx:x,cy:y);
    private static double Ease(double x){x=Math.Clamp(x,0,1);return x*x*(3-2*x);}
    private static double Lift(double p,double peak=.46,double span=.35)=>Ease(1-Math.Abs(p-peak)/span);
    private static double Wave(double p,double cycles=1)=>Math.Sin(Math.Tau*p*cycles);
    // Unequal attack and decay make a quick strike, a quiet return and no cut at the seam.
    private static double Hit(double p,double at=.25,double attack=.18,double decay=.55)=>
        Ease(1-Math.Abs(p-at)/(p<at?attack:decay));
    private static double Pendulum(double p,double cycles=2)=>
        Wave(p,cycles)*Ease(p/.095)*Ease((1-p)/.62);
    internal struct Pose
    {
        internal Matrix Body,A,B,C;
        private double x,y,r;
        private Brush? fill;
        private bool round;
        public Pose(){Body=A=B=C=Matrix.Identity;}
        internal void Light(double px,double py,double radius,Brush color,bool dot=false)
        {x=px;y=py;r=radius;fill=color;round=dot;}
        internal readonly void Accents(DrawingContext dc)
        {
            if(fill==null||r<.05)return;
            if(round){dc.DrawEllipse(fill,null,new(x,y),r,r);return;}
            dc.PushTransform(new MatrixTransform(r,0,0,r,x,y));
            dc.DrawGeometry(fill,null,twinkle);
            dc.Pop();
        }
    }
    private static readonly Geometry twinkle=Motion.Freeze(Geometry.Parse(
        "M0,-1 Q.16,-.16 1,0 Q.16,.16 0,1 Q-.16,.16 -1,0 Q-.16,-.16 0,-1Z"));
    internal static double Duration(SkinKind kind,Signal state)
    {
        double pace=kind.LayoutKind() switch
        {
            SkinKind.Sand or SkinKind.Jade or SkinKind.Express=>.78,
            SkinKind.Mango or SkinKind.Cinema or SkinKind.Ink=>.86,
            SkinKind.Honey or SkinKind.Silver or SkinKind.Calico=>.92,
            SkinKind.Ghost or SkinKind.Wizard or SkinKind.Orbit=>1.14,
            SkinKind.Knight or SkinKind.RoyalSeal or SkinKind.Lion=>1.08,
            _=>1
        };
        return pace*(state switch{Signal.Input=>1.46,Signal.Approval=>1.21,Signal.Error=>1.08,_=>1.02});
    }
    internal static Pose Animate(SkinKind kind,Signal signal,double p)
    {
        if(kind.IsBanner())kind=kind.IsGilded()?SkinKind.RoyalSeal:SkinKind.Knight;
        var pose=new Pose();
        if(p<=0||p>=1)return pose;
        if(kind.IsJourney())return JourneyPose(kind,signal,p);
        switch(signal)
        {
            case Signal.Input:Reply(ref pose,kind,p);break;
            case Signal.Approval:Permission(ref pose,kind,p);break;
            case Signal.Error:Failure(ref pose,kind,p);break;
            case Signal.Success:Success(ref pose,kind,p);break;
        }
        return pose;
    }
    private static void Reply(ref Pose m,SkinKind kind,double p)
    {
        double swing=Pendulum(p),floatUp=Lift(p,.50,.50),hop=Hit(p);
        switch(kind)
        {
            case SkinKind.Knight:
                // Rock on the bottom fold. The ribbon lags behind the seal.
                m.Body=Move(y:-1.35*floatUp,angle:6.6*swing,cy:23);
                m.A=Move(angle:-12*Pendulum(Math.Max(0,p-.045),1.9),cy:19);
                m.Light(14,16,3.2*Lift(p,.70,.20),Cream);break;
            case SkinKind.Jester:
                m.Body=Move(y:-2.35*hop,angle:4*Pendulum(p,1.5));
                m.A=Move(sx:1-.58*Lift(p,.4,.27),cx:16);
                m.B=Move(y:-4*Lift(p,.34,.22),angle:18*swing,cx:5,cy:21);
                m.C=Move(y:-4.1*Lift(p,.55,.22),angle:-16*swing,cx:27,cy:21);break;
            case SkinKind.Lion:
                m.A=Move(y:-3.6*floatUp,sx:1+.11*floatUp,sy:1+.11*floatUp,cy:17);
                m.Light(7+18*Ease(p),10-2*floatUp,3.3*Lift(p,.58,.30),Cream);break;
            case SkinKind.Wizard:
                double reveal=Ease(p/.4)*Ease((1-p)/.35);
                m.A=Move(1.4*Wave(p)*reveal,-5*reveal,11*Wave(p)*reveal);
                m.B=Zoom(1+.33*Lift(p,.48),16,19);
                m.C=Zoom(1+.51*Lift(p,.64,.23),26.5,6.5);
                m.Light(7+2*Wave(p),13-12*p,3*Lift(p,.41,.3),Gold);break;
            case SkinKind.Ghost:
                m.Body=Move(x:1.6*Wave(p)*floatUp,y:-2.55*floatUp);
                m.A=Move(sy:1-.42*Wave(p,2)*floatUp,cy:9);
                m.B=Move(y:-1.3*floatUp,sx:1+.2*Wave(p,2)*floatUp,cy:18);break;
            case SkinKind.RoyalSeal:
                double press=Lift(p,.55,.11);
                m.A=Move(y:-3.4*Lift(p,.33,.22),angle:-13*hop,sx:1+.21*hop+.15*press,
                    sy:1+.21*hop-.16*press,cy:18);
                m.Body=Move(y:1.5*press,sy:1-.06*press);
                m.Light(19,14,3.6*Lift(p,.74,.16),Cream);break;
            case SkinKind.Cloud:
                m.A=Move(y:-4.8*Lift(p,.25,.22));m.B=Move(y:-4.8*Lift(p,.46,.22));
                m.C=Move(y:-4.8*Lift(p,.67,.22));m.Body=Move(y:-1.2*floatUp);break;
            case SkinKind.Jade:
                m.A=Move(x:2.4*Lift(p,.26,.23));
                double blink=p is >.1 and <.29 or >.52 and <.71?.08:1;
                m.B=Move(x:1.4*Lift(p,.45),sx:blink,cx:16);break;
            case SkinKind.Ink:
                m.A=Move(y:-5.3*Lift(p,.31,.28),angle:-12*hop,sx:1+.16*hop,sy:1+.16*hop,cx:23,cy:25);
                m.Body=Move(y:1.25*Lift(p,.59,.105),angle:1.85*Lift(p,.62,.16));
                m.Light(21,22,2.6*Lift(p,.68,.15),Cream);break;
            case SkinKind.Silver:
                m.A=Move(3.7*Lift(p,.18,.17)-4.75*Lift(p,.54,.32),3*hop-1.45*floatUp,
                    -12*Lift(p,.47,.25),cx:15,cy:11);break;
            case SkinKind.Carbon:
                m.A=Move(angle:30*Ease(p/.84));
                m.B=Move(sx:1-.82*Lift(p,.36,.31),cx:12);
                double hand=Math.Tau*Ease(p);
                m.Light(16+11*Math.Sin(hand),16-11*Math.Cos(hand),2*floatUp,Gold,true);break;
            case SkinKind.Robot:
                m.Body=Move(angle:-6*Lift(p,.31,.23)+3.4*Lift(p,.62,.23),cy:26);
                m.A=Zoom(1+.72*Lift(p,.25,.17),11,16);m.B=Zoom(1+.72*Lift(p,.45,.17),16,16);
                m.C=Zoom(1+.72*Lift(p,.65,.17),21,16);m.Light(17,3,3.6*Lift(p,.34,.22),Cream);break;
            case SkinKind.Orbit:
                // The tiny courier follows the visible front arc of the orbit.
                double a=Ease(p/.51)*Ease((1-p)/.49);
                m.A=Move(-22*a,3.9*Math.Sin(Math.PI*a)+2*a);
                m.B=Zoom(1+.52*Lift(p,.54,.22),24,4.4);m.Body=Move(y:-1.3*floatUp);break;
            case SkinKind.WingedAce:
                m.Body=Move(y:-1.85*floatUp,angle:5*swing,cy:24);
                m.A=Move(y:-2.1*Lift(p,.26,.18));m.B=Move(y:-2.1*Lift(p,.44,.18));
                m.C=Move(y:-2.1*Lift(p,.62,.18));break;
            case SkinKind.WingedHeart:
                m.A=Move(angle:26*swing,cx:8,cy:15);m.B=Move(angle:-26*swing,cx:24,cy:15);
                m.Body=Move(y:-2*floatUp);m.C=Move(y:-1.6*hop);break;
            case SkinKind.HeartRocket:
                m.A=Move(y:-3.5*Lift(p,.26,.2));m.B=Move(y:-3.5*Lift(p,.44,.2));
                m.C=Move(y:-3.5*Lift(p,.62,.2));m.Body=Move(2.1*hop,-1.25*hop,-3*swing);break;
            case SkinKind.LoveLetter:
                m.A=Move(y:-4.3*floatUp,angle:-4*swing,cy:20);
                m.B=Zoom(1+.24*Lift(p,.55,.21),16,21);m.Body=Move(angle:4*swing,cy:25);break;
            case SkinKind.Mango:
                double launch=4.1*Lift(p,.43,.24)-2*Lift(p,.17,.16)-.9*Lift(p,.73,.16);
                m.Body=Move(launch,-launch*.43,-launch*.82);
                m.A=Move(x:-launch*.55,sx:1+.38*hop,cx:10);
                m.B=Zoom(1+.54*Lift(p,.55,.21),25,5);break;
            case SkinKind.Sand:
                m.A=Move(sy:1-.17*Math.Round(4*floatUp),cy:8);
                m.Body=Move(y:-Math.Round(2*Lift(p,.63,.3)));break;
            case SkinKind.Vinyl:
                m.A=Move(1.1*Wave(p,2)*floatUp,-4*Lift(p,.29,.27)-2.4*Lift(p,.70,.24),-10*swing);
                m.Body=Move(sx:1+.06*swing,sy:1-.05*swing,cy:23);break;
            case SkinKind.Cinema:
                m.A=Move(angle:-12*Lift(p,.22,.22)+11*Lift(p,.47,.09)-5*Lift(p,.62,.14),cx:4,cy:10);
                m.Body=Move(y:1.6*Lift(p,.47,.1));m.Light(29,9,3*Lift(p,.49,.12),Gold);break;
            case SkinKind.Express:
                m.A=Move(x:-2.75*Hit(p,.46,.17,.34));
                m.Body=Move(2.7*Lift(p,.27,.23)-2.7*Lift(p,.57,.25),0,3*Pendulum(p,1.5));break;
            case SkinKind.Calico:
                m.A=Move(angle:8*Pendulum(p,3),sy:1+.36*swing,cy:19);
                m.Body=Move(y:-1.45*hop,angle:-8*Lift(p,.31,.30)+3.5*Lift(p,.73,.21),cy:24);break;
            case SkinKind.Honey:
                m.Body=Move(1.85*Wave(p)*floatUp,-2.5*floatUp,2.4*swing);
                m.A=Move(angle:16*Wave(p,4)*floatUp,sy:1-.64*Math.Abs(Wave(p,3))*floatUp,cx:9,cy:13);
                m.B=Zoom(1+.55*Lift(p,.41,.26),25,7);break;
            case SkinKind.Polar:
                m.A=Move(y:3.8*Lift(p,.19,.17)-3.6*Hit(p,.51,.25,.44),angle:-6*floatUp,cy:17);
                m.Light(25,5,3.4*Lift(p,.58,.22),Blue);break;
        }
    }
}
