// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CO–CR. Every outline and all three landmarks are functions of the same
    // reversible travel coordinate. The task list keeps its own live height.
    private static Point FormPin(Glide f,int pin,double home)
    {
        double t=f.T,w=f.W,h=f.H;
        Point seed=new(w*.5,h*.5+(pin switch{0=>-23,1=>1,_=>24.5}));
        Point seat=pin==0?new(30,29):new(home*f.Zoom,pin==1?f.LiveY:f.DoneY);
        if(t<=0)return seed;
        if(t>=.884)return seat;
        double side=pin==0?0:pin==1?-1:1;
        if(f.Mode==Catalog.Facet)
        {
            double reach=Smooth(pin==0?0:.109,.355,t);
            Point p=new(w*.5+side*(w-42)*.307,Blend(seed.Y,h*(pin==0?.387:.588),reach));
            if(pin==0)p.Y-=4*Smooth(.017,.152,t)*(1-Smooth(.171,.357,t));
            double a=Smooth(pin==0?.428:pin==1?.461:.49,pin==0?.772:pin==1?.764:.823,t);
            double arc=Math.Sin(a*Math.PI);
            return new(Blend(p.X,seat.X,a)+(pin==2?24:pin==1?-7:0)*arc,
                Blend(p.Y,seat.Y,a)+(pin==2?13:pin==1?-3:9)*arc);
        }
        if(f.Mode==Catalog.Bridge)
        {
            var bridge=Arch(f);
            // The blue and green counters ride on the ends of the curved beam.
            double stride=.5*(w*.5+bridge.Hole);
            double a=Smooth(.017,.326,t);
            Point p=new(w*.5+side*stride*a,
                Blend(seed.Y,pin==0?Math.Min(29,bridge.Crown*.5):h-.53*(w*.5-bridge.Hole),
                    pin==0?a:Smooth(.135,.355,t)));
            if(pin==0)
                return new(Blend(p.X,seat.X,Smooth(.409,.709,t)),
                    Blend(p.Y,seat.Y,Smooth(.39,.627,t)));
            double rise=Smooth(pin==1?.439:.555,pin==1?.732:.795,t);
            return new(Blend(p.X,seat.X,Smooth(pin==1?.51:.564,pin==1?.732:.809,t)),
                Blend(p.Y,seat.Y,rise));
        }
        if(f.Mode==Catalog.HandFan)
        {
            var card=Slip(f,pin);
            Point crest=card.Matrix.Transform(new Point(card.W*.5,Math.Min(32,card.H*.28)));
            // Separate horizontally before all three approach the top edge.
            Point p=new(Blend(seed.X,crest.X,Smooth(.004,.233,t)),
                Blend(seed.Y,crest.Y,Smooth(.228,.396,t)));
            if(pin==0)p.Y-=3*Smooth(.013,.184,t)*(1-Smooth(.234,.372,t));
            double a=Smooth(.421+pin*.047,.71+pin*.052,t);
            return new(Blend(p.X,seat.X,a),Blend(p.Y,seat.Y,a)+(pin==2?18:pin==1?13:0)*Math.Sin(Math.PI*a));
        }
        var roll=Roll(f);
        double lip=PaperInset(f),z=(h-2*lip)/f.NativeHeight;
        // Once the sheet reaches the type, travel on the actual baselines.
        // On a left dock, let the title go before the roll crosses the text.
        double icon=Math.Max(33*roll.Bent,lip+29*z);
        double y=pin==0?icon:pin==1?Math.Max(icon+28,lip+79*z):lip+z*(f.NativeHeight-77.5);
        double spread=f.Left?Smooth(.19+.102*pin,.431+.129*pin,t):
            Smooth(.483+.049*pin,.73+.048*pin,t);
        return new(Blend(roll.Center,home*z,spread),Blend(seed.Y,y,Smooth(.013,.352,t)));
    }

    private static void DrawForm(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        if(f.T<=.00001||f.T>=.99999)
        {
            DrawStudioPanel(d,s,skin,p,f,hover,time);
            return;
        }
        if(f.Mode==Catalog.HandFan) SpreadCards(d,s,skin,p,f,hover,time);
        else if(f.Mode==Catalog.PaperRoll) Unroll(d,s,skin,p,f,hover,time);
        else
        {
            bool diamond=f.Mode==Catalog.Facet;
            double t=f.T,w=f.W,h=f.H;
            double strength=diamond?GemAmount(t):Arch(f).Amount;
            Geometry edge=diamond?DiamondOutline(f):ArchOpening(f);
            double outline=Smooth(.003,.129,strength);
            if(outline<1)
            {
                d.Alpha(1-outline);d.Shadow(0,0,w,h,f.Radius);d.Pop();
            }
            if(strength>0)
            {
                d.Alpha(outline);CastSilhouette(d,edge,4);d.Pop();
            }
            d.PushClip(edge);
            Surface(d,skin,w,h,time,Smooth(.649,.83,t));
            if(diamond)GemLight(d,f,edge,skin,strength);
            else BridgeLight(d,f,skin,strength);
            FormPage(d,s,skin,p,f,hover,time);
            d.Pop();
            if(strength>0)
            {
                d.Alpha(outline);
                d.DrawGeometry(null,Edge(skin is 1 or 4?"#F9FFFFFF":p.Line,1.3),edge);
                d.Pop();
            }
            if(outline<1){d.Alpha(1-outline);Border(d,skin,w,h,f.Radius);d.Pop();}
        }
        double rule=1-Smooth(.004,.161,f.T);
        if(rule>0)
        {
            Point a=f.Badge(false,68),b=f.Badge(true,106);
            Point mid=a+(b-a)*.5;
            d.Alpha(rule);d.Line(mid.X-11,mid.Y-.25,mid.X+11,mid.Y-.25,p.Line);d.Pop();
        }
        UprightPins(d,s,skin,p,f,static u=>u);
    }

    private static void FormPage(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T;
        double title=Smooth(f.Mode==Catalog.Facet?.696:f.Mode==Catalog.HandFan?.701:.617,.808,t);
        double body=Smooth(.738,.915,t);
        EmergingText(d,s,skin,p,f,hover,time,title,body);
        StudioLabels(d,f,skin,p,Smooth(.716,.813,t),body);
    }

    private static void FormRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double a=1-q,dir=fromTop?-1:1;
        d.Alpha(Smooth(.016,.837,q));
        if(mode==Catalog.Facet)d.PushTransform(new ScaleTransform(1-.09*a,1-.1*a,150,27));
        else if(mode==Catalog.Bridge)d.At(0,dir*16*a);
        else if(mode==Catalog.HandFan)d.PushTransform(new RotateTransform(3.6*hand*dir*a,150,27));
        else d.At(20*hand*a,0);
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }
}
