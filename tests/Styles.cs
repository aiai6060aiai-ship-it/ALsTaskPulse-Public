// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static Window ParkSettings(Application app)
    {
        // These tests drive the WPF controls directly. Keep the fixture clear
        // of the user's pointer throughout the open, fold and replay checks.
        var dialog=app.Windows.Cast<Window>().Single(w=>w.IsVisible&&w.Title.Contains("设置 ·"));
        dialog.Topmost=false;dialog.ShowInTaskbar=false;
        dialog.Left=SystemParameters.VirtualScreenLeft-dialog.Width-32;
        return dialog;
    }
    private static void AppearanceMigration()
    {
        int[] retired=[2,3,15,21,34,35,37,38,39,40,41,112,113];
        var supported=Enumerable.Range(1,113).Except(retired).ToArray();
        Check(SkinCatalog.All.Select(p=>(int)p).SequenceEqual(supported)&&
            (int)SkinKind.Lion==18&&(int)SkinKind.Ghost==20&&(int)SkinKind.SwordPact==36&&
            (int)SkinKind.WingedHeart==22&&(int)SkinKind.HeartRocket==23&&(int)SkinKind.LoveLetter==24&&
            (int)SkinKind.WingedAce==25&&(int)SkinKind.CrownWax==26&&(int)SkinKind.GemMole==69&&
            (int)SkinKind.CitrusBus==70&&(int)SkinKind.Spacewalk==94&&(int)SkinKind.LightGlass==111&&
            Enum.GetValues<MotionPreset>().Select(m=>(int)m).SequenceEqual(new[]{1,3,4,15,16,61,64,75,89}),
            "retired IDs are absent and all remaining persisted IDs are stable");
            var fresh=new SkinSelection(new Settings());
            Check(fresh.Count==100&&fresh.Deleted.Count==0&&fresh.PermanentlyDeleted!.Count==0,
                "a fresh install has exactly 100 skins and an empty trash");
            foreach(var id in retired)
            {
                var oldId=(SkinKind)id;
                var migrated=new Settings{Palette=oldId,DeletedSkins=[oldId,SkinKind.Cloud],
                    PermanentlyDeletedSkins=[oldId,SkinKind.Silver]};
                migrated.Validate();
                var selection=new SkinSelection(migrated);
                selection.Select(oldId);
                Check(selection.Count==98&&selection.Selected==SkinKind.Robot&&!selection.IsAvailable(oldId)&&
                    migrated.Palette==SkinKind.Robot&&migrated.DeletedSkins!.SetEquals([SkinKind.Cloud])&&
                    migrated.PermanentlyDeletedSkins!.SetEquals([SkinKind.Silver]),
                    $"retired ID {id} cannot be selected or counted twice after an upgrade");
            }
            var previous=new Settings{Palette=SkinKind.LightGlass,DeletedSkins=[SkinKind.FoxBard],
                PermanentlyDeletedSkins=retired.Select(i=>(SkinKind)i).ToHashSet()};
            previous.Validate();
            Check(previous.PermanentlyDeletedSkins==null&&previous.Palette==SkinKind.LightGlass&&
                previous.DeletedSkins!.SetEquals([SkinKind.FoxBard])&&new SkinSelection(previous).Count==99,
                "valid high IDs and recoverable choices survive upgrade");
        var legacy=JsonSerializer.Deserialize<Settings>("""{"Pinned":false,"Rows":4,"Dark":true,"Aliases":{"sample":"测试"}}""")!;
        legacy.Validate();
        var saved=JsonSerializer.SerializeToElement(legacy);
        Check(legacy.Palette==SkinKind.Cloud&&legacy.Animation==MotionPreset.Silk&&legacy.Rate==1&&
            !legacy.Pinned&&legacy.Label(TaskAt(3) with{Id="sample"})=="工作台提醒"&&
            !saved.TryGetProperty("Aliases",out _)&&!saved.TryGetProperty("Dark",out _)&&
            saved.GetProperty("Animation").GetInt32()==1&&saved.GetProperty("Palette").GetInt32()==1,
            "old aliases and brightness are ignored while pin mode and default theme survive migration");
        foreach(int palette in Enumerable.Range(0,114))
        foreach(int motion in new[]{0,1,3,4,15,16})
        {
            var raw=JsonSerializer.Serialize(new{Palette=palette,Animation=motion,Dark=false,AnimationSpeed=1.25,
                IconFrameRate=120,Seconds=30,Listen=true,Left=true,Pinned=false});
            var options=JsonSerializer.Deserialize<Settings>(raw)!;
            options.Validate();
            var read=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(options))!;
            Check((int)read.Palette==(supported.Contains(palette)?palette:1)&&(int)read.Animation==Math.Max(1,motion)&&
                read.Rate==1.25&&read.IconFps==120&&read.Seconds==30&&read.Listen&&read.Left&&!read.Pinned,
                $"saved palette {palette} and motion {motion} migrate independently and retain other preferences");
        }
        legacy.Animation=(MotionPreset)2;legacy.Palette=(SkinKind)999;legacy.AnimationSpeed=42;legacy.Validate();
        Check(legacy.Animation==MotionPreset.Silk&&legacy.Palette==SkinKind.Cloud&&legacy.Rate==2,
            "unsupported presets are not selectable or loaded");
        legacy.SetRate(-1);Check(legacy.Rate==.25,"minimum speed enforced");
    }
    private static void StyleChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model();var opt=t.Options;opt.Left=true;opt.Pinned=false;opt.Position=AwayFromPointer(opt);opt.Rows=3;
        var stage=StudioTasks();
        var running=new[]{stage[0],stage[1],TaskAt(6) with{Name="校对目录页",Project="开发者手册",Start=now-155000},
            TaskAt(7) with{Name="整理会议纪要",Project="团队日历",Start=now-124000},
            TaskAt(8) with{Name="检查页面布局",Project="每周简报",Start=now-39000}};
        var done=stage[3] with{End=now-45000};
        using var overlay=new Overlay(t,Skin.From(opt));
        void Apply(params Chat[] list){t.Apply(Snap([..list,done],Clock.Now));overlay.Refresh();}
        int changes=0;
        var dialogs=new Dialogs(t,new()){Apply=()=>{changes++;overlay.Theme(Skin.From(opt));},Status=()=>"已连接本机 Codex"};
        void Pump(int ms)
        {
            var loop=new DispatcherFrame();
            var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromMilliseconds(ms)};
            timer.Tick+=(_,_)=>{timer.Stop();loop.Continue=false;};timer.Start();Dispatcher.PushFrame(loop);
        }
        Apply(running);Pump(260);
        var win=app.Windows.OfType<Flyout>().Single();
        // This fixture opens and folds the drawer programmatically. A real
        // pointer crossing it during a fold would also schedule auto-hide.
        IsolateSyntheticHover(win);
        var surface=Nodes<DockSurface>(win).Single();
        void Wait(bool opening=false)
        {
            Pump(25);
            var timer=Stopwatch.StartNew();
            // Reveal posts its first update below the priority of the pump timer.
            bool Pending()=>surface.Moving||(opening&&overlay.PanelMode!="drawer");
            while(Pending()&&timer.ElapsedMilliseconds<5200)Pump(11);
            if(Pending())throw new TimeoutException($"Style transition did not settle: {overlay.PanelMode}, moving={surface.Moving}");
            Pump(30);
        }
        Window SettingsWindow()
        {
            dialogs.Settings();
            var dialog=ParkSettings(app);
            Pump((int)(240/opt.Rate)+30);
            return dialog;
        }
        Slider Rate(Window w)=>Nodes<Slider>(w).Single(x=>System.Windows.Automation.AutomationProperties.GetName(x)=="动画速率");
        void Click(Button button)=>button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        void ClickLabel(Window w,string text)=>Click(Nodes<Button>(w).First(x=>Nodes<TextBlock>(x).Any(c=>c.Text==text)));
        void Toggle()=>Click(Nodes<Button>(win).Single(x=>Equals(x.ToolTip,"展开或收起运行任务")));
        bool Inside(Button button)
        {
            var pt=button.TranslatePoint(new Point(17,22),win);
            return win.InputHitTest(pt) is DependencyObject hit&&(hit==button||button.IsAncestorOf(hit));
        }
        var dialog=SettingsWindow();
        SaveImageClone(dialog,"settings-151.png");
        var choices=Nodes<RadioButton>(dialog).ToArray();
        Check(!choices.Any(r=>r.GroupName is "动效" or "皮肤")&&
            Nodes<MotionField>(dialog).Single().Value.Selected==MotionPreset.Silk&&NamedButton(dialog,"管理动效").IsEnabled&&
            NamedButton(dialog,"管理皮肤").IsEnabled&&Nodes<TextBlock>(dialog).Any(l=>l.Text=="云瓷白"),
            "independent motion and skin pickers with Silk and Cloud by default");
        Check(!choices.Any(r=>r.GroupName=="原版明暗"||r.Content is "原版" or "原版 Q 弹" or "跟随系统" or "浅色" or "深色")&&
            !Nodes<TextBlock>(dialog).Any(l=>l.Text.Contains("原版")),"no retired options or brightness controls");
        ChooseMotion(dialog,"D 层叠涟漪");ChooseSkin(dialog,"雾银刻度");
        Rate(dialog).Value=1.6;ClickLabel(dialog,"取消");Pump(55);
        Check(changes==0&&opt.Animation==MotionPreset.Silk&&opt.Palette==SkinKind.Cloud&&opt.Rate==1,"cancel leaves all three preferences unchanged");
        var expected=new[]{("A 柔滑舒展","云瓷白",MotionPreset.Silk,SkinKind.Cloud,1.35),
            ("C 果冻回弹","炭黑时计",MotionPreset.Jelly,SkinKind.Carbon,1.0),
            ("D 层叠涟漪","雾银刻度",MotionPreset.Ripple,SkinKind.Silver,.8),
            ("A 柔滑舒展","晴空助手",MotionPreset.Silk,SkinKind.Robot,1.25),
            ("O 像素拼合","星环漫游",MotionPreset.Pixel,SkinKind.Orbit,1.2),
            ("C 果冻回弹","雾银刻度",MotionPreset.Jelly,SkinKind.Silver,1.15),
            ("P 弧面收放","炭黑时计",MotionPreset.Funnel,SkinKind.Carbon,1.1),
            ("A 柔滑舒展","芒果速递",MotionPreset.Silk,SkinKind.Mango,1.05),
            ("O 像素拼合","薄荷流沙",MotionPreset.Pixel,SkinKind.Sand,1.25),
            ("P 弧面收放","绯色唱片",MotionPreset.Funnel,SkinKind.Vinyl,1.15),
            ("O 像素拼合","飞翼心跳",MotionPreset.Pixel,SkinKind.WingedHeart,1.0),
            ("A 柔滑舒展","心动火箭",MotionPreset.Silk,SkinKind.HeartRocket,1.0),
            ("P 弧面收放","怦然来信",MotionPreset.Funnel,SkinKind.LoveLetter,1.0),
            ("D 层叠涟漪","黑桃飞翼",MotionPreset.Ripple,SkinKind.WingedAce,.8),
            ("A 柔滑舒展","松林列车",MotionPreset.Silk,SkinKind.ForestTrain,1),
            ("C 果冻回弹","流光沙漏",MotionPreset.Jelly,SkinKind.LightGlass,1.1),
            ("BI 斜弧舒展","赤羽骑士",MotionPreset.ArcLift,SkinKind.Knight,1.2),
            ("BL 悬面回正","赤羽骑士",MotionPreset.GlidePlane,SkinKind.Knight,1.0),
            ("BW 脉线舒展","赤羽骑士",MotionPreset.PulseBanner,SkinKind.Knight,1.15),
            ("CK 横旋展页","飞翼心跳",MotionPreset.QuarterTurn,SkinKind.WingedHeart,.8)};
        Image Snapshot(double width,double height)
        {
            var target=new RenderTargetBitmap((int)Math.Ceiling(win.ActualWidth*2),(int)Math.Ceiling(win.ActualHeight*2),192,192,PixelFormats.Pbgra32);
            target.Render(win);
            var box=surface.Outline;
            var origin=surface.TranslatePoint(box.TopLeft,win);
            double x=origin.X+(box.Width-width)/2,y=origin.Y+(box.Height-height)/2;
            var cropped=new DrawingVisual();
            using(var dc=cropped.RenderOpen())dc.DrawImage(target,new Rect(-x,-y,win.ActualWidth,win.ActualHeight));
            var shot=new RenderTargetBitmap((int)width*2,(int)height*2,192,192,PixelFormats.Pbgra32);
            shot.Render(cropped);
            return new Image{Source=shot,Width=width,Height=height,Stretch=Stretch.None};
        }
        var panels=Skin.Line();var bars=Skin.Line();
        void ClearPointer()
        {
            // A real hover intentionally keeps the drawer open. The user may
            // have moved across the monitor since the previous style check.
            var work=Desktop.ScreenFor(opt).WorkingArea;
            opt.Left=System.Windows.Forms.Cursor.Position.X>=work.Left+work.Width/2;
            opt.Position=AwayFromPointer(opt);
        }
        void AutoHide()
        {
            if(win.IsMouseOver||overlay.Hovering(System.Windows.Forms.Cursor.Position))
            {
                Console.WriteLine("Moving the test drawer clear of an active hover");
                ClearPointer();overlay.Refresh(true);Pump(80);
            }
            overlay.Poll(Clock.Now+5000);Wait();
            Console.WriteLine($"After leave: mode={overlay.PanelMode}, width={surface.Outline.Width}, moving={surface.Moving}, hover={win.IsMouseOver}");
        }
        foreach(var (preset,palette,mode,kind,speed) in expected)
        {
            ClearPointer();
            dialog=SettingsWindow();
            ChooseMotion(dialog,preset);ChooseSkin(dialog,palette);
            var rate=Rate(dialog);
            rate.Value=.25;
            Click(Nodes<Button>(dialog).Single(v=>Equals(v.ToolTip,"恢复 1.00 倍速")));
            var sample=Nodes<DockSurface>(dialog).Single();
            Check(rate.Value==1&&rate.Minimum==.25&&rate.Maximum==2&&rate.TickFrequency==.05&&
                sample.Palette==kind&&sample.Preset==mode,$"{kind}: speed range, reset and preview mapping");
            rate.Value=speed;ClickLabel(dialog,"保存设置");Wait();
            Check(opt.Palette==kind&&opt.Animation==mode&&opt.Rate==speed&&Motion.Rate==speed&&opt.Seconds==5,$"{mode}: save applies live without altering timers");
            var read=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(opt))!;read.Validate();
            Check(read.Palette==kind&&read.Animation==mode&&read.Rate==speed,$"{kind}: serialized settings round trip");
            Check(overlay.PanelMode=="handle"&&surface.Outline.Width==BadgeWidth(surface),$"{kind}: new badge shown while idle");
            SaveImageClone(win,$"handle-{kind}.png");
            if(kind>=SkinKind.Mango)bars.Children.Add(Snapshot(78,120));
            overlay.Reveal();Pump((int)(68/speed));
            if(Motion.Enabled&&surface.Moving)
            {
                double y=surface.Outline.Height;
                Console.WriteLine($"{mode} at sample: {surface.Outline.Width:F1} x {y:F1} DIP");
                SaveImageClone(win,$"transition-{kind}.png");
            }
            Wait(opening:true);
            Check(overlay.PanelMode=="drawer"&&surface.Outline.Width==300&&surface.Outline.Height==395&&
                Nodes<Button>(win).Where(v=>v.Tag is string or Notice).All(Inside),$"{kind}: open drawer retains live row and unread hit areas");
            SaveImageClone(win,$"drawer-{kind}.png");
            if(kind>=SkinKind.Mango)panels.Children.Add(Snapshot(352,448));
            Toggle();Pump(52);double start=surface.DisplayHeight;Toggle();
            bool continuous=Math.Abs(start-surface.DisplayHeight)<.001;
            Pump(60);Toggle();Wait();
            int hitRows=Nodes<Button>(win).Count(v=>v.Tag is string&&Inside(v));
            Check((continuous||!Motion.Enabled)&&surface.DisplayHeight==503&&hitRows==5,
                $"{mode}: reversals settle on all five clickable rows ({overlay.PanelMode}, {surface.DisplayHeight}, {hitRows}, continuous={continuous})");
            Apply([..running,TaskAt(9)]);Wait();
            hitRows=Nodes<Button>(win).Count(v=>v.Tag is string&&Inside(v));
            Check(surface.DisplayHeight==557&&hitRows==6,$"{mode}: insert at top ({overlay.PanelMode}, {surface.DisplayHeight}, {hitRows})");
            Apply(running);Wait();Toggle();Wait();
            Check(surface.DisplayHeight==395&&Nodes<Button>(win).Count(v=>v.Tag is string&&Inside(v))==3,$"{mode}: remove and fold");
            dialog=SettingsWindow();SaveImageClone(dialog,$"settings-{kind}.png");
            Check(Nodes<MotionField>(dialog).Single().Value.Selected==mode&&Nodes<TextBlock>(dialog).Any(l=>l.Text==palette)&&Math.Abs(Rate(dialog).Value-speed)<.001,$"{kind}: reopen settings restores choice");
            ClickLabel(dialog,"取消");AutoHide();
            Check(overlay.PanelMode=="handle"&&surface.Outline.Width==BadgeWidth(surface)&&!surface.Moving,$"{mode}: return to the original handle size");
        }
        SaveImage(panels,"skin-windows.png");SaveImage(bars,"handle-windows.png");
        long OpenRipple(double speed)
        {
            opt.Palette=SkinKind.Cloud;opt.Animation=MotionPreset.Ripple;opt.SetRate(speed);
            overlay.Theme(Skin.From(opt));Wait();
            var clock=Stopwatch.StartNew();
            overlay.Reveal();
            bool staggered=false;
            do
            {
                Pump(10);
                var rows=Nodes<Views.LiveRow>(win).ToArray();
                if(rows.Length==3&&rows[0].Opacity>rows[2].Opacity+.2)staggered=true;
                // Reveal posts to DispatcherPriority.Input. A 10 ms timer can
                // finish before that first callback under load.
            } while((overlay.PanelMode!="drawer"||surface.Moving)&&clock.ElapsedMilliseconds<5200);
            long elapsed=clock.ElapsedMilliseconds;
            Console.WriteLine($"Ripple {speed:F2}x in {elapsed} ms: {overlay.PanelMode}, moving={surface.Moving}, height={surface.DisplayHeight}, staggered={staggered}, rows={string.Join(",",Nodes<Views.LiveRow>(win).Select(r=>$"{r.Opacity:F2}/{Inside(r)}"))}, icon frames={surface.Icons.FrameCount}");
            Check(overlay.PanelMode=="drawer"&&!surface.Moving&&surface.DisplayHeight==395&&
                (staggered||!Motion.Enabled)&&Nodes<Views.LiveRow>(win).All(r=>r.Opacity==1&&Inside(r)),
                $"Cloud + Ripple at {speed:F2}x: staggered reveal and live rows");
            AutoHide();
            return elapsed;
        }
        var slow=OpenRipple(.25);var fast=OpenRipple(2);
        Console.WriteLine($"Ripple open at 0.25x / 2.00x: {slow} / {fast} ms");
        Check(!Motion.Enabled||slow>fast*3,"rate alters real animation duration");
        dialog=SettingsWindow();ChooseSkin(dialog,"云瓷白");ChooseMotion(dialog,"A 柔滑舒展");
        Rate(dialog).Value=1;
        ClickLabel(dialog,"保存设置");Wait();
        Check(changes==expected.Length+1&&opt.Rate==1&&opt.Animation==MotionPreset.Silk&&opt.Palette==SkinKind.Cloud,"restore default motion, rate and skin");
        foreach(var mode in Enum.GetValues<MotionPreset>())
        {
            var w=new DockSpring();var h=new DockSpring();var rows=new DockSpring();
            w.Aim(true,true);h.Aim(true,true);rows.Aim(108,true,mode==MotionPreset.Jelly?17:10);
            w.Advance(.08,mode,Axis.Width);h.Advance(.08,mode,Axis.Height);
            double peak=0;
            for(int i=0;i<280;i++){rows.Advance(1d/240,mode);peak=Math.Max(peak,rows.Position);}
            Console.WriteLine($"{mode}: width {w.Position:F3}, height {h.Position:F3} @80ms, row peak {peak:F2}");
            Check(!rows.Moving&&rows.Position==108&&(mode switch
            {
                MotionPreset.Silk=>w.Position>h.Position+.25&&peak<=108,
                MotionPreset.Jelly=>peak>121&&w.Position>h.Position,
                MotionPreset.Ripple=>h.Position>w.Position&&peak>108,
                MotionPreset.Pixel=>w.Position is >.21 and <.26&&w.Position==h.Position&&peak is >=108 and <109,
                MotionPreset.Funnel=>w.Position is >.18 and <.21&&w.Position==h.Position&&peak is >110 and <114,
                MotionPreset.ArcLift=>w.Position is >.119 and <.121&&w.Position==h.Position&&peak==108,
                MotionPreset.GlidePlane=>w.Position is >.111 and <.113&&w.Position==h.Position&&peak is >=108 and <108.1,
                MotionPreset.PulseBanner=>w.Position is >.098 and <.100&&w.Position==h.Position&&peak==108,
                MotionPreset.QuarterTurn=>w.Position is >.092 and <.093&&w.Position==h.Position&&peak==108,
                _=>false
            }),$"{mode}: intended timing and overshoot");
        }
        Console.WriteLine($"Total {passed}");
    }
}
