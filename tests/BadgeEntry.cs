// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static void BadgeEntryChecks(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var model=Model();var opt=model.Options;
        opt.Pinned=false;opt.Palette=SkinKind.Silver;opt.Animation=MotionPreset.Silk;opt.IconFps=1;
        opt.Position=AwayFromPointer(opt);
        var one=TaskAt(0);var two=TaskAt(1);
        model.Apply(Snap([one]));
        using var overlay=new Overlay(model,Skin.From(opt));
        overlay.Refresh();
        var win=app.Windows.OfType<Flyout>().Single();
        var dock=Nodes<DockSurface>(win).Single();
        var hwnd=new WindowInteropHelper(win).Handle;
        var host=(Grid)win.Content;
        double MarkScale()=>dock.Logo.RenderTransform.Value.M11;
        void Change(params Chat[] rows){model.Apply(Snap(rows,Clock.Now));overlay.Refresh();}
        void Finish(){for(int i=0;i<100&&dock.Moving;i++)dock.Advance(1d/90);}
        Check(!Motion.Enabled||dock.Moving&&!dock.Reshaping&&dock.Outline.Left>=dock.Width+9&&MarkScale()<.4,
            "first frame parks the entire badge outside the desktop");
        GetWindowRect(hwnd,out var initial);
        if(preview&&Motion.Enabled)RecordBadgeEntry(dock);
        else dock.Advance(.08);
        var midway=dock.Outline;
        Change(one,two);overlay.CheckDisplay();overlay.Refresh(true);
        Console.WriteLine($"refreshed during entry: {midway} -> {dock.Outline}, moving {dock.Moving}");
        Check(midway==dock.Outline,"task count, display check and forced refresh do not reset the entrance");
        var positions=new List<double>();
        void Observe(object? sender,EventArgs args)=>positions.Add(dock.Outline.X);
        CompositionTarget.Rendering+=Observe;
        try{StepLoop(850);}
        finally{CompositionTarget.Rendering-=Observe;}
        GetWindowRect(hwnd,out var final);
        var rest=dock.Outline;
        if(!preview&&Motion.Enabled)
        {
            Console.WriteLine($"Live entry: {positions.Count} frames, maximum rebound {rest.X-positions.Min():F2} DIP");
            Check(positions.Any(x=>x>rest.X+1&&x<midway.X)&&positions.Min()<rest.X-1,
                "visible travel and rebound on actual composition frames");
        }
        Check(!dock.Moving&&rest.Width==BadgeWidth(dock)&&Math.Abs(rest.Right-dock.Width+1)<1&&MarkScale()==opt.IconSize/30d&&
            initial.Equals(final)&&host.Opacity==1&&((TranslateTransform)host.RenderTransform).X==0,
            "one stationary window, one spring, no host fade, full-size logo even with a 1 FPS activity clock");
        Change(one);
        Console.WriteLine($"refreshed after entry: {rest} -> {dock.Outline}, moving {dock.Moving}");
        Check(!dock.Moving&&dock.Outline==rest,"an already visible running badge stays put");
        Change();StepLoop(240);
        Check(!win.IsVisible&&!dock.Moving,"empty monitor releases its frame subscription");
        opt.Left=true;
        Change(one);
        Check(!Motion.Enabled||dock.Moving&&dock.Outline.Right<=-9,"after idle, the next task re-enters on the left");
        dock.Advance(.075);
        var before=dock.Outline;
        overlay.Reveal();overlay.Refresh(true);
        Check(!Motion.Enabled||dock.Open&&dock.Reshaping&&dock.Outline==before,"hover takes over from the current entry position");
        Finish();
        Check(dock.Open&&!dock.Moving&&dock.Outline.Width==Views.Width,"hover during entry finishes with a usable drawer");
        overlay.Poll(Clock.Now+3000);Finish();
        Check(!dock.Open&&!dock.Moving&&Math.Abs(dock.Outline.Left-1)<1,"collapse returns directly to the badge");
        Change();StepLoop(240);
        Change(one);dock.Advance(.08);before=dock.Outline;
        Change();Change(two);
        Check(!Motion.Enabled||dock.Moving&&dock.Outline==before,"a task interrupting withdrawal resumes from the last visible frame");
        StepLoop(250);
        Check(win.IsVisible&&win.Kind=="handle","the old hide callback cannot remove a returning badge");
        Change();StepLoop(240);
        Change(one);dock.Advance(.04);Change();StepLoop(300);
        Check(!win.IsVisible&&!dock.Moving,"a very short task cannot revive the hidden badge");
        var done=TaskAt(2,Phase.Completed,false);
        Change(done);Finish();
        Check(dock.Outline.Height==40&&dock.Logo.Opacity==0,"unread-only entrance leaves just the number");
        Change(done,one);
        Check(!Motion.Enabled||dock.Moving&&Math.Abs(dock.Outline.Left-1)<1&&MarkScale()<.4,
            "a new mark pops in above an existing unread count without sliding the count away");
        Finish();opt.IconsPaused=true;Change(done);Change(done,two);
        Check(!dock.Moving&&MarkScale()==opt.IconSize/30d,"paused icon animation skips the mark pop");
        foreach(var motion in Enum.GetValues<MotionPreset>())
        {
            bool ok=true;
            foreach(var kind in Enum.GetValues<SkinKind>())
            foreach(bool left in new[]{false,true})
            {
                var settings=new Settings{Left=left,Animation=motion,Palette=kind,Position=.5,Pinned=false};
                var skin=Skin.From(settings);
                using var sample=new DockSurface(null,skin);
                sample.SetBadge(skin.HandleFace(1,0,true),true);
                var work=new System.Drawing.Rectangle(0,0,DockSurface.Span,300);
                void Play(bool animate)=>sample.Present(work,1,settings,false,animate,replayEntry:true);
                Play(false);
                var landing=sample.Outline;
                ok&=!sample.Moving;
                Play(true);
                double Distance()=>(sample.Outline.X-landing.X)*(left?-1:1);
                bool offscreen=Distance()>60,partial=false;
                double bounce=0;
                for(int j=0;j<80&&sample.Moving;j++)
                {
                    sample.Advance(.01);
                    partial|=Distance() is >5 and <35;
                    bounce=Math.Max(bounce,-Distance());
                    ok&=sample.Outline.Size==landing.Size;
                }
                ok&=!sample.Moving&&sample.Outline==landing&&(!Motion.Enabled||offscreen&&partial&&bounce is >1 and <9);
            }
            Check(ok,$"{motion}: all skins, both sides, bounded rebound, exact landing and immediate mode");
        }
        Console.WriteLine("Total "+passed);
    }

    private static void RecordBadgeEntry(DockSurface dock)
    {
        const int width=108,height=104;
        var view=new Rect(dock.Width-width,dock.Outline.Top+(dock.Outline.Height-height)/2,width,height);
        var brush=new VisualBrush(dock){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=view,AutoLayoutContent=false};
        List<(BitmapSource image,double ms)> frames=[];
        var strip=Skin.Line();
        for(int i=0;i<=27;i++)
        {
            if(i>0)dock.Advance(.02);
            dock.UpdateLayout();
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen())
            {
                var box=new Rect(0,0,width,height);
                dc.DrawRectangle(Skin.ColorOf("#211E2C"),null,box);
                dc.DrawRectangle(brush,null,box);
            }
            var frame=new RenderTargetBitmap(width*3,height*3,288,288,PixelFormats.Pbgra32);
            frame.Render(visual);frame.Freeze();
            frames.Add((frame,i==0?360:i==27?980:40));
            if(i is 0 or 3 or 5 or 7 or 10 or 27)strip.Children.Add(new Image{Source=frame,Width=width,Height=height});
        }
        SaveImage(strip,"badge-entry-strip.png");
        SaveAnimation([frames[^1],..frames.SkipLast(1)],"badge-entry.gif");
    }
}
