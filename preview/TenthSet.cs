// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // The one-take groups keep the same three landmarks throughout.
    // Progress is sampled from the reversible spring, never from a timer
    // started by a particular click or from the target open/closed flag.
    private readonly record struct Glide(int Mode,double T,double W,double H,bool Left,double Corner,double NativeHeight)
    {
        public double Crest=>Math.Sin(Math.PI*Smooth(.004,.966,T));
        public double Zoom=>W/300;
        public double Hand=>Left?1:-1;
        public double Radius=>Mode switch
        {
            Catalog.Capsule=>Blend(15,Math.Min(W,H)*.5,Smooth(0,.317,T))*(1-Smooth(.321,.752,T))
                +Corner*Smooth(.321,.752,T),
            Catalog.Elbow=>Blend(15,Corner,Smooth(0,.878,T))+4*Crest,
            _=>Blend(15,Corner,Smooth(0,.921,T))
        };
        public double NotchX=>Math.Max(0,W-42-22*Smooth(.022,.454,T))*(1-Smooth(.47,.91,T));
        public double NotchY=>Math.Max(0,H-56)*Smooth(.024,.301,T)*(1-Smooth(.475,.943,T));
        public double Settle=>Mode switch
        {
            Catalog.Capsule=>Smooth(.485,.774,T),
            Catalog.Panorama=>Smooth(.271,.736,T),
            Catalog.Parallax=>Smooth(.103,.507,T),
            _=>Smooth(.504,.844,T)
        };
        public double LiveY=>58+21*Zoom;
        public double DoneTop=>H-101*Zoom;
        public double DoneY=>DoneTop+23.5*Zoom;
        public double Reveal=>Mode switch
        {
            Catalog.Capsule=>Smooth(.522,.919,T),
            Catalog.Panorama=>Smooth(.308,.878,T),
            Catalog.Parallax=>Smooth(.242,.758,T),
            Catalog.Confluence=>Smooth(.55,.896,T),
            Catalog.Pendulum=>Smooth(.335,.858,T),
            Catalog.Jade=>Smooth(.693,.96,T),
            Catalog.Torsion=>Smooth(.361,.927,T),
            Catalog.Prism=>Smooth(.568,.9,T),
            Catalog.Crescent=>Smooth(.592,.927,T),
            Catalog.Switchback=>Smooth(.682,.94,T),
            Catalog.Elevation=>Smooth(.512,.937,T),
            Catalog.Folio=>Smooth(.491,.934,T),
            Catalog.Vinyl=>Smooth(.562,.929,T),
            Catalog.Equalizer=>Smooth(.477,.913,T),
            Catalog.Sail=>Smooth(.511,.935,T),
            Catalog.Infinity=>Smooth(.651,.926,T),
            Catalog.Stair=>Smooth(.492,.908,T),
            Catalog.Loom=>Smooth(.536,.94,T),
            Catalog.Petals=>Smooth(.58,.937,T),
            Catalog.Quicksilver=>Smooth(.681,.946,T),
            Catalog.Harp=>Smooth(.638,.959,T),
            Catalog.Arcade=>Smooth(.731,.954,T),
            Catalog.Armillary=>Smooth(.746,.957,T),
            Catalog.ArcLift=>Smooth(.508,.915,T),
            Catalog.RoundBloom=>Smooth(.623,.925,T),
            Catalog.Sections=>Smooth(.478,.845,T),
            Catalog.GlidePlane=>Smooth(.313,.801,T),
            _=>Smooth(.576,.926,T)
        };
        public Point Logo
        {
            get
            {
                if(Mode is >=Catalog.Glider and <=Catalog.Speech)return FlightPin(this,0,30);
                if(Mode is >=Catalog.CheckStroke and <=Catalog.WaterClock)return TracePin(this,0,30);
                if(Mode is >=Catalog.Facet and <=Catalog.PaperRoll)return FormPin(this,0,30);
                if(Mode is >=Catalog.QuarterTurn and <=Catalog.MirrorLift)return StudioPin(this,0,30);
                if(Mode>=Catalog.PixelWing)return CarriedPin(this,0,30);
                if(Mode>=Catalog.Catenary)return QuietPin(this,0,30);
                if(Mode>=Catalog.Bookmark)return NineteenthPin(this,0,30);
                if(Mode>=Catalog.Pearls)return EighteenthPin(this,0,30);
                if(Mode>=Catalog.GuideRail)return SeventeenthPin(this,0,30);
                if(Mode>=Catalog.ArcLift)return SixteenthPin(this,0,30);
                if(Mode>=Catalog.Quicksilver)return FifteenthPin(this,0,30);
                if(Mode>=Catalog.Infinity)return FourteenthPin(this,0,30);
                if(Mode>=Catalog.Folio)return ThirteenthPin(this,0,30);
                if(Mode>=Catalog.Prism)return TwelfthPin(this,0,30);
                if(Mode>=Catalog.Confluence)return PinPosition(this,0,30);
                double rise=Smooth(.002,Mode==Catalog.Panorama?.482:.346,T);
                double x=21+9*rise,y=19+10*rise;
                if(Mode==Catalog.Elbow&&Left)x+=Math.Max(0,W-2*x)*(1-Smooth(.371,.811,T));
                if(Mode==Catalog.Capsule)y+=2*rise*(1-Settle);
                return new(x,y);
            }
        }
        public Point Badge(bool done,double home)
        {
            if(Mode is >=Catalog.Glider and <=Catalog.Speech)return FlightPin(this,done?2:1,home);
            if(Mode is >=Catalog.CheckStroke and <=Catalog.WaterClock)return TracePin(this,done?2:1,home);
            if(Mode is >=Catalog.Facet and <=Catalog.PaperRoll)return FormPin(this,done?2:1,home);
            if(Mode is >=Catalog.QuarterTurn and <=Catalog.MirrorLift)return StudioPin(this,done?2:1,home);
            if(Mode>=Catalog.PixelWing)return CarriedPin(this,done?2:1,home);
            if(Mode>=Catalog.Catenary)return QuietPin(this,done?2:1,home);
            if(Mode>=Catalog.Bookmark)return NineteenthPin(this,done?2:1,home);
            if(Mode>=Catalog.Pearls)return EighteenthPin(this,done?2:1,home);
            if(Mode>=Catalog.GuideRail)return SeventeenthPin(this,done?2:1,home);
            if(Mode>=Catalog.ArcLift)return SixteenthPin(this,done?2:1,home);
            if(Mode>=Catalog.Quicksilver)return FifteenthPin(this,done?2:1,home);
            if(Mode>=Catalog.Infinity)return FourteenthPin(this,done?2:1,home);
            if(Mode>=Catalog.Folio)return ThirteenthPin(this,done?2:1,home);
            if(Mode>=Catalog.Prism)return TwelfthPin(this,done?2:1,home);
            if(Mode>=Catalog.Confluence)return PinPosition(this,done?2:1,home);
            double x=21,y=done?66.5:43;
            double at=Settle,vertical=at;
            switch(Mode)
            {
                case Catalog.Capsule:
                    x+=(W-42)*(done?.944:.743);
                    y=Blend(y,31,Smooth(.091,.374,T));
                    vertical=Smooth(.364,done?.652:.603,T);
                    break;
                case Catalog.Panorama:
                    x+=(W-42)*(.5+Hand*.135);
                    y+=(H-84)*(done?.752:.254);
                    break;
                case Catalog.Parallax:
                    x+=(W-42)*(done?.415:.269);
                    y+=(H-84)*(done?.744:.265);
                    break;
                case Catalog.Elbow:
                    x=(W-Hand*NotchX)/2;
                    y+=(H-84)*(done?.777:.286);
                    break;
            }
            double target=done?Math.Max(110,DoneY):LiveY;
            return new(Blend(x,home*Zoom,at),Math.Clamp(Blend(y,target,vertical),14,H-14));
        }
    }

    private static double Blend(double a,double b,double t)=>a+(b-a)*t;

    private static void DrawContinuousPanel(DrawingContext d,Pose s,int skin,Rect bounds,bool left,int hover,double time,bool darkStage)
    {
        var p=Palette.All[skin];
        var f=new Glide(s.Mode,s.Travel,bounds.Width,bounds.Height,left,p.Radius,s.FullHeight);
        d.At(bounds.X,bounds.Y);
        if(s.Mode is >=Catalog.Glider and <=Catalog.Speech)
        {
            DrawFlightSet(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode is >=Catalog.CheckStroke and <=Catalog.WaterClock)
        {
            DrawTraceSet(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode is >=Catalog.Facet and <=Catalog.PaperRoll)
        {
            DrawForm(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode is >=Catalog.QuarterTurn and <=Catalog.MirrorLift)
        {
            DrawStudioPanel(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.PixelWing)
        {
            PassagePanel(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.Catenary)
        {
            DrawQuietPanel(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.Bookmark)
        {
            DrawNineteenth(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.Pearls)
        {
            DrawEighteenth(d,s,skin,p,f,hover,time,darkStage);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.GuideRail)
        {
            DrawSeventeenth(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.ArcLift)
        {
            DrawSixteenth(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.Quicksilver)
        {
            DrawFifteenth(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.Infinity)
        {
            DrawFourteenth(d,s,skin,p,f,hover,time);
            d.Pop();return;
        }
        if(s.Mode>=Catalog.Folio)
        {
            DrawThirteenth(d,s,skin,p,f,hover,time);
            d.Pop();
            return;
        }
        if(s.Mode>=Catalog.Prism)
        {
            DrawTwelfth(d,s,skin,p,f,hover,time);
            d.Pop();
            return;
        }
        if(s.Mode>=Catalog.Confluence)
        {
            DrawEleventh(d,s,skin,p,f,hover,time);
            d.Pop();
            return;
        }
        if(s.Mode==Catalog.Panorama&&f.Crest>.00001)
        {
            DrawPanorama(d,s,skin,p,f,hover,time);
            d.Pop();
            return;
        }

        bool layers=s.Mode==Catalog.Parallax;
        if(layers)
        {
            // Oblique perspective around the centre of the backing plate.
            double a=f.Crest;
            double xx=1-.184*a,xy=f.Hand*.166*a,yx=-f.Hand*.136*a,yy=1-.124*a;
            double tx=(1-xx)*f.W*.5-yx*f.H*.5-f.Hand*9*a;
            double ty=(1-yy)*f.H*.5-xy*f.W*.5+13*a;
            d.PushTransform(new MatrixTransform(xx,xy,yx,yy,tx,ty));
        }
        var outline=GlideOutline(f);
        if(f.Mode==Catalog.Elbow&&f.NotchX>.05&&f.NotchY>.05)
            CastSilhouette(d,outline,4+4*f.Crest);
        else d.Shadow(0,0,f.W,f.H,f.Radius);
        if(layers&&f.Crest>0)
        {
            d.Alpha(.87*f.Crest);
            d.At(-f.Hand*3.2*f.Crest,5.6*f.Crest);
            d.DrawGeometry(Tint("#ABC6EC","#5E7FB7",42),Edge("#A4F7FCFF"),outline);
            d.Pop();d.Pop();
        }
        d.PushClip(outline);
        Surface(d,skin,f.W,f.H,time);
        GlideFinish(d,f,skin);
        if(layers)d.Pop();
        DrawLandmarks(d,s,skin,p,f,hover,time);
        if(!layers)d.Pop();
        if(f.Mode==Catalog.Elbow&&f.NotchX>.05&&f.NotchY>.05)
        {
            d.DrawGeometry(null,Edge(skin is 1 or 4?"#EDFFFFFF":p.Line,1.25),outline);
        }
        else Border(d,skin,f.W,f.H,f.Radius);
        if(layers)d.Pop();
        d.Pop();
    }

    private static void CastSilhouette(DrawingContext d,Geometry shape,double lift)
    {
        d.At(0,lift);
        d.DrawGeometry(Fill("#11112851"),Edge("#0616335D",22),shape);
        d.DrawGeometry(null,Edge("#09102B57",13),shape);
        d.DrawGeometry(null,Edge("#0F142950",6),shape);
        d.Pop();
    }

    // AN · A single concave outline joins the horizontal and vertical arms.
    // Collapse the three inside radii into the final bottom corner together.
    private static Geometry GlideOutline(Glide f)
    {
        double r=f.Radius,w=f.W,h=f.H;
        if(f.Mode!=Catalog.Elbow||f.NotchX<=.05||f.NotchY<=.05)
            return new RectangleGeometry(new Rect(0,0,w,h),r,r);
        double a=Smooth(.05,32,Math.Min(f.NotchX,f.NotchY));
        double nx=Blend(r,f.NotchX,a),ny=Blend(r,f.NotchY,a);
        double space=Math.Min(nx,ny);
        double sweep=Blend(space,Math.Min(space*.476,12+68*f.Crest),a);
        double corner=Math.Min(r,space*.476)*a;
        Point V(double x,double y)=>new(f.Left?w-x:x,y);
        var geometry=new StreamGeometry();
        using(var g=geometry.Open())
        {
            const double k=.5522847498;
            g.BeginFigure(V(r,0),true,true);
            void Line(double x,double y)=>g.LineTo(V(x,y),true,true);
            void Turn(double x,double y,double dx,double dy,double ex,double ey)=>
                g.BezierTo(V(x-(1-k)*dx,y-(1-k)*dy),V(x+(1-k)*ex,y+(1-k)*ey),V(x+ex,y+ey),true,true);
            Line(w-r,0);Turn(w,0,r,0,0,r);
            Line(w,h-r);Turn(w,h,0,r,-r,0);
            Line(nx+corner,h);Turn(nx,h,-corner,0,0,-corner);
            Line(nx,h-ny+sweep);
            g.BezierTo(V(nx-k*sweep*(1-a),h-ny+sweep*(1-k*a)),
                V(nx-sweep*(1-k*a),h-ny+k*sweep*(1-a)),V(nx-sweep,h-ny),true,true);
            Line(corner,h-ny);Turn(0,h-ny,-corner,0,0,-corner);
            Line(0,r);Turn(0,0,0,-r,r,0);
        }
        return geometry;
    }

    private static void GlideFinish(DrawingContext d,Glide f,int skin)
    {
        double amount=f.Crest;
        if(amount<=0)return;
        double w=f.W,h=f.H;
        d.Alpha(amount*(skin==1?1:.54));
        if(f.Mode==Catalog.Capsule)
        {
            d.Box(0,0,w,h,0,Tint("#A5FFFFFF","#405482EE",75));
            d.DrawEllipse(Glow("#98A3F7F0"),null,new(w*(.93-.54*f.T),h),w*.61,h*.86);
            d.Box(2.5,2,w-5,h-4,f.Radius-2,(Brush?)null,"#7BFFFFFF",1.2);
        }
        else if(f.Mode==Catalog.Parallax)
        {
            d.Box(0,0,w,h,0,Tint("#644780E6","#935354A8",44));
            d.DrawEllipse(Glow("#BAB3F9FF"),null,new(.87*w,.71*h),w*.79,h*.59);
        }
        else if(f.Mode==Catalog.Elbow)
        {
            double x=f.Left?w-f.NotchX:f.NotchX;
            d.Box(0,0,w,h,0,Tint("#1E725CDC","#50539AD1",60));
            d.DrawEllipse(Glow("#B2C9FBFF"),null,new(x,h-f.NotchY),132,142);
            d.DrawEllipse(Glow("#C4FFFFFF"),null,f.Logo,104,95);
        }
        d.Pop();
    }

    private static double RestingBadge(int skin,bool done)
    {
        if(skin==2)return (done?111:78)+Format("00",12.2,"#FFFFFF",600,Mono).Width*.5;
        if(skin==3)return 17+Format(done?"已完成 · 未读  ":"进行中  ",13,"#FFFFFF",700,Serif).WidthIncludingTrailingWhitespace
            +Format("1",13,"#FFFFFF",700,Serif).Width*.5;
        return done?105.5:68.5;
    }

    private static void GlideBadge(DrawingContext d,Glide f,int skin,Palette p,Point at,bool done,double value,string? floatingInk=null)
    {
        string accent=done?p.Done:p.Action;
        double rest=Smooth(.112,.918,f.T);
        double bubble=Smooth(.011,.343,f.T)*(1-Smooth(.431,.865,f.T));
        if(f.Mode>=Catalog.ArcLift)bubble*=.49;
        double pad=skin is 1 or 4?Smooth(.034,.393,f.T):bubble;
        double pearl=f.Mode==Catalog.Pearls?PearlPhase(f.T):0;
        double numeral=f.Mode==Catalog.TypeFirst?NumberPhase(f.T):0;
        pad*=(1-pearl)*(1-Smooth(.012,.189,numeral));
        if(floatingInk!=null)pad=0;
        if(pad>0)
        {
            d.Alpha(pad);
            double w=21+14*bubble,h=16+10*bubble;
            var bg=skin switch{1=>done?"#BBF0E4":"#D4DFFF",2 or 3=>p.Key,_=>"#36FFFFFF"};
            d.Box(at.X-w/2,at.Y-h/2,w,h,h/2,bg);
            d.Alpha(bubble*.9);
            d.Box(at.X-w/2,at.Y-h/2,w,h,h/2,(Brush?)null,"#87FFFFFF",1);
            d.Pop();d.Pop();
        }
        double size=Blend(14,skin switch{2=>12.2,3=>13,_=>11.4},rest)+1.73*bubble+pearl*9+numeral*32;
        string face=skin switch{2=>Mono,3=>Serif,_=>UI};
        string ink=floatingInk??(skin==4?"#FFFFFF":accent);
        int weight=numeral>.14?520:skin==2?600:700;
        void Digit(int i,double y)
        {
            d.Text(i.ToString(),at.X,y,size,ink,weight,.5,face);
        }
        if(skin==2)
        {
            double leftPad=f.Mode>=Catalog.Pearls?Smooth(.69,.874,f.T):Smooth(.39,.796,f.T);
            double half=Format("0",size,ink,weight,face).Width*.5;
            d.Alpha(leftPad);
            d.Text("0",at.X-half,at.Y,size,ink,weight,.5,face);
            d.Pop();
            at.X+=half*leftPad;
        }
        value=Math.Clamp(value,1,6);
        int low=(int)Math.Floor(value);
        double fraction=value-low;
        if(fraction<.0001)Digit(low,at.Y);
        else
        {
            double step=size*1.29;
            d.Clip(at.X-10,at.Y-step/2,20,step);
            Digit(low,at.Y-step*fraction);
            Digit(low+1,at.Y+step*(1-fraction));
            d.Pop();
        }
    }

    private static void DrawLandmarks(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time,bool drawPins=true)
    {
        double z=f.Zoom;
        Point primary=f.Badge(false,RestingBadge(skin,false));
        Point secondary=f.Badge(true,RestingBadge(skin,true));
        double cap=1-Smooth(.011,.237,f.T);
        if(cap>0)
        {
            d.Alpha(cap);
            double cx=f.Mode>=Catalog.Quicksilver?f.W*.5:21;
            double cy=f.Mode>=Catalog.Quicksilver?f.H*.5+12.5:54.5;
            d.Line(cx-11,cy,cx+11,cy,p.Line);d.Pop();
        }
        double visibleTitle=Smooth(160,208,f.W)*Math.Max(Smooth(48,73,primary.Y),Smooth(161,190,primary.X));
        if(f.Mode==Catalog.Elbow&&f.Left)visibleTitle*=Smooth(.728,.854,f.T);
        double buttons=Smooth(247,291,f.W)*Smooth(48,74,Math.Min(primary.Y,secondary.Y));
        if(f.Mode>=Catalog.Confluence)
        {
            double clear=f.Mode switch
            {
                Catalog.Confluence=>Smooth(.677,.811,f.T),
                Catalog.Pendulum=>Smooth(.62,.783,f.T),
                Catalog.Jade=>Smooth(.794,.903,f.T),
                Catalog.Prism=>Smooth(.731,.857,f.T),
                Catalog.Crescent=>Smooth(.784,.896,f.T),
                Catalog.Switchback=>Smooth(.735,.865,f.T),
                Catalog.Elevation=>Smooth(.698,.83,f.T),
                Catalog.Folio=>Smooth(.676,.824,f.T),
                Catalog.Vinyl=>Smooth(.768,.898,f.T),
                Catalog.Equalizer=>Smooth(.723,.884,f.T),
                Catalog.Sail=>Smooth(.72,.885,f.T),
                Catalog.Infinity=>Smooth(.79,.902,f.T),
                Catalog.Stair=>Smooth(.694,.862,f.T),
                Catalog.Loom=>Smooth(.718,.86,f.T),
                Catalog.Petals=>Smooth(.761,.893,f.T),
                Catalog.Quicksilver=>Smooth(.715,.85,f.T),
                Catalog.Harp=>Smooth(.794,.902,f.T),
                Catalog.Arcade=>Smooth(.797,.898,f.T),
                Catalog.Armillary=>Smooth(.802,.902,f.T),
                Catalog.ArcLift=>Smooth(.361,.568,f.T),
                Catalog.RoundBloom=>Smooth(.732,.879,f.T),
                Catalog.Sections=>Smooth(.237,.52,f.T),
                Catalog.GlidePlane=>Smooth(.321,.514,f.T),
                _=>Smooth(.575,.793,f.T)
            };
            visibleTitle*=clear;
            buttons*=clear;
        }
        Heading(d,skin,f.W,hover,visibleTitle,buttons);
        var pos=f.Logo;
        double icon=24+6*Smooth(.009,.517,f.T);
        if(f.Mode==Catalog.RoundBloom)icon+=11*Smooth(.222,.402,f.T)*(1-Smooth(.49,.822,f.T));
        if(drawPins)Mark(d,skin,pos.X-icon*.5,pos.Y-icon*.5,icon);

        var list=new DrawingGroup();
        if(f.Reveal>0)
        {
            using var g=list.Open();
            DrawContent(g,skin,p,s,hover,time,f.Left);
        }
        void Section(bool done)
        {
            double top=done?f.DoneTop:58;
            double bottom=done?f.H:f.DoneTop;
            double span=bottom-top;
            double lift=f.Mode==Catalog.Parallax?f.Crest*Smooth(.047,.398,f.T):0;
            double layer=done?.43:1;
            double dx=f.Hand*lift*(done?13:32);
            double dy=-lift*(done?8:21);
            d.At(dx,dy);
            if(lift>0&&span>3)
            {
                double amount=lift*Smooth(3,58,span);
                double gap=Math.Min(5,span*.075),x=4;
                double radius=Math.Min(18,span*.23);
                d.Alpha(amount);
                d.At(-dx*.36,-dy*.46);
                d.Box(x,top+gap,f.W-x*2,span-gap*2,radius,"#3033508B","#0E23436A",8);
                d.Pop();
                d.Box(x-f.Hand*layer,top+gap+3*layer,f.W-x*2,span-gap*2,radius,
                    Tint("#BFC8E0FF","#8D567BC0",42));
                var glass=skin switch
                {
                    2=>Tint("#F9274440","#D9162928"),3=>Tint("#FFFEFAF2","#F4EFE1D2"),
                    4=>Tint("#F548347E","#EC272451"),_=>Tint("#FCFFFFFF","#E6DFEBFF",44)
                };
                d.Box(x,top+gap,f.W-x*2,span-gap*2,radius,glass,"#DCFFFFFF",1.25);
                d.Pop();
            }
            if(span>.01&&f.Reveal>0)
            {
                // Cropping follows the live available height. The two rows of
                // counters above are never part of the text reveal mask.
                d.Clip(0,top,f.W,span);
                double q=f.Reveal;
                if(q<1&&f.Mode==Catalog.ArcLift)
                {
                    double inset=ArcInset(f,Shape16(f),bottom/f.H);
                    double available=f.W-inset;
                    q*=Smooth(134,239,available);
                    d.PushOpacityMask(SixteenthMask(f,q));
                }
                else if(q<1&&f.Mode>=Catalog.ArcLift)
                    d.PushOpacityMask(SixteenthMask(f,q));
                else if(q<1&&f.Mode>=Catalog.Quicksilver)
                    d.PushOpacityMask(FifteenthMask(f,q));
                else if(q<1&&f.Mode>=Catalog.Infinity)
                    d.PushOpacityMask(FourteenthMask(f,q));
                else if(q<1&&f.Mode>=Catalog.Folio)
                    d.PushOpacityMask(ThirteenthMask(f,q));
                else if(q<1)
                {
                    bool horizontal=f.Mode is Catalog.Panorama or Catalog.Elbow or Catalog.Pendulum or Catalog.Torsion or Catalog.Crescent or Catalog.Switchback;
                    double axis=horizontal?f.W:span;
                    double band=Math.Min(axis*.72,64);
                    double distance=(axis+band)*q;
                    Point At(double u)=>horizontal?new(f.Left?u:f.W-u,0):new(0,top+u);
                    d.PushOpacityMask(new LinearGradientBrush(Colors.Black,Colors.Transparent,0)
                    {
                        MappingMode=BrushMappingMode.Absolute,StartPoint=At(distance-band),EndPoint=At(distance)
                    });
                }
                d.At(0,top-(done?s.FullHeight-101:58)*z);
                d.PushTransform(new ScaleTransform(z,z));
                d.DrawDrawing(list);
                d.Pop();d.Pop();
                if(q<1)d.Pop();
                d.Pop();
            }
            if(drawPins)GlideBadge(d,f,skin,p,done?secondary:primary,done,done?1:s.Count.Value);
            d.Pop();
        }
        Section(true);
        Section(false);
    }

    // Sample the rounded edge using the same projection as the surface.
    private static Geometry ProjectedOutline(double w,double h,double r,Func<double,double,Point> screen)
    {
        var shape=new StreamGeometry();
        using(var g=shape.Open())
        {
            for(int j=0;j<4;j++)
            {
                double x=j is 0 or 1?w-r:r,y=j is 1 or 2?h-r:r;
                for(int i=0;i<=8;i++)
                {
                    double a=(j-1)*Math.PI/2+i*Math.PI/16;
                    Point mapped=screen(x+r*Math.Cos(a),y+r*Math.Sin(a));
                    if(i==0&&j==0)g.BeginFigure(mapped,true,true);
                    else g.LineTo(mapped,true,true);
                }
                for(int i=1;i<44;i++)
                {
                    double u=i/44d;
                    var point=j switch
                    {
                        0=>screen(w,r+u*(h-2*r)),
                        1=>screen(w-r-u*(w-2*r),h),
                        2=>screen(0,h-r-u*(h-2*r)),
                        _=>screen(r+u*(w-2*r),0)
                    };
                    g.LineTo(point,true,true);
                }
            }
        }
        shape.Freeze();
        return shape;
    }

    // AL · Bend the live layout around a vertical cylinder. Rotate in 3-D
    // and project its curved face, edge and shadow through a single camera.
    private static void DrawPanorama(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        const int columns=48,rows=12;
        double w=f.W,h=f.H,r=f.Radius,bend=f.Crest;
        double angle=Math.Max(.00001,bend*1.192);
        double radius=w*.5/Math.Sin(angle);
        var (sn,cs)=Math.SinCos(.184*f.Hand*bend);
        var (sp,cp)=Math.SinCos(-.213*bend);
        Point3D Project(double u,double v)
        {
            double a=angle*(2*u-1);
            double x=radius*Math.Sin(a),y=h*(v-.5);
            double z=radius*(Math.Cos(angle)-Math.Cos(a))*1.53;
            double horizontal=x*cs+z*sn,depth=z*cs-x*sn;
            double vertical=y*cp+depth*sp;
            double forward=depth*cp-y*sp;
            double factor=456/(456-forward);
            return new(horizontal*factor,vertical*factor,forward);
        }
        Point3D[] corners=[Project(0,0),Project(1,0),Project(0,1),Project(1,1)];
        double x0=corners.Min(c=>c.X),y0=corners.Min(c=>c.Y);
        double sx=w/(corners.Max(c=>c.X)-x0),sy=h/(corners.Max(c=>c.Y)-y0);
        Point Screen(double x,double y)
        {
            var a=Project(x/w,y/h);
            return new((a.X-x0)*sx,(a.Y-y0)*sy);
        }
        var shape=ProjectedOutline(w,h,r,Screen);
        d.Alpha(1-bend);d.Shadow(0,0,w,h,r);d.Pop();
        d.Alpha(bend);CastSilhouette(d,shape,6);
        d.At(-f.Hand*2.5*bend,4*bend);
        d.DrawGeometry(Tint("#B6D3FF","#5C79AA",50),Edge("#A8EDF9FF",1.35),shape);
        d.Pop();d.Pop();

        var artwork=new DrawingGroup();
        using(var g=artwork.Open())
        {
            // TexturedMesh uses a 300-unit source width. Map the current
            // layout into that space without resizing the live icon or type.
            g.PushTransform(new ScaleTransform(300/w,1));
            g.Clip(0,0,w,h,r);
            Surface(g,skin,w,h,time);
            var glass=new LinearGradientBrush
            {
                StartPoint=new(f.Left?0:1,0),EndPoint=new(f.Left?1:0,0)
            };
            foreach(var (at,tint) in new (double,string)[]{
                (0,"#8AC7EFFF"),(.056,"#DCFFFFFF"),(.18,"#662A64A7"),
                (.46,"#667798DC"),(.70,"#173FCCFF"),(.9,"#7062D4E8"),(1,"#CFFFFFFF")})
                glass.GradientStops.Add(new(Ink.Color(tint),at));
            g.Alpha(bend);g.Box(0,0,w,h,0,glass);g.Pop();
            DrawLandmarks(g,s,skin,p,f,hover,time);
            double ray=-.19+1.45*f.T;
            var gloss=new LinearGradientBrush
            {
                StartPoint=new(f.Left?ray:1-ray,0),
                EndPoint=new(f.Left?ray+.23:.77-ray,.032)
            };
            gloss.GradientStops.Add(new(Ink.Color("#00FFFFFF"),0));
            gloss.GradientStops.Add(new(Ink.Color("#94FFFFFF"),.38));
            gloss.GradientStops.Add(new(Ink.Color("#00FFFFFF"),1));
            g.Alpha(bend);g.Box(0,0,w,h,0,gloss);g.Pop();
            g.Pop();
            Border(g,skin,w,h,r);
            g.Pop();
        }
        var mesh=new MeshGeometry3D();
        for(int j=0;j<=rows;j++)
        for(int i=0;i<=columns;i++)
        {
            double u=i/(double)columns,v=j/(double)rows;
            var pt=Project(u,v);
            int k=mesh.Positions.Count;
            mesh.Positions.Add(new((pt.X-x0)*sx-w*.5,h*.5-(pt.Y-y0)*sy,pt.Z));
            mesh.TextureCoordinates.Add(new(u,v));
            if(i>0&&j>0)FaceQuad(mesh,k-columns-2,k-1,k-columns-1,k);
        }
        TexturedMesh(d,artwork,h,mesh,new Rect(-4,-4,w+8,h+8));
        d.Alpha(bend);
        d.DrawGeometry(null,Edge("#D9F4FCFF",1.45),shape);
        d.Pop();
    }

    // Row movement is driven by the same visible length for insertion,
    // removal and folding. The title and its running clock travel together.
    private static void ContinuousRow(DrawingContext d,Pose s,int skin,Palette p,int id,int slot,
        bool hover,double time,double top,double visible,bool left)
    {
        if(visible<=.01)return;
        double q=Smooth(0,54,visible),outward=left?1:-1;
        double y=94+top;
        double drift=1-q;
        if(s.Mode==Catalog.Parallax)drift+=.159*Math.Abs(s.ListMotion)*Math.Exp(-.3*slot);
        if(drift<=.00001)
        {
            d.At(0,y);Row(d,skin,p,id,slot,hover,time,0);d.Pop();return;
        }
        double edge=94+Math.Max(0,top);
        d.Clip(10,edge,280,visible);
        d.At(0,edge+(visible-54)*.5);
        if(s.Mode is >=Catalog.Glider and <=Catalog.Speech)
        {
            FlightRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode is >=Catalog.CheckStroke and <=Catalog.WaterClock)
        {
            TraceRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode is >=Catalog.Facet and <=Catalog.PaperRoll)
        {
            FormRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode is >=Catalog.QuarterTurn and <=Catalog.MirrorLift)
        {
            StudioRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.PixelWing)
        {
            PassageRow(d,skin,p,id,slot,hover,time,s.Mode,visible/54,left);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.Catenary)
        {
            QuietRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.Bookmark)
        {
            NineteenthRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.Pearls)
        {
            EighteenthRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.GuideRail)
        {
            SeventeenthRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.ArcLift)
        {
            SixteenthRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.Quicksilver)
        {
            FifteenthRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.Infinity)
        {
            FourteenthRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();return;
        }
        if(s.Mode>=Catalog.Folio)
        {
            ThirteenthRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();
            return;
        }
        if(s.Mode>=Catalog.Prism)
        {
            TwelfthRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();
            return;
        }
        if(s.Mode>=Catalog.Confluence)
        {
            EleventhRow(d,skin,p,id,slot,hover,time,s.Mode,q,outward,top<0);
            d.Pop();d.Pop();
            return;
        }
        switch(s.Mode)
        {
            case Catalog.Capsule:
                double width=42+238*q;
                d.Clip(left?10:290-width,0,width,54,20*drift);
                d.At(0,drift*9);
                break;
            case Catalog.Panorama:
                double scale=1-.345*drift;
                d.PushTransform(new ScaleTransform(scale,1-.14*drift,left?10:290,27));
                d.PushTransform(new SkewTransform(0,outward*drift*3.3,150,27));
                break;
            case Catalog.Parallax:
                d.At(33*outward*drift,-8*drift);
                d.PushTransform(new ScaleTransform(1-drift*.072,1-drift*.072,150,27));
                d.Alpha(Math.Min(.28,drift*.64));
                d.Box(14,2,272,50,11,p.Key,p.Line);
                d.Pop();
                break;
            default:
                double theta=1.35*drift;
                d.At(outward*51*Math.Sin(theta),13*(1-Math.Cos(theta)));
                d.PushTransform(new RotateTransform(-outward*drift*4.2,left?10:290,27));
                break;
        }
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();d.Pop();d.Pop();
    }
}
