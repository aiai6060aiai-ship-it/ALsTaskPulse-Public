// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    // These fixtures raise their own enter/leave sequence. Let real mouse
    // input pass through the test HWND so it cannot inject a second sequence.
    // Continuity and interaction checks keep native hit testing enabled.
    private static void IsolateSyntheticHover(Flyout win)
    {
        const int exStyle=-20,transparent=0x20;
        var handle=new System.Windows.Interop.WindowInteropHelper(win).Handle;
        Desktop.SetWindowLongW(handle,exStyle,Desktop.GetWindowLongW(handle,exStyle)|transparent);
    }

    private static void HoverMotionChecks()
    {
        const MotionPreset silk=MotionPreset.Silk;
        foreach(int hz in new[]{50,60,75,90,100,119})
        {
            var clock=new FrameClock();
            double tick=1d/hz;
            var normal=clock.SpreadDelay(tick,hz);
            var recovery=new[]{2,2,1,1,1,1,1,1}.Select(n=>clock.SpreadDelay(n*tick,hz)).ToArray();
            Check(normal==tick&&recovery.Max()<=1.25*tick+1e-9&&Math.Abs(recovery.Sum()-10*tick)<1e-9,
                $"{hz} Hz: two missed refreshes recovered in six frames without a double step");
            double slow=Enumerable.Range(0,100).Sum(_=>clock.SpreadDelay(2*tick,hz));
            clock.Start();
            Check(Math.Abs(200*tick-slow)<=2*tick+1e-9&&clock.SpreadDelay(tick,hz)==tick&&
                clock.SpreadDelay(.03,0)==.03,$"{hz} Hz: bounded lag, new animation starts clean and other clocks pass through");
        }
        foreach(int span in new[]{75,190,565,735,1120})
        foreach(bool open in new[]{true,false})
        {
            RevealMotion Start()
            {
                var m=new RevealMotion();
                m.Aim(!open,false,silk,span);
                m.Aim(open,true,silk,span);
                return m;
            }
            var direct=Start();direct.Advance(.1);
            double distance=open?direct.Progress:1-direct.Vertical;
            Check(distance is >.10 and <.32&&direct.Progress>direct.Vertical,
                $"{span}/{open}: controlled initial movement, width leads on reveal and trails on return ({distance:P1} at 100 ms)");
            foreach(int hz in new[]{60,120,240,300,360})
            {
                var m=Start();
                bool continuous=true;
                double peak=0;
                for(int i=1;i<=hz&&m.Moving;i++)
                {
                    double x=m.Progress,y=m.Vertical;
                    m.Advance(1d/hz);
                    if(i==hz/10)continuous&=Math.Abs(direct.Progress-m.Progress)<1e-9&&Math.Abs(direct.Vertical-m.Vertical)<1e-9;
                    double dx=(m.Progress-x)*(open?1:-1),dy=(m.Vertical-y)*(open?1:-1);
                    continuous&=dx>=-1e-9&&dy>=-1e-9&&m.Progress is >=0 and <=1&&m.Vertical is >=0 and <=1;
                    peak=Math.Max(peak,Math.Max(dx*250,dy*span)*hz);
                    // A refresh or title change has no effect on in-flight travel.
                    m.Aim(open,true,silk,span+54);
                }
                Check(continuous&&!m.Moving&&m.Progress==(open?1:0)&&m.Vertical==m.Progress&&peak<Math.Max(2200,3.6*span),
                    $"{span}/{open} at {hz} Hz: monotonic, bounded, matching travel ({peak:F1} DIP/s)");
            }
            foreach(double at in new[]{.001,.026,.109,.199,.272,.335,.402,.48})
            {
                var m=Start();m.Advance(at);
                bool ok=true;
                for(int k=0;k<5;k++)
                {
                    var state=(m.Progress,m.Vertical,m.Velocity);
                    m.Aim(!m.Open,true,silk,span);
                    ok&=state==(m.Progress,m.Vertical,m.Velocity);
                    for(int j=0;j<=k*3;j++)
                    {
                        m.Advance(1d/300);
                        ok&=m.Progress is >=0 and <=1&&m.Vertical is >=0 and <=1;
                    }
                }
                m.Advance(.65);
                Check(ok&&!m.Moving&&m.Progress==(open?0:1)&&m.Vertical==m.Progress,$"{span}/{open}: five reversals after {at}s");
            }
        }

        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        ExpressHoverChecks();
        SkinHoverChecks();
        var model=Model();var opt=model.Options;
        opt.Palette=SkinKind.Knight;opt.Pinned=false;opt.IconFps=1;opt.Rows=12;
        opt.Position=AwayFromPointer(opt);
        var work=Desktop.ScreenFor(opt).WorkingArea;
        opt.Left=System.Windows.Forms.Cursor.Position.X>work.Left+work.Width/2;
        var skin=Skin.From(opt);
        foreach(bool logo in new[]{true,false})
        {
            int Red(double width)
            {
                var v=new DrawingVisual();
                using(var dc=v.RenderOpen())
                    skin.DrawShell(dc,new(new Rect(0,0,width,100),15,15),logo,new Size(50,78));
                var bmp=new RenderTargetBitmap(180,200,192,192,PixelFormats.Pbgra32);
                bmp.Render(v);
                var pixels=new int[180*200];bmp.CopyPixels(pixels,180*4,0);
                return pixels.Count(p=>((p>>16)&255)>128&&((p>>8)&255)<72&&(p&255)<72);
            }
            int before=Red(75.9),after=Red(76.1);
            Check(before>5000&&Math.Abs(after-before)<120,$"Knight logo={logo}: continuous ribbon at 76 DIP ({before}, {after})");
        }
        var data=Enumerable.Range(0,120).Select(i=>TaskAt(i))
            .Concat(Enumerable.Range(120,48).Select(i=>TaskAt(i,Phase.Completed,false))).ToArray();
        model.Apply(Snap(data));
        using var overlay=new Overlay(model,skin);
        overlay.Refresh(true);
        var win=app.Windows.OfType<Flyout>().Single(w=>w.Kind=="handle");
        IsolateSyntheticHover(win);
        StepLoop(850);
        var dock=Nodes<DockSurface>(win).Single();
        Check(model.Running.Count==120&&model.Unread.Count==48&&Nodes<Views.TaskButton>(win).Count() is >0 and <40,
            "168 tasks: premeasured while collapsed, bounded visible rows");
        var bar=Nodes<Border>(win).Single(b=>b.ToolTip is string tip&&tip.Contains("悬停展开"));
        static void Pointer(UIElement target,RoutedEvent e)=>target.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice,Environment.TickCount){RoutedEvent=e});
        Pointer(bar,UIElement.MouseEnterEvent);StepLoop(60);
        Check(dock.Open&&(!Motion.Enabled||dock.Progress is >0 and <1),"hover opens even with a 1 FPS icon");
        if(dock.ScreenHz>=120&&Motion.Enabled)Check(dock.Sampling,"high-refresh drawer owns an independent clock");
        Pointer(win,UIElement.MouseLeaveEvent);StepLoop(36);
        Pointer(win,UIElement.MouseEnterEvent);StepLoop(160);
        Check(dock.Open,"re-entry cancels a pending exit");
        StepLoop(540);
        Check(dock.Open&&!dock.Sampling&&!dock.Moving&&dock.Outline.Width==Views.Width&&dock.Outline.Height==dock.PanelHeight,
            $"fully open, no sampling after motion (open={dock.Open}, moving={dock.Moving}, sampling={dock.Sampling}, "+
            $"size={dock.Outline.Size}, expected={Views.Width}x{dock.PanelHeight})");
        System.Drawing.Point BadgeCenter()
        {
            double scale=Desktop.Scale(Desktop.ScreenFor(opt));
            var (x,y)=Desktop.Place(work,opt.Left,opt.Position,scale,dock.BadgeWidth,dock.BadgeHeight,1);
            return new(x+(int)(dock.BadgeWidth*scale/2),y+(int)(dock.BadgeHeight*scale/2));
        }
        var previous=BadgeCenter();
        opt.Left=!opt.Left;overlay.Refresh(true);
        Check(!overlay.Hovering(previous)&&overlay.Hovering(BadgeCenter()),
            "moving an open window updates the hover region and releases the former badge");
        opt.Left=!opt.Left;overlay.Refresh(true);
        var scroll=Nodes<SmoothScroll>(dock).Last(s=>s.ScrollableHeight>0);
        scroll.ScrollToBottom();StepLoop(85);
        var offset=scroll.VerticalOffset;
        var sw=Stopwatch.StartNew();
        Pointer(win,UIElement.MouseLeaveEvent);
        while(dock.Open&&sw.ElapsedMilliseconds<500)StepLoop(4);
        double delay=sw.Elapsed.TotalMilliseconds;
        Check(!dock.Open&&delay is >=95 and <=205,$"event-based close without polling after {delay:F1} ms");
        StepLoop(50);
        overlay.Reveal();StepLoop(650);
        Check(dock.Open&&!dock.Moving&&offset>0&&Math.Abs(scroll.VerticalOffset-offset)<.01,
            "reversing a long drawer preserves its scroll position");
        overlay.Poll(Clock.Now+3000);StepLoop(680);
        Check(!dock.Open&&!dock.Moving&&!dock.Sampling&&dock.Outline.Width==BadgeWidth(dock),"collapsed at exact endpoint");
        // Queue a real content change after the first open and let the
        // application-idle pass update the mounted rows while still hidden.
        model.Apply(Snap([TaskAt(1) with{Name="新标题"}],Clock.Now));
        overlay.Refresh();StepLoop(220);
        Check(!dock.Open&&Nodes<Views.LiveRow>(dock).Count()==1&&Nodes<TextBlock>(dock).Any(n=>n.Text=="新标题"),
            "hidden model refresh prepares a changed list before the next hover");
        overlay.Reveal();StepLoop(42);
        model.Apply(Snap([],Clock.Now));overlay.Refresh();StepLoop(220);
        Check(!dock.Moving&&!dock.Sampling&&!win.IsVisible,"withdrawal mid-hover releases clock and does not revive the window");
    }

    // Catch a skin replacing its entire face at one particular width or
    // inferring a new count from the growing height of a running handle.
    private static void SkinHoverChecks()
    {
        var work=new System.Drawing.Rectangle(0,0,DockSurface.Span,540);
        foreach(var kind in SkinCatalog.All)
        foreach(var (running,results) in new[]{(4,0),(4,1),(0,1)})
        {
            var model=Model();
            var opt=model.Options;
            opt.Palette=kind;opt.Pinned=false;opt.Position=.5;opt.Animation=MotionPreset.Silk;
            var data=Enumerable.Range(0,running).Select(i=>TaskAt(i)).ToList();
            if(results>0)data.Add(TaskAt(12,Phase.Completed,false));
            model.Apply(Snap(data));
            var skin=Skin.From(opt);
            var ui=new Views(model,skin);
            var list=ui.CreateDrawer(true);
            list.Update(false,work.Height-16);
            using var dock=new DockSurface(null,skin);
            dock.SetList(list,skin);
            dock.SetBadge(ui.Handle(true),running>0);
            dock.Present(work,1,opt,false,false);
            dock.Measure(new Size(work.Width,work.Height));
            dock.Arrange(new Rect(0,0,work.Width,work.Height));
            var badge=new Size(dock.BadgeWidth,dock.BadgeHeight);
            string label=$"{kind} {running}+{results}";
            int[] Render(double w,double h)
            {
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen())
                    skin.DrawShell(dc,new(new Rect(0,0,w,h),15,15),running>0,badge);
                var bitmap=new RenderTargetBitmap(200,160,96,96,PixelFormats.Pbgra32);
                bitmap.Render(visual);
                var pixels=new int[200*160];bitmap.CopyPixels(pixels,200*4,0);
                return pixels;
            }
            static int Changed(int[] a,int[] b)
            {
                int count=0;
                for(int j=0;j<a.Length;j++)
                    for(int shift=0;shift<=24;shift+=8)
                        if(Math.Abs(((a[j]>>shift)&255)-((b[j]>>shift)&255))>=48){count++;break;}
                return count;
            }
            double h=badge.Height+18;
            int horizontal=Changed(Render(75.99,h),Render(76.01,h));
            int vertical=running==0?Changed(Render(65,47.99),Render(65,48.01)):
                results==0?Changed(Render(65,83.99),Render(65,84.01)):0;
            Check(horizontal<16&&vertical<16,$"{label}: changes across shell thresholds {horizontal}/{vertical} pixels");
            foreach(bool left in new[]{true,false})
            {
                opt.Left=left;
                dock.Present(work,1,opt,false,false);
                bool stable=true;
                foreach(bool open in new[]{true,false})
                {
                    dock.Present(work,1,opt,open,true);
                    for(int i=0;i<100&&dock.Moving;i++)
                    {
                        dock.Advance(.008);
                        if(list.Body.Opacity>0)
                            stable&=Math.Abs(list.Root.RenderTransform.Value.OffsetY-dock.Outline.Top)<.01;
                        if(list.Actions.Opacity>0)
                            stable&=dock.Outline.Width>=285&&list.Actions.RenderTransform.Value.OffsetX==0;
                    }
                    stable&=!dock.Moving&&list.Body.Clip==null&&dock.Outline.Width==(open?Views.Width:badge.Width);
                }
                dock.Present(work,1,opt,true,true);
                dock.Advance(.13);
                var from=(dock.Outline,list.Root.RenderTransform.Value,list.Body.Opacity);
                dock.Present(work,1,opt,false,true);
                Check(stable&&(!Motion.Enabled||from==(dock.Outline,list.Root.RenderTransform.Value,list.Body.Opacity)),
                    $"{label}, left={left}: anchored list, controls, endpoints and reversal");
            }
        }
    }

    // Exercise the actual moving shell. A four-row drawer passes 84 DIP in
    // height before reaching 76 DIP in width, even with no results at all.
    private static void ExpressHoverChecks()
    {
        var work=new System.Drawing.Rectangle(0,0,DockSurface.Span,740);
        foreach(var (running,results) in new[]{(4,0),(10,0),(4,1),(0,1)})
        foreach(bool left in new[]{false,true})
        {
            var model=Model();
            var opt=model.Options;
            opt.Palette=SkinKind.Express;opt.Animation=MotionPreset.Silk;opt.SetRate(.8);
            opt.Left=left;opt.Pinned=false;opt.Position=.5;opt.Rows=10;
            var data=Enumerable.Range(0,running).Select(i=>TaskAt(i)).ToList();
            if(results>0)data.Add(TaskAt(12,Phase.Completed,false));
            model.Apply(Snap(data));
            var skin=Skin.From(opt);
            var ui=new Views(model,skin);
            var list=ui.CreateDrawer(true);
            list.Update(false,work.Height-16);
            using var dock=new DockSurface(null,skin);
            dock.SetList(list,skin);
            dock.SetBadge(ui.Handle(true),running>0);
            dock.Present(work,1,opt,false,false);
            dock.Measure(new Size(work.Width,work.Height));
            dock.Arrange(new Rect(0,0,work.Width,work.Height));
            string label=$"Express {running}+{results}, left={left}";
            var frame=new RenderTargetBitmap(work.Width,work.Height,96,96,PixelFormats.Pbgra32);
            var sample=new int[1];
            foreach(bool open in new[]{true,false})
            {
                dock.Present(work,1,opt,open,true);
                int lastTrack=open?0:255,lastShade=open&&results>0?243:0;
                int peakTrackStep=0,peakShadeStep=0;
                bool stable=true;
                for(int i=0;i<100;i++)
                {
                    dock.UpdateLayout();
                    var box=dock.Outline;
                    frame.Clear();
                    frame.Render(dock);
                    // Sample the white margin clear of the count, train and text.
                    int Pixel(double y)
                    {
                        frame.CopyPixels(new Int32Rect((int)(box.Right-12),(int)(box.Top+y),1,1),sample,4,0);
                        return sample[0];
                    }
                    int shade=dock.Progress<.30?255-((Pixel(running==0?22:results>0?94:61)>>16)&255):0;
                    int track=box.Height>65&&dock.Progress>=.30?255-((Pixel(59)>>8)&255):0;
                    if(Motion.Enabled)
                    {
                        peakTrackStep=Math.Max(peakTrackStep,Math.Abs(track-lastTrack));
                        peakShadeStep=Math.Max(peakShadeStep,Math.Abs(shade-lastShade));
                        stable&=open?track>=lastTrack-2&&shade<=lastShade+2:track<=lastTrack+2&&shade>=lastShade-2;
                    }
                    if(list.Body.Opacity>0)stable&=Math.Abs(list.Root.TranslatePoint(new Point(),dock).Y-box.Top)<.01;
                    if(list.Actions.Opacity>0)stable&=box.Width>=285&&list.Actions.RenderTransform.Value.OffsetX==0;
                    if(results==0)stable&=shade==0;
                    lastTrack=track;lastShade=shade;
                    if(!dock.Moving)break;
                    dock.Advance(opt.Rate/100);
                }
                Check(stable&&!dock.Moving&&peakShadeStep<65&&peakTrackStep<55&&
                    lastTrack==(open?255:0)&&lastShade==(!open&&results>0?243:0),
                    $"{label}, open={open}: continuous badge and fixed rails, max changes {peakShadeStep}/{peakTrackStep}, final {lastShade}/{lastTrack}");
            }
            if(!Motion.Enabled)continue;
            dock.Present(work,1,opt,true,true);
            dock.Advance(.16*opt.Rate);
            var from=(dock.Outline,list.Root.RenderTransform.Value,list.Body.Opacity);
            dock.Present(work,1,opt,false,true);
            Check(from==(dock.Outline,list.Root.RenderTransform.Value,list.Body.Opacity),
                $"{label}: reversing during the track fade preserves the list origin");
        }
    }
}
