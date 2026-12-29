// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

// The card faces, wing and seal are immutable. Only their placement and
// the two speed lines change on a tick of the dock's existing icon clock.
internal static class WingedAceArt
{
    internal const double Period=2;
    internal const string Spade="M0 -19 C-6 -12 -18 -6 -18 3 C-18 11 -10 15 -3.4 9 Q-3 14 -8 18 H8 Q3 14 3.4 9 C10 15 18 11 18 3 C18 -6 6 -12 0 -19Z";
    private static readonly Brush Ink=Skin.ColorOf("#0C1D3A"),Blue=Skin.ColorOf("#0068FF"),
        Gold=Skin.ColorOf("#FFCF23"),White=Brushes.White;
    private static Pen Stroke(Brush color,double width)=>Freeze(new Pen(color,width)
        {StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round});
    private static readonly Pen Fast=Stroke(Blue,4.8),Slow=Stroke(Ink,3.2),Edge=Stroke(Ink,2.8);
    private static readonly Geometry Pip=Freeze(Geometry.Parse(Spade)),
        Rank=Freeze(Geometry.Parse("M-4.5 5 L0 -5 4.5 5 M-3 2 H3"));
    private static DrawingGroup Part(Action<DrawingContext> draw)
    {
        var group=new DrawingGroup();
        using(var dc=group.Open())draw(dc);
        return Freeze(group);
    }
    private static void At(DrawingContext dc,double x,double y,double scale=1,double angle=0)
    {
        var m=new Matrix(scale,0,0,scale,x,y);
        if(angle!=0)m.RotateAt(angle,x,y);
        dc.PushTransform(new MatrixTransform(m));
    }
    private static void Suit(DrawingContext dc,double y,double radius,double rim)
    {
        double scale=radius/18;
        At(dc,0,y,scale);
        dc.DrawGeometry(Ink,Stroke(Ink,rim/scale),Pip);
        dc.Pop();
    }
    private static DrawingGroup Face(bool logo)=>Part(dc=>
    {
        double x=logo?13.5:11,y=logo?21.6:16;
        dc.DrawRoundedRectangle(White,Stroke(Ink,logo?3.85:3.6),
            logo?new(-21.5,-30.5,43,61):new(-18.25,-24.5,36.5,49),logo?5:4.1,logo?5:4.1);
        var pen=Stroke(Ink,2.75);
        At(dc,-x,-y,logo?.87:.53);dc.DrawGeometry(null,pen,Rank);dc.Pop();
        At(dc,x,y,logo?.78:.53,180);dc.DrawGeometry(null,pen,Rank);dc.Pop();
        Suit(dc,logo?-.1:1.2,logo?14.6:12.6,logo?1.4:1.32);
        At(dc,logo?-8:-6.1,logo?-1:.3,logo?.55:.47);
        dc.DrawGeometry(null,Stroke(White,3.6),Geometry.Parse("M-4 3 Q-3 -2 3 -4"));
        dc.Pop();
    });
    private static readonly DrawingGroup Ace=Face(true),Front=Face(false);
    private static readonly DrawingGroup Back=Part(dc=>
    {
        dc.DrawRoundedRectangle(Blue,Stroke(Ink,3.6),new(-18.25,-24.5,36.5,49),4.1,4.1);
        dc.DrawRoundedRectangle(null,Stroke(White,2.15),new(-13,-19,26,38),2,2);
        dc.DrawGeometry(null,Stroke(White,2.5),Geometry.Parse("M0 -12 L8 0 0 12 -8 0Z"));
    });
    private static readonly DrawingGroup Wing=Part(dc=>
    {
        dc.DrawGeometry(White,Stroke(Ink,3.05),Geometry.Parse(
            "M0 -11 Q12 -11 24 -17 C26 -10 23 -6 20 -4 C22 1 18 4 15 5 C15 10 9 14 0 13Z"));
        dc.DrawGeometry(null,Stroke(Blue,3.4),Geometry.Parse("M5 3 Q12 3 15 0 M6 8 L10 7"));
    });
    private static readonly DrawingGroup Glint=Part(dc=>dc.DrawGeometry(White,Stroke(Ink,2.45),
        Geometry.Parse("M0 -9 Q1.8 -1.9 8.9 0 Q2 1.7 0 9 Q-2 1.7 -8.9 0 Q-1.8 -2 0 -9Z")));
    private static readonly DrawingGroup Complete=Part(dc=>
    {
        Suit(dc,7,29.5,2.9);
        At(dc,0,6,.99);
        dc.DrawGeometry(null,Stroke(White,5.75),Geometry.Parse("M-12 0 L-3 8.5 12 -7"));
        dc.Pop();
        At(dc,0,-21,.776,-10);
        dc.DrawGeometry(Gold,Stroke(Ink,3.75),Geometry.Parse("M-16 9 L-21 -10 -9 -3 0 -15 9 -3 21 -10 16 9Z"));
        dc.DrawGeometry(null,Stroke(Skin.ColorOf("#FFA31B"),2.6),Geometry.Parse("M-14 6 L-15 0 M14 6 L15 0"));
        dc.DrawRoundedRectangle(Gold,Stroke(Ink,3.1),new(-17,6,34,6.4),2.7,2.7);
        dc.DrawEllipse(Skin.ColorOf("#E72C48"),Stroke(Ink,1.7),new(0,-1.7),3.4,3.4);
        dc.Pop();
    });

    internal static void Draw(DrawingContext dc,GlyphRole role,int row,double seconds,bool highlights=false)
    {
        // The still pose matches the preview: two blue backs, then a face.
        double t=seconds%Period+1.20;
        switch(role)
        {
            case GlyphRole.Logo:
                At(dc,16,16.9,.407);Emblem(dc,Tau*t,highlights);break;
            case GlyphRole.Complete:
                At(dc,16,15.3,.46);dc.DrawDrawing(Complete);break;
            default:
                At(dc,16,16,.537);Flip(dc,Tau*(t/Period-row*.31+.05));break;
        }
        dc.Pop();
    }
    private static void Emblem(DrawingContext dc,double u,bool highlights)
    {
        At(dc,0,2.7*Sin(u)+.3,.914,2*Sin(u*.5));
        for(int sign=-1;sign<=1;sign+=2)
        {
            var wing=Matrix.Identity;
            wing.Rotate(15*Cos(2*u));wing.Scale(sign,1);wing.Translate(15*sign,2);
            dc.PushTransform(new MatrixTransform(wing));dc.DrawDrawing(Wing);dc.Pop();
        }
        At(dc,0,.5,1,-6+3.2*Sin(u));dc.DrawDrawing(Ace);dc.Pop();
        At(dc,28,-29,highlights?.93+.135*Sin(2*u):.93);dc.DrawDrawing(Glint);dc.Pop();
        dc.Pop();
    }
    private static void Flip(DrawingContext dc,double u)
    {
        // Dwell on both faces, then turn quickly past the thin edge.
        double facing=Cos(u-.64*Sin(2*u)),side=Abs(facing),slide=Cos(2*u+.43);
        At(dc,3+2.5*slide,3.9*Sin(2*u-.28),.986,-5+13*Sin(u+.24));
        dc.DrawLine(Fast,new(-37-2*slide,-3),new(-17-2*side,-3));
        dc.DrawLine(Slow,new(-35+slide,5),new(-19,5));
        At(dc,4,-1,1,5.3*Sin(2*u));
        var turn=Matrix.Identity;
        turn.Scale(.046+.954*side,1);turn.Skew(0,-9*Sin(u));
        dc.PushTransform(new MatrixTransform(turn));
        dc.DrawDrawing(facing>0?Front:Back);
        dc.Pop();
        if(side<.084)dc.DrawLine(Edge,new(0,-23),new(0,23));
        dc.Pop();dc.Pop();
    }
}
