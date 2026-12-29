// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BT. The numbers are always live. The moving edge is the exact mask
    // for their foreground colour, both on a light desktop and in the film.
    private static void TypePanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time,bool dark)
    {
        double t=f.T,h=f.H,w=f.W;
        double air=Smooth(.025,.36,t)*(1-Smooth(.436,.805,t));
        double top=h*air,span=h-top,r=Math.Min(f.Radius,span*.5);
        var sheet=new RectangleGeometry(new Rect(0,top,w,span),r,r);
        Point mark=f.Logo;
        double title=Smooth(.294,.379,t);
        double caption=Smooth(.218,.383,t)*(1-Smooth(.49,.64,t));
        void Letters(bool floating)
        {
            string neutral=floating?(dark?"#F4F8FD":"#172C4C"):p.Ink;
            string muted=floating?(dark?"#BDCADD":"#415B75"):p.Sub;
            if(floating)
            {
                d.Alpha(title);
                d.Text("ALsTaskPulse",mark.X+25,mark.Y,skin==3?17:15.7,neutral,skin==3?700:650,0,skin==3?Serif:UI);
                d.Pop();
            }
            else
            {
                d.At(mark.X-30,mark.Y-29);
                Heading(d,skin,w,hover,title,Smooth(.744,.868,t));
                d.Pop();
            }
            if(caption>0)
            {
                double cx=w*.5,cy=h*.573;
                d.Alpha(caption*.32);d.Line(cx,cy-12,cx,cy+19,muted,.91);d.Pop();
            }
            for(int i=0;i<2;i++)
            {
                bool done=i==1;
                var centre=f.Badge(done,RestingBadge(skin,done));
                string ink=dark?(done?"#A1EBD8":"#CCDEFF"):(done?"#087565":"#2854CB");
                GlideBadge(d,f,skin,p,centre,done,done?1:s.Count.Value,floating?ink:null);
                if(caption>0)
                {
                    d.Alpha(caption);
                    d.Text(done?"已完成 · 未读":"进行中",centre.X,centre.Y+35,12.4,muted,520,.5);
                    d.Pop();
                }
            }
        }
        if(span>.001)
        {
            d.Alpha(Smooth(0,43,span));d.Shadow(0,top,w,span,r);d.Pop();
            d.PushClip(sheet);
            Surface(d,skin,w,h,time,Smooth(.73,.878,t));
            EmergingText(d,s,skin,p,f,hover,time,0,Smooth(.784,.919,t));
            Letters(false);
            d.Pop();
            if(span>1.2)
            {
                d.At(0,top);Border(d,skin,w,span,r);d.Pop();
            }
        }
        if(air>0)
        {
            d.PushClip(new CombinedGeometry(GeometryCombineMode.Exclude,new RectangleGeometry(new Rect(-2,-2,w+4,h+4)),sheet));
            Letters(true);d.Pop();
        }
        double cap=1-Smooth(.001,.14,t);
        if(cap>0)
        {
            d.Alpha(cap);d.Line(w*.5-11,h*.5+12.5,w*.5+11,h*.5+12.5,p.Line);d.Pop();
        }
        double size=24+6*Smooth(.009,.517,t);
        Mark(d,skin,mark.X-size*.5,mark.Y-size*.5,size);
    }
}
