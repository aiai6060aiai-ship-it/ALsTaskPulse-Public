// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    // Only the materials are static. The seal, controls, counts and crown
    // divider have separate anchors so they follow the live layout.
    internal static class Royal
    {
        internal static readonly FontFamily Wordmark=new("Times New Roman");
        internal static readonly FontFamily Figures=new("Cambria");
        private static ImageBrush Texture(string name,double w,double h)=>Freeze(new ImageBrush(SkinArt(name))
        {
            TileMode=TileMode.FlipXY,ViewportUnits=BrushMappingMode.Absolute,Viewport=new(0,0,w,h)
        });
        internal static readonly Brush Paper=Texture("RoyalPaper",58,39);
        internal static readonly Brush Velvet=Texture("RoyalVelvet",104,7);
        internal static readonly Brush Count=Freeze(new ImageBrush(SkinArt("RoyalCount")));
        internal static readonly Pen Rule=Freeze(new Pen(ColorOf("#AC8658"),.75));
        private static readonly BitmapSource top=SkinArt("RoyalHeader"),foot=SkinArt("RoyalBase");
        private static readonly BitmapSource dock=SkinArt("RoyalDock");
        private static BitmapSource Slice(BitmapSource image,int x,int y,int w,int h)=>
            Freeze(new CroppedBitmap(image,new Int32Rect(x,y,w,h)));
        private static readonly BitmapSource left=Slice(SkinArt("RoyalRails"),0,0,30,171),
            right=Slice(SkinArt("RoyalRails"),30,0,30,171),
            point=Slice(dock,0,0,171,82),shaft=Slice(dock,0,82,171,242),tip=Slice(dock,0,324,171,86);
        // Let the scroll cover the centre before the shield disappears.
        // The halo follows the same shoulders on the way back.
        internal static double Unfold(double width)=>RevealMotion.Smooth(84,161,width);
        internal static void Draw(DrawingContext dc,Rect rect)
        {
            double x=rect.Left,y=rect.Top,w=rect.Width,h=rect.Height;
            if(w<=0||h<=0)return;
            double scroll=Unfold(w);
            double shield=1-RevealMotion.Smooth(123,179,w);
            if(shield>0)
            {
                if(shield<1)dc.PushOpacity(shield);
                double a=Math.Min(w*.43,h*.22),b=Math.Min(w*.4,h*.17);
                dc.DrawImage(shaft,new Rect(x,y+a-.5,w,h-a-b+1));
                dc.DrawImage(point,new Rect(x,y,w,a));
                dc.DrawImage(tip,new Rect(x,rect.Bottom-b,w,b));
                if(shield<1)dc.Pop();
            }
            if(scroll<=0)return;
            if(scroll<1)dc.PushOpacity(scroll);
            // Preserve both chased gold caps as rows expand. Only the
            // straight rails stretch, while the vellum repeats at fixed scale.
            double head=Math.Min(Views.HeaderHeight+17,Math.Min(h*.65,w*.38)),baseHeight=Math.Min(39,h*.27);
            double rail=Math.Min(10,w*.08),middle=h-head-baseHeight+2;
            // Back the feathered paper edges of both caps, including the
            // portion inside the artwork. The gold shoulders stay transparent.
            double topOverlap=head*.12,bottomOverlap=baseHeight*.2;
            dc.DrawRectangle(Paper,null,new Rect(x+rail*.7,y+head-1-topOverlap,
                w-rail*1.4,middle+topOverlap+bottomOverlap));
            dc.DrawImage(left,new Rect(x,y+head-1,rail,middle));
            dc.DrawImage(right,new Rect(rect.Right-rail,y+head-1,rail,middle));
            dc.DrawImage(top,new Rect(x,y,w,head));
            dc.DrawImage(foot,new Rect(x,rect.Bottom-baseHeight,w,baseHeight));
            if(scroll<1)dc.Pop();
        }
    }
}
