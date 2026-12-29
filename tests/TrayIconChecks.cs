// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using ALsTaskPulse;

internal static partial class Program
{
    private static void TrayIconChecks()
    {
        // Round-trip the HICON supplied to NotifyIcon, not the source bitmap.
        static Bitmap Frame(int count,bool failed,int size)
        {
            using var icon=TrayIcon.Draw(count,failed,size);
            return icon.ToBitmap();
        }
        static string Mask(Bitmap image)
        {
            char[] result=new char[image.Width*image.Height];
            for(int y=0;y<image.Height;y++)
            for(int x=0;x<image.Width;x++)
            {
                var p=image.GetPixel(x,y);
                result[y*image.Width+x]=p.A>=200&&p.R>158&&p.G>158&&p.B>158?'#':'.';
            }
            return new string(result);
        }
        Check(TrayIcon.PixelSize()>0,"tray monitor returns a positive physical size");
        foreach(int size in new[]{16,20,24,28,32,40,48,64})
        {
            using var idle=Frame(0,false,size);
            using var two=Frame(2,false,size);
            using var error=Frame(2,true,size);
            using var more=Frame(100,false,size);
            using var max=Frame(int.MaxValue,false,size);
            Check(two.Size==new Size(size,size)&&two.GetPixel(0,0).A<64&&two.GetPixel(size/2,size/2).A>245,
                $"tray {size}px respects scale and has a transparent rounded corner");
            var normal=two.GetPixel(size/2,1);
            var warning=error.GetPixel(size/2,1);
            Check(normal.B>normal.R+100&&warning.R>warning.B+100&&Mask(idle)!=Mask(two),
                $"tray {size}px separate pulse, unread and failed states");
            var mask=Mask(two);
            int height=mask.LastIndexOf('#')/size-mask.IndexOf('#')/size+1;
            Check(height>=size*.56&&height<=size*.72,$"tray {size}px centered 2 is readable ({height}px tall)");
            Check(Mask(more)==Mask(max),$"tray {size}px overflow remains 99+");
            var shapes=new HashSet<string>{Mask(idle)};
            var counts=size==16?Enumerable.Range(1,100):new[]{1,2,8,9,10,11,12,23,55,88,99,100};
            foreach(int n in counts)
            {
                using var icon=Frame(n,false,size);
                var pixels=Mask(icon);
                if(!shapes.Add(pixels))throw new Exception($"Tray number {n} indistinct at {size}px");
                var strokes=Enumerable.Range(0,pixels.Length).Where(i=>pixels[i]=='#').ToArray();
                int left=strokes.Min(i=>i%size),right=strokes.Max(i=>i%size);
                int top=strokes.First()/size,bottom=strokes.Last()/size;
                if(left==0||right==size-1||top==0||bottom==size-1||
                   Math.Abs(left+right+1-size)>size*.2||Math.Abs(top+bottom+1-size)>2)
                    throw new Exception($"Tray number {n} clipped or off center at {size}px ({left},{top})-({right},{bottom})");
            }
            Check(shapes.Count==counts.Count()+1,$"tray {size}px distinct glyphs, clear margins and centered ink");
        }
    }
}
