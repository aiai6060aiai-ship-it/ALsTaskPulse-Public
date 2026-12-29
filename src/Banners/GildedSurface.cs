// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    // Keep the two decorated ends at their original height, regardless of
    // the number of rows. No text, numbers or sample data in the frames.
    private sealed class VellumFrame(BannerArt.Theme theme)
    {
        private readonly BitmapSource badge=theme.Image("Badge");
        private BitmapSource? crown,middle,foot;
        public void Paint(DrawingContext dc,Rect r,double progress)
        {
            double open=RevealMotion.Smooth(.04,.38,progress);
            if(open<1)dc.DrawImage(badge,r);
            if(open<=0)return;
            if(crown==null)
            {
                var source=theme.Image("Panel");
                BitmapSource Slice(int y,int h)=>Freeze(new CroppedBitmap(source,new Int32Rect(7,y*2,610,h*2)));
                crown=Slice(0,85);
                middle=Slice(85,293);
                foot=Slice(378,46);
            }
            if(open<1)dc.PushOpacity(open);
            double h=Math.Min(1,r.Height/146),top=81*h,bottom=46*h;
            dc.DrawImage(crown,new Rect(r.Left,r.Top,r.Width,top));
            dc.DrawImage(middle,new Rect(r.Left,r.Top+top-.35,r.Width,r.Height-top-bottom+.7));
            dc.DrawImage(foot,new Rect(r.Left,r.Bottom-bottom,r.Width,bottom));
            if(open<1)dc.Pop();
        }
    }
    internal static readonly FontFamily VellumNumbers=new("Cambria, Georgia");
    private VellumFrame? vellum;
    private void DrawGildedShell(DrawingContext dc,Rect rect,double progress)=>
        (vellum??=new VellumFrame(banner!)).Paint(dc,rect,progress);
    private void GildedCount(Border box,TextBlock digit)
    {
        box.Background=Freeze(new ImageBrush(banner!.Image("Count")){Stretch=Stretch.Fill});
        box.Height=25;box.MinWidth=24;box.CornerRadius=new CornerRadius(0);
        box.Padding=new Thickness(5,0,5,1);
        digit.FontFamily=VellumNumbers;digit.FontSize=14;
    }
    private static readonly Pen VellumEdge=Stroke(ColorOf("#815327"),2.5),GoldRule=Stroke(ColorOf("#EDC975"),1.45);
    private void DrawGildedRule(DrawingContext d,double width,double y)
    {
        d.DrawLine(VellumEdge,new(49,y),new(width+5,y));
        d.DrawLine(GoldRule,new(49,y-.26),new(width+5,y-.26));
        var motif=banner!.Image("Flourish");
        d.DrawImage(motif,new Rect((width+49-52)*.5,y-12.5,52,25));
        d.DrawImage(motif,new Rect(5,y-9,39,19));
    }
}
