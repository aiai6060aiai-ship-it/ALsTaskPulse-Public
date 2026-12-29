// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BQ. The zero contour of a single smooth distance field can separate
    // into three islands and meet again without a cut between silhouettes.
    private static Geometry PearlContour(Glide f,Point[] pins,double[] radius,double k)
    {
        double w=f.W,h=f.H,r=f.Radius;
        if(k<=.0001)return new RectangleGeometry(new Rect(0,0,w,h),r,r);
        // Interpolate the bounding box of each lobe independently. Its
        // radius follows that box, not the paths of the departing digits.
        var centres=new Point[3];
        double[] innerX=new double[3],innerY=new double[3],round=new double[3];
        double bind=Smooth(.475,.526,f.T);
        for(int i=0;i<3;i++)
        {
            Point orbit=new(w*(i==0?.5:i==1?.227:.773),h*(i==0?.263:.756));
            Point anchor=pins[i]+(orbit-pins[i])*bind;
            centres[i]=new(Blend(w*.5,anchor.X,k),Blend(h*.5,anchor.Y,k));
            double halfX=Blend(w*.5,radius[i],k),halfY=Blend(h*.5,radius[i],k);
            round[i]=Math.Min(Math.Min(halfX,halfY),Blend(r,radius[i],k)+.437*Math.Min(w,h)*k*(1-k));
            innerX[i]=halfX-round[i];innerY[i]=halfY-round[i];
        }
        double fillet=k*(21+Math.Min(w,h)*.793*(1-k));
        double Distance(double x,double y)
        {
            double d=1e4;
            for(int i=0;i<3;i++)
            {
                double u=Math.Abs(x-centres[i].X)-innerX[i],v=Math.Abs(y-centres[i].Y)-innerY[i];
                double a=Math.Max(0,u),b=Math.Max(0,v);
                double l=Math.Sqrt(a*a+b*b)+Math.Min(0,Math.Max(u,v))-round[i];
                double blend=Math.Max(0,fillet-Math.Abs(l-d));
                d=Math.Min(l,d)-blend*blend/(4*fillet);
            }
            double dx=Math.Abs(x-w*.5)-w*.5+r,dy=Math.Abs(y-h*.5)-h*.5+r;
            double ex=Math.Max(0,dx),ey=Math.Max(0,dy);
            double limit=Math.Sqrt(ex*ex+ey*ey)+Math.Min(0,Math.Max(dx,dy))-r;
            double soft=.56*fillet*(1-k)+.001;
            double bnd=Math.Max(0,soft-Math.Abs(d-limit));
            return Math.Max(d,limit)+bnd*bnd/(4*soft);
        }

        // A numbered edge is shared by its adjacent cells. Connect it once
        // and emit complete closed paths so neither shadows nor fills crack.
        const double stride=2.25,margin=26;
        int nx=(int)Math.Ceiling((w+2*margin)/stride)+1,ny=(int)Math.Ceiling((h+2*margin)/stride)+1;
        var nodes=new Dictionary<int,(Point point,int a,int b)>();
        void Connect(int i,int j)
        {
            var n=nodes[i];
            nodes[i]=n.a<0?(n.point,j,-1):(n.point,n.a,j);
        }
        void Pair(int i,int j){Connect(i,j);Connect(j,i);}
        double[] last=new double[nx],curr=new double[nx];
        Span<int> ids=stackalloc int[4];
        for(int iy=0;iy<ny;iy++)
        {
            double y=iy*stride-margin;
            for(int ix=0;ix<nx;ix++)
            {
                double x=ix*stride-margin;
                curr[ix]=Distance(x,y);
                if(iy==0||ix==0)continue;
                int id=2*((iy-1)*nx+ix-1);
                double a=last[ix-1],b=last[ix],c=curr[ix],e=curr[ix-1];
                int n=0;
                if(a<0!=b<0)ids[n++]=id;
                if(b<0!=c<0)
                {
                    ids[n++]=id+3;
                    nodes[id+3]=(new(x,y-stride+stride*b/(b-c)),-1,-1);
                }
                if(c<0!=e<0)
                {
                    ids[n++]=id+2*nx;
                    nodes[id+2*nx]=(new(x-stride+stride*e/(e-c),y),-1,-1);
                }
                if(e<0!=a<0)ids[n++]=id+1;
                if(n==2)Pair(ids[0],ids[1]);
                if(n==4)
                {
                    bool inCentre=Distance(x-stride/2,y-stride/2)<0;
                    if(inCentre==(a<0)){Pair(ids[0],ids[1]);Pair(ids[2],ids[3]);}
                    else {Pair(ids[0],ids[3]);Pair(ids[1],ids[2]);}
                }
            }
            (last,curr)=(curr,last);
        }
        var outline=new StreamGeometry{FillRule=FillRule.EvenOdd};
        using(var g=outline.Open())
        {
            foreach(int key in nodes.Keys.ToArray())
            {
                if(!nodes.TryGetValue(key,out var head))continue;
                g.BeginFigure(head.point,true,true);
                nodes.Remove(key);
                int prev=key,current=head.a;
                while(nodes.Remove(current,out var next))
                {
                    g.LineTo(next.point,true,true);
                    int after=next.a==prev?next.b:next.a;
                    prev=current;current=after;
                }
            }
        }
        outline.Freeze();
        return outline;
    }

    private static void PearlPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double k=PearlPhase(f.T),w=f.W,h=f.H,m=Math.Min(w,h);
        Point[] pins=[f.Logo,f.Badge(false,RestingBadge(skin,false)),f.Badge(true,RestingBadge(skin,true))];
        double[] radius=[Math.Max(18,.242*m),Math.Max(14,.202*m),Math.Max(14,.202*m)];
        var shell=PearlContour(f,pins,radius,k);
        double cast=Smooth(0,.192,k);
        d.Alpha(1-cast);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        d.Alpha(cast);CastSilhouette(d,shell,5);d.Pop();
        d.PushClip(shell);
        Surface(d,skin,w,h,time,Smooth(.734,.884,f.T));
        if(skin==1&&k>0)
        {
            d.Alpha(k);
            for(int i=0;i<3;i++)
            {
                var at=pins[i];double r=radius[i];
                var color=i switch{0=>"#DEB6CCE9",1=>"#E092B6F6",_=>"#D284DBC5"};
                d.DrawEllipse(Glow(color),null,new(at.X+r*.38,at.Y+r*.58),r*1.21,r);
                d.DrawEllipse(Glow("#FFFFFFFF"),null,new(at.X-r*.29,at.Y-r*.43),r,r*.95);
            }
            d.Pop();
        }
        EmergingText(d,s,skin,p,f,hover,time,Smooth(.747,.872,f.T),Smooth(.773,.923,f.T));
        if(f.T<.15)
        {
            d.Alpha(1-Smooth(.004,.15,f.T));
            d.Line(w*.5-11,h*.5+12.5,w*.5+11,h*.5+12.5,p.Line);d.Pop();
        }
        double size=24+6*Smooth(.009,.517,f.T)+11*k;
        Mark(d,skin,pins[0].X-size*.5,pins[0].Y-size*.5,size);
        GlideBadge(d,f,skin,p,pins[1],false,s.Count.Value);
        GlideBadge(d,f,skin,p,pins[2],true,1);
        d.Pop();
        d.DrawGeometry(null,Edge(skin is 1 or 4?"#F3FFFFFF":p.Line,1.17),shell);
    }
}
