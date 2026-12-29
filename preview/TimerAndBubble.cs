// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CX. The two lengths on the track represent active and unread counts.
    // This is the time string from the first visible row, including its face,
    // weight and final right-aligned baseline. There is no second timer.
    private static void DrawElapsed(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H,z=f.Zoom;
        double sweep=Smooth(.012,.317,t)*(1-Smooth(.465,.758,t));
        double r=Blend(f.Radius,Math.Min(w,h)*.5,sweep);
        d.Shadow(0,0,w,h,r);
        d.Clip(0,0,w,h,r);
        Surface(d,skin,w,h,time,Smooth(.649,.836,t));
        double accent=Smooth(.116,.373,t)*(1-Smooth(.473,.675,t));
        if(accent>0)
        {
            d.Alpha(accent*.87);
            double inset=8.5,x=w-inset,y=h-inset;
            double rad=Math.Max(1,r-inset);
            double length=2*(w+h-4*r)+Math.Tau*rad;
            double part=length*s.Count.Value/(1+s.Count.Value);
            var rim=new StreamGeometry();
            using(var g=rim.Open())
            {
                void L(double px,double py)=>g.LineTo(new(px,py),true,true);
                void Arc(double px,double py)=>g.ArcTo(new(px,py),new(rad,rad),0,false,SweepDirection.Clockwise,true,true);
                g.BeginFigure(new(r,inset),false,true);
                L(w-r,inset);Arc(x,r);L(x,h-r);Arc(w-r,y);
                L(r,y);Arc(inset,h-r);L(inset,r);Arc(r,inset);
            }
            const double width=3.3;
            void Stroke(double start,double extent,Brush ink)
            {
                double span=Math.Max(.01,extent*accent-6);
                var pen=new Pen(ink,width)
                {
                    DashCap=PenLineCap.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,
                    DashStyle=new DashStyle(new[]{span/width,(length*2-span)/width},-(start+3)/width)
                };
                d.DrawGeometry(null,pen,rim);
            }
            Stroke(0,part,skin==1?Tint("#6874F5","#55A5FB",15):Fill(p.Action));
            Stroke(part,length-part,skin==1?Fill("#30C7AB"):Fill(p.Done));
            d.Pop();
        }
        double body=Smooth(.755,.931,t);
        double alpha=Smooth(.204,.342,t)*(1-body);
        if(alpha>0)
        {
            int id=Math.Clamp((int)Math.Round(s.Count.Value)-1,0,5);
            var text=Catalog.Rows[id].time;
            string font=skin==2?Mono:skin==3?Serif:UI;
            int weight=skin==3?500:skin==2?550:600;
            double fontSize=skin==2?13:skin==3?13.5:12.7;
            double width=Format(text,fontSize,p.Action,weight,font).Width;
            double dest=(skin==2?253:282-width*.5)*z;
            double sy=(f.DoneTop-58)/(s.FullHeight-159);
            double u=Smooth(.47,.75,t);
            double x=Blend(w*.493,dest,u);
            // Keep the time proportional in flight. Match the row's scale
            // only when the page has made room for the first task.
            double clockSy=Blend(z,sy,Smooth(.707,.796,t));
            double y=Blend(Blend(h*.5,59,Smooth(.411,.58,t)),58+63*clockSy,u)+Math.Sin(Math.PI*u)*9;
            double scale=Blend(Math.Min(2.7,w*.393/width),z,u);
            d.Alpha(alpha);d.At(x,y);
            d.PushTransform(new ScaleTransform(scale,Blend(scale,clockSy,u)));
            if(skin==2)
            {
                d.Alpha(u);d.Box(-31,-12,62,24,5,p.Key);d.Pop();
            }
            d.Text(text,0,0,fontSize,p.Action,weight,.5,font);
            d.Pop();d.Pop();d.Pop();
        }
        TracePage(d,s,skin,p,f,hover,time);
        SeventeenthPins(d,s,skin,p,f);
        d.Pop();Border(d,skin,w,h,r);
    }

    // CZ. The tail is a continuation of the lower boundary. Its control
    // points coincide when it is drawn back into the bottom of the panel.
    private static Geometry SpeechShape(Glide f,double k)
    {
        double w=f.W,h=f.H-28*k;
        double r=Blend(f.Radius,Math.Min(h*.38,w*.265),k);
        var g=new StreamGeometry();
        using var path=g.Open();
        Point P(double x,double y)=>new(f.Left?w-x:x,y);
        void L(double x,double y)=>path.LineTo(P(x,y),true,true);
        void C(double x,double y,double a,double b,double u,double v)=>
            path.BezierTo(P(x,y),P(a,b),P(u,v),true,true);
        const double a=.44771525;
        path.BeginFigure(P(r,0),true,true);
        L(w-r,0);C(w-a*r,0,w,a*r,w,r);
        L(w,h-r);
        double tip=w-r,reach=Math.Min(r-6,w*.19)*k;
        C(w,h-a*r,w-a*r,h,tip,h);
        if(k>0)
        {
            C(tip+.09*reach,h+12*k,tip+.62*reach,h+22*k,tip+reach,h+25*k);
            C(tip+reach*1.22,h+29*k,tip-reach*.8,h+27*k,tip-reach*1.16,h);
        }
        L(r,h);C(a*r,h,0,h-a*r,0,h-r);
        L(0,r);C(0,a*r,a*r,0,r,0);
        return g;
    }
    private static void DrawTyping(DrawingContext d,Pose s,int skin,Palette p,Glide f,double time)
    {
        double t=f.T;
        double body=Smooth(.755,.931,t);
        if(t<.17||body>=1)return;
        int count=Math.Clamp((int)Math.Round(s.Lines.Value),1,6);
        double sy=(f.DoneTop-58)/(s.FullHeight-159),z=f.Zoom;
        double height=f.H-28*BubbleLift(t);
        double stride=Math.Min(28,f.W*.64/Math.Max(2,count-1));
        for(int i=0;i<count;i++)
        {
            int id=Math.Clamp((int)Math.Round(s.Count.Value)-1-i,0,5);
            double order=count==1?0:(double)i/(count-1);
            double arrive=Smooth(.448+order*.056,.71+order*.045,t);
            double phase=Smooth(.198+order*.115,.412+order*.1,t);
            double bounce=Math.Sin(phase*Math.PI);
            double dot=Smooth(.181+order*.07,.295+order*.072,t);
            if(dot<=0)continue;
            double x0=f.W*.5+(i-(count-1)*.5)*stride;
            double y0=height*.69-11*bounce;
            double axis=skin switch{2=>26,3=>27,4=>32,_=>33};
            double x=Blend(x0,axis*z,arrive);
            double y=Blend(y0,58+(63+54*i)*sy,arrive)+Math.Sin(arrive*Math.PI)*9;
            double mark=Smooth(.53,.98,arrive);
            double size=Blend(6.8+1.5*bounce,16*z,mark);
            d.Alpha(dot*(1-body));d.At(x,y);
            if(mark<1)
            {
                d.Alpha((1-mark)*(.7+.26*bounce));
                d.Dot(0,0,size,p.Action);d.Pop();
            }
            if(mark>0)
            {
                d.Alpha(mark);
                d.PushTransform(new ScaleTransform(z,Math.Max(.04,sy)));
                d.At(-axis,-27);
                d.Clip(axis-18,10,36,34);
                Row(d,skin,p,id,i,false,time,0);
                d.Pop();d.Pop();d.Pop();d.Pop();
            }
            d.Pop();d.Pop();
        }
    }
}
