// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static void IconChecks(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var opt=JsonSerializer.Deserialize<Settings>("""{"Pinned":false,"Rows":3,"Position":0.5,"Palette":1,"Animation":1}""")!;
        opt.Validate();
        Check(!opt.IconsPaused&&opt.IconFps==30&&opt.Palette==SkinKind.Cloud&&!JsonSerializer.Serialize(opt).Contains("Icon"),
            "old settings preserve IDs and serialize without extra fields");
        opt.IconFrameRate=0;opt.Validate();Check(opt.IconFps==1,"invalid low FPS corrected");
        opt.IconFrameRate=999;opt.Validate();Check(opt.IconFps==360,"invalid high FPS corrected");
        opt.IconFps=30;
        var t=new Tracker(opt,new Journal{FirstSeen=now-3600000});
        Chat[] live=[
            TaskAt(8) with{Name="检查页面布局",Project="每周简报",Start=now-39000},
            TaskAt(7) with{Name="整理会议纪要",Project="团队日历",Start=now-138000},
            TaskAt(6) with{Name="校对目录页",Project="开发者手册",Start=now-265000},
            TaskAt(3) with{Start=now-340000},TaskAt(2) with{Start=now-360000}];
        var done=TaskAt(9,Phase.Completed,false) with{Name="更新导航图标",Project="DemoBoard",End=now-3000};
        t.Apply(Snap([..live,done]));
        var kinds=Enum.GetValues<SkinKind>();
        var holder=new Grid();
        var host=new Window{ShowActivated=false,ShowInTaskbar=false,Opacity=0,
            WindowStyle=WindowStyle.None,AllowsTransparency=true,SizeToContent=SizeToContent.WidthAndHeight,Content=holder};
        var docks=new List<DockSurface>();
        foreach(var kind in kinds)
        {
            var skin=new Skin(kind);
            skin.Icons.Configure(true,opt);
            var ui=new Views(t,skin);
            var dock=new DockSurface(null,skin);
            var list=ui.CreateDrawer(true);
            list.Update(false,430);
            dock.SetList(list,skin);dock.SetBadge(ui.Handle(true),true);
            dock.Present(new(0,0,348,435),1,opt,false,false);
            holder.Children.Add(dock);
            docks.Add(dock);
        }
        host.Show();StepLoop(250);
        BitmapSource Capture(DockSurface dock,double width,double height,double scale)
        {
            var shape=dock.Outline;
            var source=new Rect(shape.X+(shape.Width-width)/2,shape.Y+(shape.Height-height)/2,width,height);
            var visual=new DrawingVisual();
            using(var d=visual.RenderOpen())
            {
                var b=new VisualBrush(dock){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=source,Stretch=Stretch.Fill,AutoLayoutContent=false};
                d.DrawRectangle(b,null,new Rect(0,0,width,height));
            }
            var result=new RenderTargetBitmap((int)(width*scale),(int)(height*scale),96*scale,96*scale,PixelFormats.Pbgra32);
            result.Render(visual);result.Freeze();return result;
        }
        byte[] Pixels(DockSurface dock)
        {
            var result=Capture(dock,42,90,2);
            byte[] data=new byte[result.PixelWidth*result.PixelHeight*4];
            result.CopyPixels(data,result.PixelWidth*4,0);return data;
        }
        var before=docks.Select(Pixels).ToArray();
        StepLoop(305);
        var middle=docks.Select(Pixels).ToArray();
        StepLoop(385);
        for(int i=0;i<docks.Count;i++)
        {
            var d=docks[i];
            int Delta(byte[] sample)=>sample.Zip(before[i]).Count(pair=>Math.Abs(pair.First-pair.Second)>8);
            int delta=Math.Max(Delta(Pixels(d)),Delta(middle[i]));
            // A short sample may land entirely between window lights or hammer strikes.
            if(Motion.Enabled&&d.Palette.IsBanner()&&delta<=20)
            {
                var wait=Stopwatch.StartNew();
                while(delta<=20&&wait.Elapsed.TotalSeconds<BannerArt.Period)
                {
                    StepLoop(75);
                    delta=Math.Max(delta,Delta(Pixels(d)));
                }
            }
            Console.WriteLine($"{d.Palette}: {d.Icons.FrameCount} frames; sample delta {delta}, t={d.Icons.Seconds:F2}, width={d.Outline.Width}, dpi={VisualTreeHelper.GetDpi(d).DpiScaleX}, moving={d.Moving}, playing={d.Icons.Playing}");
            Check(!d.Moving&&d.Outline.Width==BadgeWidth(d)&&d.Icons.Playing==Motion.Enabled&&
                (Motion.Enabled?delta>20&&d.Icons.FrameCount>2:delta==0),$"{d.Palette} settled handle follows animation preference");
        }
        if(preview)
        {
            RecordHandles(docks.Where(d=>d.Palette>=SkinKind.Mango).ToList(),Capture);
        }
        var badges=docks.Select(d=>Capture(d,68,116,2)).ToArray();
        foreach(var d in docks)d.Present(new(0,0,348,435),1,opt,true,false);
        StepLoop(210);
        var panels=Skin.Line();
        for(int i=0;i<docks.Count;i++)
        {
            var d=docks[i];
            Check(!d.Moving&&d.Open&&d.Outline.Width==300&&d.Outline.Height==(d.Palette.IsGilded()||d.Palette is SkinKind.Ghost or SkinKind.RoyalSeal?420:395)&&
                Nodes<Views.LiveRow>(d).Count(l=>l.IsVisible)==3&&Nodes<PulseGlyph>(d).Count(g=>g.Role==GlyphRole.Logo&&g.IsVisible)==1,
                $"{d.Palette} shows a single shared logo and three running rows");
            if(d.Palette<SkinKind.Mango)continue;
            var shot=Capture(d,330,432,2);
            panels.Children.Add(new Image{Source=shot,Width=330,Height=432});
        }
        SaveImage(panels,"skins-150.png");
        var cards=Skin.Line();
        foreach(var kind in kinds.Where(k=>k>=SkinKind.Mango))
        {
            var skin=new Skin(kind);
            var ui=new Views(t,skin);
            var toast=ui.Toast(new(done.Key,Signal.Success,done.Id,done.End,[done.Id],done.Turn));
            var detail=skin.DetailCard(live[0],null);
            var request=ui.Request(new("test",Signal.Approval,live[1].Id,now,[live[1].Id]));
            request.Width=300;
            cards.Children.Add(Skin.Gap(Skin.Stack(toast,Skin.Gap(detail,0,22,0,22),request),14,16,14,16));
        }
        SaveImage(cards,"cards-150.png");
        SaveImage(Skin.Line(badges.Select(b=>(UIElement)new Image{Source=b,Width=68,Height=116}).ToArray()),"handles-150.png");
        SaveRunningBadges(Capture);
        var primary=docks.Single(d=>d.Palette==SkinKind.Robot);
        var engine=primary.Icons;
        primary.Present(new(0,0,348,435),1,opt,false,false);
        opt.IconsPaused=true;
        foreach(var d in docks)d.Icons.Configure(true,opt);
        StepLoop(60);
        var still=Pixels(primary);
        long frame=engine.FrameCount;
        StepLoop(170);
        Check(docks.All(d=>!d.Icons.Playing&&d.Icons.Seconds==0)&&engine.FrameCount==frame&&still.SequenceEqual(Pixels(primary)),
            "master switch freezes visible logos and running indicators");
        opt.IconsPaused=false;
        if(Motion.Enabled)
        {
            foreach(int fps in new[]{7,23,60})
            {
                opt.IconFps=fps;engine.Configure(true,opt);
                long count=engine.FrameCount;
                var watch=Stopwatch.StartNew();StepLoop(1110);
                double seconds=watch.Elapsed.TotalSeconds;
                double measured=(engine.FrameCount-count)/seconds;
                Console.WriteLine($"Requested {fps} FPS, delivered {measured:F1} updates/s in {seconds:F2}s");
                Check(measured>Math.Min(fps*.6,12)&&measured<=fps+1.2,$"custom {fps} frame budget");
            }
        }
        opt.IconFps=30;engine.Configure(false,opt);
        Check(!engine.Playing,"no moving mark without running tasks");
        engine.Configure(true,opt);host.Hide();StepLoop(75);
        Check(!engine.Playing,"hidden panels drop their clock");
        host.Show();StepLoop(85);
        Check(engine.Playing==Motion.Enabled,"showing a running panel resumes the clock");
        host.Close();foreach(var d in docks)d.Dispose();
        Check(docks.All(d=>!d.Icons.Playing),"dispose detaches all clocks");
        AccentChecks(Capture);
        IconSettings(app,t);
        Console.WriteLine($"Total {passed}");
    }
    // Match the compact running-only desktop handle, with a stationary icon.
    private static void SaveRunningBadges(Func<DockSurface,double,double,double,BitmapSource> capture)
    {
        var options=new Settings{Position=.5,IconsPaused=true,Left=true};
        var light=Skin.Stack();var dark=Skin.Stack();
        foreach(var row in SkinCatalog.All.Chunk(7))
        {
            var day=Skin.Line();var night=Skin.Line();
            foreach(var kind in row)
            {
                var skin=new Skin(kind);
                using var dock=new DockSurface(null,skin);
                dock.SetBadge(skin.HandleFace(2,0,true),true);
                dock.Present(new(0,0,DockSurface.Span,120),1,options,false,false);
                dock.Measure(new Size(DockSurface.Span,120));
                dock.Arrange(new Rect(0,0,DockSurface.Span,120));dock.UpdateLayout();
                var shot=capture(dock,76,108,3);
                foreach(var strip in new[]{day,night})
                {
                    var caption=skin.Label(kind.Name(),12,strip==day?Skin.ColorOf("#41506B"):Brushes.White,true);
                    caption.HorizontalAlignment=HorizontalAlignment.Center;
                    var cell=Skin.Stack(new Image{Source=shot,Width=76,Height=108},caption);
                    cell.Width=100;
                    strip.Children.Add(Skin.Gap(cell,0,7,0,17));
                }
            }
            light.Children.Add(day);dark.Children.Add(night);
        }
        SaveImage(new Border{Child=light,Background=Brushes.White,Padding=new(12)},"badges-light.png");
        SaveImage(new Border{Child=dark,Background=Skin.ColorOf("#192036"),Padding=new(12)},"badges-dark.png");
    }
    private static void AccentChecks(Func<DockSurface,double,double,double,BitmapSource> capture)
    {
        var gallery=Skin.Line();
        long yesterday=new DateTimeOffset(DateTime.Today.AddDays(-1).AddHours(16).AddMinutes(40)).ToUnixTimeMilliseconds();
        foreach(var kind in SkinCatalog.All.Where(k=>k>=SkinKind.Mango))
        {
            var opt=new Settings{Palette=kind,Rows=1,Pinned=false,IconsPaused=true,Position=.5};
            var tracker=new Tracker(opt,new Journal{FirstSeen=yesterday-50000});
            var previous=TaskAt(9,Phase.Completed,false) with {End=yesterday,Start=yesterday-30000,Name="更新导航图标",Project="DemoBoard"};
            var current=TaskAt(2) with {Start=now-432560000,Name="检查页面布局",Project="每周简报"};
            var question=TaskAt(4) with {Question="确认",QuestionTime=now};
            var skin=Skin.From(opt);
            var ui=new Views(tracker,skin);
            using var dock=new DockSurface(null,skin);
            var page=ui.CreateDrawer(true);
            dock.SetList(page,skin);
            void Show(bool opened,int running,int unread)
            {
                page.Update(false,500);
                dock.SetBadge(skin.HandleFace(running,unread,true),running>0);
                dock.Present(new(0,0,348,510),1,opt,opened,false);
                dock.Measure(new Size(348,510));dock.Arrange(new Rect(0,0,348,510));dock.UpdateLayout();
            }
            Image Shot(double width,double height)=>new(){Source=capture(dock,width,height,2),Width=width,Height=height};
            var strip=Skin.Line();
            tracker.Apply(Snap([previous]));
            Show(false,0,1);
            Check(dock.Outline.Size==BadgeSize(dock,40)&&dock.Logo.Opacity==0&&!skin.Icons.Playing,
                $"{kind}: standalone unread count has no animated mark");
            strip.Children.Add(Shot(68,116));
            Show(true,0,1);
            var only=Shot(330,skin.Story?218:184);
            if(kind==SkinKind.RoyalSeal)
            {
                tracker.Apply(Snap([current]));
                Show(false,1,0);
                Check(dock.Outline.Size==BadgeSize(dock,76)&&dock.Logo.Opacity==1,
                    "RoyalSeal: running-only handle keeps the shared seal and one count");
                strip.Children.Add(Shot(68,116));
            }
            tracker.Apply(Snap([current,question,previous]));
            foreach(int count in new[]{1,99,102})
            {
                Show(false,count,count);
                bool overflow=count>99;
                string value=overflow?"99+":count.ToString();
                var digits=Nodes<TextBlock>(dock).Where(x=>x.Text==value&&x.HorizontalAlignment==HorizontalAlignment.Center);
                var expected=BadgeSize(dock,106);
                Check(dock.Outline.Size==expected&&digits.Count(x=>x.ActualWidth>0&&x.ActualWidth<=40)>=2,
                    $"{kind}: mixed counts {value} fit in a stable {expected} handle (actual {dock.Outline.Size})");
                strip.Children.Add(Shot(68,116));
            }
            Show(true,1,1);
            var done=Nodes<Views.CompletedRow>(dock).Single();
            var live=Nodes<Views.LiveRow>(dock).Single();
            Check(done.Time.Text.Contains('/')&&done.Time.Text.EndsWith("16:40")&&
                live.Time.Text.StartsWith("120:")&&new[]{done.Time,live.Time}.All(t=>t.ActualWidth>0&&t.ActualWidth<115),
                $"{kind}: previous-day finish, 120-hour timer and pending request coexist");
            var group=Skin.Stack(Shot(330,skin.Story?342:308),only,strip);
            strip.HorizontalAlignment=HorizontalAlignment.Center;
            if(skin.Story)SaveImage(group,"states-"+kind+".png");
            else gallery.Children.Add(group);
        }
        SaveImage(gallery,"states-150.png");
    }
    private static void IconSettings(Application app,Tracker tracker)
    {
        var opt=tracker.Options;
        opt.Left=System.Windows.Forms.Cursor.Position.X>Desktop.ScreenFor(opt).WorkingArea.Left+Desktop.ScreenFor(opt).WorkingArea.Width/2;
        using var live=new Overlay(tracker,Skin.From(opt));
        live.Refresh();StepLoop(200);
        var desktop=app.Windows.OfType<Flyout>().SelectMany(w=>Nodes<DockSurface>(w)).Single();
        var dialogs=new Dialogs(tracker,new()){Apply=()=>live.Theme(Skin.From(opt)),Status=()=>"已连接本机 Codex"};
        Window Show()
        {
            dialogs.Settings();
            var dialog=ParkSettings(app);
            StepLoop(265);
            return dialog;
        }
        var win=Show();
        void Click(string label)=>Nodes<Button>(win).Single(b=>AutomationProperties.GetName(b)==label)
            .RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        void Choose(string title)=>ChooseSkin(win,title);
        CheckBox On()=>Nodes<CheckBox>(win).Single(x=>Equals(x.Content,"有任务时播放图标动画"));
        TextBox Edit()=>Nodes<TextBox>(win).Single(x=>AutomationProperties.GetName(x)=="自定义图标帧率");
        Slider Slider()=>Nodes<Slider>(win).Single(x=>AutomationProperties.GetName(x)=="图标帧率");
        DockSurface Sample()=>Nodes<DockSurface>(win).Single();
        foreach(var title in new[]{"晴空助手","星环漫游","雾银刻度","炭黑时计","芒果速递","薄荷流沙","绯色唱片"})
        {
            var last=Sample().Icons;
            Choose(title);StepLoop(80);
            Check(!last.Playing&&Sample().Icons.Playing==Motion.Enabled&&Sample().Open&&
                  Sample().Palette!=desktop.Palette,title+" switches the preview only and releases its previous clock");
        }
        Choose("薄荷流沙");Edit().Text="37";StepLoop(130);
        Check(Slider().Value==37&&Sample().Icons.Fps==37&&desktop.Icons.Fps==30,"typing custom FPS updates the preview only");
        SaveImageClone(win,"settings-150.png");
        Slider().Value=1;
        var movement=Stopwatch.StartNew();
        Click("贴边开合");
        var preview=Nodes<LivePreview>(win).Single();
        var display=Sample();
        int steps=0;
        bool closed=false;
        void SawFrame()
        {
            steps++;
            closed|=!display.Open&&display.Outline.Width<60;
        }
        display.OutlineFrame+=SawFrame;
        while(preview.Playing&&movement.ElapsedMilliseconds<4000)
        {
            StepLoop(25);
            closed|=!display.Open&&display.Outline.Width<60;
        }
        display.OutlineFrame-=SawFrame;
        Console.WriteLine($"1 FPS preview: {movement.ElapsedMilliseconds} ms, {steps} frames, closed={closed}, playing={preview.Playing}, open={display.Open}, width={display.Outline.Width}, progress={display.Progress}, disposed={preview.Disposed}");
        Check((closed||!Motion.Enabled)&&!preview.Playing&&Sample().Open&&Sample().Outline.Width==300,
            "1 FPS icon limit does not stall the independent panel spring");
        Slider().Value=16;Check(Edit().Text=="16"&&Sample().Icons.Fps==16,"slider updates typed value and sample");
        On().IsChecked=false;Check(!Sample().Icons.Playing&&!Edit().IsEnabled&&desktop.Icons.Playing==Motion.Enabled,
            "turning animation off affects only the preview before save");
        var saved=JsonSerializer.Serialize(opt);
        Click("取消");StepLoop(80);
        Check(saved==JsonSerializer.Serialize(opt)&&desktop.Palette==SkinKind.Cloud,"cancel discards changes");
        win=Show();Choose("星环漫游");
        foreach(string invalid in new[]{"","-8","0","361","12.5","abc"})
        {
            Edit().Text=invalid;Click("保存设置");
            Check(win.IsVisible&&JsonSerializer.Serialize(opt)==saved,"invalid input blocked: "+invalid);
        }
        Edit().Text="41";On().IsChecked=false;Click("保存设置");StepLoop(140);
        var reload=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(opt))!;reload.Validate();
        Check(reload.IconsPaused&&reload.IconFps==41&&desktop.Palette==SkinKind.Orbit&&!desktop.Icons.Playing,
            "saved switch, FPS and skin round trip and apply immediately");
        win=Show();Check(On().IsChecked==false&&Edit().Text=="41","reopen preserves custom FPS with animation off");
        SaveImageClone(win,"settings-orbit.png");
        On().IsChecked=true;Click("保存设置");StepLoop(150);
        Check(desktop.Icons.Playing==Motion.Enabled&&desktop.Icons.Fps==41,"same-skin changes after save reach the desktop");
        var one=TaskAt(0) with{Start=now};
        var unread=TaskAt(9,Phase.Completed,false) with{End=now-200};
        void Change(params Chat[] chats){tracker.Apply(Snap(chats,Clock.Now));live.Refresh();StepLoop(120);}
        Change(unread);
        var wait=Stopwatch.StartNew();
        while(desktop.Moving&&wait.ElapsedMilliseconds<2000)StepLoop(20);
        Console.WriteLine($"Unread only={tracker.ResultsOnly}, mode={live.PanelMode}, playing={desktop.Icons.Playing}, opacity={desktop.Logo.Opacity}, bounds={desktop.Outline}, badge height={desktop.BadgeHeight}, moving={desktop.Moving}");
        Check(!desktop.Icons.Playing&&desktop.Logo.Opacity==0&&desktop.Outline.Height==40,"unread-only handle contains just the number");
        Change(one,unread);live.SwitchPin();StepLoop(120);
        Check(desktop.Open&&desktop.Icons.Playing==Motion.Enabled,"pinned title animates with a running task");
        Change(one with{Question="check",QuestionTime=now});
        Check(tracker.Running.Count==0&&!desktop.Icons.Running&&desktop.Icons.Playing==Motion.Enabled&&
            Nodes<StatusGlyph>(desktop).Any(g=>g.State==Signal.Input&&g.IsVisible),
            "a pending-only drawer animates its request but the title rests");
        Change(one with{Turn="new"});
        Check(desktop.Icons.Playing==Motion.Enabled,"new task restarts the pinned title animation");
        Change();StepLoop(220);
        Check(!live.PanelVisible&&!desktop.Icons.Playing,"empty desktop releases its clock and hides");
        opt.Palette=SkinKind.Carbon;
        win=Show();SaveImageClone(win,"settings-carbon.png");Click("取消");StepLoop(80);
    }
    private static void RecordHandles(List<DockSurface> docks,Func<DockSurface,double,double,double,BitmapSource> capture)
    {
        var frames=new List<(BitmapSource image,double ms)>();
        var watch=Stopwatch.StartNew();
        double last=0;
        while(watch.Elapsed.TotalSeconds<3.2)
        {
            var visual=new DrawingVisual();
            double stamp=watch.Elapsed.TotalMilliseconds;
            using(var dc=visual.RenderOpen())
            {
                dc.DrawRectangle(Skin.ColorOf("#E1E7F0"),null,new Rect(0,0,68*docks.Count,116));
                for(int i=0;i<docks.Count;i++)dc.DrawImage(capture(docks[i],68,116,2),new Rect(i*68,0,68,116));
            }
            var bitmap=new RenderTargetBitmap(136*docks.Count,232,192,192,PixelFormats.Pbgra32);
            bitmap.Render(visual);bitmap.Freeze();
            if(frames.Count>0)frames[^1]=(frames[^1].image,stamp-last);
            frames.Add((bitmap,50));last=stamp;
            StepLoop(Math.Max(8,50-(int)(watch.Elapsed.TotalMilliseconds-stamp)));
        }
        SaveAnimation(frames,"icons-150.gif");
    }
}
