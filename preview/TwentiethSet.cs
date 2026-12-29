// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // Draw the actual skin only through the moving cells. There is no
    // independent handle, expanding background rectangle or particle layer.
    private static void DrawPixelAssembly(DrawingContext d,Pose s,int skin,double cx,double cy,
        bool left,int hover,double time)
    {
        var p=Palette.All[skin];
        var rect=Bounds(s,cx,cy,left);
        double w=rect.Width,h=rect.Height,t=s.Travel;
        var f=new Glide(s.Mode,t,w,h,left,p.Radius,s.FullHeight);
        var tiles=new AssemblyTiles(f,skin);
        var (mask,colour)=tiles.Form();
        double solid=1-Smooth(.006,.12,t)+Smooth(.854,.986,t);
        d.At(rect.X,rect.Y);
        if(solid>0)
        {
            d.Alpha(solid);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        }
        double margin=Smooth(.06,.21,t)*(1-Smooth(.728,.875,t));
        double extraX=Math.Min(300-w,margin*78),extraY=Math.Min((s.FullHeight-h)*.5,margin*102);
        d.Clip(left?0:-extraX,-extraY,w+extraX,h+2*extraY,f.Radius);
        d.PushClip(mask);
        double ax=left?0:w-300,ay=(h-s.FullHeight)*.5;
        if(skin is 1 or 4)
        {
            d.At(ax,ay);Surface(d,skin,300,s.FullHeight,time);d.Pop();
        }
        else
        {
            d.Box(ax,ay,300,s.FullHeight,0,skin==2?"#11221F":"#F9F3EA");
            Surface(d,skin,w,h,time,Smooth(.59,.858,t));
        }
        if(colour!=null)d.DrawDrawing(colour);
        if(t>.48)
        {
            double z=f.Zoom;
            d.PushOpacityMask(tiles.Letters());
            d.At(0,h-f.NativeHeight*z);
            d.PushTransform(new ScaleTransform(z,z));
            DrawContent(d,skin,p,s,hover,time,left);
            d.Pop();d.Pop();
            double header=.73+.27*t;
            double start=tiles.Logo.X+12+3*t-45*header;
            d.At(start,tiles.Logo.Y-29*header);
            d.PushTransform(new ScaleTransform(header,header));
            Heading(d,skin,(w-start)/header,hover,Smooth(.621,.824,t),Smooth(.585,.847,t));
            d.Pop();d.Pop();d.Pop();
        }
        if(solid>0)
        {
            d.Alpha(solid);Border(d,skin,w,h,f.Radius);d.Pop();
        }
        d.Pop();d.Pop();

        // Keep the three landmarks on their own moving pieces. Never swap
        // them for copies in the header or the two section titles.
        double size=24+6*t;
        Point logo=tiles.Logo,live=tiles.Live,done=tiles.Done;
        Mark(d,skin,logo.X-size*.5,logo.Y-size*.5,size);
        if(t<.24)
        {
            double mid=Blend(live.Y,done.Y,.49);
            d.Alpha(1-Smooth(0,.24,t));d.Line(live.X-11,mid,live.X+11,mid,p.Line);d.Pop();
        }
        double scale=Blend(1,.48+.52*f.Zoom,Smooth(.02,.481,t));
        d.PushTransform(new ScaleTransform(scale,scale,live.X,live.Y));
        GlideBadge(d,f,skin,p,live,false,s.Count.Value);d.Pop();
        d.PushTransform(new ScaleTransform(scale,scale,done.X,done.Y));
        GlideBadge(d,f,skin,p,done,true,1);d.Pop();
        d.Pop();
    }

    private static void AssemblyRow(DrawingContext d,int mode,int skin,Palette p,int id,int slot,
        bool hover,double time,double top,double visible,bool left)
    {
        if(visible<=.01)return;
        if(visible>=53.999)
        {
            d.At(0,94+top);Row(d,skin,p,id,slot,hover,time,0);d.Pop();return;
        }
        double edge=94+Math.Max(0,top);
        d.Clip(10,edge,280,visible);
        d.At(10,edge+(visible-54)*.5);
        var tiles=new AssemblyGrid(mode,280,54,visible/54,left,true);
        d.Alpha(.61*Smooth(0,13,visible)*(1-Smooth(27,52,visible)));
        tiles.Paint(d);d.Pop();
        d.At(-10,0);
        d.Alpha(Smooth(14,53,visible));
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();d.Pop();d.Pop();
    }

    private readonly partial struct AssemblyGrid
    {
        private readonly int mode,nx,ny;
        private readonly double w,h,dx,dy,t,unit;
        private readonly bool left,line;
        private double Hand=>left?1:-1;

        public AssemblyGrid(int mode,double width,double height,double progress,bool left,bool line,double nativeHeight=0)
        {
            this.mode=mode;w=width;h=height;t=progress;this.left=left;this.line=line;
            nx=mode switch
            {
                Catalog.PixelWave=>line?35:20,
                Catalog.PixelRain=>line?28:16,
                Catalog.PixelFlip=>line?20:10,
                _=>line?32:18
            };
            // Keep cell identities stable as the dock unfolds, even at 42 × 84.
            dx=w/nx;ny=Math.Max(1,(int)Math.Round(nativeHeight>0?nativeHeight*nx/300:h/dx));dy=h/ny;
            unit=Math.Min(dx,dy);
        }

        // Screen position, phase and colour all use the same dock-relative
        // index. Reversing or pausing a gesture needs no second particle clock.
        private static int Seed(int col,int row)
        {
            long z=col*147+row*691+col*row*17+111;
            return (int)((z*z*13+z*71)%997);
        }

        private static void Rectangle(StreamGeometryContext path,double x,double y,double width,double height)
        {
            path.BeginFigure(new(x,y),true,true);
            path.LineTo(new(x+width,y),false,false);
            path.LineTo(new(x+width,y+height),false,false);
            path.LineTo(new(x,y+height),false,false);
        }

        private void Join(StreamGeometryContext path,double x,double y,double amount)
        {
            if(amount<=0)return;
            double width=(dx+.64)*amount,height=(dy+.64)*amount;
            Rectangle(path,x-width*.5,y-height*.5,width,height);
        }

        public Geometry Paint(DrawingContext d)
        {
            if(t>=.985)return new RectangleGeometry(new(-.5,-.5,w+1,h+1));
            var result=new StreamGeometry{FillRule=FillRule.Nonzero};
            using(var path=result.Open())
            {
                for(int j=0;j<ny;j++)
                {
                    double y=(j+.5)*dy;
                    int first=-1;
                    for(int i=0;i<nx;i++)
                    {
                        int seed=Seed(i,j);
                        double x=(left?i+.5:nx-i-.5)*dx;
                        double u=(i+.5)/nx,v=(j+.5)/ny;
                        bool set=mode switch
                        {
                            Catalog.PixelWave=>Wave(d,path,x,y,u,v,seed),
                            Catalog.PixelRain=>Rain(d,path,x,y,u,v,i,seed),
                            Catalog.PixelFlip=>Flip(d,path,x,y,u,v,i,j,seed),
                            _=>Swirl(d,path,x,y,u,v,seed)
                        };
                        if(set&&first<0)first=i;
                        if(first<0||set&&i<nx-1)continue;
                        int end=set?i+1:i;
                        Rectangle(path,(left?first:nx-end)*dx-.32,j*dy-.32,(end-first)*dx+.64,dy+.64);
                        first=-1;
                    }
                }
            }
            result.Freeze();
            return result;
        }

    }
}
