// SPDX-License-Identifier: MPL-2.0
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;

namespace ALsTaskPulse;

internal static class TrayIcon
{
    // The shell displays a small icon on the taskbar's monitor, which can
    // have a different scale from the monitor hosting the floating panel.
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]private static extern nint FindWindow(string name,string? title);
    [DllImport("user32.dll")]private static extern uint GetDpiForWindow(nint hwnd);
    [DllImport("user32.dll")]private static extern uint GetDpiForSystem();
    [DllImport("user32.dll")]private static extern int GetSystemMetricsForDpi(int metric,uint dpi);
    [DllImport("user32.dll")]private static extern bool DestroyIcon(nint handle);
    internal static int PixelSize()
    {
        const int SM_CXSMICON=49;
        var dpi=GetDpiForWindow(FindWindow("Shell_TrayWnd",null));
        int pixels=GetSystemMetricsForDpi(SM_CXSMICON,dpi==0?GetDpiForSystem():dpi);
        return pixels>0?pixels:16;
    }

    public static Icon Draw(int count,bool failed,int size)
    {
        using var image=Render(count,failed,size);
        var native=image.GetHicon();
        try{using var tmp=Icon.FromHandle(native);return (Icon)tmp.Clone();}finally{DestroyIcon(native);}
    }

    private static Bitmap Render(int count,bool failed,int size)
    {
        const int samples=6;
        using var source=new Bitmap(size*samples,size*samples);
        using(var g=Graphics.FromImage(source))
        {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.ScaleTransform(samples,samples);
            var box=new RectangleF(0,0,size,size);
            var (top,bottom)=count<=0 ? (Color.FromArgb(120,84,244),Color.FromArgb(4,156,206))
                : failed ? (Color.FromArgb(243,56,89),Color.FromArgb(176,12,57))
                : (Color.FromArgb(57,120,252),Color.FromArgb(38,54,216));
            using var fill=new LinearGradientBrush(box,top,bottom,65f);
            using var path=new GraphicsPath();
            float d=size*.61f;
            path.AddArc(0,0,d,d,180,90);
            path.AddArc(size-d,0,d,d,270,90);
            path.AddArc(size-d,size-d,d,d,0,90);
            path.AddArc(0,size-d,d,d,90,90);
            path.CloseFigure();
            g.FillPath(fill,path);
            if(count<=0)
            {
                float k=size/16f;
                using var pen=new Pen(Color.White,1.6f*k){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round};
                g.DrawLines(pen,new PointF[]{new(2*k,8.5f*k),new(5*k,8.5f*k),new(6.5f*k,3.6f*k),
                    new(9.1f*k,12.3f*k),new(10.9f*k,7.5f*k),new(14*k,7.5f*k)});
            }
            else Number(g,size,count);
        }
        var image=new Bitmap(size,size);
        using var output=Graphics.FromImage(image);
        output.CompositingMode=CompositingMode.SourceCopy;
        output.InterpolationMode=InterpolationMode.HighQualityBicubic;
        output.PixelOffsetMode=PixelOffsetMode.Half;
        output.DrawImage(source,new Rectangle(0,0,size,size));
        return image;
    }

    // Align the visible strokes, not the font's line box or its side bearings.
    private static void Number(Graphics g,int size,int count)
    {
        string label=Math.Min(99,count).ToString(CultureInfo.InvariantCulture);
        using var face=new FontFamily("Segoe UI");
        using var format=StringFormat.GenericTypographic;
        using var glyph=new GraphicsPath();
        glyph.AddString(label,face,(int)FontStyle.Bold,100,PointF.Empty,format);
        var bounds=glyph.GetBounds();
        float h=MathF.Round(size*(count<10 ? .63f : .50f));
        float w=Math.Min(h*bounds.Width/bounds.Height,size*(count>99 ? .59f : .75f));
        float x=count>99?size/16f:(size-w)/2, y=(size-h)/2;
        // Center the upright stem of a lone 1 rather than its flag.
        if(count==1)x-=size*.046f;
        float sx=w/bounds.Width,sy=h/bounds.Height;
        using var matrix=new Matrix(sx,0,0,sy,x-bounds.Left*sx,y-bounds.Top*sy);
        glyph.Transform(matrix);
        g.FillPath(Brushes.White,glyph);
        // The font's small '+' blurs to a dot at 96 dpi. Snap its two
        // strokes to physical pixels and keep a gap after the second 9.
        if(count>99)
        {
            float pen=Math.Max(1,MathF.Round(size/16f));
            float arm=MathF.Round(size*.19f-pen)/2;
            float left=MathF.Round(size*.80f-pen/2);
            float top=MathF.Floor((size-pen)/2);
            g.FillRectangle(Brushes.White,left-arm,top,pen+arm*2,pen);
            g.FillRectangle(Brushes.White,left,top-arm,pen,pen+arm*2);
        }
    }
}
