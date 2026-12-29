// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CG–CJ. The logo and both digits exist exactly once, even at the
    // endpoints. Their coordinates follow the same sheet as the pixels.
    private static Point CarriedPin(Glide f,int index,double home)
    {
        double w=f.W,h=f.H,t=f.T;
        Point start=new(w*.5,h*.5+(index switch {0=>-23,1=>1,_=>24.5}));
        Point destination=index==0?new(30,29):new(home*f.Zoom,index==1?f.LiveY:f.DoneY);
        Point mid;
        double release,land;
        switch(f.Mode)
        {
            case Catalog.PixelWing:
                mid=new(.5*w,h*(index switch {0=>.298,1=>.501,_=>.702}));
                release=Smooth(.002,.318,t);
                land=Smooth(.454+.027*index,.745+.026*index,t);
                break;
            case Catalog.PixelFrame:
                // Open up horizontal space before the upper two corners
                // level out. The lower badge rides the rim on the way down.
                mid=new(index==0?.139*w:.861*w,index==2?.861*h:.139*h);
                double across=Smooth(.004,.372,t);
                mid.X=Blend(start.X,mid.X,across);
                mid.Y=Blend(start.Y,mid.Y,Smooth(.08,.421,t));
                release=1;
                land=Smooth(.455+.032*index,.708+.04*index,t);
                break;
            case Catalog.PixelBraid:
                if(t>=.436)return new PassageGrid(f.Mode,w,h,t,f.Left).BraidSeat(index,destination);
                mid=new(w*(f.Left?.899:.101),h*(.5+.305*Math.Sin((index-1)*Math.Tau/3)));
                release=Smooth(.001,.379,t);
                land=0;
                break;
            default:
                var grid=new PassageGrid(f.Mode,w,h,t,f.Left);
                mid=grid.RaisedSeat(index,destination,Smooth(.42+.027*index,.757+.028*index,t));
                release=Smooth(.002,.311,t);
                land=0;
                break;
        }
        var lifted=start+(mid-start)*release;
        double space=Math.Min(16,(h-84)*.207)*Smooth(.025,.197,t)*(1-Smooth(.204,.38,t));
        lifted.Y+=(index-1)*space;
        return lifted+(destination-lifted)*land;
    }

    private static void PassagePanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double w=f.W,h=f.H,t=f.T;
        double edge=1-Smooth(.017,.119,t)+Smooth(.862,.94,t);
        var grid=new PassageGrid(f.Mode,w,h,t,f.Left);
        if(edge>0)
        {
            d.Alpha(edge);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        }
        d.Clip(0,0,w,h,f.Radius);
        var (mask,pixels)=grid.Form();
        if(mask!=null)d.PushClip(mask);
        Surface(d,skin,w,h,time,Smooth(.694,.877,t));
        if(mask!=null)d.Pop();
        if(pixels!=null)
        {
            d.Alpha(grid.Light);d.DrawDrawing(pixels);d.Pop();
        }
        if(mask!=null)d.PushClip(mask);
        // The live list stays in the same coordinate system throughout.
        // Let each caption emerge after its counter clears the text.
        bool waitForTurn=f.Mode==Catalog.PixelRelief||(f.Mode==Catalog.PixelBraid&&f.Left);
        double first=waitForTurn?.798:.745;
        EmergingText(d,s,skin,p,f,hover,time,Smooth(first,.879,t),Smooth(.803,.933,t));
        if(mask!=null)d.Pop();
        Point logo=f.Logo,live=f.Badge(false,RestingBadge(skin,false)),done=f.Badge(true,RestingBadge(skin,true));
        var split=1-Smooth(.012,.174,t);
        if(split>0)
        {
            var at=live+(done-live)*.5;
            d.Alpha(split);d.Line(at.X-11,at.Y-.25,at.X+11,at.Y-.25,p.Line);d.Pop();
        }
        double mount=Smooth(.048,.279,t)*(1-Smooth(.624,.851,t));
        // Maintain clearance when the handle is short or the panel is
        // part way through changing direction with a different list height.
        double room=Math.Min((logo-live).Length,(logo-done).Length);
        double fit=Math.Clamp(Math.Min(room/43,(live-done).Length/38),.65,1);
        double size=24+6*Smooth(.006,.561,t)+6*mount;
        if(mount>0)
        {
            d.Alpha(mount);
            void Seat(Point at,double radius)
            {
                double r=radius*(.78+.22*mount)*fit,side=2*r;
                var ground=skin switch{2=>"#112820",3=>"#FFFAF2",4=>"#322158",_=>"#F7FDFF"};
                d.Box(at.X-r-.8,at.Y-r+2.4,side+1.6,side+1.6,r*.58,"#39304272");
                d.Box(at.X-r,at.Y-r,side,side,r*.57,ground,"#CCFFFFFF",1.1);
            }
            Seat(logo,22);Seat(live,17);Seat(done,17);
            d.Pop();
        }
        Mark(d,skin,logo.X-size*.5,logo.Y-size*.5,size);
        GlideBadge(d,f,skin,p,live,false,s.Count.Value);
        GlideBadge(d,f,skin,p,done,true,1);
        d.Pop();
        if(edge>0){d.Alpha(edge);Border(d,skin,w,h,f.Radius);d.Pop();}
    }

    private static void PassageRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double t,bool left)
    {
        d.At(10,0);
        var grid=new PassageGrid(mode,280,54,t,left,true);
        var (mask,pixels)=grid.Form();
        if(pixels!=null)
        {
            d.Alpha(.75*grid.Light*Smooth(.02,.307,t));d.DrawDrawing(pixels);d.Pop();
        }
        if(mask!=null)d.PushClip(mask);
        d.Alpha(Smooth(.457,.924,t));
        d.At(-10,0);
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
        if(mask!=null)d.Pop();
        d.Pop();
    }
}
