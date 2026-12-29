// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CQ. Rotate the actual three leaves in their own planes. Their outer
    // corners never leave the envelope, even on a mid-stroke reversal.
    private readonly record struct SlipFrame(double W,double H,Matrix Matrix);
    private static SlipFrame Slip(Glide f,int which)
    {
        double t=f.T,w=f.W,h=f.H;
        int side=which-1;
        double raise=Smooth(0,.415,t)*(1-Smooth(.439,.709,t));
        double across=Smooth(.365,.716,t);
        double width=Blend(Math.Min(w,42+42*Smooth(.01,.387,t)),w/3,across);
        double height=h-raise*(which==1?8:36);
        double angle=side*Math.Asin(Math.Min(.426*raise,Math.Max(0,w-width)/height));
        var (sin,cos)=Math.SinCos(angle);
        double span=width*cos+height*Math.Abs(sin);
        double cx=w*.5+side*(w-span)*.5;
        double cy=h*.5+raise*(which==1?-4:10);
        var matrix=Matrix.Identity;
        matrix.Translate(-width*.5,-height*.5);
        matrix.Rotate(angle*180/Math.PI);
        matrix.Translate(cx,cy);
        return new(width,height,matrix);
    }
    private static void SpreadCards(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H,r=f.Radius;
        double lift=Smooth(.001,.114,t);
        double cards=1-Smooth(.739,.846,t);
        double marks=Smooth(.262,.393,t)*(1-Smooth(.444,.569,t));
        // Keep an opaque face through the handoff. The back sheet only fills
        // the seams after the leaves align, before the three rims dissolve.
        double baseLayer=Smooth(.683,.739,t);
        if(baseLayer>0)
        {
            d.Alpha(baseLayer);d.Shadow(0,0,w,h,r);
            d.Clip(0,0,w,h,r);
            Surface(d,skin,w,h,time,Smooth(.614,.795,t));
            d.Pop();Border(d,skin,w,h,r);d.Pop();
        }
        if(cards>0)
        {
            d.Alpha(cards);
            for(int n=0;n<3;n++)
            {
                int j=n==0?0:n==1?2:1; // middle card is closest to the viewer
                if(j!=1)d.Alpha(lift);
                var a=Slip(f,j);
                double cr=Math.Min(r,Math.Min(a.W,a.H)*.48);
                d.PushTransform(new MatrixTransform(a.Matrix));
                d.Shadow(0,0,a.W,a.H,cr,j==1?12:9);
                d.Clip(0,0,a.W,a.H,cr);
                Surface(d,skin,a.W,a.H,time,0);
                if(skin==1)
                {
                    string hue=j switch{0=>"#6E929EFF",1=>"#6A8AC6FF",_=>"#7A81E3D5"};
                    d.Alpha(lift);d.Box(0,0,a.W,a.H,0,Tint("#03FFFFFF",hue,81));d.Pop();
                }
                if(marks>0)
                {
                    double mid=a.W*.5,line=a.W*.48;
                    string ink=j==2?p.Done:p.Action;
                    d.Alpha(marks*.23);
                    for(int i=0;i<3;i++)
                    {
                        double len=i switch{0=>line,1=>line*.8,_=>line*.45};
                        d.Box(mid-len*.5,62+8*i,len,2,1,ink);
                    }
                    d.Pop();
                }
                d.Pop();Border(d,skin,a.W,a.H,cr);d.Pop();
                if(j!=1)d.Pop();
            }
            d.Pop();
        }
        d.Clip(0,0,w,h,r);
        FormPage(d,s,skin,p,f,hover,time);
        d.Pop();
    }

    // CR. An upright roll unwinds across the screen. The page is anchored
    // at the docked edge and is revealed by the tangent of the moving spool.
    private readonly record struct RollSpan(double Center,double Width,double Bent);
    private static double PaperInset(Glide f)=>9*Roll(f).Bent*(1-Smooth(.55,.71,f.T));
    private static RollSpan Roll(Glide f)
    {
        double t=f.T;
        double k=Smooth(.002,.294,t)*(1-Smooth(.576,.843,t));
        double width=Math.Min(f.W,42+34*k);
        return new(f.Left?f.W-width*.5:width*.5,width,k);
    }
    private static readonly Brush RollLight=Alloy(new(0,0),new(1,0),
        (0,"#88426497"),(.065,"#54649ADB"),(.217,"#97DBEFFF"),(.348,"#E8FFFFFF"),
        (.491,"#68FCFFFF"),(.666,"#1F6FA4D7"),(.844,"#626E95CF"),(1,"#AB476899"));
    private static readonly Brush RollShade=Alloy(new(0,0),new(1,0),
        (0,"#7A152340"),(.273,"#47233C67"),(.747,"#0D53659C"),(1,"#0055648A"));

    private static void Unroll(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        var roll=Roll(f);
        double strip=roll.Width*(1-.74*Smooth(.573,.849,t)),k=roll.Bent;
        double x=f.Left?w-strip:0,lip=PaperInset(f),r=f.Radius;
        double advance=Smooth(.094,.327,t);
        double unfold=Smooth(.537,.705,t);
        double edge=strip*.5*(1-unfold);
        double length=w-edge,origin=f.Left?0:edge;
        if(advance>0)
        {
            d.Alpha(advance);
            d.Shadow(origin,lip,length,h-2*lip,r);
            d.Clip(origin,lip,length,h-2*lip,r);
            Surface(d,skin,w,h,time,Smooth(.673,.817,t));
            // Keep the time column fixed to the unrolling edge. No second
            // copy of the logo or counters is present under the cylinder.
            double z=Math.Min(1,(h-lip*2)/s.FullHeight);
            double l=f.Left?0:w-300*z;
            d.At(l,lip);d.PushTransform(new ScaleTransform(z,z));
            double open=Smooth(.277,.536,t);
            if(open>0)
            {
                double text=f.Left?Smooth(.652,.768,t):Smooth(.76,.861,t);
                double title=f.Left?Smooth(.414,.581,t):Smooth(.642,.816,t);
                d.Clip(0,0,190,58);Heading(d,skin,300,hover,title,0);d.Pop();
                d.Clip(190,0,110,58);Heading(d,skin,300,hover,1,Smooth(.376,.579,t));d.Pop();
                d.Alpha(open);
                var list=new DrawingGroup();
                using(var g=list.Open())DrawContent(g,skin,p,s,hover,time,f.Left);
                d.Clip(0,94,300,s.FullHeight-195);
                d.DrawDrawing(list);d.Pop();
                d.Clip(0,s.FullHeight-65,300,65);d.DrawDrawing(list);d.Pop();
                for(int i=0;i<2;i++)
                {
                    double top=i==0?58:s.FullHeight-101;
                    d.Alpha(text);d.Clip(0,top,168,36);d.DrawDrawing(list);d.Pop();d.Pop();
                    d.Clip(168,top,132,36);d.DrawDrawing(list);d.Pop();
                }
                d.Pop();
            }
            d.Pop();d.Pop();
            if(k>0)
            {
                d.Alpha(k);
                double leading=f.Left?x:x+strip;
                d.At(leading,h*.5);
                if(f.Left)d.PushTransform(new ScaleTransform(-1,1));
                d.Box(-2,-h*.5,36,h,0,RollShade);
                if(f.Left)d.Pop();
                d.Pop();d.Pop();
            }
            d.Pop();d.At(origin,lip);Border(d,skin,length,h-2*lip,r);d.Pop();d.Pop();
        }
        double visible=1-Smooth(.703,.85,t);
        if(visible<=0)return;
        double margin=24*(1-Smooth(.603,.715,t));
        d.Clip(-margin,-margin,w+2*margin,h+2*margin,r);
        d.Alpha(visible);
        d.At(x,0);
        double radiusX=Math.Min(strip*.5,Blend(15,strip*.5,k));
        double radiusY=Blend(15,7.5,k);
        var shell=new RectangleGeometry(new Rect(0,0,strip,h),radiusX,radiusY);
        if(advance<1)
        {
            d.Alpha(1-advance);d.Shadow(0,0,strip,h,15);d.Pop();
        }
        if(advance>0)
        {
            d.Alpha(advance);CastSilhouette(d,shell,3);d.Pop();
        }
        d.PushClip(shell);
        Surface(d,skin,strip,h,time,0);
        d.Alpha(k*(skin==1?1:skin==2?.37:.54));
        d.Box(0,0,strip,h,0,RollLight);
        double half=strip*.5;
        // Elliptical return and inner lip at the leading end.
        d.DrawEllipse(Tint("#F3CDDDF9","#F0F6FFFF"),Edge("#F3FFFFFF",1.2),new(half,radiusY),half-.5,radiusY-.42);
        d.DrawEllipse(Tint("#B4496892","#836785C4"),null,new(half,radiusY+.2),half*.657,radiusY*.543);
        d.DrawEllipse(Tint("#A49EBBE8","#C0FFFFFF"),null,new(half-1.5,radiusY+1),half*.51,radiusY*.392);
        d.Pop();d.Pop();
        d.DrawGeometry(null,Edge(skin is 1 or 4?"#ECFFFFFF":p.Line,1.16),shell);
        d.Pop();d.Pop();d.Pop();
    }
}
