// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // Each intermediate form and its lighting depend only on the current
    // spring position. Reversing a gesture retraces the same surface.
    private static double ThirteenthShape(Glide f)=>f.Mode switch
    {
        Catalog.Folio=>Smooth(.009,.367,f.T)*(1-Smooth(.415,.923,f.T)),
        Catalog.Vinyl=>Smooth(.006,.353,f.T)*(1-Smooth(.497,.858,f.T)),
        Catalog.Equalizer=>Smooth(.071,.391,f.T)*(1-Smooth(.493,.837,f.T)),
        _=>Smooth(.019,.405,f.T)*(1-Smooth(.456,.92,f.T))
    };

    private static double GrooveTurn(double t)=>1.272*Smooth(.168,.474,t)+.828*Smooth(.334,.758,t);

    private static Point ThirteenthPin(Glide f,int index,double home)
    {
        double w=f.W,h=f.H,t=f.T;
        var start=new Point(21,index switch{0=>19,1=>43,_=>66.5});
        var rest=index==0?new Point(30,29):new Point(home*f.Zoom,index==1?f.LiveY:f.DoneY);
        Point guide;
        double land;
        switch(f.Mode)
        {
            case Catalog.Folio:
                guide=new(Blend(21,w*(index switch{0=>.5,1=>.227,_=>.773}),Smooth(.001,.244,t)),
                    Blend(start.Y,h*(index==0?.213:.544),Smooth(.083,.396,t)));
                land=Smooth(.438,.795,t);
                break;
            case Catalog.Vinyl:
                double orbit=index switch{0=>0,1=>-.342,_=>.342};
                double angle=GrooveTurn(t);
                guide=new(Blend(21,w*(.5-f.Hand*orbit*Math.Cos(angle)),Smooth(.004,.19,t)),
                    Blend(start.Y,h*(.5+orbit*Math.Sin(angle)),Smooth(.123,.338,t)));
                land=index==0?Smooth(.503,.813,t):Smooth(.604,.841,t);
                break;
            case Catalog.Equalizer:
                double u=index switch{0=>.138,1=>.5,_=>.862};
                guide=new(21+u*(w-42),Blend(start.Y,h*.5,Smooth(.129,.377,t)));
                land=Smooth(.498,.837,t);
                break;
            default:
                double v=index switch{0=>.144,1=>.488,_=>.824};
                guide=new(Blend(21,w*(.5+f.Hand*(index-1)*.103),Smooth(.002,.367,t)),
                    Blend(start.Y,h*v,Smooth(.03,.378,t)));
                land=Smooth(.436,.813,t);
                break;
        }
        return guide+(rest-guide)*land;
    }

    // Let the text emerge in the same direction as its supporting material.
    private static Brush ThirteenthMask(Glide f,double q)
    {
        Point center=new(f.W*.5,f.H*.5);
        GradientBrush ramp=f.Mode switch
        {
            Catalog.Vinyl=>new RadialGradientBrush
            {
                Center=center,GradientOrigin=center,RadiusX=f.W*.711,RadiusY=f.H*.711
            },
            Catalog.Sail=>new LinearGradientBrush
            {
                StartPoint=new(f.Left?0:f.W,f.H),EndPoint=new(f.Left?f.W:0,0)
            },
            _=>new LinearGradientBrush
            {
                StartPoint=center,EndPoint=f.Mode==Catalog.Folio?new(f.W,center.Y):new(center.X,f.H),
                SpreadMethod=GradientSpreadMethod.Reflect
            }
        };
        ramp.MappingMode=BrushMappingMode.Absolute;
        double edge=q*1.32;
        ramp.GradientStops.Add(new(Colors.Black,edge-.32));
        ramp.GradientStops.Add(new(Colors.Transparent,edge));
        return ramp;
    }

    private static void DrawThirteenth(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double k=ThirteenthShape(f);
        if(k<=.000001)
        {
            d.Shadow(0,0,f.W,f.H,f.Radius);
            d.Clip(0,0,f.W,f.H,f.Radius);
            Surface(d,skin,f.W,f.H,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();
            Border(d,skin,f.W,f.H,f.Radius);
            return;
        }
        switch(f.Mode)
        {
            case Catalog.Folio:OpenFolio(d,s,skin,p,f,k,hover,time);break;
            case Catalog.Vinyl:RecordPanel(d,s,skin,p,f,k,hover,time);break;
            case Catalog.Equalizer:PulsePanel(d,s,skin,p,f,k,hover,time);break;
            case Catalog.Sail:WindPanel(d,s,skin,p,f,k,hover,time);break;
        }
    }

    // The book and sail share a camera and texture sampler. Generate the
    // silhouette and all three upright pin positions from the same vertices.
    private static void ProjectSheet(DrawingContext d,Pose s,int skin,Palette p,Glide f,double k,
        int hover,double time,Func<double,double,Point3D> vertex,Action<DrawingContext> coat)
    {
        const int cols=48,rows=32;
        double w=f.W,h=f.H,r=f.Radius;
        bool book=f.Mode==Catalog.Folio;
        var mesh=new MeshGeometry3D();
        Rect range=Rect.Empty;
        for(int j=0;j<=rows;j++)
        for(int i=0;i<=cols;i++)
        {
            double u=i/(double)cols,v=j/(double)rows;
            Point3D pt=vertex(u,v);
            range.Union(new Point(pt.X,pt.Y));
            int n=mesh.Positions.Count;
            mesh.Positions.Add(pt);
            mesh.TextureCoordinates.Add(new(u,v));
            if(i>0&&j>0)FaceQuad(mesh,n-cols-2,n-1,n-cols-1,n);
        }
        double sx=w/range.Width,sy=h/range.Height;
        Point Fit(Point3D pt)=>new((pt.X-range.X)*sx,(pt.Y-range.Y)*sy);
        Point Screen(double x,double y)=>Fit(vertex(x/w,y/h));
        for(int n=0;n<mesh.Positions.Count;n++)
        {
            var pt=mesh.Positions[n];
            var at=Fit(pt);
            mesh.Positions[n]=new(at.X-w*.5,h*.5-at.Y,pt.Z);
        }
        var shape=ProjectedOutline(w,h,r,Screen);
        double raised=Smooth(.001,.24,k);
        d.Alpha(1-raised);d.Shadow(0,0,w,h,r);d.Pop();
        d.Alpha(raised);
        CastSilhouette(d,shape,4+k*(book?6:9));
        d.At(-f.Hand*(book?.5:2.2)*k,(book?5.2:2.1)*k);
        d.DrawGeometry(book?Tint("#7E99BE","#4765A4",61):Tint("#C5B2B0","#907D97",55),
            Edge("#B0FCFFFF",1.05),shape);
        d.Pop();
        if(book)
        {
            d.At(0,2.6*k);
            d.DrawGeometry(Tint("#F5FAFF","#A9BDDF",77),Edge("#FCFFFFFF",1.06),shape);
            d.Pop();
        }
        d.Pop();
        var page=new DrawingGroup();
        using(var g=page.Open())
        {
            g.PushTransform(new ScaleTransform(300/w,1));
            g.Clip(0,0,w,h,r);
            Surface(g,skin,w,h,time);
            g.Alpha(k*(skin==1?1:skin==3?.76:.55));
            coat(g);
            g.Pop();
            DrawLandmarks(g,s,skin,p,f,hover,time,false);
            g.Pop();
            Border(g,skin,w,h,r);
            g.Pop();
        }
        TexturedMesh(d,page,h,mesh,new Rect(-3,-3,w+6,h+6));
        d.Alpha(k);d.DrawGeometry(null,Edge("#D8FCFFFF",1.48),shape);d.Pop();
        UprightPins(d,s,skin,p,f,pt=>Screen(pt.X,pt.Y));
    }

    // AW · The spine is a rounded, tangent-continuous bend. The rigid parts
    // of both leaves recede from the viewer as they rotate around its ends.
    private static void OpenFolio(DrawingContext d,Pose s,int skin,Palette p,Glide f,double k,int hover,double time)
    {
        double w=f.W,h=f.H,angle=k*1.015;
        double roll=Math.Min(w*.147,18),joint=roll*angle;
        var (sn,cs)=Math.SinCos(angle);
        var (st,ct)=Math.SinCos(.537*k);
        var (sy,cy)=Math.SinCos(.144*k*f.Hand*Math.Cos(5.16*f.T));
        Point3D Project(double u,double v)
        {
            double side=Math.Sign(u-.5),distance=Math.Abs(u-.5)*w;
            double turn=Math.Min(distance/roll,angle);
            double outer=Math.Max(0,distance-joint);
            double x=side*(roll*Math.Sin(turn)+outer*cs);
            double z=-roll*(1-Math.Cos(turn))-outer*sn;
            double y=(v-.5)*h;
            double horizontal=x*cy+z*sy,depth=z*cy-x*sy;
            double vertical=y*ct+depth*st,forward=depth*ct-y*st;
            double scale=862/(862-forward);
            return new(horizontal*scale,vertical*scale,forward);
        }
        void Finish(DrawingContext g)
        {
            var glass=new LinearGradientBrush{StartPoint=new(f.Left?1:0,0),EndPoint=new(f.Left?0:1,0)};
            foreach(var (at,color) in new (double,string)[]{
                (0,"#ECF5FF"),(.11,"#B9D6FE"),(.412,"#7695D3"),(.473,"#526DA9"),
                (.496,"#C4DFFF"),(.504,"#FFFFFF"),(.537,"#A5BFEA"),(.647,"#E7F2FF"),
                (.917,"#FAFDFF"),(1,"#BFD5F3")})
                glass.GradientStops.Add(new(Ink.Color(color),at));
            g.Box(0,0,w,h,0,glass);
            g.Box(4,4,w-8,h-8,f.Radius-3.5,(Brush?)null,"#81FFFFFF",1.2);
            g.Line(w*.5,2,w*.5,h-2,"#B7E5F5FF",1.3);
            double offset=w*(.04+.46*Smooth(.051,.716,f.T));
            for(int i=0;i<2;i++)
                g.DrawEllipse(Glow("#93FCFFFF"),null,new(w*.5+(i==0?-offset:offset),h*.26),w*.18,h*.83);
        }
        ProjectSheet(d,s,skin,p,f,k,hover,time,Project,Finish);
    }

    // AX · The outside corner becomes a disc before the spindle moves.
    // The groove markings rotate with the readouts, while the specular
    // reflections move much less, as they would under fixed studio lights.
    private static void RecordPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,double k,int hover,double time)
    {
        double w=f.W,h=f.H,r=Math.Min(w,h)*.5;
        double corner=Blend(f.Radius,r,k);
        d.Shadow(0,0,w,h,corner);
        d.Alpha(k);
        d.Box(0,5*k,w,h,corner,Tint("#34445B","#090D16",81),"#667487",1.2);
        d.Box(0,2*k,w,h,corner,Tint("#8391A8","#2D3546",49),"#BDCEE4",.93);
        d.Pop();
        d.Clip(0,0,w,h,corner);
        Surface(d,skin,w,h,time);
        double ink=k*(1-Smooth(.522,.769,f.T));
        d.Alpha(ink);
        d.Box(0,0,w,h,corner,Tint("#263041","#0A0F19",51));
        d.At(w*.5,h*.5);
        d.PushTransform(new ScaleTransform(r/120,r/120));
        void Ring(double size,string color,double width)=>d.DrawEllipse(null,Edge(color,width),new(),size,size);
        d.Dot(0,0,119,"#101621","#CADAED",1.36);
        Ring(115.5,"#536175",2.5);Ring(112,"#060B11",3.3);
        // Paired fans of reflected light are anisotropic across the grooves.
        double rotation=-f.Hand*GrooveTurn(f.T);
        d.PushTransform(new RotateTransform(-29+rotation*9.4));
        var band=new LinearGradientBrush{StartPoint=new(0,0),EndPoint=new(1,0)};
        foreach(var (at,color) in new (double,string)[]{
            (0,"#051F2F46"),(.245,"#03253C5B"),(.344,"#26325078"),(.417,"#526A85B3"),
            (.481,"#A9B9C9DB"),(.515,"#A7E1EAFF"),(.547,"#685B7390"),(.633,"#36294365"),
            (.754,"#201A2B48"),(1,"#020D1C32")})
            band.GradientStops.Add(new(Ink.Color(color),at));
        d.DrawEllipse(band,null,new(),110,110);
        d.DrawEllipse(Glow("#C0A2A8C5"),null,new(6,-77),25,46);
        d.Pop();
        for(int i=0;i<34;i++)
        {
            double radius=38+2.075*i;
            Ring(radius,i%9==0?"#C20E131D":"#69334156",i%9==0?1.7:.88);
            Ring(radius+.86,i%9==0?"#947D929F":"#406D85AA",.57);
        }
        Ring(109.3,"#93BCCBDC",.79);
        d.PushTransform(new RotateTransform(rotation*180/Math.PI));
        for(int j=0;j<3;j++)
        {
            double start=j*2*Math.PI/3;
            for(int i=0;i<5;i++)
            {
                double a=start+.036*i;
                double x=Math.Sin(a),y=-Math.Cos(a),end=i==0?109:112;
                d.Line(end*x,end*y,115*x,115*y,i==0?"#FFDBAB":"#88E8F2FF",i==0?1.68:1.02);
            }
        }
        d.DrawEllipse(Tint("#E9DFCA","#857054",67),Edge("#FDF2DA",1.05),new(),35,35);
        d.Dot(0,0,30,"#1A2436","#6B5136",.85);
        d.DrawEllipse(Tint("#FFFFF8","#BABDC4",51),null,new(),23,23);
        Ring(27.5,"#A6F3CE98",.7);
        d.Dot(0,-31.9,1.25,"#FFFCF2");
        d.Pop();d.Pop();d.Pop();d.Pop();
        DrawLandmarks(d,s,skin,p,f,hover,time,false);
        d.Pop();
        Border(d,skin,w,h,corner);
        UprightPins(d,s,skin,p,f,static pt=>pt);
    }

    // AY · One connected contour. The amplitude travelling from the dock
    // drives both sides, leaving a continuous rail for the three markers.
    private static void PulsePanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,double k,int hover,double time)
    {
        const int rods=15;
        double w=f.W,h=f.H,step=w/rods;
        double gap=Math.Min(3.12,.225*step)*k;
        double floor=h*.434*k;
        double front=Smooth(.052,.777,f.T)*1.18-.085;
        static double Bump(double distance,double width)=>Math.Exp(-Math.Pow(distance/width,2));
        double[] tips=new double[rods];
        for(int j=0;j<rods;j++)
        {
            double u=(j+.5)/rods;
            double v=f.Left?u:1-u;
            double x=v-front;
            double peak=.836*Bump(x,.104)+.437*Bump(x+.248,.071)+.332*Bump(x-.229,.073);
            double balance=.09+.146*Math.Pow(Math.Sin(j*1.215-f.T*6.274),2);
            double height=.278+.722*Math.Min(1,peak+balance);
            tips[j]=.5*h*(1-height)*k;
        }
        var body=new StreamGeometry();
        using(var g=body.Open())
        {
            const double c=.55228475;
            for(int pass=0;pass<2;pass++)
            {
                Point Map(double x,double y)=>pass==0?new(x,y):new(w-x,h-y);
                void To(double x,double y)=>g.LineTo(Map(x,y),true,true);
                for(int j=0;j<rods;j++)
                {
                    double start=j*step+(j==0?0:gap*.5);
                    double end=(j+1)*step-(j==rods-1?0:gap*.5);
                    double top=tips[pass==0?j:rods-1-j];
                    double corner=Math.Min((end-start)*.494,(floor-top)*.85);
                    if(j==0&&pass==0)g.BeginFigure(Map(start,top+corner),true,true);
                    else To(start,top+corner);
                    g.BezierTo(Map(start,top+(1-c)*corner),Map(start+corner*(1-c),top),
                        Map(start+corner,top),true,true);
                    To(end-corner,top);
                    g.BezierTo(Map(end-corner*(1-c),top),Map(end,top+corner*(1-c)),
                        Map(end,top+corner),true,true);
                    if(j==rods-1)continue;
                    To(end,floor);
                    g.BezierTo(Map(end,floor+.667*gap),Map(end+gap,floor+.667*gap),
                        Map(end+gap,floor),true,true);
                }
            }
        }
        body.Freeze();
        Geometry silhouette=body;
        if(k<.999)
            silhouette=new CombinedGeometry(GeometryCombineMode.Intersect,body,
                new RectangleGeometry(new(0,0,w,h),f.Radius*(1-k),f.Radius*(1-k)));
        double lift=Smooth(0,.23,k);
        d.Alpha(1-lift);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        d.Alpha(lift);
        d.At(0,4.3*k);
        d.DrawGeometry(Fill("#34142641"),Edge("#100F2840",7),silhouette);
        d.Pop();d.Pop();
        d.PushClip(silhouette);
        Surface(d,skin,w,h,time);
        d.Alpha(k*(skin==1?1:.68));
        d.Box(0,0,w,h,0,Tint("#588FAD","#315F7F",62));
        for(int j=0;j<rods;j++)
        {
            double v=(j+.5)/rods,top=tips[j],length=h-2*top;
            double hot=Bump((f.Left?v:1-v)-front,.244);
            var finish=new LinearGradientBrush{StartPoint=new(.15,0),EndPoint=new(.85,1)};
            finish.GradientStops.Add(new(Ink.Color("#E2FFFF"),0));
            finish.GradientStops.Add(new(Ink.Color("#83EADC"),.18));
            finish.GradientStops.Add(new(Ink.Color("#40A1B9"),.546));
            finish.GradientStops.Add(new(Ink.Color("#386F9D"),.85));
            finish.GradientStops.Add(new(Ink.Color("#8BD6DB"),1));
            d.Box(step*j,top,step+.14,length,0,finish);
            d.Box(step*j,top,step,length,0,Tint("#95F7FFFF","#4700346A",0));
            d.Alpha(.185+.72*hot);
            d.DrawEllipse(Glow("#C0C1FFFA"),null,new((j+.5)*step,h*(.5+.22*Math.Sin(7*v-10*f.T))),
                step*1.3,length*.42);
            d.Pop();
        }
        d.Box(0,h*.426,w,h*.148,0,Tint("#9DDCEFFF","#A6B5F3EB",90));
        d.DrawGeometry(null,Edge("#AAFFFFFF",2),silhouette);
        d.Pop();
        DrawLandmarks(d,s,skin,p,f,hover,time,false);
        d.Pop();
        d.Alpha(lift);d.DrawGeometry(null,Edge("#D4FFFFFF",1.1),silhouette);d.Pop();
        d.Alpha(1-lift);Border(d,skin,w,h,f.Radius);d.Pop();
        UprightPins(d,s,skin,p,f,static pt=>pt);
    }

    // AZ · Keep one edge under tension. Pressure moves diagonally from the
    // foot to the head of the sail, changing both its depth and its free hem.
    private static void WindPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,double k,int hover,double time)
    {
        double w=f.W,h=f.H;
        double head=Math.Clamp(59/w,.178,1);
        double wind=1.14-1.25*Smooth(.064,.846,f.T);
        double Along(double u)=>f.Left?u:1-u;
        Point3D Project(double u,double v)
        {
            double a=Along(u);
            double pressure=Math.Exp(-Math.Pow((v+.143*a-wind)/.364,2));
            double belly=Math.Sin(Math.PI*a);
            double foot=Math.Sin(v*Math.PI);
            double span=head+(1-head)*(v*(.875+.125*v)+.111*foot);
            double mast=.092*(1-v);
            double reach=Blend(a,mast+a*span,k);
            double x=f.Hand*w*(reach-.5);
            double y=h*(v-.5)+k*h*(.068*belly*v-.172*a*a*v*v+.053*pressure*a*foot);
            double z=k*w*(.265*belly*(.46+.38*foot+.49*pressure)-.073*a*foot);
            double perspective=980/(980-z);
            return new(x*perspective,y*perspective,z);
        }
        void Finish(DrawingContext g)
        {
            var cloth=new LinearGradientBrush{StartPoint=new(Along(0),.185),EndPoint=new(Along(1),.033)};
            foreach(var (at,color) in new (double,string)[]{
                (0,"#E6D8D6"),(.072,"#F9F2EB"),(.134,"#F0D4CC"),(.309,"#DDABA9"),
                (.487,"#FBDBCB"),(.699,"#FFF9F1"),(.848,"#EDDBDB"),(1,"#BAA2B1")})
                cloth.GradientStops.Add(new(Ink.Color(color),at));
            g.Box(0,0,w,h,0,cloth);
            g.DrawEllipse(Glow("#EFFFFDF2"),null,new(Along(.548)*w,h*wind),w*.456,h*.483);
            g.DrawEllipse(Glow("#6E976D8F"),null,new(Along(.148)*w,h*(wind+.216)),w*.285,h*.377);
            for(int i=1;i<=3;i++)
            {
                double v=i*.239;
                var seam=new StreamGeometry();
                using(var line=seam.Open())
                {
                    line.BeginFigure(new(Along(0)*w,h*v),false,false);
                    line.QuadraticBezierTo(new(Along(.43)*w,h*(v+.04)),
                        new(Along(1)*w,h*(v-.077)),true,true);
                }
                g.DrawGeometry(null,Edge("#29986971",2.2),seam);
                g.At(0,1);g.DrawGeometry(null,Edge("#A7FFFFFF",1.03),seam);g.Pop();
            }
            g.Box(3.4,3.4,w-6.8,h-6.8,f.Radius-3,(Brush?)null,"#CDFFFFFF",1.36);
            double edge=Along(.036)*w;
            g.Line(edge,8,edge,h-8,"#55774F68",1.45);
            g.Line(edge+f.Hand*1.55,8,edge+f.Hand*1.55,h-8,"#CDFFFDFB",1.36);
        }
        ProjectSheet(d,s,skin,p,f,k,hover,time,Project,Finish);
    }

    private static void ThirteenthRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double slack=1-q,sign=fromTop?-1:1;
        void Content()=>Row(d,skin,p,id,slot,hover,time,0);
        switch(mode)
        {
            case Catalog.Folio:
            {
                double slope=Math.Sin(slack*1.31);
                for(int side=-1;side<=1;side+=2)
                {
                    d.PushTransform(new ScaleTransform(1-.677*slope,1,150,27));
                    d.PushTransform(new SkewTransform(0,-side*6.2*slope,150,27));
                    d.Clip(side<0?10:150,0,140,54);
                    Content();d.Pop();d.Pop();d.Pop();
                }
                break;
            }
            case Catalog.Vinyl:
            {
                double rx=15+137*q;
                d.PushClip(new EllipseGeometry(new(150,27),rx,15+61*q));
                d.PushTransform(new RotateTransform(-hand*sign*10*slack,150,27));
                Content();d.Pop();d.Pop();
                break;
            }
            case Catalog.Equalizer:
            {
                var bars=new GeometryGroup{FillRule=FillRule.Nonzero};
                for(int j=0;j<15;j++)
                {
                    double u=(j+.5)/15;
                    double pulse=Math.Pow(Math.Cos((hand>0?u:1-u)*6.3-5.2*q),2);
                    double height=54*(q+slack*(.17+.82*pulse));
                    bars.Children.Add(new RectangleGeometry(new Rect(10+j*(280d/15)+slack,27-height*.5,
                        280d/15-2*slack,height),5*slack,5*slack));
                }
                d.PushClip(bars);Content();d.Pop();
                break;
            }
            default:
            {
                double pivot=hand>0?10:290;
                d.PushTransform(new SkewTransform(9*hand*slack,4.2*sign*hand*slack,pivot,27));
                d.PushTransform(new ScaleTransform(1-.302*slack,1-.15*slack,pivot,27));
                Content();d.Pop();d.Pop();
                break;
            }
        }
    }
}
