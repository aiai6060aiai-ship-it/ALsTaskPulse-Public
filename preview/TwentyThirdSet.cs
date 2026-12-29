// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CK–CN. Keep the three objects in the compact bar alive through the full
    // stroke, including a change of direction between the two resting poses.
    private static Point StudioPin(Glide f,int index,double home)
    {
        double t=f.T,w=f.W,h=f.H;
        Point seed=new(w*.5,h*.5+(index switch{0=>-23,1=>1,_=>24.5}));
        Point seat=index==0?new(30,29):new(home*f.Zoom,index==1?f.LiveY:f.DoneY);
        if(t==0)return seed;
        if(t>=.925)return seat;
        if(f.Mode==Catalog.QuarterTurn)
        {
            // Coordinates on the long axis of the moving bar.
            double u=Smooth(.004,.409,t);
            double x=index switch{0=>Blend(19,30,u),1=>43+.812*(w-84),_=>66.5+.922*(w-84)};
            double y=Blend(h*.5,30,Smooth(.274,.512,t));
            if(index==0)return new(x,Blend(y,29,Smooth(.49,.739,t)));
            double across=Smooth(index==1?.536:.607,index==1?.743:.817,t);
            double down=Smooth(index==1?.484:.557,index==1?.669:.755,t);
            return new(Blend(x,seat.X,across),Blend(y,Math.Max(y,seat.Y),down));
        }
        if(f.Mode==Catalog.TwinTides)
        {
            double x=index switch{0=>.39,1=>.234,_=>.766};
            double y=index switch{0=>.185,1=>.465,_=>.535};
            Point island=new(Blend(seed.X,w*x,Smooth(.026,.334,t)),Blend(seed.Y,h*y,Smooth(.139,.398,t)));
            double land=Smooth(.447,index==0?.712:index==1?.739:.779,t);
            return island+(seat-island)*land;
        }
        if(index==0)return seed+(seat-seed)*Smooth(.002,.317,t);
        bool wave=f.Mode==Catalog.WaveRows;
        double goalX=wave?w-(index==1?72:29):w*(index==1?.34:.883);
        double goalY=wave?29:h*.763;
        Point summary=new(Blend(seed.X,goalX,Smooth(.028,.338,t)),Blend(seed.Y,goalY,Smooth(.126,.367,t)));
        double horizontal=Smooth(index==1?.512:.605,index==1?.719:.804,t);
        double vertical=Smooth(index==1?.427:.456,index==1?.627:.762,t);
        return new(Blend(summary.X,seat.X,horizontal),Blend(summary.Y,seat.Y,vertical));
    }

    private static void DrawStudioPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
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
            case Catalog.QuarterTurn:TurnBar(d,s,skin,p,f,hover,time);break;
            case Catalog.TwinTides:TidePair(d,s,skin,p,f,hover,time);break;
            case Catalog.WaveRows:RowSignal(d,s,skin,p,f,hover,time);break;
            case Catalog.MirrorLift:MirrorPanel(d,s,skin,p,f,hover,time);break;
        }
    }

    private static void StudioLabels(DrawingContext d,Glide f,int skin,Palette p,double amount,double body)
    {
        if(amount<=0||body>=1)return;
        StatusWord(d,f,skin,p,false,amount*(1-body),f.Badge(false,RestingBadge(skin,false)));
        StatusWord(d,f,skin,p,true,amount*(1-Smooth(.147,1,body)),f.Badge(true,RestingBadge(skin,true)));
    }

    // CK. Rotate the initial 42 by 84 rectangle a quarter turn. The frame
    // for the artwork rotates, but all three foreground marks stay upright.
    private static void TurnBar(DrawingContext d,Pose s,int skin,Palette p,Glide bounds,int hover,double time)
    {
        double t=bounds.T;
        double w=84+216*(bounds.W-42)/258;
        double h=bounds.H-(42-21*Smooth(.003,.375,t))*(1-Smooth(.486,.827,t));
        var f=bounds with{W=w,H=h};
        double angle=90*(1-Smooth(.004,.606,t)),a=angle*Math.PI/180;
        var (sin,cos)=Math.SinCos(a);
        double span=w*cos+h*sin;
        double cx=bounds.W*.5+f.Hand*(span-bounds.W)*.5;
        Point Map(Point point)
        {
            double x=point.X-w*.5,y=point.Y-h*.5;
            return new(cx+x*cos-y*sin,bounds.H*.5+x*sin+y*cos);
        }
        double r=f.Radius+6*Smooth(.05,.38,t)*(1-Smooth(.47,.69,t));
        var rect=new RectangleGeometry(new Rect(-w*.5,-h*.5,w,h),r,r);
        var shadow=new TransformGroup();
        shadow.Children.Add(new RotateTransform(angle));
        shadow.Children.Add(new TranslateTransform(cx,bounds.H*.5));
        rect.Transform=shadow;
        double floating=Smooth(0,.133,t)*(1-Smooth(.5,.726,t));
        if(floating<1)
        {
            d.Alpha(1-floating);
            d.Shadow(cx-bounds.W*.5,0,bounds.W,bounds.H,r);
            d.Pop();
        }
        if(floating>0)
        {
            d.Alpha(floating);CastSilhouette(d,rect,5);d.Pop();
        }
        d.At(cx,bounds.H*.5);
        d.PushTransform(new RotateTransform(angle));
        d.At(-w*.5,-h*.5);
        d.Clip(0,0,w,h,r);
        // The illumination stays fixed in screen space during the turn.
        double height=h*cos+w*sin;
        d.At(w*.5,h*.5);d.PushTransform(new RotateTransform(-angle));
        d.At(-span*.5,-height*.5);
        Surface(d,skin,span,height,time,Smooth(.625,.802,t));
        d.Pop();d.Pop();d.Pop();
        double line=Smooth(.185,.354,t)*(1-Smooth(.433,.568,t));
        if(line>0)
        {
            d.Alpha(line);
            d.Box(59,h*.5-1.2,Math.Max(0,w-163),2.4,1.2,Alloy(new(0,0),new(1,0),
                (0,"#4590AFFF"),(.48,skin==1?"#988AAAF1":"#ADAAB8E6"),(1,"#6335CBA9")));
            d.Pop();
        }
        double title=Smooth(.494,.625,t),body=Smooth(.742,.886,t);
        EmergingText(d,s,skin,p,f,hover,time,title,body);
        StudioLabels(d,f,skin,p,Smooth(.655,.746,t),body);
        double split=1-Smooth(.016,.168,t);
        if(split>0)
        {
            d.Alpha(split);
            double x=(f.Badge(false,68).X+f.Badge(true,106).X)*.5-.25;
            d.Line(x,h*.5-11,x,h*.5+11,p.Line);
            d.Pop();
        }
        d.Pop();Border(d,skin,w,h,r);
        d.Pop();d.Pop();d.Pop();
        UprightPins(d,s,skin,p,f,Map);
    }

    // CL. Two complementary arcs share a single boundary. The visible
    // slit is cut all the way through both surfaces and their shadows.
    private static void TidePair(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        double round=Smooth(.008,.363,t)*(1-Smooth(.421,.786,t));
        double k=Smooth(.154,.35,t)*(1-Smooth(.434,.727,t));
        double r=Blend(f.Radius,Math.Min(w,h)*.5,round);
        var outline=new RectangleGeometry(new(0,0,w,h),r,r);
        Geometry shell=outline;
        Geometry? lower=null;
        if(k>.002)
        {
            double y=Blend(h*.5+12*(1-Smooth(.14,.29,t)),h-105*f.Zoom,Smooth(.49,.753,t));
            double amp=Math.Min(.246*h,58)*k;
            var curve=new StreamGeometry();
            using(var g=curve.Open())
            {
                g.BeginFigure(new(-2,y),true,true);
                g.BezierTo(new(w*.148,y+amp*1.42),new(w*.366,y+amp*1.34),new(w*.5,y),true,true);
                g.BezierTo(new(w*.634,y-amp*1.34),new(w*.852,y-amp*1.42),new(w+2,y),true,true);
                g.LineTo(new(w+2,h+30),false,false);g.LineTo(new(-2,h+30),false,false);
            }
            var slot=curve.GetWidenedPathGeometry(new Pen(Brushes.Black,10*k),.15,ToleranceType.Absolute);
            shell=Geometry.Combine(outline,slot,GeometryCombineMode.Exclude,null,.14,ToleranceType.Absolute);
            lower=curve;
        }
        QuietShade(d,f,shell,k);
        d.PushClip(shell);
        Surface(d,skin,w,h,time,Smooth(.695,.857,t));
        if(lower!=null)
        {
            d.Alpha(k);
            d.Box(0,0,w,h,0,Tint("#2DA0B5FF","#1BFFFFFF",43));
            d.PushClip(lower);
            d.Box(0,0,w,h,0,skin==1?Tint("#FCF4FEFF","#F8BEF2E8",54):Tint("#3323A889","#5D58EACA",63));
            d.DrawEllipse(Glow("#59FFFFFF"),null,new(w*.65,h*.58),w*.54,h*.33);
            d.Pop();d.Pop();
        }
        double body=Smooth(.744,.884,t);
        StudioLabels(d,f,skin,p,Smooth(.668,.765,t),body);
        if(t>.579)
        {
            var at=f.Logo;
            d.At(at.X-30,at.Y-29);
            Heading(d,skin,w,hover,Smooth(.579,.747,t),Smooth(.752,.855,t));
            d.Pop();
        }
        EmergingText(d,s,skin,p,f,hover,time,0,body);
        SeventeenthPins(d,s,skin,p,f);
        d.Pop();
        double edge=Smooth(.005,.115,k);
        if(edge>0){d.Alpha(edge);d.DrawGeometry(null,Edge(skin is 1 or 4?"#EDFFFFFF":p.Line,1.25),shell);d.Pop();}
        if(edge<1){d.Alpha(1-edge);Border(d,skin,w,h,r);d.Pop();}
    }

    private static void StudioRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double a=1-q,dir=fromTop?-1:1;
        d.Alpha(Smooth(.038,.845,q));
        if(mode==Catalog.QuarterTurn)d.PushTransform(new RotateTransform(dir*3.4*a,32,27));
        else if(mode==Catalog.TwinTides)d.At(9*dir*hand*a,6*dir*a);
        else if(mode==Catalog.WaveRows)d.PushTransform(new ScaleTransform(1-.13*a,1,33,27));
        else d.At(0,15*a);
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }
}
