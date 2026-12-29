// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    // An authorization request remains locked. A moving key, a rattling
    // shackle or a gauge asks for attention without suggesting consent.
    private static void Permission(ref Pose m,SkinKind kind,double p)
    {
        double h=Hit(p),f=Lift(p,.5,.5),s=Pendulum(p);
        switch(kind)
        {
            case SkinKind.Cloud:
                m.Body=Move(sx:1+.09*h,sy:1-.09*h,cy:25);
                m.B=Zoom(1+.32*Lift(p,.58,.28),16,15);
                m.Light(20,8,3.7*Lift(p,.64,.26),White);break;
            case SkinKind.Jade:
                m.B=Move(y:p is >.18 and <.48?-1.5:0,sx:1-.45*Lift(p,.56,.22),cy:20);
                m.Light(6+20*Ease(p),15,1.75*f,White,true);break;
            case SkinKind.Ink:
                m.Body=Move(y:-4*Lift(p,.25,.24)+1.15*Lift(p,.51,.09),angle:-6*h,cy:26);
                m.A=Move(y:4*Lift(p,.25,.24),sx:1+.24*Lift(p,.54,.23));break;
            case SkinKind.Silver:
                m.A=Move(angle:108*Lift(p,.35,.34)-33*Lift(p,.72,.23),cy:20.5);
                m.Body=Move(x:.7*Lift(p,.64,.16));break;
            case SkinKind.Carbon:
                m.B=Move(angle:32*Lift(p,.28,.25)-17*Lift(p,.62,.26),cy:18.5);
                double rad=Math.Tau*(.72*Ease(p)-.42);
                m.Light(16+9*Math.Cos(rad),19+9*Math.Sin(rad),1.75*f,Cream,true);break;
            case SkinKind.Robot:
                m.A=Move(y:-1.2*Lift(p,.22,.2));m.B=Move(x:2.1*Pendulum(p,1.5));
                m.Light(26,12,3.8*Lift(p,.53,.28),White);break;
            case SkinKind.Orbit:
                m.C=Move(angle:21*Wave(p)*f,cy:18);
                m.Body=Move(y:-1.8*f);m.B=Zoom(1+.17*Lift(p,.54),16,18);break;
            case SkinKind.WingedAce:
                m.Body=Move(angle:6*s,cy:22);m.A=Move(y:1.7*h);
                m.B=Zoom(1+.24*f,16,20);break;
            case SkinKind.WingedHeart:
                m.Body=Zoom(1+.09*h+.055*Lift(p,.57,.14));m.B=Zoom(1+.22*f,16,18.4);break;
            case SkinKind.HeartRocket:
                m.Body=Move(y:-1.9*h,angle:9*s);m.A=Move(y:1.2*f);break;
            case SkinKind.LoveLetter:
                m.A=Move(y:1.7*Lift(p,.38,.22));m.B=Move(angle:22*s,cy:20);
                m.Body=Move(x:1.1*s);break;
            case SkinKind.Mango:
                m.Body=Move(-2.8*Lift(p,.22,.2)+1.3*Lift(p,.49,.2),0,-2*s);
                m.C=Move(sx:1-.45*Lift(p,.56,.31));m.A=Move(y:1.9*Lift(p,.45,.18));break;
            case SkinKind.Sand:
                m.A=Move(y:-Math.Round(2*Lift(p,.29,.25)));
                m.B=Move(y:Math.Round(2*Lift(p,.54,.20)));m.Body=Move(x:Math.Round(s));break;
            case SkinKind.Vinyl:
                m.B=Move(angle:50*Lift(p,.38,.37)-13*Lift(p,.73,.2),cy:19);
                m.Light(16+8*Math.Sin(p*Math.Tau),19-8*Math.Cos(p*Math.Tau),1.45*f,Cream,true);break;
            case SkinKind.Cinema:
                m.B=Move(sy:1-.6*Lift(p,.26,.20)-.38*Lift(p,.64,.19),cy:20);
                m.A=Move(y:-1.25*h);m.Light(11,14,2.8*Lift(p,.48,.28),White);break;
            case SkinKind.Express:
                m.Body=Move(2.6*h-1.8*Lift(p,.57,.18),-.55*s,0);
                m.B=Move(angle:13*s,cy:20);m.A=Move(x:-1.3*h);break;
            case SkinKind.Calico:
                m.Body=Move(angle:7.5*Pendulum(p,1.45),cy:6);
                m.A=Move(angle:-6*s,cy:8);m.B=Zoom(1+.19*Lift(p,.43),16,20);break;
            case SkinKind.Honey:
                m.Body=Move(1.3*Wave(p,3)*f,-1.6*f,3.3*Wave(p)*f);
                m.B=Move(sy:1+.26*Lift(p,.64,.24),cy:19);break;
            case SkinKind.Polar:
                m.Body=Move(y:-2.2*h,angle:3.25*s,cy:27);
                m.A=Move(y:2.2*Lift(p,.46,.2));m.Light(7+17*Ease(p),15,2.5*f,White);break;
            case SkinKind.Knight:
                m.A=Move(x:1.08*Pendulum(p,3),y:-1.25*h+1.32*Lift(p,.41,.14));
                m.Body=Move(y:1.15*Lift(p,.45,.15),angle:3*Pendulum(p,2.5),cy:10);
                m.Light(8,17,2.9*Lift(p,.63,.19),Cream);break;
            case SkinKind.Jester:
                m.Body=Move(angle:10.5*s,cy:6);
                m.B=Move(angle:-22*Pendulum(p,1.45),cy:18);m.A=Move(y:-1.3*h);break;
            case SkinKind.Lion:
                m.C=Move(y:-2.35*Lift(p,.33,.26),sx:1+.2*h,cx:16,cy:9);
                m.B=Zoom(1+.32*Lift(p,.63,.25),16,20);
                m.Light(18,6,3.8*Lift(p,.4,.27),Cream);break;
            case SkinKind.Wizard:
                m.Body=Move(y:-2.1*f,angle:-17*Wave(p)*f,cx:9,cy:25);
                m.A=Move(angle:90*Ease(p),sx:1+.41*f,sy:1+.41*f,cy:8);
                m.Light(22-12*p,5+17*p,3.2*f,Gold);break;
            case SkinKind.Ghost:
                m.A=Move(y:-2.2*f);m.B=Move(y:-2*f,sx:1+.24*f,sy:1+.21*f,cy:19);
                m.Light(16,20-6*p,2.6*f,White);break;
            case SkinKind.RoyalSeal:
                m.Body=Move(2*h,-1.6*h,17*Lift(p,.36,.33)-6*Lift(p,.69,.25),cx:8,cy:25);
                m.A=Zoom(1+.26*Lift(p,.45),16,9);m.Light(24,11,3.8*Lift(p,.73,.2),Cream);break;
        }
    }
    private static void Failure(ref Pose m,SkinKind kind,double p)
    {
        double h=Hit(p,.26,.20,.67),s=Pendulum(p,2.4),f=Lift(p,.49,.49);
        switch(kind)
        {
            case SkinKind.Cloud:
                m.C=Move(y:-4*h+1.2*Lift(p,.51,.14));
                m.Body=Move(sx:1+.08*Lift(p,.51,.18),sy:1-.11*Lift(p,.51,.18),cy:26);break;
            case SkinKind.Jade:
                m.A=Move(x:Math.Round(2.5*s),sx:1-.34*h);
                m.Body=Move(sx:1-.16*Lift(p,.53,.25));break;
            case SkinKind.Ink:
                m.A=Move(sx:1-.48*h,sy:1-.45*h,cx:26,cy:6);
                m.Body=Move(angle:3.5*s);break;
            case SkinKind.Silver:
                m.C=Move(angle:18*s,cy:23);m.Body=Move(y:-1.25*h);break;
            case SkinKind.Carbon:
                m.A=Move(angle:-30*Ease(p));m.C=Move(sx:1+.23*h,sy:1+.30*h);break;
            case SkinKind.Robot:
                m.Body=Move(y:2.6*h,angle:7*h-4*Lift(p,.74,.2),cy:24);
                m.Light(16,4,3*Lift(p,.15,.14),Red,true);break;
            case SkinKind.Orbit:
                m.A=Move(-3.4*h,3.4*h,sx:1-.3*h,sy:1-.3*h,cx:14,cy:16);
                m.Body=Move(-2.45*h,2*h,-8*h);break;
            case SkinKind.WingedAce:
                m.Body=Move(x:1.9*s,y:1.6*h,angle:8*s,cy:23);
                m.A=Zoom(1+.17*f,16,16);break;
            case SkinKind.WingedHeart:
                m.Body=Move(y:2.8*h,angle:-6*s);m.A=Move(angle:-29*f,cx:8,cy:15);
                m.B=Move(angle:29*f,cx:24,cy:15);m.C=Move(sx:1+.47*h);break;
            case SkinKind.HeartRocket:
                m.Body=Move(x:1.5*s,y:1.4*h,angle:-13*h+6*s);m.A=Zoom(1+.3*f);break;
            case SkinKind.LoveLetter:
                m.A=Move(y:-2.4*h,sx:1+.16*f,sy:1+.16*f,cx:23,cy:22);
                m.Body=Move(x:2.4*s,angle:5*s,cy:24);break;
            case SkinKind.Mango:
                m.Body=Move(y:-2.8*h+1.5*Lift(p,.59,.12),angle:-5*s,cy:26);
                m.A=m.C=Zoom(1+.22*Lift(p,.57,.36),23,21);break;
            case SkinKind.Sand:
                m.A=Zoom(1-.17*Math.Round(3*Lift(p,.29,.25)));m.Body=Move(x:Math.Round(1.8*s));break;
            case SkinKind.Vinyl:
                m.Body=Move(angle:22*h-8*Lift(p,.51,.24));
                m.A=Move(angle:-30*h);break;
            case SkinKind.Cinema:
                m.Body=Move(y:2*Math.Round(s),angle:3*s);m.A=Zoom(1+.30*f);break;
            case SkinKind.Express:
                m.Body=Move(angle:7.4*s,cy:29);m.A=Zoom(1+.29*h,16,14);break;
            case SkinKind.Calico:
                m.Body=Move(y:1.75*h,angle:4.2*Pendulum(p,1.2),cy:25);
                m.A=Move(sx:1+.18*h,sy:1+.57*Lift(p,.35),cy:21);break;
            case SkinKind.Honey:
                m.Body=Move(angle:-7*Wave(p)*f);m.C=Move(y:1.8*s,sy:1+.2*h);break;
            case SkinKind.Polar:
                m.Body=Move(-2*h,-h,5*s);m.A=Zoom(1+.26*Lift(p,.49,.36),22,21);break;
            case SkinKind.Knight:
                m.A=Move(-1.65*h,1.6*h,-6.5*h,cx:11,cy:20);
                m.B=Move(1.65*h,-.65*h,6*h,cx:21,cy:20);
                m.Light(16,12,3.15*Lift(p,.21,.16),Gold);break;
            case SkinKind.Jester:
                m.A=Move(-2.5*f,1.1*f,-17*f,cy:25);m.Body=Move(angle:6*h,cy:24);break;
            case SkinKind.Lion:
                m.A=Move(y:1.4*h,angle:8*h,skew:6*s,cx:8);break;
            case SkinKind.Wizard:
                m.B=Move(y:-2.6*h,angle:10*s,cy:4);m.A=Move(skew:11*s);
                m.C=Move(2.5*f,-5*f);m.Body=Move(angle:-4*s);break;
            case SkinKind.Ghost:
                m.A=Move(sx:1+.6*h,sy:1+.44*f,cy:21);m.Body=Move(y:-2*f,sy:1+.06*f);break;
            case SkinKind.RoyalSeal:
                m.A=Move(angle:12*s,cy:19);m.B=Move(angle:15*s,cy:14);
                m.Body=Move(y:1.75*Lift(p,.41,.17),sx:1+.075*h,sy:1-.09*h);break;
        }
    }
    private static void Success(ref Pose m,SkinKind kind,double p)
    {
        double h=Hit(p,.32,.25,.57),bounce=Lift(p,.6,.19),s=Pendulum(p,1.5),f=Lift(p,.5,.5);
        switch(kind)
        {
            case SkinKind.Cloud:
                m.C=Move(y:-3*h,angle:-8*s,sx:1+.17*h,sy:1+.17*h);
                m.Body=Zoom(1+.075*bounce);break;
            case SkinKind.Jade:
                m.C=Move(x:Math.Round(2*s),sx:1-.35*h,cx:22);m.Light(7+18*p,25,1.5*f,Mint,true);break;
            case SkinKind.Ink:
                m.Body=Move(y:-2.8*h+1.25*bounce,angle:6*h,sx:1+.12*h,sy:1+.12*h-.12*bounce);break;
            case SkinKind.Silver:
                m.Body=Move(angle:20*h);m.C=Move(angle:-25*h);break;
            case SkinKind.Carbon:
                m.A=Move(angle:30*Ease(p));m.C=Zoom(1+.21*h);break;
            case SkinKind.Robot:
                m.Body=Move(y:-2.6*h,angle:4*s,sy:1-.13*bounce,cy:26);
                m.Light(16,3,3.8*Lift(p,.66,.22),Gold);break;
            case SkinKind.Orbit:
                m.Body=Move(angle:18*s,sx:1+.13*h,sy:1+.13*h);
                m.Light(22+4*p,8-4*p,3.6*Lift(p,.47),Gold);break;
            case SkinKind.WingedAce:
                m.Body=Move(y:-1.7*h+.7*bounce,angle:4*s,sx:1+.055*h,sy:1-.055*bounce);
                m.Light(24,6,3.2*Lift(p,.59,.24),Gold);break;
            case SkinKind.WingedHeart:
                m.Body=Move(y:-3*h-.9*bounce,sx:1+.075*h,sy:1+.12*h);break;
            case SkinKind.HeartRocket:
                m.Body=Move(y:-1.65*h,angle:11*s,sx:1+.08*h,sy:1+.08*h);
                m.Light(25,6,3.1*Lift(p,.65,.22),Gold);break;
            case SkinKind.LoveLetter:
                m.Body=Move(y:-3.1*h+1.3*bounce,angle:-6*h,sx:1+.08*bounce,sy:1-.14*bounce,cy:26);break;
            case SkinKind.Mango:
                m.Body=Move(3.7*h-1.8*bounce,-.75*h,0,1+.07*h,1-.04*h);break;
            case SkinKind.Sand:
                m.Body=Move(x:Math.Round(2*h),y:-Math.Round(4*h)+Math.Round(bounce));break;
            case SkinKind.Vinyl:
                m.Body=Move(angle:-22*h+6*bounce);m.Light(15+10*Wave(p),16-10*Math.Cos(Math.Tau*p),2.6*f,Gold);break;
            case SkinKind.Cinema:
                m.Body=Move(angle:-10*h+4*bounce,sx:1+.15*h,sy:1-.09*h);break;
            case SkinKind.Express:
                m.Body=Move(x:3.2*h-1.3*bounce,sx:1-.18*h,sy:1+.09*h);break;
            case SkinKind.Calico:
                m.Body=Move(angle:14*Pendulum(p,2.3),cy:6);break;
            case SkinKind.Honey:
                m.Body=Move(angle:7*s,sx:1-.2*h,sy:1+.1*h);m.Light(22,5,3.6*bounce,Cream);break;
            case SkinKind.Polar:
                m.Body=Move(y:1.7*bounce,angle:-9*h,sx:1+.11*h,sy:1+.11*h-.12*bounce);break;
            case SkinKind.Knight:
                m.Body=Move(y:-1.65*h,angle:3*s,sy:1+.075*h,cy:25);
                m.Light(6+19*Ease(p),9-3*h,4.6*f,White);break;
            case SkinKind.Jester:
                m.Body=Move(y:-2.75*h,angle:15*s,sx:1-.41*h);break;
            case SkinKind.Lion:
                m.Body=Move(angle:8*s,cy:7);m.Light(14+7*p,6,3.8*bounce,Cream);break;
            case SkinKind.Wizard:
                m.Body=Move(y:-2.6*f,angle:-13*s);
                m.Light(16+13*Wave(p),16-13*Math.Cos(p*Math.Tau),3.6*f,Gold);break;
            case SkinKind.Ghost:
                m.Body=Move(y:-3.6*h,sy:1-.12*bounce,cy:29);
                m.Light(16,22-16*p,3.6*f,GhostLight);break;
            case SkinKind.RoyalSeal:
                m.Body=Move(angle:-8*h,sx:1+.12*h+.06*bounce,sy:1+.12*h-.14*bounce);
                m.Light(10+13*p,10,3.2*bounce,Cream);break;
        }
    }
}
