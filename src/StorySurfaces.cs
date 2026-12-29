// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    private Brush FlagPaint=>banner?.Flag??Ribbon;
    // Decode the selected drawer's ornaments with the idle list preparation.
    // Some of these images never appear on the collapsed handle.
    internal void PrepareShellArt()
    {
        switch(Kind)
        {
            case SkinKind.Honey: SkinArt("Hive");break;
            case SkinKind.Jester: SkinArt("Diamonds");break;
            case SkinKind.Lion: SkinArt("Braid");break;
            case SkinKind.Ghost:
                SkinArt("Arch");SkinArt("Gothic");SkinArt("Stone");SkinArt("Arcade");break;
        }
    }

    private void StoryShell(DrawingContext dc,Rect r,double radius,bool? badgeLogo,Size badge,double progress,double panel)
    {
        var c=story!;
        double x=r.Left,y=r.Top,w=r.Width,h=r.Height;
        double band=Views.HeaderHeight,b=y+band;
        bool single=!(badgeLogo??(badge.Height>=48));
        bool mixed=badge.Height>BadgeBand+CountPitch*1.5;
        double digits=RevealMotion.BadgeOpacity(progress);
        void RectFill(Brush color,double l,double top,double width,double height)
        {
            if(width>0&&height>0)dc.DrawRectangle(color,null,new(l,top,width,height));
        }
        void Trim(Brush color,double inset,double weight)
        {
            var q=r;q.Inflate(-inset,-inset);
            if(q.Width>0&&q.Height>0)dc.DrawRoundedRectangle(null,PenFor(color,weight),q,radius-inset,radius-inset);
        }
        void Strip(string key,double l,double top,double width,double height)=>
            dc.DrawImage(SkinArt(key),new Rect(l,top,width,height));
        void Rail(double l,double top,double width,double height)
        {
            if(height<=0)return;
            ReadOnlySpan<double> offsets=[0,.08,.124,.876,.92,1];
            for(int i=0;i<offsets.Length-1;i++)
                RectFill(i%2==0?FlagPaint:Gilt,l+width*offsets[i],top,width*(offsets[i+1]-offsets[i]),height);
        }
        if(Layout==SkinKind.Express)
        {
            // Use the original badge height, independent of the moving shell.
            RectFill(Paper,x,y,w,h);
            if(digits>0&&(single||mixed))
            {
                double start=single?0:ResultBand;
                if(digits<1)dc.PushOpacity(digits);
                RectFill(c.Footer,x,y+start,w,h-start);
                if(digits<1)dc.Pop();
            }
            // Fade both tracks together after the count clears. Keep their
            // subpixel position relative to the train on the way back, too.
            // A results-only badge is shorter than the header. Follow the
            // slower dimension so simultaneous fades cannot compound.
            double rails=Math.Min(RevealMotion.Smooth(.30,.67,progress),RevealMotion.Smooth(65,105,h));
            // The illustrated bands reserve up to 165 DIP for the emblem
            // and right ornament before there is room for a connecting line.
            if(Journey!=null)rails=Math.Min(rails,RevealMotion.Smooth(166,234,w));
            if(rails>0)
            {
                if(rails<1)dc.PushOpacity(rails);
                if(Journey!=null)Journey.Header(dc,x,y,w);
                else
                {
                    RectFill(Blue,x,y+57,w,4);
                    RectFill(Blue,x,y+64,w,1.6);
                }
                if(rails<1)dc.Pop();
            }
            return;
        }
        if(Layout==SkinKind.Knight)
        {
            // The same ribbon carries the badge number and becomes the
            // flag. Keep its top under the digits until they have faded.
            double u=RevealMotion.Smooth(badge.Width+1,182,w);
            double unfold=RevealMotion.Smooth(109,205,w);
            // Finish shortening the armour before the flag unfolds.
            band=Math.Min(h,band+(badge.Height-band)*(1-RevealMotion.Smooth(0,.235,progress)));
            b=y+band;
            double start=single?0:BadgeBand;
            double flagTop=y+start+(band-start)*unfold;
            double flagEnd=r.Bottom-6*u;
            double flagLeft=x+8*u;
            double flagWidth=Math.Min(w,badge.Width+1)*(1-u)+45*u;
            bool snap=band>=h||w==Views.Width;
            if(snap)dc.PushGuidelineSet(new GuidelineSet([x,x+w],[y,b]));
            if(band>=h)RectFill(Armor,x,y,w,h);
            else
            {
                RectFill(Paper,x,y,w,h);
                RectFill(Armor,x,y,w,band);
            }
            if(flagEnd>flagTop)
            {
                double notch=Math.Min(14*u,(flagEnd-flagTop)*.5);
                if(notch>0)
                {
                    var flag=new StreamGeometry();
                    using(var path=flag.Open())
                    {
                        path.BeginFigure(new(flagLeft,flagTop),true,true);
                        path.LineTo(new(flagLeft+flagWidth,flagTop),false,false);
                        path.LineTo(new(flagLeft+flagWidth,flagEnd),false,false);
                        path.LineTo(new(flagLeft+flagWidth/2,flagEnd-notch),false,false);
                        path.LineTo(new(flagLeft,flagEnd),false,false);
                    }
                    dc.PushClip(flag);
                }
                Rail(flagLeft,flagTop,flagWidth,flagEnd-flagTop);
                if(notch>0)dc.Pop();
            }
            if(u>0)
            {
                dc.PushOpacity(u);
                RectFill(Brushes.White,x+15,y+8,w-30,2);
                dc.Pop();
            }
            if(unfold>0)
            {
                dc.PushOpacity(unfold);
                RectFill(Edge,x,b-1,w,1.5);
                dc.Pop();
            }
            if(snap)dc.Pop();
            return;
        }
        // Keep one colour boundary as the short header grows. Blending
        // two edges at different heights would leave a grey strip.
        if(!single&&Kind is (SkinKind.Jester or SkinKind.Wizard or SkinKind.Ghost))
        {
            band=BadgeBand+(band-BadgeBand)*RevealMotion.Smooth(.13,.30,progress);
            b=y+band;
        }
        // Only snap at rest. The moving divider must track the subpixel
        // position of the logo and captions, including on a reversal.
        bool aligned=progress<=0||progress>=1;
        if(aligned)dc.PushGuidelineSet(new GuidelineSet([x,x+w],[y,b]));
        if(panel<1)
        {
            RectFill(c.Header,x,y,w,h);
            switch(Kind)
            {
                case SkinKind.Calico: RectFill(Peony,x,y,w,h);break;
                case SkinKind.Polar: RectFill(c.Footer,x,y,w,h);break;
                case SkinKind.Jester:
                case SkinKind.Ghost: RectFill(c.Paper,x,single?y:b,w,h);break;
                case SkinKind.Wizard: RectFill(c.Footer,x,single?y:b,w,h);break;
            }
        }
        if(digits>0)
        {
            // Badge details leave with the count. Its original height
            // identifies the mail slot even when the shell grows past it.
            if(digits<1)dc.PushOpacity(digits);
            switch(Kind)
            {
                case SkinKind.Honey: Trim(HoneyRim,5,1);break;
                case SkinKind.Polar when !single:
                    double split=mixed?badge.Height-CountPitch:badge.Height;
                    AirMail(dc,x,y+split-6,w,4);
                    break;
                case SkinKind.Jester when !single: Strip("Diamonds",x,y+BadgeBand-4,badge.Width*3.8,7);break;
                case SkinKind.Lion: Trim(Gilt,4,1.7);break;
                case SkinKind.Ghost when !single:
                    Strip("Arch",r.Right-18,y+1,17,Math.Min(33,BadgeBand-4));
                    dc.PushTransform(new ScaleTransform(-1,1,x+w/2,0));
                    Strip("Arch",r.Right-18,y+1,17,Math.Min(33,BadgeBand-4));dc.Pop();
                    Strip("Stone",x,y+BadgeBand-3,w,3);
                    break;
                case SkinKind.Cinema: Trim(SoftCoral,5,1);break;
            }
            if(digits<1)dc.Pop();
        }
        if(panel>0)
        {
            if(panel<1)dc.PushOpacity(panel);
            RectFill(Paper,x,y,w,h);
            RectFill(c.Header,x,y,w,band);
            if(panel<1)dc.Pop();
        }
        // Leave a clear space for the departing digits before drawing
        // the film, diamonds or stripes across their old position.
        double details=RevealMotion.Smooth(.30,.60,progress);
        if(details>0)
        {
            if(details<1)dc.PushOpacity(details);
            switch(Kind)
            {
                case SkinKind.Cinema:
                case SkinKind.Calico:
                    double inset=6;
                    dc.PushClip(new RectangleGeometry(new Rect(x,y,w,band)));
                    dc.DrawRoundedRectangle(null,PenFor(Kind==SkinKind.Cinema?SoftCoral:Pink,1.1),
                        new(x+inset,y+inset,w-2*inset,band+24),18,18);
                    dc.Pop();
                    if(Kind==SkinKind.Calico)RectFill(Pink,x,b-1,w,1.5);
                    else
                    {
                        RectFill(Night,x,b-2,w,10);
                        for(double at=x+9;at<x+w-4;at+=12)
                            dc.DrawRoundedRectangle(Ivory,null,new(at,b+1,5.5,4),1.5,1.5);
                    }
                    break;
                case SkinKind.Honey:
                    Strip("Hive",r.Right-70,y+2,67,26);
                    RectFill(HoneyRim,x,b-1,w,1.5);
                    foreach(double a in new[]{x+19,r.Right-32})
                    {
                        dc.DrawEllipse(c.Header,PenFor(HoneyRim,1.5),new(a,b+3),5.5,7);
                        RectFill(c.Header,a-5,b-5,10,8);
                        dc.DrawEllipse(Brushes.White,null,new(a-2,b+5),1,1.9);
                    }
                    break;
                case SkinKind.Polar: AirMail(dc,x,b+1,w,6.7);break;
                case SkinKind.Jester:
                    RectFill(Gilt,x,b-2,w,2);Strip("Diamonds",x,b,Views.Width,11);break;
                case SkinKind.Lion:
                    RectFill(c.Header,x,b-1,w,4);
                    for(int i=0;i<2;i++)
                    {
                        double center=x+w/2,dy=5-i*5;
                        var point=new StreamGeometry();
                        using(var pen=point.Open())
                        {
                            pen.BeginFigure(new(x,y),true,true);
                            pen.LineTo(new(x,b-7+dy),false,false);
                            pen.QuadraticBezierTo(new(center-22,b+1+dy),new(center,b+12+dy),true,false);
                            pen.QuadraticBezierTo(new(center+22,b+1+dy),new(x+w,b-7+dy),true,false);
                            pen.LineTo(new(x+w,y),false,false);
                        }
                        dc.DrawGeometry(c.Header,PenFor(Gilt,2.4),point);
                    }
                    foreach(double origin in new[]{x+10,r.Right-10})
                    {
                        double direction=origin<x+w/2?1:-1;
                        for(int j=0;j<3;j++)dc.DrawLine(PenFor(Gilt,1.7),new(origin+j*5*direction,y+21-j*5),new(origin+(j*5+2.5)*direction,y+18-j*5));
                    }
                    dc.PushTransform(new TranslateTransform(x+w/2,b+4));dc.DrawGeometry(Gilt,null,Glint);dc.Pop();
                    Strip("Braid",x+1,r.Bottom-17,w-2,8);
                    break;
                case SkinKind.Wizard:
                    RectFill(Spell,x,b-1,w,2);RectFill(Lilac,x,b+2,w,1.3);
                    foreach(Point p in new Point[]{new(89,12),new(177,49),new(212,19)})
                    {
                        dc.PushTransform(new TranslateTransform(x+p.X,y+p.Y));
                        dc.DrawGeometry(Brushes.White,null,Glint);dc.Pop();
                    }
                    break;
                case SkinKind.Ghost:
                    Strip("Arch",r.Right-54,y+2,52,band-2);
                    dc.PushTransform(new ScaleTransform(-1,1,x+w/2,0));
                    Strip("Arch",r.Right-54,y+2,52,band-2);dc.Pop();
                    dc.PushOpacity(.65);Strip("Gothic",x+w/2-58,y+2,116,23);dc.Pop();
                    RectFill(c.Paper,x,b-3,w,12);
                    Strip("Stone",x+3,b-1,w-6,8);
                    double arcade=RevealMotion.Smooth(band+45,band+75,h);
                    if(arcade>0)
                    {
                        if(arcade<1)dc.PushOpacity(arcade);
                        Strip("Arcade",x+2,r.Bottom-40,w-4,39);
                        if(arcade<1)dc.Pop();
                    }
                    break;
            }
            if(details<1)dc.Pop();
        }
        if(aligned)dc.Pop();
    }
    private void AirMail(DrawingContext dc,double x,double y,double w,double height)
    {
        dc.PushClip(new RectangleGeometry(new(x,y,w,height)));
        dc.PushTransform(new SkewTransform(-45,0,x,y));
        int i=0;
        for(double a=x;a<x+w+height;a+=height*1.88)
            dc.DrawRectangle(i++%2==0?Ruby:Mail,null,new Rect(a,y,height*1.22,height));
        dc.Pop();dc.Pop();
    }
    // The footer follows the measured divider, independently of how many
    // rows have been revealed, scrolled or retired.
    internal void StoryFooter(DrawingContext dc,double top,double bottom,double width,bool divider)
    {
        if(Kind==SkinKind.RoyalSeal)
        {
            if(divider&&top>=DividerHeight)
                dc.DrawImage(SkinArt("RoyalCrown"),new Rect(0,top-DividerHeight*.5-16.5,width,28));
            return;
        }
        var c=story!;
        // The body sits 8 DIP inside the shell. Extend its fill exactly to
        // the inner edge of the line, leaving room for the ghost's arcade.
        double inset=Kind==SkinKind.Ghost?3:FrameLine.Thickness;
        double x=inset-8,w=width-2*x;
        double y=divider?top-6:top+4,h=bottom+(Kind==SkinKind.Ghost?-4:BottomInset-inset)-y;
        if(h<1)return;
        dc.PushClip(new RectangleGeometry(new Rect(x,y-27,w,h+27),Radius-inset,Radius-inset));
        var panel=new Rect(x,y,w,h);
        if(Layout is SkinKind.Cinema or SkinKind.Express or SkinKind.Calico or SkinKind.Honey or SkinKind.Polar
            or SkinKind.Jester or SkinKind.Wizard or SkinKind.Ghost)
        {
            dc.DrawRectangle(c.Footer,null,panel);
        }
        void Rule(Brush brush,double weight,double start,double end)=>
            dc.DrawLine(PenFor(brush,weight),new(start,y),new(end,y));
        switch(Layout)
        {
            case SkinKind.Cinema:
                if(divider)
                {
                    for(double a=1;a<width;a+=7.7)Rule(Sub,1,a,a+3.4);
                    foreach(double at in new[]{x+1,width-x-1})dc.DrawEllipse(Paper,PenFor(Sub,1),new(at,y),6,6);
                }
                break;
            case SkinKind.Calico:
                if(divider)for(double a=0;a<width;a+=7)Rule(Pink,1,a,a+3);
                if(h>53)dc.DrawImage(SkinArt("Tail"),new(width-44,bottom-19,46,27));
                break;
            case SkinKind.Honey:
                if(h>52)dc.DrawImage(SkinArt("Comb"),new(width-72,bottom-16,58,24));break;
            case SkinKind.Polar:
                if(divider)
                {
                    for(int i=0;i<4;i++)dc.DrawEllipse(c.Footer,null,new(x+w*(i+.5)/4,y+8),w/7,15);
                }
                if(h>49)dc.DrawImage(SkinArt("Waves"),new(width-60,bottom-16,49,23));
                break;
            case SkinKind.Knight:
                if(Gilded&&divider){DrawGildedRule(dc,width,y);break;}
                if(divider)
                {
                    for(double a=47;a<width-12;a+=18)
                    {
                        dc.DrawLine(PenFor(Edge,1.4),new(a,y),new(a+9,y));
                        dc.DrawLine(PenFor(Edge,1.4),new(a+9,y),new(a+9,y-4));
                        dc.DrawLine(PenFor(Edge,1.4),new(a+9,y-4),new(a+18,y-4));
                        dc.DrawLine(PenFor(Edge,1.4),new(a+18,y-4),new(a+18,y));
                    }
                }
                break;
            case SkinKind.Jester when divider:
                Rule(Gilt,1.5,x,width-x);
                dc.PushTransform(new RotateTransform(45,width/2,y));
                dc.DrawRectangle(Ribbon,PenFor(Gilt,1.2),new(width/2-4,y-4,8,8));dc.Pop();break;
            case SkinKind.Lion when divider:
                Rule(Gilt,1.25,9,width-9);dc.DrawImage(SkinArt("Cross"),new(width/2-19,y-7,38,14));break;
            case SkinKind.Wizard:
                if(divider){Rule(Lilac,1.2,6,width-6);dc.DrawImage(SkinArt("Clasp"),new(width/2-16,y-7,32,14));}
                if(h>53)dc.DrawImage(SkinArt("Plume"),new(width-47,bottom-17,47,28));break;
            case SkinKind.Ghost when divider:
                Rule(Edge,1,10,width-10);dc.DrawImage(SkinArt("Bat"),new(width/2-15,y-6,30,12));break;
        }
        dc.Pop();
    }
}
