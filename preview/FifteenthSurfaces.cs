// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BE. The neck shares a horizontal tangent with both reservoirs. The
    // inner contour uses the very same curves to carry a reflected softbox.
    private static Geometry SilverEdge(Glide f,double k,double inset=0)
    {
        double w=f.W,h=f.H;
        double ry=Blend(f.Radius,h*.481,k),rx=Blend(f.Radius,w*.24,k);
        double tail=Blend(f.Radius,w*.142,k),ty=Blend(f.Radius,h*.306,k);
        double waist=w*.615,reach=w-rx-tail;
        double a=rx+Blend(reach*.17,w*.158,k);
        double b=waist-Blend(reach*.18,w*.175,k);
        double c=waist+Blend(reach*.18,w*.147,k);
        double e=w-tail-Blend(reach*.17,w*.101,k);
        const double circle=.55228475;
        var path=new StreamGeometry();
        using(var g=path.Open())
        {
            Point V(double x,double y)
            {
                x=inset+x*(1-2*inset/w);y=inset+y*(1-2*inset/h);
                return new(f.Left?w-x:x,y);
            }
            void C(double ax,double ay,double bx,double by,double x,double y)=>
                g.BezierTo(V(ax,ay),V(bx,by),V(x,y),true,true);
            double y0=h*k*.106,y1=h*(1-k*.084);
            double offset=13*k*Math.Sin((f.T-.41)*6.4);
            double top=.419*h*k+offset,bottom=h*(1-.405*k)+offset;
            g.BeginFigure(V(rx,0),true,true);
            C(a,0,b,top,waist,top);
            C(c,top,e,y0,w-tail,y0);
            C(w-tail*(1-circle),y0,w,y0+ty*(1-circle),w,y0+ty);
            g.LineTo(V(w,y1-ty),true,true);
            C(w,y1-ty*(1-circle),w-tail*(1-circle),y1,w-tail,y1);
            C(e,y1,c,bottom,waist,bottom);
            C(b,bottom,a,h,rx,h);
            C(rx*(1-circle),h,0,h-ry*(1-circle),0,h-ry);
            g.LineTo(V(0,ry),true,true);
            C(0,ry*(1-circle),rx*(1-circle),0,rx,0);
        }
        path.Freeze();
        return path;
    }

    private static void LiquidMetal(DrawingContext d,Glide f,double k)
    {
        double w=f.W,h=f.H,phase=Smooth(.08,.829,f.T);
        Point V(double u,double v)=>new(w*(f.Left?1-u:u),h*v);
        double glint=.09+.314*phase;
        var chrome=Alloy(new(.05,0),new(.196,1),
            (0,"#FBFDFF"),(.094,"#A6C6EC"),(.215,"#DBEDFF"),(.372,"#FDFEFF"),
            (.503,"#C0D9F5"),(.567,"#7EA1CB"),(.623,"#416597"),(.701,"#83A7D6"),
            (.79,"#D9F7FF"),(.906,"#F6FBFF"),(1,"#7696C3"));
        d.Box(0,0,w,h,0,chrome);
        // Curved reflections run through the narrow part, without seams.
        var horizon=new StreamGeometry();
        using(var p=horizon.Open())
        {
            double lift=.17*(phase-.5);
            p.BeginFigure(V(-.02,.38-lift),true,true);
            p.BezierTo(V(.135,.862-lift),V(.397,.53),V(.564,.552+lift),true,true);
            p.BezierTo(V(.716,.581+lift),V(.902,.32+lift),V(1.028,.489+lift),true,true);
            p.LineTo(V(1.03,.773),true,true);
            p.BezierTo(V(.876,.53+lift),V(.781,.613+lift),V(.578,.615+lift),true,true);
            p.BezierTo(V(.341,.619+lift),V(.183,1.002-lift),V(-.03,.554-lift),true,true);
        }
        d.DrawGeometry(Alloy(new(.46,0),new(.52,1),
            (0,"#1A20436A"),(.393,"#A123477C"),(.66,"#6244608F"),(1,"#13B6EDFF")),null,horizon);
        d.DrawEllipse(Glow("#E9FBFDFF"),null,V(.217,.306),w*.237,h*.499);
        d.DrawEllipse(Glow("#BD83C8FE"),null,V(.075,.834),w*.18,h*.286);
        d.DrawEllipse(Glow("#EBECFCFF"),null,V(.853,.367),w*.163,h*.454);
        d.DrawEllipse(Glow("#AE4B60B4"),null,V(.958,.789),w*.114,h*.315);
        var border=SilverEdge(f,k);
        d.DrawGeometry(null,Edge("#37637FAD",10),border);
        d.DrawGeometry(null,Edge("#A2F2FFFF",5),border);
        d.DrawGeometry(null,Edge("#CFFFFFFF",1.34),SilverEdge(f,k,3.25));
        d.PushClip(SilverEdge(f,k,4.4));
        var sheen=Alloy(new(f.Left?1-glint:glint,0),new(f.Left?.922-glint:glint+.078,.058),
            (0,"#00FFFFFF"),(.385,"#EBFFFFFF"),(.696,"#42FFFFFF"),(1,"#00FFFFFF"));
        d.Box(0,0,w,h,0,sheen);
        d.DrawEllipse(Glow("#FFFFFFFE"),null,V(.57,.508),w*.201,h*.126);
        d.Pop();
    }

    // BF. Sample a sheaf of curved gold strings in depth. They start and
    // end on one plane. The same parameterization places the moving pins.
    private static Point StringPoint(Glide f,double k,double u,double v)
    {
        double wave=Math.Sin(Math.PI*u);
        double phase=Smooth(.057,.849,f.T);
        double x=f.W*u,y=f.H*v;
        double bend=.337+.269*phase;
        double s=Smooth(bend-.435,bend+.446,u);
        double center=.309+.372*s-.085*Math.Sin(Math.Tau*(u+.3-phase*.512));
        double extent=.538+.092*Math.Cos(5.15*u-1.39)-.156*wave*wave;
        double depth=wave*(.232*Math.Cos(3.92*u-3.65*phase)+.311*(v-.5));
        double projection=1/(1-k*depth*f.W/720);
        double tip=.014+.132*v*v;
        double root=.983-.064*(1-v)*(1-v);
        double across=Blend(tip,root,u)+.04*wave*(v-.5);
        // A soft taper on the two binding edges keeps them inside the frame.
        double xx=Blend(x,f.W*across,k);
        double yy=Blend(y,f.H*(center+(v-.5)*extent),k);
        double px=f.W*.5+(xx-f.W*.5)*projection;
        double py=f.H*.5+(yy-f.H*.5)*projection;
        return new(f.Left?f.W-px:px,py);
    }

    private static Geometry HarpEdge(Glide f,double k)
    {
        double radius=Blend(f.Radius,Math.Min(13,.12*f.W),k);
        return ProjectedOutline(f.W,f.H,radius,(x,y)=>StringPoint(f,k,x/f.W,y/f.H));
    }

    private static void HarpStrings(DrawingContext d,Glide f,double k)
    {
        const int rows=23,segments=39;
        double w=f.W,h=f.H;
        double phase=Smooth(.063,.823,f.T);
        d.Box(0,0,w,h,0,Alloy(new(.08,0),new(.69,1),
            (0,"#F4E1C2"),(.22,"#B68E68"),(.45,"#7D563C"),(.746,"#E1BF96"),(1,"#AA7E56")));
        var gold=Alloy(new(f.Left?1:0,.35),new(f.Left?0:1,.637),
            (0,"#F4E2C6"),(.052,"#CDA77F"),(.196,"#FCEED3"),(.309,"#F2D6AF"),
            (.491,"#C8A17E"),(.581,"#AD7C54"),(.736,"#F7D9AC"),(.861,"#FFF0D7"),(1,"#C39266"));
        for(int row=0;row<rows;row++)
        {
            double v=(row+.5)/rows;
            var strip=new StreamGeometry();
            var spec=new StreamGeometry();
            using(var body=strip.Open())
            using(var crest=spec.Open())
            {
                for(int i=0;i<=segments;i++)
                {
                    double u=i/(double)segments;
                    var a=StringPoint(f,k,u,(row+.06)/rows);
                    var b=StringPoint(f,k,u,(row+.161)/rows);
                    if(i==0){body.BeginFigure(a,true,true);crest.BeginFigure(b,false,false);}
                    else {body.LineTo(a,true,true);crest.LineTo(b,true,true);}
                }
                for(int i=segments;i>=0;i--)
                    body.LineTo(StringPoint(f,k,i/(double)segments,(row+.866)/rows),true,true);
            }
            d.DrawGeometry(gold,null,strip);
            d.DrawGeometry(null,Edge("#8CFFFAE8",1.03),spec);
            double spot=1.19-1.38*phase+.271*(v-.5);
            if(spot>-.18&&spot<1.18)
            {
                d.PushClip(strip);
                d.DrawEllipse(Glow("#F9FFFEED"),null,StringPoint(f,k,Math.Clamp(spot,0,1),v),w*.176,h*.108);
                d.Pop();
            }
        }
        var edge=HarpEdge(f,k);
        d.DrawGeometry(null,Edge("#72A06F44",6),edge);
        d.DrawGeometry(null,Edge("#F5FFF3D3",2.74),edge);
        d.DrawEllipse(Glow("#A5FFFCF4"),null,StringPoint(f,k,.089,.215),w*.299,h*.244);
        d.DrawEllipse(Glow("#87FFF7C8"),null,StringPoint(f,k,.965,.734),w*.312,h*.187);
    }
}
