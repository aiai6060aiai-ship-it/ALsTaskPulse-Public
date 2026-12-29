// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CT. Two previews come from the compact control and open into the actual
    // live and unread regions. Keep the small badge on the same sheet.
    private static Point NoteMark(Glide f)
    {
        double t=f.T;
        double x=f.Left?21:f.W-21;
        double y=Blend(f.H*.5-23,f.H*.5,Smooth(.12,.368,t));
        double slide=Smooth(.404,.741,t);
        return new(Blend(x,30,slide),Blend(y,29,Smooth(.416,.687,t))-17*Math.Sin(Math.PI*slide));
    }
    private static Rect NoteFrame(Glide f,bool lower)
    {
        double t=f.T,h=f.H,w=f.W,lag=lower?.064:0;
        double launch=Smooth(.014+lag,.221+lag,t);
        double grow=Smooth(.083+lag,.401+lag*.74,t);
        double join=Smooth(.455,.764,t);
        double gap=76,indent=lower?18:0;
        double near=f.Left?21:w-21;
        double x=Blend(near-16,f.Left?Math.Min(gap,w-32):Math.Min(indent,w-32),launch);
        double y=Blend(h*.5+(lower?24.5:1),lower?h-31:31,Smooth(.134+lag*.45,.254+lag*.6,t));
        double width=Blend(32,Math.Max(32,w-gap-indent),grow);
        double height=Blend(29,62,grow);
        double split=Math.Clamp(f.DoneTop,2,h-2);
        return new Rect(Blend(x,0,join),Blend(y-height*.5,lower?split:0,join),
                        Blend(width,w,join),Blend(height,lower?h-split:split,join));
    }
    private static void DrawNotes(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        Point joint=f.Logo;
        double links=Smooth(.13,.31,t)*(1-Smooth(.445,.593,t));
        double backing=Smooth(.653,.744,t);
        double leaves=1-Smooth(.75,.834,t);
        if(backing>0)
        {
            d.Alpha(backing);d.Shadow(0,0,w,h,f.Radius);
            d.Clip(0,0,w,h,f.Radius);Surface(d,skin,w,h,time,Smooth(.727,.848,t));d.Pop();
            Border(d,skin,w,h,f.Radius);d.Pop();
        }
        for(int i=0;i<2;i++)
        {
            bool lower=i==1;
            var frame=NoteFrame(f,lower);
            double lag=lower?.064:0;
            if(links>0)
            {
                double y=frame.Top+frame.Height*.5;
                Point end=new(f.Left?frame.Left+9:frame.Right-9,y);
                double delta=(end.X-joint.X)*.57;
                var curve=new StreamGeometry();
                using(var g=curve.Open())
                {
                    g.BeginFigure(joint,false,false);
                    g.BezierTo(new(joint.X+delta,joint.Y),new(end.X-delta,y),end,true,true);
                }
                d.Alpha(links);
                d.DrawGeometry(null,Edge(lower?"#D092DBD1":"#D69BB8F1",1.85),curve);
                d.Pop();
            }
            double strength=leaves*Smooth(.006+lag*.69,.096+lag*.83,t);
            if(strength<=0)continue;
            double r=Math.Min(Math.Min(frame.Width,frame.Height)*.5,Blend(18,f.Radius,Smooth(.5,.737,t)));
            d.Alpha(strength);
            d.At(frame.X,frame.Y);
            d.Shadow(0,0,frame.Width,frame.Height,r,8);
            d.Clip(0,0,frame.Width,frame.Height,r);
            Surface(d,skin,frame.Width,frame.Height,time,0);
            if(skin==1)
            {
                d.Alpha(1-Smooth(.445,.704,t));
                d.Box(0,0,frame.Width,frame.Height,0,Tint(lower?"#B6C4F7EB":"#B6CDDEFF","#77FFFFFF",2));
                d.Pop();
            }
            double text=Smooth(126,157,frame.Width)*(1-Smooth(.469,.56,t));
            if(text>0)
            {
                d.Alpha(text);d.Clip(45,0,frame.Width-52,frame.Height);
                double mx=47+9*(1-text),cy=frame.Height*.5;
                int index=lower?6:Math.Clamp((int)Math.Round(s.Count.Value)-1,0,5);
                d.Text(lower?"已完成 · 未读":"进行中",mx,cy-10,10.9,lower?p.Done:p.Action,560);
                d.Text(Catalog.Rows[index].title,mx,cy+9,13,p.Ink,630);
                d.Pop();d.Pop();
            }
            d.Pop();Border(d,skin,frame.Width,frame.Height,r);
            d.Pop();d.Pop();
        }
        double iconLayer=1-Smooth(.531,.718,t);
        if(iconLayer>0)
        {
            double shrink=Smooth(.025,.338,t);
            double height=84-42*shrink,r=Blend(15,16,shrink);
            double left=joint.X-21,top=joint.Y-19-2*shrink;
            d.Alpha(iconLayer);d.At(left,top);
            d.Shadow(0,0,42,height,r);
            d.Clip(0,0,42,height,r);Surface(d,skin,42,height,time,0);d.Pop();
            Border(d,skin,42,height,r);d.Pop();d.Pop();
        }
        if(t>.7)
        {
            d.Clip(0,0,w,h,f.Radius);
            TracePage(d,s,skin,p,f,hover,time);d.Pop();
        }
    }

    // CU. A card rises out of a rim, with separate occlusion for the inside
    // wall, the raised page, and the lip facing the viewer.
    private static void DrawInbox(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H,r=f.Radius;
        double lift=Smooth(.103,.36,t)*(1-Smooth(.452,.731,t));
        double drawer=Smooth(.018,.116,t)*(1-Smooth(.649,.812,t));
        double fold=Smooth(.384,.711,t);
        double a=Blend(0,Math.Min(21,w*.104),lift);
        double recess=Blend(0,Math.Min(47,h*.21),lift);
        double front=Blend(h-Math.Min(h*.411,67),f.DoneTop,fold);
        double back=front-recess;
        double riser=h-front;
        double radius=Math.Min(r,w*.164);
        var lip=TrayLip(w,h,front,drawer,Math.Min(radius,riser*.4));
        if(drawer>0)
        {
            d.Alpha(drawer);
            d.Shadow(0,front,w,riser,radius,10);
            var well=new StreamGeometry();
            using(var g=well.Open())
            {
                g.BeginFigure(new(0,front+radius),true,true);
                g.QuadraticBezierTo(new(0,front+3),new(a*.9,back+10),true,true);
                g.QuadraticBezierTo(new(a+5,back),new(a+15,back),true,true);
                g.LineTo(new(w-a-15,back),true,true);
                g.QuadraticBezierTo(new(w-a-5,back),new(w-a*.9,back+10),true,true);
                g.QuadraticBezierTo(new(w,front+3),new(w,front+radius),true,true);
                g.LineTo(new(w*.5,h-4),true,true);
            }
            d.DrawGeometry(skin==1?Tint("#A0B7D8","#D5E9FF"):Tint(p.Sub,p.Key),Edge("#96F9FFFF",1.25),well);
            d.Pop();
        }
        // As the tray sinks the sheet fills its footprint, directly behind it.
        double inset=lift*Math.Min(34,w*.143);
        double pageWidth=w-2*inset;
        double pageHeight=h-lift*Smooth(.19,.265,t)*(riser*.57);
        double sheetR=Math.Min(r,pageWidth*.48);
        d.At(inset,0);d.Shadow(0,0,pageWidth,pageHeight,sheetR);
        d.Clip(0,0,pageWidth,pageHeight,sheetR);
        Surface(d,skin,pageWidth,pageHeight,time,Smooth(.71,.84,t));
        double lines=Smooth(.187,.402,t)*(1-Smooth(.457,.643,t));
        if(lines>0)
        {
            d.Alpha(lines*.74);
            double mid=pageWidth*.5;
            for(int i=0;i<3;i++)
            {
                double len=pageWidth*(i==0?.625:i==1?.493:.332);
                d.Box(mid-len*.5,69+i*13,len,4.5,2.25,skin==1?"#ADC5EA":p.Sub);
            }
            d.Pop();
        }
        if(lift>0)
        {
            d.Alpha(lift);d.Box(0,front-32,pageWidth,41,0,Tint("#004876B2","#6A4769AC"));d.Pop();
        }
        d.Pop();Border(d,skin,pageWidth,pageHeight,sheetR);d.Pop();
        if(drawer>0)
        {
            d.Alpha(drawer);
            d.PushClip(lip);
            d.At(0,front);
            Surface(d,skin,w,riser,time,0);
            if(skin==1)d.Box(0,0,w,riser,0,Tint("#92FFFFFF","#B6C8D9FE",64));
            d.Pop();d.Pop();
            d.DrawGeometry(null,Edge(skin is 1 or 4?"#F4FFFFFF":p.Line,1.35),lip);
            d.Pop();
        }
        d.Clip(0,0,w,h,r);TracePage(d,s,skin,p,f,hover,time);d.Pop();
    }
    private static Geometry TrayLip(double w,double h,double y,double k,double r)
    {
        double mid=w*.5;
        double notch=Math.Min(15,(h-y)*.23)*k;
        double mouth=Math.Min(w*.21,55)*k;
        var contour=new StreamGeometry();
        using var g=contour.Open();
        g.BeginFigure(new Point(0,h-r),true,true);
        g.LineTo(new(0,y+r),true,true);
        g.QuadraticBezierTo(new(0,y),new(r,y),true,true);
        g.LineTo(new(mid-mouth,y),true,true);
        g.BezierTo(new(mid-mouth*.69,y),new(mid-mouth*.83,y+notch),new(mid-mouth*.46,y+notch),true,true);
        g.LineTo(new(mid+mouth*.46,y+notch),true,true);
        g.BezierTo(new(mid+mouth*.83,y+notch),new(mid+mouth*.69,y),new(mid+mouth,y),true,true);
        g.LineTo(new(w-r,y),true,true);
        g.QuadraticBezierTo(new(w,y),new(w,y+r),true,true);
        g.LineTo(new(w,h-r),true,true);
        g.QuadraticBezierTo(new(w,h),new(w-r,h),true,true);
        g.LineTo(new(r,h),true,true);
        g.QuadraticBezierTo(new(0,h),new(0,h-r),true,true);
        return contour;
    }
}
