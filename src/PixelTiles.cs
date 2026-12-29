// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.RevealMotion;

namespace ALsTaskPulse;

// The dock and the row clip share one deterministic grid. In particular, a
// reversal at the same position must light exactly the same cells.
internal static class PixelTiles
{
    private static readonly Brush Cyan=Skin.ColorOf("#53B7EB"),Violet=Skin.ColorOf("#8B8AFA"),Sky=Skin.ColorOf("#90BCFE");
    internal static Geometry Build(double width,double height,double pitch,double t,bool left,
        DrawingContext? dc=null,Skin? skin=null)
    {
        int nx=(int)Math.Ceiling(width/pitch),ny=(int)Math.Ceiling(height/pitch);
        double dx=width/nx,dy=height/ny;
        var tiles=new StreamGeometry{FillRule=FillRule.Nonzero};
        using(var path=tiles.Open())
        {
            void Box(double x,double y,double w,double h)
            {
                path.BeginFigure(new(x,y),true,true);
                path.LineTo(new(x+w,y),false,false);
                path.LineTo(new(x+w,y+h),false,false);
                path.LineTo(new(x,y+h),false,false);
            }
            for(int j=0;j<ny;j++)
            {
                double vertical=Math.Abs((j+.5)/ny-.5)*2;
                double y=dy*(j+.5);
                int run=-1;
                for(int i=0;i<nx;i++)
                {
                    int seed=(i*37+j*91+i*j*19+i*i*7+j*j*11)%103;
                    double threshold=.08+.455*i/Math.Max(1,nx-1)+.137*vertical+.219*seed/102;
                    double a=Smooth(threshold-.135,threshold+.072,t);
                    // Coalesce neighbouring solid cells to keep long lists cheap.
                    if(a>=1&&run<0)run=i;
                    if(run>=0&&(a<1||i==nx-1))
                    {
                        int end=a>=1?i+1:i;
                        Box((left?run:nx-end)*dx-.45,y-dy/2-.45,(end-run)*dx+.9,dy+.9);
                        run=-1;
                    }
                    if(a<=.001||a>=1)continue;
                    double x=dx*((left?i:nx-i-1)+.5);
                    if(dc!=null&&skin!=null)
                    {
                        bool cloud=skin.Kind==SkinKind.Cloud;
                        Brush shade=(seed%5) switch
                        {
                            0=>skin.Blue,1=>cloud?Cyan:skin.Green,
                            2=>cloud?Violet:skin.Sub,_=>cloud?Sky:skin.Tint
                        };
                        double size=.86*Math.Min(dx,dy)*Math.Sqrt(a),r=Math.Min(3,size*.24);
                        dc.PushOpacity(.82*Smooth(.015,.38,a));
                        dc.DrawRoundedRectangle(shade,null,new Rect(x-size*.5,y-size*.5,size,size),r,r);
                        dc.Pop();
                    }
                    double q=Smooth(.23,1,a);
                    if(q<=.001)continue;
                    double w=(dx+.9)*q,h=(dy+.9)*q;
                    Box(x-w/2,y-h/2,w,h);
                }
            }
        }
        tiles.Freeze();
        return tiles;
    }
}
