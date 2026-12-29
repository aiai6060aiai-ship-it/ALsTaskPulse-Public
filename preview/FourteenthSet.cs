// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // The same pose controls the outer contour, the material and the pin
    // positions. There is no second transition when a gesture changes direction.
    private static double Sculpture(Glide f)=>f.Mode switch
    {
        Catalog.Infinity=>Smooth(.021,.397,f.T)*(1-Smooth(.468,.822,f.T)),
        Catalog.Stair=>Smooth(.006,.441,f.T)*(1-Smooth(.477,.929,f.T)),
        Catalog.Loom=>Smooth(.017,.418,f.T)*(1-Smooth(.459,.836,f.T)),
        _=>Smooth(.013,.41,f.T)*(1-Smooth(.478,.893,f.T))
    };
    private static double BlossomAngle(Glide f)=>f.Hand*(1.47*Smooth(.061,.843,f.T)-.734);

    private static Point FourteenthPin(Glide f,int index,double home)
    {
        double t=f.T,w=f.W,h=f.H;
        Point origin=new(21,index switch{0=>19,1=>43,_=>66.5});
        Point seat=index==0?new(30,29):new(home*f.Zoom,index==1?f.LiveY:f.DoneY);
        double x,y,travel;
        switch(f.Mode)
        {
            case Catalog.Infinity:
                double side=index switch{1=>-1,2=>1,_=>0};
                double arc=.24+1.025*Smooth(.186,.68,t);
                x=.5*w+side*(.252+.17*Math.Cos(arc))*w;
                y=.5*h+side*.346*h*Math.Sin(arc);
                x=Math.Clamp(x,20,w-20);
                travel=index==0?Smooth(.572,.836,t):Smooth(.647,.863,t);
                break;
            case Catalog.Stair:
                x=w*(.5+.069*f.Hand*(index-1));
                y=h*(index+.5)/3;
                travel=Smooth(.497,.815,t);
                break;
            case Catalog.Loom:
                x=w*(index switch{0=>.5,1=>.3,_=>.7});
                y=h*(index switch{0=>.1,1=>.5,_=>.9});
                y=Math.Clamp(y,20,h-20);
                travel=Smooth(.532,.834,t);
                break;
            default:
                double angle=BlossomAngle(f)-Math.PI*.5+(index==1?-1:1)*Math.PI*.8;
                double radius=index==0?0:.316;
                x=w*(.5+radius*Math.Cos(angle));
                y=h*(.5+radius*Math.Sin(angle));
                travel=index==0?Smooth(.507,.837,t):Smooth(.598,.831,t);
                break;
        }
        var point=new Point(Blend(origin.X,x,Smooth(.007,.25,t)),Blend(origin.Y,y,Smooth(.119,.369,t)));
        return point+(seat-point)*travel;
    }

    private static Brush FourteenthMask(Glide f,double q)
    {
        double w=f.W,h=f.H;
        GradientBrush mask=f.Mode switch
        {
            Catalog.Infinity=>new LinearGradientBrush
            {
                StartPoint=new(w*.5,0),EndPoint=new(w,0),SpreadMethod=GradientSpreadMethod.Reflect
            },
            Catalog.Stair=>new LinearGradientBrush{StartPoint=new(0,0),EndPoint=new(0,h)},
            Catalog.Loom=>new LinearGradientBrush
            {
                StartPoint=new(f.Left?0:w,0),EndPoint=new(f.Left?w:0,h)
            },
            _=>new RadialGradientBrush
            {
                Center=new(w*.5,h*.5),GradientOrigin=new(w*.5,h*.5),RadiusX=w*.712,RadiusY=h*.712
            }
        };
        mask.MappingMode=BrushMappingMode.Absolute;
        mask.GradientStops.Add(new(Colors.Black,1.28*q-.28));
        mask.GradientStops.Add(new(Colors.Transparent,1.28*q));
        return mask;
    }

    private static void DrawFourteenth(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double k=Sculpture(f);
        double w=f.W,h=f.H,r=f.Radius;
        if(k<.000001)
        {
            d.Shadow(0,0,w,h,r);
            d.Clip(0,0,w,h,r);
            Surface(d,skin,w,h,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();
            Border(d,skin,w,h,r);
            return;
        }
        if(f.Mode==Catalog.Stair)
        {
            StairPanel(d,s,skin,p,f,k,hover,time);
            return;
        }
        var outline=f.Mode switch
        {
            Catalog.Infinity=>InfinityOutline(f,k),
            Catalog.Loom=>ClothOutline(f,k),
            _=>BlossomOutline(f,k)
        };
        double relief=Smooth(.001,.226,k);
        d.Alpha(1-relief);d.Shadow(0,0,w,h,r);d.Pop();
        d.Alpha(relief);
        CastSilhouette(d,outline,4+k*5);
        d.At(-f.Hand*1.54*k,(f.Mode==Catalog.Loom?2.35:4.24)*k);
        var edge=f.Mode switch
        {
            Catalog.Infinity=>Tint("#BCDDF9","#293B82",52),
            Catalog.Loom=>Tint("#E3CEA8","#997960",76),
            _=>Tint("#E7D7FF","#715697",48)
        };
        d.DrawGeometry(edge,Edge("#B5FFFFFF",1.12),outline);
        d.Pop();d.Pop();
        d.PushClip(outline);
        Surface(d,skin,w,h,time);
        d.Alpha(k*(skin switch{1=>1,3=>.79,_=>.62}));
        switch(f.Mode)
        {
            case Catalog.Infinity:InfinityFinish(d,f,k);break;
            case Catalog.Loom:ClothFinish(d,f,k);break;
            case Catalog.Petals:BlossomFinish(d,f,k);break;
        }
        d.DrawGeometry(null,Edge("#59FFFFFF",5.4),outline);
        d.Pop();
        DrawLandmarks(d,s,skin,p,f,hover,time,false);
        d.Pop();
        d.Alpha(relief);
        d.DrawGeometry(null,Edge("#D9FBFFFF",1.25),outline);
        d.Pop();
        d.Alpha(1-relief);Border(d,skin,w,h,r);d.Pop();
        UprightPins(d,s,skin,p,f,static pt=>pt);
    }

    // BA · The eyelets are cut out of the actual surface. The crossover
    // has a travelling highlight above a separate, recessed return path.
    private static double Eyelets(Glide f)=>Smooth(.183,.401,f.T)*(1-Smooth(.5,.685,f.T));
    private static Geometry InfinityOutline(Glide f,double k)
    {
        double w=f.W,h=f.H,r=f.Radius;
        double rx=Blend(r,.242*w,k),ry=Blend(r,.5*h,k);
        double depth=h*.313*k;
        const double b=.55228475;
        var shell=new StreamGeometry();
        using(var g=shell.Open())
        {
            for(int turn=0;turn<2;turn++)
            {
                Point P(double x,double y)=>turn==0?new(x,y):new(w-x,h-y);
                if(turn==0)g.BeginFigure(P(rx,0),true,true);
                double dx=w*.5-rx;
                g.BezierTo(P(rx+.44*dx,0),P(w*.5-.32*dx,depth),P(w*.5,depth),true,true);
                g.BezierTo(P(w*.5+.32*dx,depth),P(w-rx-.44*dx,0),P(w-rx,0),true,true);
                g.BezierTo(P(w-rx+b*rx,0),P(w,ry-b*ry),P(w,ry),true,true);
                g.LineTo(P(w,h-ry),true,true);
                g.BezierTo(P(w,h-ry+b*ry),P(w-rx+b*rx,h),P(w-rx,h),true,true);
            }
        }
        double gap=Eyelets(f);
        if(gap<.0001)return shell;
        var shape=new GeometryGroup{FillRule=FillRule.EvenOdd};
        shape.Children.Add(shell);
        foreach(double u in new[]{.248,.752})
            shape.Children.Add(new EllipseGeometry(new(u*w,h*.5),w*.091*gap,h*.199*gap));
        shape.Freeze();
        return shape;
    }

    private static void InfinityFinish(DrawingContext d,Glide f,double k)
    {
        double w=f.W,h=f.H;
        var steel=new LinearGradientBrush{StartPoint=new(.076,0),EndPoint=new(0,1)};
        foreach(var (at,tone) in new (double,string)[]{
            (0,"#638CD1"),(.091,"#DDF9FF"),(.193,"#6CA6EC"),(.386,"#254895"),(.54,"#637ACA"),
            (.678,"#B5CEFB"),(.809,"#E1FFFF"),(.934,"#7290CE"),(1,"#313E8D")})
            steel.GradientStops.Add(new(Ink.Color(tone),at));
        d.Box(0,0,w,h,0,steel);
        double gap=Eyelets(f);
        if(gap>.001)
        {
            d.Alpha(Smooth(0,.36,gap));
            foreach(double u in new[]{.248,.752})
            {
                Point c=new(w*u,h*.5);
                d.DrawEllipse(null,Edge("#55303480",14),c,.091*w*gap,.199*h*gap);
                d.DrawEllipse(null,Edge("#C4CCF7FF",2.6),c,.091*w*gap+2,.199*h*gap+2);
            }
            d.Pop();
        }
        d.Alpha(k);
        Point Map(double x,double y)=>new((f.Left?1-x:x)*w,y*h);
        var bridge=new StreamGeometry();
        using(var g=bridge.Open())
        {
            g.BeginFigure(Map(.248,0),true,true);
            g.BezierTo(Map(.447,0),Map(.603,.698),Map(.752,.698),true,true);
            g.LineTo(Map(.752,1),true,true);
            g.BezierTo(Map(.544,1),Map(.364,.302),Map(.248,.302),true,true);
        }
        d.At(-f.Hand*3,5);
        d.DrawGeometry(Fill("#58102265"),Edge("#22102265",8),bridge);
        d.Pop();
        var sheen=new LinearGradientBrush{StartPoint=new(f.Left?.72:.28,.817),EndPoint=new(f.Left?.28:.72,.181)};
        foreach(var (at,tone) in new (double,string)[]{
            (0,"#3952A2"),(.298,"#6598E5"),(.52,"#DAF4FF"),(.646,"#FFFFFF"),(.84,"#8EC4EF"),(1,"#447BC6")})
            sheen.GradientStops.Add(new(Ink.Color(tone),at));
        var feather=new LinearGradientBrush(Colors.Transparent,Colors.Transparent,0);
        feather.GradientStops.Add(new(Colors.Black,.35));
        feather.GradientStops.Add(new(Colors.Black,.65));
        d.PushOpacityMask(feather);
        d.DrawGeometry(sheen,Edge("#A7DFFEFF",1.35),bridge);
        d.Pop();
        double sweep=Smooth(.117,.826,f.T);
        for(int i=0;i<2;i++)
        {
            double a=5.2*sweep+Math.PI*i;
            Point spot=Map(.248+.504*i+.164*Math.Cos(a),.5+.338*Math.Sin(a));
            d.DrawEllipse(Glow("#D0FFFFFF"),null,spot,w*.162,h*.23);
        }
        d.Pop();
    }

    // BB · A single page in axonometric projection. The two risers retract
    // at different times. All six adjoining edges share exact coordinates.
    private static void StairPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,double k,int hover,double time)
    {
        double w=f.W,h=f.H,t=f.T,r=f.Radius,pitch=h/3;
        var (sn,cs)=Math.SinCos(f.Hand*.648*k);
        var (sp,cp)=Math.SinCos(1.039*k);
        double first=sp*.306*h*Smooth(.019,.352,t)*(1-Smooth(.427,.788,t));
        double second=sp*.306*h*Smooth(.103,.457,t)*(1-Smooth(.571,.912,t));
        double sx=w/(w*cs+h*Math.Abs(sn));
        double sy=h/((h*cs+w*Math.Abs(sn))*cp+first+second);
        double x0=-Math.Min(0,h*sn)*sx,y0=-Math.Min(0,-w*sn)*cp*sy;
        double xx=cs*sx,xy=-sn*cp*sy,yx=sn*sx,yy=cs*cp*sy;
        Point Place(double x,double y,double drop)=>new(x0+x*xx+y*yx,y0+x*xy+y*yy+drop*sy);
        double bottom=first+second;
        var shell=new StreamGeometry();
        using(var g=shell.Open())
        {
            const double a=.44771525;
            Point Start(double x,double y)=>Place(x,y,0);
            Point End(double x,double y)=>Place(x,y,bottom);
            g.BeginFigure(Start(r,0),true,true);
            g.LineTo(Start(w-r,0),true,true);
            g.BezierTo(Start(w-a*r,0),Start(w,a*r),Start(w,r),true,true);
            g.LineTo(Start(w,pitch),true,true);
            g.LineTo(Place(w,pitch,first),true,true);
            g.LineTo(Place(w,2*pitch,first),true,true);
            g.LineTo(End(w,2*pitch),true,true);
            g.LineTo(End(w,h-r),true,true);
            g.BezierTo(End(w,h-a*r),End(w-a*r,h),End(w-r,h),true,true);
            g.LineTo(End(r,h),true,true);
            g.BezierTo(End(a*r,h),End(0,h-a*r),End(0,h-r),true,true);
            g.LineTo(End(0,2*pitch),true,true);
            g.LineTo(Place(0,2*pitch,first),true,true);
            g.LineTo(Place(0,pitch,first),true,true);
            g.LineTo(Start(0,pitch),true,true);
            g.LineTo(Start(0,r),true,true);
            g.BezierTo(Start(0,a*r),Start(a*r,0),Start(r,0),true,true);
        }
        double relief=Smooth(.003,.2,k);
        d.Alpha(1-relief);d.Shadow(0,0,w,h,r);d.Pop();
        d.Alpha(relief);
        CastSilhouette(d,shell,4+8*k);
        d.At(0,6*k);
        d.DrawGeometry(Tint("#496376","#183447",56),Edge("#C3EFFFEE",1.3),shell);
        d.Pop();d.Pop();
        var face=new DrawingGroup();
        using(var g=face.Open())
        {
            Surface(g,skin,w,h,time);
            for(int j=0;j<3;j++)
            {
                g.Alpha(k*(skin is 1 or 3?.94:.55));
                double y=pitch*j;
                g.Box(0,y,w,pitch,0,Tint("#71ADBE","#D6FBF7",107));
                double shimmer=Smooth(.076+j*.072,.656+j*.077,t);
                g.DrawEllipse(Glow("#F5FFFFFF"),null,new(w*(f.Left?shimmer:1-shimmer),y+.59*pitch),w*.55,pitch*.94);
                g.Box(4,y+4,w-8,pitch-8,Math.Min(14,pitch*.16),(Brush?)null,"#BEFFFFFF",1.34);
                g.Pop();
            }
            DrawLandmarks(g,s,skin,p,f,hover,time,false);
        }
        d.PushClip(shell);
        d.DrawGeometry(Fill("#B7E7EC"),null,shell);
        double[] levels=[0,first,bottom];
        for(int i=0;i<3;i++)
        {
            double level=levels[i],y=pitch*i;
            if(i>0&&level>levels[i-1])
            {
                var start=Place(0,y,levels[i-1]);
                var end=Place(w,y,levels[i-1]);
                var front=Place(0,y,level);
                var back=Place(w,y,level);
                var riser=new StreamGeometry();
                using(var g=riser.Open())
                {
                    g.BeginFigure(start,true,true);g.LineTo(end,true,true);
                    g.LineTo(back,true,true);g.LineTo(front,true,true);
                }
                var glaze=new LinearGradientBrush{StartPoint=new(0,.5),EndPoint=new(1,.5)};
                foreach(var (u,ink) in new (double,string)[]{
                    (0,"#648896"),(.159,"#1E4357"),(.542,"#517C8D"),(.81,"#306073"),(1,"#8AB3B8")})
                    glaze.GradientStops.Add(new(Ink.Color(ink),u));
                d.Alpha(Smooth(0,8,(level-levels[i-1])*sy));
                d.DrawGeometry(glaze,null,riser);
                d.PushClip(riser);
                d.DrawLine(Edge("#6B132542",10),start,end);
                d.DrawLine(Edge("#BEFCFFFF",3.2),start,end);
                d.DrawLine(Edge("#A8A3EFEF",2.1),front,back);
                d.Pop();d.Pop();
            }
            d.PushTransform(new MatrixTransform(xx,xy,yx,yy,x0,y0+level*sy));
            d.Clip(0,y-.12,w,pitch+.24);
            d.DrawDrawing(face);
            d.Pop();d.Pop();
        }
        d.Pop();
        d.DrawGeometry(null,Edge(skin is 1 or 4?"#F4FFFFFF":p.Line,1.28),shell);
        UprightPins(d,s,skin,p,f,pt=>
        {
            double v=pt.Y/pitch;
            double drop=first*Smooth(.87,1.13,v)+second*Smooth(1.87,2.13,v);
            return Place(pt.X,pt.Y,drop);
        });
    }

    // BC · The swinging widths leave real gaps between neighbouring bands.
    // The same strip rectangles are used for clipping, shading and weaving.
    private static Rect SilkStrip(Glide f,double k,int i,bool warp)
    {
        double width=(warp?f.W:f.H)/5;
        double phase=warp?(f.Left?i:4-i):4-i;
        double gap=k*(.085+.045*Math.Cos(phase*1.34-f.T*11.5))*width;
        double lo=i*width+(i==0?0:gap),hi=(i+1)*width-(i==4?0:gap);
        return warp?new(lo,0,hi-lo,f.H):new(0,lo,f.W,hi-lo);
    }

    private static Geometry ClothOutline(Glide f,double k)
    {
        var weave=new GeometryGroup{FillRule=FillRule.Nonzero};
        for(int i=0;i<5;i++)
        {
            double round=8*k;
            weave.Children.Add(new RectangleGeometry(SilkStrip(f,k,i,true),round,round));
            weave.Children.Add(new RectangleGeometry(SilkStrip(f,k,i,false),round,round));
        }
        var trim=new RectangleGeometry(new(0,0,f.W,f.H),f.Radius,f.Radius);
        var silhouette=new CombinedGeometry(GeometryCombineMode.Intersect,weave,trim);
        silhouette.Freeze();
        return silhouette;
    }

    private static void ClothFinish(DrawingContext d,Glide f,double k)
    {
        double w=f.W,h=f.H;
        LinearGradientBrush Silk(bool vertical)
        {
            var paint=new LinearGradientBrush{StartPoint=new(0,0),EndPoint=vertical?new(1,0):new(0,1)};
            foreach(var (u,warp,weft) in new (double,string,string)[]{
                (0,"#A58B76","#8A685B"),(.044,"#FFF9E7","#E1B991"),(.091,"#DBBFA7","#B89070"),
                (.235,"#F1E2CD","#CCA789"),(.417,"#FDF9F0","#EBC7A6"),
                (.681,"#EBDBCA","#CFB496"),(.918,"#BFA897","#B28F77"),
                (.959,"#EED8C3","#E1B791"),(1,"#9B8375","#8F7064")})
                paint.GradientStops.Add(new(Ink.Color(vertical?warp:weft),u));
            return paint;
        }
        var light=Silk(true);var dark=Silk(false);
        Drawing Band(int i,bool warp)
        {
            var rect=SilkStrip(f,k,i,warp);
            var art=new DrawingGroup();
            using(var g=art.Open())
            {
                g.Box(rect.X,rect.Y,rect.Width,rect.Height,8*k,warp?light:dark);
                double width=warp?rect.Width:rect.Height;
                for(int j=1;j<15;j++)
                {
                    double distance=j*width/15;
                    string hue=j%2==0?"#2EFFFFFF":"#136D4435";
                    if(warp)g.Line(rect.Left+distance,3,rect.Left+distance,h-3,hue,.67);
                    else g.Line(3,rect.Top+distance,w-3,rect.Top+distance,hue,.67);
                }
            }
            return art;
        }
        var vertical=Enumerable.Range(0,5).Select(i=>Band(i,true)).ToArray();
        var horizontal=Enumerable.Range(0,5).Select(i=>Band(i,false)).ToArray();
        foreach(var band in vertical)d.DrawDrawing(band);
        foreach(var band in horizontal)d.DrawDrawing(band);
        for(int j=0;j<5;j++)
        for(int i=0;i<5;i++)
        {
            bool up=(i+j)%2==0;
            Rect a=SilkStrip(f,k,i,true),b=SilkStrip(f,k,j,false);
            double cx=(a.Left+a.Right)*.5,cy=(b.Top+b.Bottom)*.5;
            d.Clip(w*i/5,h*j/5,w/5,h/5);
            if(up)
            {
                d.Box(a.X-3,b.Y,a.Width+6,b.Height,4,"#53563123");
                d.DrawDrawing(vertical[i]);
            }
            else
            {
                d.Box(a.X,b.Y-3,a.Width,b.Height+6,4,"#4D4A312C");
                d.DrawDrawing(horizontal[j]);
            }
            // The highlight runs in the direction of the yarn on top.
            double u=f.Left?i:4-i;
            double distance=(u+j-8*Smooth(.057,.872,f.T))/2.16;
            double beam=.265+.701*Math.Exp(-distance*distance);
            d.Alpha(beam);
            d.PushClip(new RectangleGeometry(up?a:b));
            d.DrawEllipse(Glow("#DCFFFAEB"),null,new(cx,cy),a.Width*(up?.811:.478),b.Height*(up?.478:.811));
            d.Pop();d.Pop();d.Pop();
        }
    }

    // BD · Follow the radius of the rounded rectangle all the way around,
    // then vary its length with five rotating lobes. The winding order and
    // the attachment of each petal to its neighbours stay unchanged.
    private static Point PetalEdge(Glide f,double k,double a)
    {
        double hw=f.W*.5,hh=f.H*.5,r=f.Radius;
        var (sn,cs)=Math.SinCos(a);
        double dx=hw*cs,dy=hh*sn;
        double ray=1/Math.Max(Math.Abs(cs),Math.Abs(sn));
        double cx=hw-r,cy=hh-r;
        if(Math.Abs(dx)*ray>cx&&Math.Abs(dy)*ray>cy)
        {
            double len=dx*dx+dy*dy,dot=cx*Math.Abs(dx)+cy*Math.Abs(dy);
            double det=dot*dot-len*(cx*cx+cy*cy-r*r);
            ray=(dot+Math.Sqrt(Math.Max(0,det)))/len;
        }
        double angle=a+Math.PI*.5-BlossomAngle(f);
        double petal=.455+.545*Math.Pow(.5+.5*Math.Cos(5*angle),.712);
        double reach=Blend(ray,petal,k);
        return new(hw+dx*reach,hh+dy*reach);
    }
    private static Geometry BlossomOutline(Glide f,double k)
    {
        var shape=new StreamGeometry();
        using(var g=shape.Open())
        {
            double angle=BlossomAngle(f)-.7*Math.PI;
            g.BeginFigure(PetalEdge(f,k,angle),true,true);
            for(int i=1;i<300;i++)g.LineTo(PetalEdge(f,k,angle+Math.Tau*i/300),true,true);
        }
        shape.Freeze();
        return shape;
    }
    private static void BlossomFinish(DrawingContext d,Glide f,double k)
    {
        double w=f.W,h=f.H,turn=BlossomAngle(f);
        Point center=new(w*.5,h*.5);
        Point At(double angle,double scale)=>new(center.X+.5*w*scale*Math.Cos(angle),center.Y+.5*h*scale*Math.Sin(angle));
        string[] hues=["#8778DB","#6495D7","#A078C9","#CA78A6","#9B7DE6"];
        string[] tips=["#DBDEFF","#C7FFFF","#E4CBFF","#FFDAE8","#D9BEFF"];
        d.Box(0,0,w,h,0,Tint("#ABB7F7","#B471B7",41));
        for(int i=0;i<5;i++)
        {
            double a=turn-Math.PI/2+i*Math.Tau/5,lo=a-Math.PI/5,hi=a+Math.PI/5;
            var petal=new StreamGeometry();
            using(var path=petal.Open())
            {
                path.BeginFigure(center,true,true);
                path.QuadraticBezierTo(At(lo-.39*f.Hand,.28),PetalEdge(f,k,lo),true,true);
                for(int j=1;j<=60;j++)path.LineTo(PetalEdge(f,k,lo+(hi-lo)*j/60),true,true);
                path.QuadraticBezierTo(At(hi-.39*f.Hand,.28),center,true,true);
            }
            double gloss=.378+.195*Math.Cos(a-1.89);
            var paint=new LinearGradientBrush
            {
                MappingMode=BrushMappingMode.Absolute,StartPoint=At(a-.936,.643),EndPoint=At(a+.863,.587)
            };
            paint.GradientStops.Add(new(Ink.Color(hues[i]),0));
            paint.GradientStops.Add(new(Ink.Color(tips[i]),gloss));
            paint.GradientStops.Add(new(Ink.Color("#FAFBFF"),gloss+.084));
            paint.GradientStops.Add(new(Ink.Color(hues[i]),.928));
            paint.GradientStops.Add(new(Ink.Color(tips[i]),1));
            d.DrawGeometry(paint,Edge("#85F6F7FF",1.02),petal);
            d.PushClip(petal);
            var fold=new StreamGeometry();
            using(var g=fold.Open())
            {
                g.BeginFigure(center,false,false);
                g.BezierTo(At(a-.477,.41),At(a-.208,.694),At(a+.045,.974),true,true);
            }
            d.DrawGeometry(null,Edge("#2F5642AA",8.5),fold);
            d.DrawGeometry(null,Edge("#BCFFFFFF",1.35),fold);
            d.DrawEllipse(Glow("#B7FFFFFF"),null,At(a-.16,.788),w*.157,h*.184);
            d.Pop();
        }
        d.DrawEllipse(Glow("#ED583F99"),null,center,w*.292,h*.292);
        d.DrawEllipse(Glow("#FAFCFAFF"),null,center,w*.178,h*.178);
    }

    private static void FourteenthRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double drift=1-q,sign=fromTop?-1:1;
        void Content()=>Row(d,skin,p,id,slot,hover,time,0);
        switch(mode)
        {
            case Catalog.Infinity:
                var loops=new GeometryGroup{FillRule=FillRule.Nonzero};
                for(int i=0;i<2;i++)
                    loops.Children.Add(new EllipseGeometry(new(80+140*i,27),15+88*q,7+46*q));
                d.PushClip(loops);
                d.PushTransform(new ScaleTransform(1-.21*drift,1,150,27));
                Content();d.Pop();d.Pop();
                break;
            case Catalog.Stair:
                for(int i=0;i<3;i++)
                {
                    double x=10+i*(280d/3);
                    d.Clip(x,0,280d/3+.11,54);
                    d.At(hand*8*drift,sign*(i-1)*14*drift);
                    Content();d.Pop();d.Pop();
                }
                break;
            case Catalog.Loom:
                for(int i=0;i<5;i++)
                {
                    d.Clip(10+56*i,0,56,54);
                    d.At(0,(i%2==0?1:-1)*sign*25*drift);
                    Content();d.Pop();d.Pop();
                }
                break;
            default:
                d.PushTransform(new RotateTransform(hand*sign*9*drift,150,27));
                d.PushTransform(new ScaleTransform(1-.28*drift,1-.22*drift,150,27));
                Content();d.Pop();d.Pop();
                break;
        }
    }
}
