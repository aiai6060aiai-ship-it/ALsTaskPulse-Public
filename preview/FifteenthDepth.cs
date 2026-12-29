// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BG. Perspective at a fixed focal distance. A camera looking slightly
    // down the gallery sees the same vanishing point on all six bevels.
    private readonly struct GalleryProjection
    {
        private readonly Glide f;
        private readonly double k,sy,cy,sp,cp,sr,cr;
        private readonly Rect bounds;
        public GalleryProjection(Glide pose,double strength)
        {
            f=pose;k=strength;
            double turn=Smooth(.085,.796,pose.T);
            (sy,cy)=Math.SinCos(pose.Hand*(.352-.285*turn)*k);
            (sp,cp)=Math.SinCos((-.223+.376*turn)*k);
            (sr,cr)=Math.SinCos(-pose.Hand*(.288-.245*turn)*k);
            bounds=Rect.Empty;
            var box=Rect.Empty;
            for(int i=0;i<=1;i++)
            for(int j=0;j<=1;j++)box.Union(Project(i*f.W,j*f.H,0));
            bounds=box;
        }
        private Point Project(double u,double v,double level)
        {
            double x=u-f.W*.5,y=v-f.H*.5;
            double z=-level*k*Math.Min(f.W,f.H)*1.06;
            double a=cy*x+sy*z,away=cy*z-sy*x;
            double b=cp*y-sp*away,depth=cp*away+sp*y;
            double zoom=473/(473-depth);
            return new((a*cr-b*sr)*zoom,(b*cr+a*sr)*zoom);
        }
        public Point Screen(double u,double v,double level)
        {
            double scale=1-.495*k*level;
            var pt=Project((u-.5*f.W)*scale+.5*f.W,(v-.5*f.H)*scale+.5*f.H,level);
            return new((pt.X-bounds.Left)/bounds.Width*f.W,(pt.Y-bounds.Top)/bounds.Height*f.H);
        }
        public Geometry Frame(double depth)
        {
            var camera=this;
            double r=Blend(f.Radius,Math.Min(f.W,f.H)*.159,k);
            return ProjectedOutline(f.W,f.H,r,(u,v)=>camera.Screen(u,v,depth));
        }
    }

    private static void GalleryFrames(DrawingContext d,Glide f,GalleryProjection camera)
    {
        double sweep=Smooth(.116,.812,f.T);
        double w=f.W,h=f.H;
        var spec=Alloy(new(.09,.75),new(.897,.31),
            (0,"#FF47877D"),(.21,"#FFB0EAD6"),(.34,"#FFF8FFEA"),(.507,"#FF62B3A9"),
            (.682,"#FF2E726D"),(.9,"#FFCDF3D8"),(1,"#FFF3FFF7"));
        var emerald=Alloy(new(.082,0),new(.886,1),
            (0,"#BDEED6"),(.135,"#94D7BD"),(.29,"#428678"),(.452,"#155F57"),
            (.613,"#174945"),(.783,"#308078"),(.93,"#83C5AB"),(1,"#D7FFEB"));
        var shaded=Alloy(new(.12,.14),new(.82,.955),
            (0,"#143D39"),(.27,"#236A63"),(.628,"#20534F"),(.853,"#0E3836"),(1,"#397971"));
        const int count=6;
        for(int i=0;i<count;i++)
        {
            double u=i/(double)count;
            // Highlights slide from the far wall to the edge while the
            // distance between neighbouring frames is being compressed.
            double light=1-Math.Min(1,Math.Abs(sweep*1.52-.267-(1-u))/.34);
            var lip=camera.Frame(u);
            var recess=camera.Frame(u+.084);
            d.DrawGeometry(emerald,null,lip);
            d.PushClip(lip);
            d.DrawEllipse(Glow("#9DDAFFE3"),null,camera.Screen(.213*w,.028*h,u),.324*w,.337*h);
            d.DrawEllipse(Glow("#804CF0D8"),null,camera.Screen(.965*w,.598*h,u),.335*w,.313*h);
            d.DrawGeometry(shaded,Edge("#63072627",3.6),recess);
            d.Alpha(.34+.5*light);
            d.DrawGeometry(null,new Pen(spec,2.64-.85*u),lip);
            d.DrawGeometry(null,Edge("#ADCAFFE7",.96),recess);
            d.Pop();
            if(light>0)
            {
                d.Alpha(light*.56);
                d.DrawGeometry(null,Edge("#C1B9FFDF",7),lip);
                d.Pop();
            }
            d.Pop();
        }
        var far=camera.Frame(1);
        d.DrawGeometry(emerald,Edge("#F6E8F6D6",1.21),far);
        d.PushClip(far);
        d.DrawEllipse(Glow("#D50A3537"),null,camera.Screen(.437*w,.549*h,1),.184*w,.29*h);
        d.Pop();
    }

    // BH. The horizon and the two inclined rings are each drawn in two
    // halves. The opaque enamel dial sits between the back and front arcs.
    private static Geometry OrreryDisc(Glide f,double k)
    {
        double rx=Blend(f.Radius,f.W*.337,k),ry=Blend(f.Radius,f.H*.337,k);
        return new RectangleGeometry(new Rect(f.W*.162*k,f.H*.162*k,
            f.W*(1-.324*k),f.H*(1-.324*k)),rx,ry);
    }
    private static void Dial(DrawingContext d,Glide f,double k)
    {
        double w=f.W,h=f.H,t=Smooth(.085,.859,f.T);
        Point hub=new(w/2,h/2);
        Point P(double a,double r)=>new((.5+r*Math.Cos(a))*w,(.5+r*Math.Sin(a))*h);
        var face=Alloy(new(.044,.152),new(.951,.816),
            (0,"#536892"),(.263,"#253D63"),(.571,"#122442"),(.874,"#112640"),(1,"#40577B"));
        d.Box(0,0,w,h,0,face);
        d.DrawEllipse(Glow("#AF587FBC"),null,P(-1.82,.144),.314*w,.287*h);
        d.DrawEllipse(Glow("#A0071427"),null,P(.82,.167),.31*w,.274*h);
        double rotation=f.Hand*(t-.47)*1.67;
        d.Alpha(Smooth(.085,.825,k));
        d.DrawEllipse(null,Edge("#9477879D",.78),hub,w*.259,h*.259);
        d.DrawEllipse(null,Edge("#FFDBB891",1.04),hub,w*.317,h*.317);
        d.DrawEllipse(null,Edge("#876982B1",.76),hub,w*.327,h*.327);
        for(int j=0;j<60;j++)
        {
            double a=Math.Tau*j/60+rotation;
            bool major=j%5==0;
            var edge=major?Edge("#FFEAD0AB",1.34):Edge("#93E0C8AA",.76);
            d.DrawLine(edge,P(a,.306),P(a,major?.277:.295));
            if(major)d.DrawEllipse(Fill("#FFEBD4"),null,P(a,.229),1.12,1.12);
            d.DrawLine(Edge(j%2==0?"#196A94C9":"#26376593",.81),P(a,.087),P(a,.198));
        }
        d.DrawEllipse(Glow("#CC122A4E"),null,hub,.187*w,.187*h);
        d.DrawEllipse(null,Edge("#90D0B993",.92),hub,w*.107,h*.107);
        d.Pop();
    }

    private static void OrbitBands(DrawingContext d,Glide f,double k,bool front)
    {
        double t=Smooth(.046,.899,f.T),w=f.W,h=f.H;
        var gold=Alloy(new(.05,.012),new(.871,.91),
            (0,"#936344"),(.17,"#F7CDA7"),(.266,"#FFFAEB"),(.412,"#D1976F"),
            (.543,"#865339"),(.681,"#F4C7A1"),(.807,"#FFFBE5"),(1,"#B88155"));
        var steel=Alloy(new(.12,.012),new(.912,.95),
            (0,"#536480"),(.15,"#BECFE2"),(.283,"#FBFFFD"),(.423,"#7990AF"),
            (.59,"#273D59"),(.772,"#B3CADE"),(.845,"#F3FBFF"),(1,"#69829B"));
        d.Alpha(Smooth(.022,.633,k));
        for(int ring=0;ring<3;ring++)
        {
            double azimuth=ring switch{0=>-.3,1=>-1.52+2.37*t,_=>1.84-1.69*t};
            double tilt=ring switch{0=>.238,1=>.66+.606*Math.Sin(t*3.62),_=>1.312-.44*t};
            tilt*=Smooth(.013,.987,k);
            double rho=ring switch{0=>.486,1=>.465,_=>.436};
            var (sn,cs)=Math.SinCos(azimuth*f.Hand);
            Point Map(double angle)
            {
                double x=Math.Cos(angle),y=Math.Sin(angle)*Math.Cos(tilt);
                double z=Math.Sin(angle)*Math.Sin(tilt);
                double radial=rho/(1-.065*z);
                double u=cs*x-sn*y,v=sn*x+cs*y;
                var p=new Point(w*(.5+radial*u),h*(.5+radial*v));
                // Continue outward along the same ray as the gimbal
                // flattens. A zero lobe amplitude yields the panel edge.
                var edge=PetalEdge(f,0,Math.Atan2(v,u));
                return edge+(p-edge)*k;
            }
            double from=front?0:Math.PI;
            var arc=new StreamGeometry();
            using(var path=arc.Open())
            {
                path.BeginFigure(Map(from),false,false);
                for(int i=1;i<=96;i++)path.LineTo(Map(from+Math.PI*i/96),true,true);
            }
            double thick=ring==0?4.8:3.52;
            var metal=ring==2?steel:gold;
            d.DrawGeometry(null,new Pen(Fill("#A4071427"),(thick+1.64)*k),arc);
            d.DrawGeometry(null,new Pen(metal,thick*k),arc);
            d.DrawGeometry(null,Edge(front?"#D3FFF7E5":"#879399A5",.77),arc);
            if(!front)continue;
            var pivot=Map(0);
            double r=(ring==0?3.21:2.68)*k;
            d.DrawEllipse(metal,Edge("#8BFFFAE5",.82),pivot,r,r);
            var glint=Map(.127+2.8*(ring==1?t:1-t));
            d.DrawEllipse(Glow("#BEFFF1D6"),null,glint,13*k,13*k);
            d.DrawEllipse(Fill("#FFFCED"),null,glint,1.52*k,1.52*k);
        }
        d.Pop();
    }
}
