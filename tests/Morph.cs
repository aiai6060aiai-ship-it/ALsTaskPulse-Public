// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

internal static partial class Program
{
    private static void SpringChecks()
    {
        var s=new DockSpring();
        const MotionPreset mode=MotionPreset.Ripple;
        s.Aim(true,true);s.Advance(.052,mode);
        double p=s.Position,v=s.Velocity;
        s.Aim(false,true);
        Check(s.Position==p&&s.Velocity==v&&v>0&&p is >0 and <1,"reversal retains both position and outward velocity");
        s.Advance(.005,mode);
        Check(s.Position>p&&s.Velocity<v,"spring brakes before reversing direction");
        s.Advance(.055,mode);p=s.Position;v=s.Velocity;
        s.Aim(true,true);
        Check(v<0&&s.Position==p&&s.Velocity==v,"reverse again while shrinking with no reset");
        s.Aim(false,false);Check(!s.Moving&&s.Position==0&&s.Velocity==0,"reduced motion snaps to endpoint");
        var slow=new DockSpring();var fast=new DockSpring();
        slow.Aim(true,true);fast.Aim(true,true);
        for(int i=0;i<6;i++)slow.Advance(1/60d,mode);
        for(int i=0;i<24;i++)fast.Advance(1/240d,mode);
        Check(Math.Abs(slow.Position-fast.Position)<1e-10&&Math.Abs(slow.Velocity-fast.Velocity)<1e-10,"frame-rate independent displacement and velocity");
        foreach(bool left in new[]{false,true})
        {
            var a=new Rect(left?1:357,445,42,60);
            var b=new Rect(left?10:90,0,300,950);
            var reveal=new RevealMotion();
            foreach(bool open in new[]{true,false})
            {
                reveal.Aim(open,true,mode);
                List<Rect> frames=[];
                for(int i=0;i<240;i++)
                {
                    reveal.Advance(1/240d);
                    frames.Add(DockSurface.Contour(a,b,left,reveal.Progress,reveal.Vertical,mode,0));
                }
                var side=left?"left":"right";
                Check(frames.All(r=>r.Left>=1-.001&&r.Right<=399.001&&r.Height<960&&r.Width>=37&&r.Width<=311)
                    &&!reveal.Moving&&frames[^1]==(open?b:a),$"{side} anchor and finite envelope at both endpoints");
                Check(open?frames.Max(r=>r.Width)>306:frames.Min(r=>r.Width)<39,$"{side} visible {(open?"overshoot":"compression")} and return");
            }
        }
    }
    private static void Morph(bool preview)
    {
        SpringChecks();
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model();t.Options.Pinned=false;t.Options.Left=false;t.Options.Position=.38;
        if(!preview)t.Options.Position=AwayFromPointer(t.Options);
        var chats=StudioTasks();
        t.Apply(Snap([chats[0],chats[1],chats[3]]));
        t.Options.Animation=MotionPreset.Ripple;
        using var overlay=new Overlay(t,Skin.From(t.Options));
        overlay.Refresh();
        var win=app.Windows.OfType<Flyout>().Single();
        var dock=Nodes<DockSurface>(win).Single();
        var pulse=dock.Logo;
        var handle=new WindowInteropHelper(win).Handle;
        void Pump(int ms)
        {
            var frame=new DispatcherFrame();
            var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromMilliseconds(ms)};
            timer.Tick+=(_,_)=>{timer.Stop();frame.Continue=false;};timer.Start();Dispatcher.PushFrame(frame);
        }
        Pump(300);
        var screen=Desktop.ScreenFor(t.Options);var scale=Desktop.Scale(screen);
        var edge=screen.WorkingArea.Right;
        var anchor=screen.WorkingArea.Top+t.Options.Position*screen.WorkingArea.Height;
        const int width=360,height=368;
        BitmapSource Capture()=>CaptureWindow(win,scale,edge,anchor,width,height);
        var frames=new List<(BitmapSource image,double ms)>();
        var stills=new List<BitmapSource>();
        if(preview){var first=Capture();frames.Add((first,700));stills.Add(first);}
        foreach(bool opening in new[]{true,false})
        {
            var direction=opening?"opening":"closing";
            var loop=new DispatcherFrame();
            var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromSeconds(3)};
            timer.Tick+=(_,_)=>loop.Continue=false;
            List<double> widths=[];
            bool continuous=true,settled=false;
            var clock=Stopwatch.StartNew();
            double last=0;
            int marker=0;
            double[] points=opening?[.2,.48,.73,.94,1.02]:[.85,.59,.31,.11,-.02];
            void Frame(object? sender,EventArgs args)
            {
                if(overlay.PanelMode!=(opening?"drawer":"handle"))return;
                var ms=clock.Elapsed.TotalMilliseconds;
                var host=(Grid)win.Content;
                continuous&=new WindowInteropHelper(win).Handle==handle&&win.IsVisible&&host.Opacity==1&&
                    app.Windows.OfType<Flyout>().Count(w=>w.IsVisible)==1&&dock.Logo==pulse&&pulse.Opacity==1;
                widths.Add(dock.Outline.Width);
                if(preview)
                {
                    var shot=Capture();
                    if(last>0)frames[^1]=(frames[^1].image,ms-last);
                    frames.Add((shot,opening?1050:550));last=ms;
                    if(marker<points.Length&&(opening?dock.Progress>=points[marker]:dock.Progress<=points[marker]))
                    {
                        stills.Add(shot);marker++;
                    }
                }
                if(!dock.Moving){settled=true;loop.Continue=false;}
            }
            CompositionTarget.Rendering+=Frame;timer.Start();
            try
            {
                if(opening)
                {
                    var bar=Nodes<Border>(win).Single(b=>b.ToolTip is string tip&&tip.Contains("悬停展开"));
                    bar.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice,Environment.TickCount){RoutedEvent=UIElement.MouseEnterEvent});
                }
                else overlay.Poll(Clock.Now+3000);
                Dispatcher.PushFrame(loop);
            }
            finally{timer.Stop();CompositionTarget.Rendering-=Frame;}
            Check(continuous&&settled&&widths.Count>0,$"{direction}: one HWND, same opaque logo, no shell fade");
            if(Motion.Enabled)
            {
                Console.WriteLine($"{direction}: {widths.Count} frames / width {widths.Min():F1}..{widths.Max():F1} DIP");
                Check(widths.Any(w=>w is >50 and <290)&&(opening?widths.Max()>301:widths.Min()<BadgeWidth(dock)-1),$"{direction}: intermediate sizes and real spring rebound");
            }
            var point=dock.TranslatePoint(new Point(dock.Outline.Left+20,dock.Outline.Top+20),win);
            Check(win.InputHitTest(point)!=null&&dock.Outline.Width==(opening?300:BadgeWidth(dock)),$"{direction}: target outline and input area available");
            if(preview)stills.Add(Capture());
        }
        if(preview)
        {
            SaveAnimation(frames);
            var strip=Skin.Stack();
            for(int i=0;i<stills.Count;i+=4)
                strip.Children.Add(Skin.Line(stills.Skip(i).Take(4).Select(b=>(UIElement)new Image{Source=b,Width=225,Height=230}).ToArray()));
            SaveImage(strip,"morph-strip.png");
        }
        // Park the dock on the other side, then reverse during the initial stretch.
        t.Options.Left=true;overlay.Refresh(true);overlay.Reveal();Pump(50);
        overlay.Poll(Clock.Now+2000);Pump(46);
        void WaitForDock()
        {
            Pump(30);
            for(int i=0;i<80&&dock.Moving;i++)Pump(18);
            if(dock.Moving)throw new TimeoutException("Dock did not settle");
        }
        overlay.Reveal();WaitForDock();
        Check(overlay.PanelMode=="drawer"&&dock.Progress==1&&!dock.Moving&&dock.Outline.Width==300,"left edge quick reversal finishes open");
        var row=Nodes<Button>(win).First(b=>b.Tag is string);
        var pt=row.TranslatePoint(new Point(18,20),win);
        Check(row.IsVisible&&row.IsMouseCaptureWithin==false&&row.IsAncestorOf((DependencyObject)win.InputHitTest(pt)),"task contents remain hittable through final clip");
        t.Apply(Snap([chats[3]]));overlay.Poll(Clock.Now+5000);WaitForDock();
        Console.WriteLine($"Unread after collapse: {overlay.PanelMode}, mouse over {win.IsMouseOver}, moving {dock.Moving}, height {dock.Outline.Height}, mark {pulse.Opacity}");
        Check(overlay.PanelMode=="handle"&&dock.Outline.Height==40&&pulse.Opacity==0,"compact unread badge after running tasks end");
        overlay.Reveal();WaitForDock();
        Check(dock.Progress==1&&pulse.Opacity==1&&Nodes<Button>(win).Any(b=>b.Tag is Notice),"unread count alone opens to the shared header");
        overlay.Poll(Clock.Now+9000);Pump(55);
        t.Apply(Snap([]));overlay.Refresh();Pump(300);
        Check(!win.IsVisible&&!dock.Moving,"last task vanishes mid-spring without reviving the dock");
        Console.WriteLine($"Total {passed}");
    }

    private static BitmapSource CaptureWindow(Window win,double scale,int edge,double anchor,int width,int height)
    {
        var source=new RenderTargetBitmap((int)Math.Ceiling(win.ActualWidth),(int)Math.Ceiling(win.ActualHeight),96,96,PixelFormats.Pbgra32);
        source.Render(win);
        var origin=win.PointToScreen(new Point());
        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen())
        {
            dc.DrawRectangle(Skin.ColorOf("#D6E6F7"),null,new Rect(0,0,width,height));
            dc.DrawImage(source,new Rect(Math.Round(width+(origin.X-edge)/scale),Math.Round(height*.5+(origin.Y-anchor)/scale),source.Width,source.Height));
        }
        var target=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        target.Render(visual);target.Freeze();return target;
    }

    // Opaque Pbgra32 captures. Use one palette for the whole animation so
    // stationary areas don't shimmer as WIC picks new colours each frame.
    private static BitmapSource IndexedFrame(BitmapSource image,BitmapPalette palette,Dictionary<int,byte> lookup)
    {
        int w=image.PixelWidth,h=image.PixelHeight;
        int[] pixels=new int[w*h];
        image.CopyPixels(pixels,w*4,0);
        byte[] indices=new byte[pixels.Length];
        for(int i=0;i<pixels.Length;i++)
        {
            int value=pixels[i];
            if(!lookup.TryGetValue(value,out byte best))
            {
                int r=(value>>16)&255,g=(value>>8)&255,b=value&255;
                int distance=int.MaxValue;
                for(int k=0;k<palette.Colors.Count;k++)
                {
                    var c=palette.Colors[k];
                    int dr=r-c.R,dg=g-c.G,db=b-c.B;
                    int d=dr*dr+dg*dg+db*db;
                    if(d>=distance)continue;
                    best=(byte)k;distance=d;
                    if(d==0)break;
                }
                lookup.Add(value,best);
            }
            indices[i]=best;
        }
        return BitmapSource.Create(w,h,96,96,PixelFormats.Indexed8,palette,indices,w);
    }

    // WPF test captures, with the measured frame delays and holds at the endpoints.
    private static void SaveAnimation(List<(BitmapSource image,double ms)> frames,string name="dock.gif")
    {
        var encoder=new GifBitmapEncoder();
        var colors=new BitmapPalette(frames[frames.Count/2].image,238).Colors.ToList();
        colors.AddRange(new[]{"#D6E6F7","#FFFFFF","#161D35","#65718A","#394ADB","#037557","#ECF0FF","#DFF8EE",
            "#F3F5FA","#E6EAF3","#141932","#303889","#4655E6","#20C6E6","#7762FF","#A4C5FF","#73F1C0"}
            .Select(c=>Skin.ColorOf(c).Color));
        var palette=new BitmapPalette(colors.Distinct().ToList());
        var lookup=new Dictionary<int,byte>();
        List<int> delays=[];
        double total=0;int emitted=0;
        foreach(var (image,ms) in frames)
        {
            total+=ms;
            int target=2*(int)Math.Round(total/20);
            if(target<=emitted)continue;
            delays.Add(target-emitted);emitted=target;
            var indexed=IndexedFrame(image,palette,lookup);
            encoder.Frames.Add(BitmapFrame.Create(indexed));
        }
        using var buffer=new MemoryStream();
        encoder.Save(buffer);
        var gif=buffer.ToArray();
        int start=13+((gif[10]&128)==0?0:3*(2<<(gif[10]&7)));
        // WPF's encoder ignores per-frame delay metadata. Give each opaque
        // frame a graphics control block before its unmodified image data.
        using var file=File.Create(Path.Combine(Dir,name));
        file.Write(gif,0,start);
        file.Write([0x21,0xff,0x0b]);
        file.Write(Encoding.ASCII.GetBytes("NETSCAPE2.0"));
        file.Write([3,1,0,0,0]);
        int index=0;
        for(int i=start;i<gif.Length&&gif[i]!=0x3b;)
        {
            int block=i;
            if(gif[i]==0x21)
            {
                i+=2;
            }
            else if(gif[i]==0x2c)
            {
                int flags=gif[i+9];
                i+=11+((flags&128)==0?0:3*(2<<(flags&7)));
            }
            else throw new InvalidDataException("Unrecognized GIF block");
            while(gif[i]!=0)i+=1+gif[i];
            i++;
            if(gif[block]!=0x2c)continue;
            int delay=delays[index++];
            file.Write([0x21,0xf9,4,4,(byte)delay,(byte)(delay>>8),0,0]);
            file.Write(gif,block,i-block);
        }
        if(index!=delays.Count)throw new InvalidDataException("Incorrect preview frame count");
        file.WriteByte(0x3b);
    }
}
