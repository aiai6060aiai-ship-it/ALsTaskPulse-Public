// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BX. One layout for the two previews and their final task rows.
    // The lower card clears the first one before either card widens.
    private static double WidenColumns(double t)=>Smooth(.595,.79,t);

    private static Rect PreviewColumn(Glide f,bool done)
    {
        double w=f.W,a=WidenColumns(f.T);
        double width=Blend((w-32)*.5,w-20,a);
        double height=Blend(Math.Clamp(f.H-103,66,90),54,a);
        double y=done?Math.Max(94,f.H-height-9):94;
        return new Rect(done?w-10-width:10,y,width,height);
    }

    private static Point ColumnCounter(Glide f,bool done,double home)
    {
        var area=PreviewColumn(f,done);
        double a=WidenColumns(f.T);
        double mid=area.Left+area.Width*.5;
        double x=Blend(mid+(done?29:11),home,a);
        double y=done?area.Top-14.5:79;
        return new(x,y);
    }

    private static void CompactRow(DrawingContext d,Glide f,Palette p,int skin,int id,bool done,double time)
    {
        var tile=PreviewColumn(f,done);
        double a=WidenColumns(f.T),side=Smooth(0,.545,a),rest=Smooth(.31,1,a);
        var (title,project,timer)=Catalog.Rows[id];
        d.At(tile.Left,tile.Top);
        double w=tile.Width,h=tile.Height;
        if(skin==1)d.Box(0,0,w,h,done?15:16,done?"#DEFFFFFF":"#CFFFFFFF","#FBFFFFFF");
        if(skin==4)d.Box(0,0,w,h,17,done?"#241E1040":"#341A174B","#2EF7EAFF");
        double anchor=skin==2?26:skin==3?30:skin==4?32:33;
        double lead=skin switch{1=>61,2=>47,3=>53,_=>54};
        double compact=Math.Min(1,(f.H-103)/90);
        double ix=Blend(w*.5,anchor-10,side),iy=Blend(24*compact,27,side);
        d.At(ix-anchor,iy-27);
        d.Clip(anchor-17,10,34,34);
        Row(d,skin,p,id,0,false,time,0);
        d.Pop();d.Pop();
        double x=Blend(w*.5,lead-10,a),align=.5*(1-a);
        d.Text(title,x,Blend(51*compact,17.5,rest),Blend(12.4,skin==3?14.8:14.1,a),
            p.Ink,skin==3?700:650,align,skin==3?Serif:UI);
        d.Text(project,x,Blend(70*compact,36,rest),Blend(10.7,11.5,a),p.Sub,400,align);
        double clock=Smooth(.658,1,a);
        if(clock>0)
        {
            d.Alpha(clock);
            d.At(w-280,0);d.Clip(212,0,78,54);
            Row(d,skin,p,id,0,false,time,0);
            d.Pop();d.Pop();d.Pop();
        }
        d.Pop();
    }

    private static void ColumnPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        double a=WidenColumns(t),show=Smooth(.299,.39,t);
        double grow=Smooth(.79,.921,t);
        d.Shadow(0,0,w,h,f.Radius);
        d.Clip(0,0,w,h,f.Radius);
        Surface(d,skin,w,h,time,Smooth(.3,.474,t));
        double title=Smooth(.283,.391,t);
        Heading(d,skin,w,hover,title,Smooth(233,280,w)*title);
        if(show>0)
        {
            d.Alpha(show);
            foreach(bool done in new[]{false,true})
            {
                var pt=f.Badge(done,RestingBadge(skin,done));
                double x=pt.X-Blend(done?94:57,RestingBadge(skin,done)-17,a);
                bool dark=skin==2;
                if(dark)
                {
                    d.Dot(x+2,pt.Y,3,done?p.Done:p.Action);
                    x+=13;
                }
                d.Text(done?"已完成 · 未读":"进行中",x,pt.Y,Blend(11.85,dark?12.4:skin==3?12.5:12.8,a),
                    dark?(done?p.Done:p.Action):p.Ink,dark?600:skin==3?700:650,0,skin==3?Serif:UI);
                if(a<1)
                {
                    int id=done?6:Math.Clamp((int)Math.Round(s.Count.Value)-1,0,5);
                    CompactRow(d,f,p,skin,id,done,time);
                }
            }
            if(a==1)
            {
                var page=new DrawingGroup();
                using(var g=page.Open())DrawContent(g,skin,p,s,hover,time,f.Left);
                double live=54+(s.LiveHeight-54)*grow;
                double doneTop=h-63;
                d.Clip(9.4,93.5,w-18.8,live+1,skin is 1 or 4?15:0);
                d.DrawDrawing(page);d.Pop();
                d.Clip(0,doneTop-.65,w,64);d.At(0,h-s.FullHeight);d.DrawDrawing(page);d.Pop();d.Pop();
                d.Alpha(grow);
                d.Clip(200,61,100,31);d.DrawDrawing(page);d.Pop();
                d.Clip(200,doneTop-25,100,25);d.At(0,h-s.FullHeight);
                d.DrawDrawing(page);d.Pop();d.Pop();
                double fold=94+s.LiveHeight;
                if(fold+1<doneTop-31)
                {
                    d.Clip(0,fold+1,w,doneTop-31-fold-1);
                    d.DrawDrawing(page);d.Pop();
                }
                d.Pop();
            }
            d.Pop();
        }
        SeventeenthPins(d,s,skin,p,f);
        d.Pop();Border(d,skin,w,h,f.Radius);
    }
}
