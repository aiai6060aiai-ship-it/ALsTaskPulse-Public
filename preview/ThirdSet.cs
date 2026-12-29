// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;
internal static partial class PanelArt
{
    private static void DrawThirdSet(DrawingContext d,Pose s,int skin,Rect r,double cx,double cy,
        bool left,int hover,double time)
    {
        // Each entrance has its own staging. The settled page, controls and task
        // positions are shared so that switching a preset never changes the layout.
        double x=Math.Clamp(s.X.Value,0,1);
        double w=r.Width,h=r.Height;
        double radius=Palette.All[skin].Radius;
        double visible=s.Mode switch
        {
            Catalog.Float=>Smooth(.10,.63,x),
            Catalog.Deck=>Smooth(.065,.22,s.Y.Value),
            Catalog.Focus=>Smooth(.02,.29,x),
            _=>Smooth(.035,.21,s.Y.Value)
        };
        if(visible<1&&s.Mode!=Catalog.Focus)
        {
            double hide=Smooth(0,.58,visible);
            d.Alpha(1-hide);
            d.At(cx+(left?-159:117),cy-42);
            d.PushTransform(new ScaleTransform(1-.18*hide,1-.18*hide,21,42));
            d.Shadow(0,0,42,84,15);
            d.Clip(0,0,42,84,15);
            Handle(d,s,skin,42,84,time,1-Smooth(.00,.095,visible));
            d.Pop();
            Border(d,skin,42,84,15);
            d.Pop();d.Pop();d.Pop();
        }
        if(visible<=0&&s.Mode!=Catalog.Focus)return;
        switch(s.Mode)
        {
            case Catalog.Float:
                d.Alpha(visible);
                d.At(r.X,r.Y);
                var scale=w/300;
                d.PushTransform(new ScaleTransform(scale,scale));
                SheetFace(d,s,skin,left,hover,time);
                d.Pop();d.Pop();d.Pop();
                break;
            case Catalog.Deck:
                d.Alpha(visible);
                CardDeck(d,s,skin,r,cy,left,hover,time);
                d.Pop();
                break;
            case Catalog.Focus:
                d.At(r.X,r.Y);
                QuickLook(d,s,skin,w,h,visible,left,hover,time);
                d.Pop();
                break;
            case Catalog.Wave:
                d.Alpha(visible);
                d.At(r.X,r.Y);
                Illuminate(d,s,skin,w,h,radius,left,hover,time);
                d.Pop();d.Pop();
                break;
        }
    }

    private static void SheetFace(DrawingContext d,Pose s,int skin,bool left,int hover,double time)
    {
        double radius=Palette.All[skin].Radius;
        d.Shadow(0,0,300,s.FullHeight,radius);
        d.Clip(0,0,300,s.FullHeight,radius);
        Page(d,s,skin,left,hover,time);
        d.Pop();
        Border(d,skin,300,s.FullHeight,radius);
    }

    // A deck consists of actual pieces of the list, drawn back to front. The
    // final frame uses the continuous sheet, including its dividers and footer.
    private static void CardDeck(DrawingContext d,Pose s,int skin,Rect r,double cy,bool left,int hover,double time)
    {
        double q=Math.Clamp(s.Y.Value,0,1);
        double merge=Smooth(.79,.947,q);
        double top=cy-s.FullHeight*.5;
        if(merge>=1)
        {
            d.At(r.X,top);
            SheetFace(d,s,skin,left,hover,time);
            d.Pop();return;
        }
        double split=Smooth(.13,.687,q);
        double shell=Smooth(.74,.895,q);
        double mid=r.X+r.Width*.5;
        var p=Palette.All[skin];
        var page=new DrawingGroup();
        using(var face=page.Open())Page(face,s,skin,left,hover,time);
        if(shell>0)
        {
            d.Alpha(shell);
            d.At(r.X,top);
            d.Shadow(0,0,300,s.FullHeight,p.Radius);
            d.Clip(0,0,300,s.FullHeight,p.Radius);
            d.DrawDrawing(page);
            d.Pop();
            Border(d,skin,300,s.FullHeight,p.Radius);
            d.Pop();d.Pop();
        }
        double count=s.LiveHeight/54;
        double stackTop=cy-29-(count+1)*5;
        double spacing=Smooth(.535,.74,q);
        double baseScale=r.Width/300;
        void Card(double start,double height,int order)
        {
            double depth=order/Math.Max(2,count+1);
            double release=Smooth(.02*depth,1,split);
            double scale=baseScale*(1-.15*depth*(1-release));
            double shift=(left?-1:1)*6*(1-release)*depth;
            double center=stackTop+10*order+29;
            double stacked=cy+(order-(count+1)*.5)*63;
            double target=stacked+(top+start+height*.5-stacked)*spacing;
            center+=(target-center)*release;
            double radius=Math.Min(17,height*.5);
            d.At(mid+shift,center);
            d.PushTransform(new ScaleTransform(scale,scale));
            d.At(-150,-height*.5);
            d.Alpha(1-merge);
            d.Shadow(0,0,300,height,radius,7);
            d.Clip(0,0,300,height,radius);
            d.At(0,-start);
            double ink=order==0?1:Smooth(.63,.86,release);
            if(ink<1)Surface(d,skin,300,s.FullHeight,time);
            d.Alpha(ink);
            d.DrawDrawing(page);
            d.Pop();d.Pop();d.Pop();
            Border(d,skin,300,height,radius);
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
        int rows=(int)Math.Ceiling(count);
        Card(94+s.LiveHeight+s.FoldHeight+42,54,rows+1);
        for(int i=rows-1;i>=0;i--)
        {
            double portion=Math.Min(54,s.LiveHeight-i*54);
            if(portion<2)continue;
            Card(94+i*54,portion,i+1);
        }
        Card(0,58,0);
    }

    // The first visible task is a stable reference. The top and bottom of the
    // page grow away from it, without squeezing the text into the short band.
    private static void QuickLook(DrawingContext d,Pose s,int skin,double w,double h,double visible,bool left,int hover,double time)
    {
        double split=s.HeightProgress;
        double radius=15+(Palette.All[skin].Radius-15)*s.WidthProgress;
        double card=Smooth(260,299,w);
        d.Shadow(0,0,w,h,radius);
        d.Clip(0,0,w,h,radius);
        if(card<1)
        {
            Surface(d,skin,w,h,time);
            double size=24+6*visible;
            double mx=21+11*visible,my=19+15*visible;
            d.Alpha(1-card);
            Mark(d,skin,mx-size/2,my-size/2,size);
            d.Pop();
            Counter(d,Palette.All[skin],skin,s.Target.Count,w,1-Smooth(0,.08,s.WidthProgress));
        }
        if(card>0)
        {
            d.Alpha(card);
            d.At(0,-87*(1-split));
            Surface(d,skin,300,s.FullHeight,time);
            double rest=Smooth(.82,.98,split);
            d.Alpha(rest);
            Heading(d,skin,300,hover,1,1);
            Mark(d,skin,15,14,30);
            d.Pop();
            DrawContent(d,skin,Palette.All[skin],s,hover,time,left);
            d.Pop();d.Pop();
        }
        d.Pop();
        Border(d,skin,w,h,radius);
    }

    // The wave lights one fixed layout from the dock. A feathered boundary
    // keeps the reveal soft even on the high-contrast skins.
    private static void Illuminate(DrawingContext d,Pose s,int skin,double w,double h,double radius,bool left,int hover,double time)
    {
        var p=Palette.All[skin];
        double t=Smooth(.10,.965,s.Y.Value);
        if(t>=1&&w==300&&h==s.FullHeight)
        {
            SheetFace(d,s,skin,left,hover,time);
            return;
        }
        double x=left?21:w-21,y=h*.5;
        double far=Math.Sqrt((w-21)*(w-21)+y*y);
        double front=15+(far+44)*t;
        var origin=new Point(x,y);
        double pulse=Smooth(.02,.24,t)*(1-Smooth(.67,.96,t));
        d.Alpha(.4+.6*t);
        d.Shadow(0,0,w,h,radius);
        d.Pop();
        d.Clip(0,0,w,h,radius);
        d.Alpha(.28+.40*t);
        Surface(d,skin,w,h,time);
        d.Pop();
        if(w>270)
        {
            d.Alpha(.21*Smooth(270,300,w));
            d.At(left?0:w-300,(h-s.FullHeight)/2);
            Page(d,s,skin,left,hover,time);
            d.Pop();d.Pop();
        }
        double size=front+26;
        var mask=new RadialGradientBrush
        {
            MappingMode=BrushMappingMode.Absolute,Center=origin,GradientOrigin=origin,
            RadiusX=size,RadiusY=size
        };
        mask.GradientStops.Add(new(Colors.Black,Math.Max(0,1-52/size)));
        mask.GradientStops.Add(new(Colors.Transparent,1));
        d.PushOpacityMask(mask);
        d.At(left?0:w-300,(h-s.FullHeight)/2);
        Page(d,s,skin,left,hover,time);
        d.Pop();d.Pop();
        string line=p.Action;
        foreach(var (width,alpha) in new[]{(32d,.035),(15d,.06),(6d,.10),(1.6,.58)})
        {
            d.Alpha(pulse*alpha);
            d.DrawEllipse(null,Edge(line,width),origin,front,front);
            d.Pop();
        }
        d.Alpha(.22*pulse);
        double echo=front+17;
        d.DrawEllipse(null,Edge(line,1),origin,echo,echo);
        d.Pop();
        d.Pop();
        d.Alpha(.45+.55*t);
        Border(d,skin,w,h,radius);
        d.Pop();
    }

    private static void MovingRow(DrawingContext d,Pose s,int skin,Palette p,int id,int slot,bool hover,
        double time,double top,double visible,bool left)
    {
        if(visible<.01)return;
        if(visible>=53.999&&s.HeightProgress>=1&&Math.Abs(s.ListMotion)<.0001)
        {
            d.At(0,94+top);
            Row(d,skin,p,id,slot,hover,time,0);
            d.Pop();
            return;
        }
        double arrival=Smooth(4,54,visible);
        double opacity=Smooth(10,49,visible);
        double y=94+Math.Max(0,top);
        double shift=0,scale=1;
        if(s.Mode==Catalog.Float)shift=(1-arrival)*12;
        if(s.Mode==Catalog.Deck)scale=.82+.18*arrival;
        if(s.Mode==Catalog.Focus&&slot!=0)opacity*=FocusExposure(s,y,visible);
        if(opacity<.001)return;
        d.Clip(10,y,280,visible);
        d.Alpha(opacity);
        d.At(0,y+(visible-54)*.5+shift);
        if(s.Mode==Catalog.Deck)
            d.PushTransform(new ScaleTransform(scale,scale,150,27));
        if(s.Mode==Catalog.Focus&&slot==0)
        {
            double accent=Math.Abs(s.ListMotion)*.15+(1-s.HeightProgress)*.075;
            d.Alpha(accent);
            d.Box(10,0,280,54,14,p.Action);
            d.Pop();
        }
        if(s.Mode==Catalog.Wave)
        {
            double energy=Math.Abs(s.ListMotion);
            double strength=energy*(slot==0?.26:.09)+.28*(1-arrival);
            if(strength>.002)
            {
                d.Alpha(strength);
                double pos=left?0:300;
                d.DrawEllipse(Glow(p.Action),null,new(pos,27),400*(1-energy*.7),45);
                d.Pop();
            }
        }
        Row(d,skin,p,id,slot,hover,time,0);
        if(s.Mode==Catalog.Deck)d.Pop();
        d.Pop();d.Pop();d.Pop();
    }
    private static double FocusExposure(Pose s,double y,double height)
    {
        if(s.Mode!=Catalog.Focus||s.HeightProgress==1)return 1;
        double top=87*(1-s.HeightProgress);
        return Smooth(.64,1,Math.Min((y+height-top)/height,(top+s.BodyHeight-y)/height));
    }
}
