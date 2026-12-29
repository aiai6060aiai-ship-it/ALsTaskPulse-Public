// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;

namespace ALsTaskPulse;

// A control responds to hover or keyboard focus once. It has no idle loop.
internal sealed class ToolGlyph(Skin skin,ImageSource source,bool pin,bool selected,int size)
    :TimedGlyph(skin,size)
{
    internal override void Advance(double dt)
    {
        elapsed+=dt;
        double duration=skin.Layout switch
        {
            SkinKind.Sand or SkinKind.Express or SkinKind.Jade=>.38,
            SkinKind.Wizard or SkinKind.Ghost or SkinKind.RoyalSeal=>.75,
            SkinKind.Carbon or SkinKind.Silver=>.62,
            _=>.54
        };
        Awake=elapsed<duration;
        SetPhase(Awake?elapsed/duration:0);
    }
    protected override void OnRender(DrawingContext dc)
    {
        double p=Phase;
        double t=Math.Sin(Math.PI*p),arc=t*t;
        double wobble=Math.Sin(2*Math.PI*p)*t;
        double angle=0,y=0,x=0;
        if(p>0)
        {
            (angle,x,y)=skin.Layout switch
            {
                SkinKind.Jade => (p is <.22 or >.77?0:24,0,p is >.3 and <.6?-1:0),
                SkinKind.Sand => (Math.Round(3*arc)*15,0,-Math.Round(2*arc)),
                SkinKind.Carbon => (Math.Floor(5*arc)*9,0,0),
                SkinKind.Silver => (47*arc-10*wobble,0,0),
                SkinKind.Ink => (-18*arc,0,1.8*wobble),
                SkinKind.Robot => (26*wobble,0,-1.25*arc),
                SkinKind.Orbit => (42*arc,1.5*wobble,-1.8*arc),
                SkinKind.Mango => (31*arc,2.1*wobble,-.6*arc),
                SkinKind.Vinyl => (-66*arc,0,0),
                SkinKind.Cinema => (54*arc,0,-.6*Math.Sin(4*Math.PI*p)*t),
                SkinKind.Express => (24*arc,2.1*wobble,0),
                SkinKind.Calico => (16*wobble,0,-2.2*arc),
                SkinKind.Honey => (24*arc,.85*Math.Sin(p*Math.Tau*3)*t,-1.7*arc),
                SkinKind.Polar => (-18*wobble,0,-1.35*arc),
                SkinKind.Knight => (-32*arc,0,.85*wobble),
                SkinKind.Jester => (34*wobble,0,-2.2*arc),
                SkinKind.Lion => (18*wobble,0,-1.45*arc),
                SkinKind.Wizard => (67*arc,0,-1.9*arc),
                SkinKind.Ghost => (-27*arc,1.3*wobble,-2.1*arc),
                SkinKind.RoyalSeal => (22*arc,0,1.1*wobble),
                _ => (32*arc,0,-1.45*arc)
            };
            if(pin){angle=angle*.2-(selected?0:13*arc);y+=selected?arc:-.9*arc;}
        }
        if(pin)angle+=skin.Kind==SkinKind.RoyalSeal?(selected?-45:0):(selected?0:40);
        double edge=RenderSize.Width;
        dc.PushTransform(new RotateTransform(angle,edge*.5,edge*.5));
        dc.DrawImage(source,new Rect(x,y,edge,edge));dc.Pop();
    }
}
