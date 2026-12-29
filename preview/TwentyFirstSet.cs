// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CC–CF share a reversible coordinate. All placements are evaluated
    // from the current stroke, including a reversal before the list settles.
    private static Point QuietPin(Glide f,int pin,double home)
    {
        double t=f.T,w=f.W,h=f.H;
        Point start=new(w*.5,h*.5+(pin switch{0=>-23,1=>1,_=>24.5}));
        Point seat=pin==0?new(30,29):new(home*f.Zoom,pin==1?f.LiveY:f.DoneY);
        if(f.Mode==Catalog.TypeDrum)
        {
            if(pin==1)
            {
                // Follow the actual scaled heading baseline, including the
                // smaller vertical space available with a single task.
                double rowScale=(f.DoneTop-58)/(f.NativeHeight-159);
                seat.Y=58+21*rowScale;
            }
            double across=Smooth(.009,pin==0?.306:.329,t);
            double along=Smooth(.022,pin==0?.296:.319,t);
            return new(Blend(start.X,seat.X,across),Blend(start.Y,seat.Y,along));
        }
        if(f.Mode==Catalog.WatchHands)
        {
            Point center=new(w*.5,h*.5);
            double reach=Smooth(.006,.266,t),homeward=Smooth(.505,.728,t);
            if(pin==0)return new(Blend(center.X,seat.X,homeward),
                Blend(Blend(start.Y,center.Y,Smooth(.172,.316,t)),seat.Y,Smooth(.424,.651,t)));
            double turn=Smooth(.127,.502,t);
            double angle=pin==1?Math.PI+.688*turn:1.14-2.04*turn;
            double radius=Math.Min(w,h)*(pin==1?.297:.347);
            Point tip=new(center.X+radius*Math.Cos(angle),center.Y+radius*Math.Sin(angle));
            Point from=start+(tip-start)*reach;
            double drop=Smooth(pin==1?.51:.468,pin==1?.722:.774,t);
            // Route the long hand outwards as it travels to the lower section.
            return new(Blend(from.X,seat.X,drop)+(pin==2?41:0)*Math.Sin(Math.PI*drop),
                Blend(from.Y,seat.Y,drop));
        }
        if(f.Mode==Catalog.LogoCradle)
        {
            if(pin==0)
            {
                double x=Blend(w*.5,seat.X,Smooth(.384,.718,t));
                double y=Blend(start.Y,9,Smooth(.047,.37,t));
                return new(x,Blend(y,seat.Y,Smooth(.478,.725,t)));
            }
            double spread=Smooth(.007,.312,t),rise=Smooth(.126,.36,t);
            Point at=new(Blend(start.X,w*(pin==1?.337:.876),spread),Blend(start.Y,h*.638,rise));
            return at+(seat-at)*Smooth(pin==1?.449:.479,pin==1?.684:.714,t);
        }
        double side=pin==1?-1:pin==2?1:0;
        double xArc=w*(.5+side*.335),yArc=pin==0?.684:.498;
        double expand=Smooth(.002,.334,t),lift=Smooth(.146,.386,t);
        Point mid=new(Blend(start.X,xArc,expand),Blend(start.Y,h*yArc,lift));
        double rest=Smooth(.417,pin==0?.699:pin==1?.73:.765,t);
        double yRest=Smooth(pin==0?.403:.495,pin==0?.66:.736,t);
        return new(Blend(mid.X,seat.X,rest),Blend(mid.Y,seat.Y,yRest));
    }

    private static void DrawQuietPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        if(f.T==0||f.T>=.951)
        {
            d.Shadow(0,0,f.W,f.H,f.Radius);
            d.Clip(0,0,f.W,f.H,f.Radius);
            Surface(d,skin,f.W,f.H,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();Border(d,skin,f.W,f.H,f.Radius);
            return;
        }
        switch(f.Mode)
        {
            case Catalog.Catenary:HangingArc(d,s,skin,p,f,hover,time);break;
            case Catalog.WatchHands:WatchFace(d,s,skin,p,f,hover,time);break;
            case Catalog.LogoCradle:CradlePanel(d,s,skin,p,f,hover,time);break;
            case Catalog.TypeDrum:RollingList(d,s,skin,p,f,hover,time);break;
        }
    }

    private static void QuietShade(DrawingContext d,Glide f,Geometry shell,double k)
    {
        double a=Smooth(.003,.43,k);
        if(a<1){d.Alpha(1-a);d.Shadow(0,0,f.W,f.H,f.Radius);d.Pop();}
        if(a>0){d.Alpha(a);CastSilhouette(d,shell,4+2*k);d.Pop();}
    }

    private static void QuietEdge(DrawingContext d,int skin,Glide f,Geometry shell,double k)
    {
        double a=Smooth(.002,.071,k);
        if(a>0)
        {
            string rim=skin switch{2=>"#566E67",3=>"#C3B7A5",4=>"#9CE1DEFF",_=>"#F4FFFFFF"};
            d.Alpha(a);d.DrawGeometry(null,Edge(rim,1.18),shell);d.Pop();
        }
        if(a<1){d.Alpha(1-a);Border(d,skin,f.W,f.H,f.Radius);d.Pop();}
    }

    private static void QuietContent(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T;
        double label=f.Mode switch
        {
            Catalog.LogoCradle=>Smooth(.276,.386,t),
            Catalog.Catenary=>Smooth(.589,.708,t),
            _=>Smooth(.632,.731,t)
        };
        double title=Smooth(.579,.737,t),body=Smooth(f.Mode==Catalog.LogoCradle?.695:.72,.879,t);
        // Leave the labels attached to the two moving counters until the
        // matching section has appeared in the live layout.
        var current=f.Badge(false,RestingBadge(skin,false));
        double clear=Smooth(-9,0,current.X-RestingBadge(skin,false)*f.Zoom);
        StatusWord(d,f,skin,p,false,clear*label*(1-body),current);
        StatusWord(d,f,skin,p,true,label*(1-Smooth(.147,1,body)),f.Badge(true,RestingBadge(skin,true)));
        if(title>0)
        {
            var at=f.Logo;
            d.At(at.X-30,at.Y-29);
            Heading(d,skin,f.W,hover,title,Smooth(.732,.855,t));
            d.Pop();
        }
        EmergingText(d,s,skin,p,f,hover,time,0,body);
    }

    // CC. Both lips of the hanging strip stretch between the same high points.
    private static void HangingArc(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        double k=Smooth(.025,.387,t)*(1-Smooth(.402,.75,t));
        double sag=Math.Min(62,h*.448)*k;
        Point Curve(double x,double y)
        {
            double u=2*x/w-1;
            double hanging=(Math.Cosh(1.33)-Math.Cosh(1.33*u))/(Math.Cosh(1.33)-1);
            return new(x,y*(1-sag/h)+sag*hanging*(.793+.207*y/h));
        }
        var shell=ProjectedOutline(w,h,f.Radius,Curve);
        QuietShade(d,f,shell,k);
        d.PushClip(shell);
        Surface(d,skin,w,h,time,Smooth(.696,.869,t));
        if(k>0)
        {
            d.Alpha(k*(skin==1?1:.58));
            d.Box(0,0,w,h,0,Alloy(new(0,.5),new(1,.5),
                (0,"#365381B4"),(.128,"#54FFFFFF"),(.413,"#0C749FE1"),
                (.728,"#047EBFF0"),(.88,"#6AFFFFFF"),(1,"#2F5579B5")));
            d.DrawEllipse(Glow("#87FFFFFF"),null,new(w*.48,h*.55),w*.54,h*.37);
            d.Pop();
        }
        QuietContent(d,s,skin,p,f,hover,time);
        SeventeenthPins(d,s,skin,p,f);
        d.Pop();QuietEdge(d,skin,f,shell,k);
    }

    // CD. The tips are the two actual count badges. The dial is etched into
    // the panel surface and follows the outline as its corners open out.
    private static void WatchFace(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        double dial=Smooth(.074,.348,t)*(1-Smooth(.428,.72,t));
        double r=Blend(f.Radius,Math.Min(w,h)*.45,dial);
        d.Shadow(0,0,w,h,r);d.Clip(0,0,w,h,r);
        Surface(d,skin,w,h,time,Smooth(.691,.859,t));
        double k=Smooth(.171,.304,t)*(1-Smooth(.471,.612,t));
        if(k>0)
        {
            double x=w*.5,y=h*.5,length=Math.Min(x,y)*.879;
            d.Alpha(k);
            for(int i=0;i<12;i++)
            {
                double a=i*Math.PI/6;
                var (sin,cos)=Math.SinCos(a);
                double stem=i%3==0?8:3;
                d.Alpha(i%3==0?.65:.43);
                d.Line(x+(length-stem)*cos,y+(length-stem)*sin,
                    x+length*cos,y+length*sin,p.Sub,i%3==0?1.75:1.34);
                d.Pop();
            }
            for(int i=0;i<2;i++)
            {
                var end=f.Badge(i==1,RestingBadge(skin,i==1));
                var from=f.Logo;
                d.Alpha(.77);
                d.Line(from.X,from.Y,end.X,end.Y,i==0?p.Action:p.Done,i==0?2.25:1.47);
                d.Pop();
            }
            d.Pop();
        }
        QuietContent(d,s,skin,p,f,hover,time);
        SeventeenthPins(d,s,skin,p,f);
        d.Pop();Border(d,skin,w,h,r);
    }

    // CE. A rounded cut into the top edge exposes the real backdrop.
    // The mark travels in that opening, then rests inside the title bar.
    private static void CradlePanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double w=f.W,h=f.H,t=f.T,x0=f.Logo.X;
        double k=Smooth(.102,.361,t)*(1-Smooth(.447,.704,t));
        double width=Math.Min(57,Math.Min(x0,w-x0)-f.Radius);
        double depth=47*k;
        Point Lip(double x,double y)
        {
            double u=Math.Min(1,Math.Abs(x-x0)/Math.Max(1,width));
            double bowl=.5+.5*Math.Cos(Math.PI*u);
            return new(x,y+depth*bowl*(1-y/h));
        }
        var shell=ProjectedOutline(w,h,f.Radius,Lip);
        QuietShade(d,f,shell,k);
        d.PushClip(shell);
        Surface(d,skin,w,h,time,Smooth(.694,.851,t));
        d.Alpha(k);
        d.DrawEllipse(Glow(skin==1?"#3F668AEF":"#29AEC4FF"),null,new(x0,depth-1),64,34);
        d.Pop();
        QuietContent(d,s,skin,p,f,hover,time);
        d.Pop();QuietEdge(d,skin,f,shell,k);
        if(k>0)
        {
            d.Alpha(k);
            d.DrawEllipse(Glow("#6811265B"),null,new(x0,f.Logo.Y+4),29,23);
            if(skin==4)d.Box(x0-14,f.Logo.Y-14,28,28,11,"#AD353276");
            d.Pop();
        }
        SeventeenthPins(d,s,skin,p,f);
    }

    private static void QuietRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double a=1-q,dir=fromTop?-1:1;
        d.Alpha(Smooth(.022,.827,q));
        if(mode==Catalog.Catenary)d.At(hand*6*a,dir*8*a);
        else if(mode==Catalog.WatchHands)d.PushTransform(new RotateTransform(dir*hand*4*a,150,27));
        else if(mode==Catalog.LogoCradle)d.At(0,-11*a);
        else d.PushTransform(new ScaleTransform(1-.057*a,1-.35*a,150,fromTop?46:8));
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }
}
