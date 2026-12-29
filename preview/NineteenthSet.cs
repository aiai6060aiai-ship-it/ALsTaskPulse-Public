// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    private static Point NineteenthPin(Glide f,int pin,double home)
    {
        double w=f.W,h=f.H,t=f.T;
        Point start=new(w*.5,h*.5+(pin switch{0=>-23,1=>1,_=>24.5}));
        Point seat=pin==0?new(30,29):new(home*f.Zoom,pin==1?f.LiveY:f.DoneY);
        if(f.Mode==Catalog.Bookmark)
        {
            double vertical=Smooth(.006,.337,t);
            double y=pin switch{0=>.179,1=>.413,_=>.637};
            Point mid=new(w*.5,Blend(start.Y,h*y,vertical));
            return mid+(seat-mid)*Smooth(.443,pin==0?.751:.821,t);
        }
        if(pin==0)
        {
            if(f.Mode==Catalog.PulseBanner)
            {
                var panel=BannerMark(f);
                return new(panel.X+panel.Width*.5,panel.Y+panel.Height*.5);
            }
            return start+(seat-start)*Smooth(.003,.363,t);
        }
        if(f.Mode==Catalog.Columns)
        {
            Point label=ColumnCounter(f,pin==2,home);
            double along=Smooth(.023,.342,t);
            return new(Blend(start.X,label.X,along),Blend(start.Y,label.Y,Smooth(.122,.345,t)));
        }
        // The two horizontal summaries share a baseline before each bullet
        // takes the path to its own section. Separate X before bringing Y level.
        bool frame=f.Mode==Catalog.WindowFrame;
        double across=Smooth(.019,.306,t);
        double cx=pin==1?.318:.871;
        double y0=frame?h-27:h-27.5;
        Point basePoint=new(Blend(start.X,w*cx,across),Blend(start.Y,y0,Smooth(.105,.34,t)));
        if(frame)
        {
            double land=pin==1?Smooth(.552,.684,t):Smooth(.588,.755,t);
            return basePoint+(seat-basePoint)*land;
        }
        double toRow=pin==1?Smooth(.448,.785,t):Smooth(.496,.821,t);
        if(pin==1)
        {
            // Follow the bottom of the contracting logo and keep a type margin.
            double edge=BannerMark(f).Bottom;
            double y=Blend(basePoint.Y,seat.Y,toRow);
            return new(Blend(basePoint.X,seat.X,toRow),Math.Max(y,edge+11+10*Smooth(.121,.318,t)));
        }
        return basePoint+(seat-basePoint)*toRow;
    }

    private static void DrawNineteenth(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        if(f.T==0||f.T>=.951)
        {
            d.Shadow(0,0,f.W,f.H,f.Radius);
            d.Clip(0,0,f.W,f.H,f.Radius);
            Surface(d,skin,f.W,f.H,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();Border(d,skin,f.W,f.H,f.Radius);
        }
        else if(f.Mode==Catalog.Bookmark)BookmarkPanel(d,s,skin,p,f,hover,time);
        else if(f.Mode==Catalog.WindowFrame)WindowPanel(d,s,skin,p,f,hover,time);
        else if(f.Mode==Catalog.PulseBanner)BannerPanel(d,s,skin,p,f,hover,time);
        else ColumnPanel(d,s,skin,p,f,hover,time);
    }

    private static void StatusPair(DrawingContext d,int skin,Palette p,Glide f,double alpha)
    {
        if(alpha<=0)return;
        d.Alpha(alpha);
        for(int i=0;i<2;i++)
        {
            bool done=i==1;
            Point at=f.Badge(done,RestingBadge(skin,done));
            string name=done?"已完成 · 未读":"进行中";
            double size=12.1;
            d.Text(name,at.X-19,at.Y,size,p.Ink,600,1,skin==3?Serif:UI);
        }
        d.Pop();
    }

    private static void NineteenthRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double a=1-q,sign=fromTop?-1:1;
        d.Alpha(Smooth(.022,.793,q));
        if(mode==Catalog.Bookmark)d.At(0,sign*12*a);
        else if(mode==Catalog.WindowFrame)d.At(-hand*16*a,0);
        else if(mode==Catalog.PulseBanner)d.PushTransform(new ScaleTransform(1-.076*a,1,32,27));
        else d.At(hand*a*7,sign*7*a);
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }
}
