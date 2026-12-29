// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static ALsTaskPulse.Motion;
using Simd=System.Numerics.Vector;
using Bytes=System.Numerics.Vector<byte>;
using Words=System.Numerics.Vector<ushort>;

namespace ALsTaskPulse;

// A 120 fps timeline on a 100 Hz display alternates four single steps
// and one double step. Smooth only the plume's velocity, leaving the
// notification, row and window clocks alone. Never replay a long stall.
internal struct PlumeClock
{
    internal double Seconds {get;private set;}
    private double step;
    internal void Advance(double elapsed,int fps)
    {
        if(fps<48)
        {
            Seconds+=elapsed;
            step=0;
            return;
        }
        double next=Math.Min(elapsed,1d/30);
        if(step==0)step=next;
        else step+=.12*(next-step);
        Seconds+=step;
    }
}

internal sealed partial class Skin
{
    // Rasterizing the moving Beziers at badge size independently each
    // frame makes their 1px outline crawl. Resolve coverage at a fixed
    // larger scale once, then interpolate premultiplied color and alpha.
    private const int FeatherWidth=80,FeatherHeight=88,Poses=112;
    private static readonly Rect FeatherBounds=new(0,0,2*FeatherWidth,2*FeatherHeight);
    private static readonly Lazy<byte[][]> Plumage=new(BuildPlumage);
    [ThreadStatic] private static byte[]? blended;

    private static byte[][] BuildPlumage()
    {
        const int columns=14;
        using var stream=Application.GetResourceStream(new Uri(
            "pack://application:,,,/ALsTaskPulse;component/Assets/Skins/KnightPlume.png")).Stream;
        var source=new PngBitmapDecoder(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad).Frames[0];
        var sheet=new FormatConvertedBitmap(source,PixelFormats.Pbgra32,null,0);
        var frames=new byte[Poses][];
        for(int i=0;i<Poses;i++)
        {
            frames[i]=new byte[FeatherWidth*FeatherHeight*4];
            sheet.CopyPixels(new Int32Rect(i%columns*FeatherWidth,i/columns*FeatherHeight,FeatherWidth,FeatherHeight),
                frames[i],4*FeatherWidth,0);
        }
        return frames;
    }

    private static byte[] BlendFeather(double phase)
    {
        var poses=Plumage.Value;
        // Slightly vary the breeze across three complete waves.
        double wind=Cycle(3*phase+.052*Math.Sin(Math.Tau*phase)-.014*Math.Sin(2*Math.Tau*phase));
        double position=wind*Poses;
        int index=(int)position;
        var a=poses[index%Poses];var b=poses[(index+1)%Poses];
        var pixels=blended??=new byte[a.Length];
        int mix=(int)Math.Round((position-index)*256);
        var right=new Words((ushort)mix);var left=new Words((ushort)(256-mix));
        var rounding=new Words(128);
        for(int i=0;i<a.Length;i+=Bytes.Count)
        {
            Simd.Widen(new Bytes(a,i),out var al,out var ah);
            Simd.Widen(new Bytes(b,i),out var bl,out var bh);
            Simd.Narrow((al*left+bl*right+rounding)>>8,(ah*left+bh*right+rounding)>>8).CopyTo(pixels,i);
        }
        return pixels;
    }

    // Static captures must keep their own pixels. The live mark uses
    // one retained surface, updated without redrawing the helmet.
    private static BitmapSource FeatherFrame(double phase)=>Freeze(BitmapSource.Create(
        FeatherWidth,FeatherHeight,96,96,PixelFormats.Pbgra32,null,BlendFeather(phase),FeatherWidth*4));

    internal sealed class LivePlume
    {
        private readonly WriteableBitmap pixels=new(FeatherWidth,FeatherHeight,96,96,PixelFormats.Pbgra32,null);
        internal void Update(double seconds)=>pixels.WritePixels(new(0,0,FeatherWidth,FeatherHeight),
            BlendFeather(Cycle(seconds/EmblemPeriod)),FeatherWidth*4,0);
        internal bool TryUpdate(double seconds)
        {
            // If WPF still owns the back buffer, don't stall input or a
            // notification while it renders. The next tick uses the latest pose.
            if(!pixels.TryLock(new Duration(TimeSpan.Zero)))return false;
            try
            {
                var bytes=BlendFeather(Cycle(seconds/EmblemPeriod));
                System.Runtime.InteropServices.Marshal.Copy(bytes,0,pixels.BackBuffer,bytes.Length);
                pixels.AddDirtyRect(new(0,0,FeatherWidth,FeatherHeight));
                return true;
            }
            finally{pixels.Unlock();}
        }
        internal void Draw(Skin skin,DrawingContext dc,Size size)
        {
            var steel=skin.sprites[0]??=SkinArt(nameof(SkinKind.Knight),0);
            dc.PushTransform(skin.LogoTransform(size,true,224));
            Emblem.Knight(dc,steel,pixels);
            dc.Pop();
        }
    }
}
