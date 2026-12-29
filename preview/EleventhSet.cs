// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // Keep the logo and both counters attached to the surface. Project
    // their centres first, then typeset the glyphs upright at those points.
    private static Point PinPosition(Glide f,int pin,double home)
    {
        double t=f.T,w=f.W,h=f.H;
        Point start=new(21,pin switch{0=>19,1=>43,_=>66.5});
        Point end=pin==0?new(30,29):new(home*f.Zoom,pin==1?f.LiveY:f.DoneY);
        Point emerging;
        double land;
        switch(f.Mode)
        {
            case Catalog.Confluence:
            {
                double arm=f.Hand*BridgeOffset(f)*.5;
                double split=Math.Min(27,.17*w);
                double x=w*.5+(pin==2?-arm:arm)+(pin==0?-split:pin==1?split:0);
                double y=h*(pin==2?.766:.234);
                emerging=new(Blend(start.X,x,Smooth(.001,.342,t)),Blend(start.Y,y,Smooth(.122,.408,t)));
                land=Smooth(.474,.804,t);
                break;
            }
            case Catalog.Pendulum:
            {
                double x=pin switch{0=>w*.5,1=>w*.32,_=>w*.65};
                double y=pin switch{0=>19+10*Smooth(0,.378,t),1=>43+.257*(h-84),_=>66.5+.726*(h-84)};
                emerging=new(Blend(start.X,x,Smooth(0,.353,t)),y);
                land=pin==0?Smooth(.392,.696,t):Smooth(.236,.555,t);
                break;
            }
            case Catalog.Jade:
            {
                double turn=.88*f.Hand*Math.Sin(Math.PI*Smooth(.131,.742,t));
                double a=-Math.PI*.5+turn+(pin==1?-1:pin==2?1:0)*(2*Math.PI/3);
                double u=Smooth(.003,.346,t);
                var onRing=new Point(w*.5+Math.Max(0,w*.5-27)*Math.Cos(a),h*.5+(h*.5-27)*Math.Sin(a));
                emerging=start+(onRing-start)*u;
                land=Smooth(.623,.885,t);
                break;
            }
            default:
            {
                double v=pin switch{0=>.128,1=>.395,_=>.801};
                double u=Smooth(.004,.374,t);
                emerging=new(Blend(21,.5*w,u),Blend(start.Y,v*h,u));
                land=Smooth(.343,.784,t);
                break;
            }
        }
        return emerging+(end-emerging)*land;
    }

    private static void UprightPins(DrawingContext d,Pose s,int skin,Palette p,Glide f,Func<Point,Point> map)
    {
        Point logo=map(f.Logo);
        double size=24+6*Smooth(.003,.54,f.T);
        Mark(d,skin,logo.X-size*.5,logo.Y-size*.5,size);
        for(int i=0;i<2;i++)
        {
            bool done=i!=0;
            var center=map(f.Badge(done,RestingBadge(skin,done)));
            GlideBadge(d,f,skin,p,center,done,done?1:s.Count.Value);
        }
    }

    private static void DrawEleventh(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        if(f.Mode==Catalog.Pendulum)
        {
            SwingPanel(d,s,skin,p,f,hover,time);
            return;
        }
        if(f.Mode==Catalog.Torsion&&f.Crest>.00001)
        {
            TwistPanel(d,s,skin,p,f,hover,time);
            return;
        }
        if(f.Crest<=.00001)
        {
            d.Shadow(0,0,f.W,f.H,f.Radius);
            d.Clip(0,0,f.W,f.H,f.Radius);
            Surface(d,skin,f.W,f.H,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();
            Border(d,skin,f.W,f.H,f.Radius);
            return;
        }
        bool jade=f.Mode==Catalog.Jade;
        var outline=jade?RingOutline(f):BridgeOutline(f);
        double glint=f.Crest;
        double shaped=Smooth(.003,.19,glint);
        d.Alpha(1-shaped);
        d.Shadow(0,0,f.W,f.H,f.Radius);
        d.Pop();
        d.Alpha(shaped);
        CastSilhouette(d,outline,4+5*glint);
        d.At(0,3.15*glint);
        d.DrawGeometry(jade?Tint("#BFF4E3","#537D9A",67):Tint("#E4F6FF","#6287B8",62),
            Edge("#BCF8FFFF",1.3),outline);
        d.Pop();d.Pop();
        d.PushClip(outline);
        Surface(d,skin,f.W,f.H,time);
        d.Alpha(glint*(skin==1?1:.6));
        if(jade)JadeLight(d,f);
        else BridgeLight(d,f);
        d.DrawGeometry(null,Edge("#42FFFFFF",8),outline);
        d.DrawGeometry(null,Edge("#A3FFFFFF",2.6),outline);
        d.Pop();
        DrawLandmarks(d,s,skin,p,f,hover,time,false);
        d.Pop();
        d.Alpha(shaped);
        d.DrawGeometry(null,Edge("#E4F9FFFF",1.2),outline);d.Pop();
        d.Alpha(1-shaped);
        d.PushClip(outline);Border(d,skin,f.W,f.H,f.Radius);d.Pop();d.Pop();
        UprightPins(d,s,skin,p,f,static point=>point);
    }

    // AO · Both lobes share a pair of cubic boundaries. A common vertical
    // tangent at mid-height keeps the neck smooth as the ends shear apart.
    private static double BridgePhase(Glide f)=>Smooth(.029,.429,f.T)*(1-Smooth(.458,.863,f.T));
    private static double BridgeOffset(Glide f)=>.218*f.W*BridgePhase(f);

    private static Geometry BridgeOutline(Glide f)
    {
        double w=f.W,h=f.H,mid=h*.5,amount=BridgePhase(f),delta=BridgeOffset(f);
        double upper=f.Left?delta:0,lower=delta-upper;
        double span=w-delta,neck=Blend(w*.5,Math.Min(29,w*.267),amount);
        double r=Blend(f.Radius,Math.Min(span*.496,h*.235),amount);
        double right=w*.5+neck,left=w*.5-neck;
        double grip=(mid-r)*.591,k=.55228475*r;
        var path=new StreamGeometry();
        using(var g=path.Open())
        {
            double a=upper,b=upper+span,c=lower,e=lower+span;
            g.BeginFigure(new(a+r,0),true,true);
            g.LineTo(new(b-r,0),true,true);
            void Curve(double x1,double y1,double x2,double y2,double x3,double y3)=>
                g.BezierTo(new(x1,y1),new(x2,y2),new(x3,y3),true,true);
            Curve(b-r+k,0,b,r-k,b,r);
            Curve(b,r+grip,right,mid-grip,right,mid);
            Curve(right,mid+grip,e,h-r-grip,e,h-r);
            Curve(e,h-r+k,e-r+k,h,e-r,h);
            g.LineTo(new(c+r,h),true,true);
            Curve(c+r-k,h,c,h-r+k,c,h-r);
            Curve(c,h-r-grip,left,mid+grip,left,mid);
            Curve(left,mid-grip,a,r+grip,a,r);
            Curve(a,r-k,a+r-k,0,a+r,0);
        }
        path.Freeze();return path;
    }

    private static void BridgeLight(DrawingContext d,Glide f)
    {
        double w=f.W,h=f.H,arm=f.Hand*BridgeOffset(f)*.5;
        var sheen=new LinearGradientBrush{StartPoint=new(.15,0),EndPoint=new(.85,1)};
        foreach(var (offset,ink) in new (double,string)[]{
            (0,"#C3FFFFFF"),(.235,"#6EB9EFFF"),(.42,"#92688BDB"),
            (.545,"#ADB3EDFF"),(.66,"#69FFFFFF"),(.91,"#927569D5"),(1,"#C3C6F6FF")})
            sheen.GradientStops.Add(new(Ink.Color(ink),offset));
        d.Box(0,0,w,h,0,sheen);
        d.DrawEllipse(Glow("#D8FFFFFF"),null,new(.43*w+arm,.097*h),.41*w,.14*h);
        d.DrawEllipse(Glow("#B3B9FFF2"),null,new(.52*w-arm,.804*h),.52*w,.23*h);
        d.DrawEllipse(Glow("#C5FFFFFF"),null,new(.5*w,.5*h),.113*w,.29*h);
        double y=h*Smooth(.008,.936,f.T);
        d.DrawEllipse(Glow("#B6E8FFFF"),null,new(w*.49,y),.32*w,.105*h);
    }

    // AP · The suspension point sweeps away from the dock. The outside
    // corner follows a longer arc, then makes one small counter-swing.
    private static void SwingPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double w=f.W,h=f.H,t=f.T,r=f.Radius;
        double swing=.608*Smooth(.004,.399,t)-.672*Smooth(.381,.786,t)+.064*Smooth(.771,.997,t);
        double angle=-f.Hand*swing;
        var (sn,cs)=Math.SinCos(angle);
        double reach=w*cs+h*Math.Abs(sn);
        // Reserve the width of the entire swing, including a six-row list.
        double scale=Math.Min(1,302/Math.Max(w,reach));
        double dx=f.Hand*((reach*scale-w)*.5+Math.Min(11,Math.Max(0,302-reach*scale)*.4)*f.Crest);
        double dy=-Math.Min(26,.066*h)*f.Crest;
        var pin=f.Logo;
        double a=scale*cs,b=scale*sn;
        var transform=new Matrix(a,b,-b,a,
            dx+w*.5-a*w*.5+b*h*.5,dy+h*.5-b*w*.5-a*h*.5);
        d.PushTransform(new MatrixTransform(transform));
        d.Shadow(0,0,w,h,r);
        if(f.Crest>0)
        {
            double weight=f.Crest;
            d.Alpha(weight);
            var edge=new LinearGradientBrush{StartPoint=new(0,0),EndPoint=new(1,.6)};
            foreach(var (at,color) in new (double,string)[]{
                (0,"#4F596D"),(.135,"#A8ABAE"),(.232,"#FFF7E9"),(.39,"#AB9E91"),
                (.61,"#6D7688"),(.76,"#DFE1E0"),(.927,"#A69C8F"),(1,"#F6F2EE")})
                edge.GradientStops.Add(new(Ink.Color(color),at));
            d.At(-f.Hand*3.2*weight,6.8*weight);
            d.Box(0,0,w,h,r,edge,"#7C54586B",1.1);
            d.Pop();
            d.At(-f.Hand*1.6*weight,3.4*weight);
            d.Box(0,0,w,h,r,edge,"#95FFFFFF",1.1);
            d.Pop();d.Pop();
        }
        d.Clip(0,0,w,h,r);
        Surface(d,skin,w,h,time);
        d.Alpha(f.Crest*(skin==1?.94:.39));
        d.Box(0,0,w,h,0,Tint("#BAFFFFFF","#9FC5BBAF",71));
        double source=.79-1.22*t;
        var reflection=new LinearGradientBrush
        {
            StartPoint=new(source,.14),EndPoint=new(source+.61,.365)
        };
        reflection.GradientStops.Add(new(Ink.Color("#00FFFFFF"),0));
        reflection.GradientStops.Add(new(Ink.Color("#D7FFFFFF"),.44));
        reflection.GradientStops.Add(new(Ink.Color("#00FFFFFF"),1));
        d.Box(0,0,w,h,0,reflection);
        d.Box(2.2,2.2,w-4.4,h-4.4,r-2,(Brush?)null,"#AFE2D8D0",1.15);
        d.Pop();
        DrawLandmarks(d,s,skin,p,f,hover,time,false);
        d.Alpha(Smooth(.069,.3,t)*(1-Smooth(.469,.665,t)));
        d.Dot(pin.X,pin.Y,21.3,"#B6FFFFFF","#8F8B8176",1.1);
        d.DrawEllipse(null,Edge("#BAFFFFFF",1.4),pin,19.7,19.7);
        d.Pop();d.Pop();
        Border(d,skin,w,h,r);
        d.Pop();
        UprightPins(d,s,skin,p,f,transform.Transform);
    }

    // AQ · The aperture is real negative space, including in the shadow
    // geometry. Its edge never passes through the three travelling markers.
    private static double Roundness(Glide f)=>Smooth(.02,.355,f.T)*(1-Smooth(.498,.873,f.T));
    private static double Bore(Glide f)=>Smooth(.274,.448,f.T)*(1-Smooth(.504,.734,f.T));
    private static double RingRadius(Glide f)=>Blend(f.Radius,Math.Min(f.W,f.H)*.5,Roundness(f));
    private static Geometry RingOutline(Glide f)
    {
        double r=RingRadius(f),hole=Bore(f);
        var shape=new GeometryGroup{FillRule=FillRule.EvenOdd};
        shape.Children.Add(new RectangleGeometry(new(0,0,f.W,f.H),r,r));
        if(hole>0)
            shape.Children.Add(new EllipseGeometry(new(f.W*.5,f.H*.5),
                Math.Max(0,f.W*.5-54)*hole,Math.Max(0,f.H*.5-54)*hole));
        shape.Freeze();
        return shape;
    }

    private static void JadeLight(DrawingContext d,Glide f)
    {
        double w=f.W,h=f.H,r=RingRadius(f),hole=Bore(f);
        Point c=new(w/2,h/2);
        var shade=new LinearGradientBrush{StartPoint=new(.05,.01),EndPoint=new(.9,.98)};
        foreach(var (u,color) in new (double,string)[]{
            (0,"#B1F8FFFF"),(.169,"#F6CCF4E1"),(.378,"#CC6AC7BB"),
            (.59,"#E7EDFFF6"),(.712,"#C981D7CA"),(.86,"#DF57AAA9"),(1,"#FFC1FAE4")})
            shade.GradientStops.Add(new(Ink.Color(color),u));
        d.Box(0,0,w,h,0,shade);
        d.Box(3,3,w-6,h-6,r-3,(Brush?)null,"#A3EFFFF6",3.3);
        d.Box(7,7,w-14,h-14,Math.Max(0,r-7),(Brush?)null,"#53419994",1);
        if(hole<=.001)return;
        double rx=(w*.5-54)*hole,ry=(h*.5-54)*hole;
        d.Alpha(Smooth(.001,.22,hole));
        d.DrawEllipse(null,Edge("#444D8D9F",20),c,rx,ry);
        d.DrawEllipse(null,Edge("#61478D8F",9),c,rx,ry);
        d.DrawEllipse(null,Edge("#E4F2FFFF",2.1),c,rx+2,ry+2);
        d.DrawEllipse(null,Edge("#AD6CB3A9",1.3),c,rx+5.5,ry+5.5);
        double travel=f.Hand*(f.T*7.58-3.03);
        for(int i=0;i<2;i++)
        {
            double a=travel+Math.PI*i;
            var spot=c+new Vector((w*.5-24)*Math.Cos(a),(h*.5-24)*Math.Sin(a));
            d.At(spot.X,spot.Y);
            d.PushTransform(new RotateTransform(a*180/Math.PI));
            d.DrawEllipse(Glow("#EDFFFFFF"),null,new Point(),32,72);d.Pop();d.Pop();
        }
        d.Pop();
    }

    // AR · Cross sections turn through opposite angles about a moving spine.
    // The two edges, their bevel and the pins all use the same projection.
    private static void TwistPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        const int across=10,along=64;
        double w=f.W,h=f.H,t=f.T;
        double bend=f.Crest,phase=(.456-t)*1.09;
        double pitch=.087*bend;
        var (sp,cp)=Math.SinCos(pitch);
        double Turn(double v)=>1.12*f.Hand*bend*Math.Cos(Math.PI*v+phase);
        Point3D Vertex(double u,double v)
        {
            var (sn,cs)=Math.SinCos(Turn(v));
            double x=(u-.5)*w;
            double y=(v-.5)*h;
            double drift=.344*f.Hand*bend*w*Math.Sin(2*Math.PI*v+phase);
            double depth=x*sn+.109*w*bend*Math.Cos(2*Math.PI*v+phase);
            return new(x*cs+drift,y*cp-depth*sp,y*sp+depth*cp);
        }
        Rect bounds=Rect.Empty;
        for(int i=0;i<=along;i++)
        for(int j=0;j<2;j++)
        {
            var pt=Vertex(j,i/(double)along);
            bounds.Union(new Point(pt.X,pt.Y));
        }
        double sx=w/bounds.Width,sy=h/bounds.Height;
        Point Screen(double x,double y)
        {
            var pt=Vertex(x/w,y/h);
            return new((pt.X-bounds.X)*sx,(pt.Y-bounds.Y)*sy);
        }
        var outline=ProjectedOutline(w,h,f.Radius,Screen);
        double shaped=Smooth(.009,.176,bend);
        d.Alpha(1-shaped);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        d.Alpha(shaped);
        CastSilhouette(d,outline,4+bend*6);
        d.At(-f.Hand*3.8*bend,3.6*bend);
        var rim=new LinearGradientBrush{StartPoint=new(0,0),EndPoint=new(.25,1)};
        foreach(var (x,tone) in new (double,string)[]{
            (0,"#D7D2FF"),(.25,"#696B9C"),(.47,"#CBF2FF"),(.64,"#686897"),(.86,"#BAB2FB"),(1,"#E1EBFF")})
            rim.GradientStops.Add(new(Ink.Color(tone),x));
        d.DrawGeometry(rim,Edge("#EDFFFFFF",1.3),outline);
        d.Pop();d.Pop();

        var face=new DrawingGroup();
        using(var g=face.Open())
        {
            g.PushTransform(new ScaleTransform(300/w,1));
            g.Clip(0,0,w,h,f.Radius);
            Surface(g,skin,w,h,time);
            var lighting=new LinearGradientBrush{StartPoint=new(.536,0),EndPoint=new(.464,1)};
            for(int i=0;i<=along;i++)
            {
                double v=i/(double)along;
                double a=Turn(v);
                double diffuse=Math.Sin(a-.23);
                double highlight=Math.Pow(Math.Max(0,Math.Cos(a+.42*f.Hand)),22);
                double pearl=Math.Pow(Math.Max(0,Math.Cos(a-.856*f.Hand)),32);
                var color=System.Windows.Media.Color.FromRgb(
                    (byte)Math.Clamp(151+58*diffuse+130*highlight+52*pearl,0,255),
                    (byte)Math.Clamp(168+54*diffuse+112*highlight+8*pearl,0,255),
                    (byte)Math.Clamp(238+14*diffuse+42*highlight+21*pearl,0,255));
                lighting.GradientStops.Add(new(color,v));
            }
            g.Alpha(bend*(skin==1?.88:.57));
            g.Box(0,0,w,h,0,lighting);
            g.Box(0,0,w,h,0,Tint("#B5F0F6FF","#002056B8",f.Left?0:180));
            g.Box(2.6,2.6,w-5.2,h-5.2,f.Radius-2,(Brush?)null,"#8FFFFFFF",1.3);
            g.Pop();
            DrawLandmarks(g,s,skin,p,f,hover,time,false);
            g.Pop();
            Border(g,skin,w,h,f.Radius);
            g.Pop();
        }
        var mesh=new MeshGeometry3D();
        for(int j=0;j<=along;j++)
        for(int i=0;i<=across;i++)
        {
            double u=i/(double)across,v=j/(double)along;
            var pt=Vertex(u,v);
            int n=mesh.Positions.Count;
            mesh.Positions.Add(new((pt.X-bounds.X)*sx-w*.5,h*.5-(pt.Y-bounds.Y)*sy,pt.Z));
            mesh.TextureCoordinates.Add(new(u,v));
            if(i>0&&j>0)FaceQuad(mesh,n-across-2,n-1,n-across-1,n);
        }
        TexturedMesh(d,face,h,mesh,new Rect(-3,-3,w+6,h+6));
        d.Alpha(bend);
        d.DrawGeometry(null,Edge("#E5FFFFFF",1.52),outline);
        d.Pop();
        UprightPins(d,s,skin,p,f,point=>Screen(point.X,point.Y));
    }

    private static void EleventhRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double phase=1-q,sign=fromTop?-1:1;
        void Content()=>Row(d,skin,p,id,slot,hover,time,0);
        switch(mode)
        {
            case Catalog.Confluence:
            {
                double span=20+140*q;
                var mask=new GeometryGroup{FillRule=FillRule.Nonzero};
                mask.Children.Add(new EllipseGeometry(new(74,27),span,7+60*q));
                mask.Children.Add(new EllipseGeometry(new(226,27),span,7+60*q));
                d.PushClip(mask);
                d.PushTransform(new ScaleTransform(1-.09*phase,1-.19*phase,150,27));
                Content();
                d.Pop();d.Pop();
                break;
            }
            case Catalog.Pendulum:
            {
                double angle=hand*sign*(8.25*phase-2.2*Math.Sin(Math.PI*q));
                d.PushTransform(new RotateTransform(angle,hand>0?32:268,14));
                d.At(9*phase*hand,0);
                Content();
                d.Pop();d.Pop();
                break;
            }
            case Catalog.Jade:
            {
                // The row grows around a real opening, like the larger ring.
                double outer=16+144*q,inner=outer*.72*(1-Smooth(.2,.776,q));
                var annulus=new GeometryGroup{FillRule=FillRule.EvenOdd};
                annulus.Children.Add(new EllipseGeometry(new(150,27),outer,10+37*q));
                if(inner>.01)annulus.Children.Add(new EllipseGeometry(new(150,27),inner,16*phase));
                d.PushClip(annulus);
                Content();d.Pop();
                d.Alpha(Math.Sin(Math.PI*q)*.62);
                d.DrawGeometry(null,Edge(p.Done,1.05),annulus);
                d.Pop();
                break;
            }
            default:
            {
                // Two ends travel in opposite directions around the midpoint.
                d.PushTransform(new SkewTransform(hand*18*phase,sign*3.7*phase,150,27));
                d.PushTransform(new ScaleTransform(1-.139*phase,1-.11*phase,150,27));
                Content();
                d.Pop();d.Pop();
                break;
            }
        }
    }
}
