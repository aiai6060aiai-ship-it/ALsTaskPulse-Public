// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CS–CV use the position of the running stroke, including any partial
    // reversals. Only the icon and the counters sit above the paper.
    private static Point TracePin(Glide f,int i,double home)
    {
        double t=f.T,w=f.W,h=f.H;
        Point seed=new(w*.5,h*.5+(i switch{0=>-23,1=>1,_=>24.5}));
        Point seat=i==0?new(30,29):new(home*f.Zoom,i==1?f.LiveY:f.DoneY);
        if(t==0)return seed;
        if(t>=.875)return seat;
        switch(f.Mode)
        {
            case Catalog.CheckStroke:
            {
                double x=i switch{0=>.146,1=>.38,_=>.864};
                double y=i switch{0=>.433,1=>.775,_=>.184};
                double across=Smooth(.004,i==2?.232:.333,t);
                double along=Smooth(i==2?.147:i==1?.098:.019,i==2?.344:.337,t);
                Point mid=new(Blend(seed.X,w*x,across),Blend(seed.Y,h*y,along));
                if(i==0)mid.Y-=5.4*Smooth(.016,.17,t)*(1-Smooth(.192,.348,t));
                if(i==2)
                {
                    mid.X-=.079*w*Smooth(.138,.222,t)*(1-Smooth(.263,.378,t));
                    // Cross the long arm only as the inside corner fills in.
                    double drop=Smooth(.46,.817,t);
                    return new(Blend(mid.X,seat.X,Smooth(.487,.819,t)),
                        Blend(mid.Y,seat.Y,drop));
                }
                return mid+(seat-mid)*Smooth(i==0?.448:.479,i==0?.762:.784,t);
            }
            case Catalog.LinkedNotes:
            {
                if(i==0)return NoteMark(f);
                var ticket=NoteFrame(f,i==2);
                Point tag=new(ticket.Left+Math.Min(26,ticket.Width*.5),ticket.Top+ticket.Height*.5);
                return tag+(seat-tag)*Smooth(i==1?.476:.5,i==1?.737:.793,t);
            }
            case Catalog.InboxLift:
            {
                double spread=Smooth(.002,.322,t);
                double raise=Smooth(.091,.496,t);
                Point at=i==0?
                    new(Blend(seed.X,w*.5,spread),Blend(seed.Y,38,raise)):
                    new(Blend(seed.X,w*(i==1?.253:.747),spread),
                        Blend(seed.Y,h-29,Smooth(i==1?.136:.083,.362,t)));
                double u=Smooth(i switch{0=>.454,1=>.462,_=>.547},i switch{0=>.738,1=>.793,_=>.82},t);
                return new(Blend(at.X,seat.X,u),Blend(at.Y,seat.Y,u));
            }
            default:
            {
                double y=i==0?Blend(seed.Y,29,Smooth(.009,.321,t)):
                    Blend(seed.Y,h*(i==1?.317:.813),Smooth(.026,.379,t));
                if(i==0)y-=5*Smooth(.011,.137,t)*(1-Smooth(.144,.311,t));
                double u=Smooth(i==2?.485:.433,i==0?.742:i==1?.776:.809,t);
                return new(Blend(w*.5,seat.X,u),Blend(y,seat.Y,u));
            }
        }
    }

    private static void DrawTraceSet(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        if(f.T<=.00001||f.T>=.99999)
        {
            DrawStudioPanel(d,s,skin,p,f,hover,time);
            return;
        }
        switch(f.Mode)
        {
            case Catalog.LinkedNotes:DrawNotes(d,s,skin,p,f,hover,time);break;
            case Catalog.InboxLift:DrawInbox(d,s,skin,p,f,hover,time);break;
            default:DrawTraceFace(d,s,skin,p,f,hover,time);break;
        }
        double rule=1-Smooth(.006,.113,f.T);
        if(rule>0)
        {
            Point a=f.Badge(false,68),b=f.Badge(true,106);
            Point mid=a+(b-a)*.5;
            d.Alpha(rule);d.Line(mid.X-11,mid.Y-.25,mid.X+11,mid.Y-.25,p.Line);d.Pop();
        }
        UprightPins(d,s,skin,p,f,static u=>u);
    }

    // Draw each text baseline once, at the native size of the sheet.
    // Content comes up into place on the tray, or follows the two notes.
    private static void TracePage(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,h=f.H;
        double title=Smooth(.706,.83,t),body=Smooth(.755,.931,t);
        if(title>0)Heading(d,skin,f.W,hover,title,Smooth(.768,.912,t));
        double label=Smooth(.73,.811,t);
        StudioLabels(d,f,skin,p,label,body);
        if(body<=0)return;
        double z=f.Zoom;
        var list=new DrawingGroup();
        using(var g=list.Open())DrawContent(g,skin,p,s,hover,time,f.Left);
        for(int i=0;i<2;i++)
        {
            bool done=i==1;
            double y=done?f.DoneTop:58,span=done?h-f.DoneTop:f.DoneTop-58;
            if(span<1)continue;
            double a=done?Smooth(.147,1,body):body;
            double top=done?s.FullHeight-101:58,sourceSpan=done?101:s.FullHeight-159;
            double sy=span/sourceSpan;
            d.Clip(0,y,f.W,span);
            d.Alpha(a);
            d.At(0,y-sy*top);
            d.PushTransform(new ScaleTransform(z,sy));
            d.Clip(0,top,300,sourceSpan);
            d.DrawDrawing(list);
            d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
        }
    }

    private static void TraceRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double k=1-q,dir=fromTop?-1:1;
        d.Alpha(Smooth(.018,.853,q));
        if(mode==Catalog.CheckStroke)d.At(hand*13*k,8*dir*k*k);
        else if(mode==Catalog.LinkedNotes)d.At(hand*(slot%2==0?18:12)*k,0);
        else if(mode==Catalog.InboxLift)d.At(0,16*k);
        else d.PushTransform(new ScaleTransform(1-.15*k,1-.035*k,150,27));
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }
}
