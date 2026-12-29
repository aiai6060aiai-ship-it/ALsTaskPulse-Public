// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

internal static partial class Program
{
    private static void PreviewChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var m=Model();var opt=m.Options;
        opt.Animation=MotionPreset.Silk;opt.Palette=SkinKind.Cloud;opt.Pinned=false;opt.Left=false;
        m.Apply(Snap([TaskAt(4),TaskAt(5,Phase.Completed,false)]));
        var saved=JsonSerializer.Serialize(opt);
        var journal=JsonSerializer.Serialize(m.Log);
        int applied=0;
        var dialogs=new Dialogs(m,new()){Apply=()=>applied++,Status=()=>"已连接本机 Codex"};
        Window Settings()
        {
            dialogs.Settings();
            var sample=ParkSettings(app);
            StepLoop(310);
            return sample;
        }
        var win=Settings();
        LivePreview preview=Nodes<LivePreview>(win).Single();
        DockSurface dock=Nodes<DockSurface>(preview).Single();
        void Choose(string title)
        {
            // Exercise the production handoff in the same composition tick. The
            // window itself pumps frames and is exercised in GalleryChecks.
            if(SkinCatalog.All.Any(k=>k.Name()==title))
            {
                var picker=Nodes<SkinField>(win).Single();
                var draft=new SkinSelection(picker.Value);
                draft.Select(SkinCatalog.All.Single(k=>k.Name()==title));
                picker.Accept(draft);
            }
            else if(MotionSelection.All.Any(m=>m.Name()==title))
            {
                var picker=Nodes<MotionField>(win).Single();
                picker.Accept(new(MotionSelection.All.Single(m=>m.Name()==title),picker.Value.Deleted));
            }
            else Nodes<RadioButton>(win).Single(x=>Equals(x.Content,title)).IsChecked=true;
        }
        void Click(string title)=>Nodes<Button>(win).Single(x=>Equals(AutomationProperties.GetName(x),title))
            .RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        var rate=Nodes<Slider>(win).Single(x=>AutomationProperties.GetName(x)=="动画速率");
        void Settle()
        {
            var watch=Stopwatch.StartNew();
            while(preview.Playing&&watch.ElapsedMilliseconds<6200)StepLoop(10);
            StepLoop(50);
            if(preview.Playing)throw new TimeoutException("Sample did not stop");
        }
        SaveImageClone(win,"settings-live.png");
        Check(dock.Open&&!preview.Playing&&dock.Preset==MotionPreset.Silk&&dock.Palette==SkinKind.Cloud&&dock.Rate==1&&
            dock.DisplayHeight==341&&preview.Count==3&&!app.Windows.OfType<Flyout>().Any(),"preview uses saved choices and a sample panel inside settings");
        Check(!dock.IsHitTestVisible&&win.ActualWidth<=SystemParameters.WorkArea.Width&&win.ActualHeight<=SystemParameters.WorkArea.Height,
            "sample cannot trigger task actions, settings fit work area");
        Click("图标入场");
        Check(!dock.Open&&(!Motion.Enabled||dock.Moving&&dock.Outline.Left>dock.Width+9),
            "entry demo starts beyond the clipped screen without playing the drawer collapse");
        StepLoop(95);
        var entry=dock.Outline;
        rate.Value=1.25;Choose("雾银刻度");
        Check(dock.Outline==entry&&dock.Rate==1.25&&dock.Palette==SkinKind.Silver,
            "badge recolors and retimes without restarting its entrance");
        Choose("屏幕左侧");Click("图标入场");
        Check(!Motion.Enabled||dock.Outline.Right< -9,"replay mirrors to the selected edge");
        Choose("屏幕右侧");rate.Value=1;Click("图标入场");
        StepLoop(510);SaveImageClone(win,"settings-entry.png");
        Settle();
        Console.WriteLine($"After entry: open {dock.Open}, height {dock.DisplayHeight}, count {preview.Count}, disposed {preview.Disposed}");
        Check(!preview.Disposed&&dock.Open&&dock.DisplayHeight==341&&preview.Count==3,"entry preview returns to the original task list");
        Choose("云瓷白");
        var toast=Nodes<ToastSurface>(preview).Single();
        Click("完成通知");
        Check(!Motion.Enabled||toast.Outline.Left>=toast.Width&&((FrameworkElement)toast.Parent).Clip!=null,
            "the whole notification starts outside the preview and is clipped to the simulated screen");
        StepLoop(75);
        Check(toast.Open&&toast.Preset==MotionPreset.Silk&&toast.Palette==SkinKind.Cloud&&!toast.IsHitTestVisible&&
            !app.Windows.OfType<Flyout>().Any(),"completion preview uses a non-interactive card inside settings");
        var motion=(toast.Progress,toast.Velocity);
        Choose("炭黑时计");Choose("D 层叠涟漪");rate.Value=1.55;
        Check(toast.Preset==MotionPreset.Ripple&&toast.Palette==SkinKind.Carbon&&toast.Rate==1.55&&
            motion==(toast.Progress,toast.Velocity)&&Motion.Rate==1,"notification preview restyles and retimes in place");
        Choose("云瓷白");Choose("A 柔滑舒展");rate.Value=1;
        StepLoop(620);
        SaveImageClone(win,"settings-toast.png");
        var at=toast.TranslatePoint(new Point(),preview);
        var end=dock.TranslatePoint(dock.Outline.BottomRight,preview);
        Check(toast.Open&&toast.Opacity==1&&at.Y>end.Y&&at.Y+toast.ActualHeight<=preview.ActualHeight,
            "card fits below the sample without covering the unread result");
        Settle();
        Check(!toast.Open&&toast.Outline.Left>=toast.Width&&!toast.Listening&&dock.Open,"notification demonstration returns outside the clipped stage");
        rate.Value=1.25;
        Check(!Motion.Enabled||toast.Open&&dock.Open,"speed changes replay the last notification demonstration");
        Click("贴边开合");rate.Value=1;Settle();
        Choose("炭黑时计");
        Check(dock.Palette==SkinKind.Carbon&&!preview.Playing,"palette updates on selection before saving");
        Choose("C 果冻回弹");
        Check(dock.Preset==MotionPreset.Jelly&&(!Motion.Enabled||!dock.Open&&dock.Moving),"curve selection plays a full dock demonstration");
        StepLoop(42);
        double p=dock.Progress,v=dock.Velocity;
        for(int i=5;i<=40;i++)rate.Value=i/20d;
        Check(dock.Rate==2&&p==dock.Progress&&v==dock.Velocity&&Motion.Rate==1,"36 speed values keep the running trajectory and leave global clocks alone");
        Choose("雾银刻度");
        Check(dock.Palette==SkinKind.Silver&&p==dock.Progress&&v==dock.Velocity,"recoloring preserves the current edge position and velocity");
        Choose("D 层叠涟漪");
        Check(dock.Preset==MotionPreset.Ripple&&p==dock.Progress&&v==dock.Velocity,"changing preset in flight keeps momentum");
        Settle();
        Check(dock.Open&&dock.Progress==1&&dock.Outline.Width==300,"automatic return to open panel");
        rate.Value=.25;StepLoop(115);
        Check(dock.Rate==.25&&(!Motion.Enabled||dock.Progress is >0 and <1),"dragging speed at rest starts a replay at the selected speed");
        Click("恢复 1.00 倍速");Settle();
        Check(dock.Rate==1&&rate.Value==1&&dock.Open,"reset immediately restores normal playback");
        Click("列表收放");StepLoop(55);
        var h=dock.DisplayHeight;double speed=dock.HeightVelocity;
        Choose("炭黑时计");
        Check((!Motion.Enabled||h>341&&speed!=0)&&Math.Abs(h-dock.DisplayHeight)<.001&&speed==dock.HeightVelocity,
            "changing skin retains live height and velocity during a fold");
        Settle();
        Check(dock.DisplayHeight==341&&preview.Count==3,"list unfolds and folds back in the sample");
        SaveImageClone(win,"settings-switched.png");
        Click("任务增减");StepLoop(55);
        h=dock.DisplayHeight;Choose("云瓷白");
        Check(preview.Count==2&&dock.DisplayHeight==h&&(!Motion.Enabled||h<341),"temporary task removal moves rows without a jump when restyled");
        Settle();
        Check(preview.Count==3&&dock.DisplayHeight==341,"sample task returns at the end");
        Click("贴边开合");StepLoop(56);Click("任务增减");StepLoop(45);Click("列表收放");StepLoop(55);Click("贴边开合");
        Settle();
        Check(dock.Open&&preview.Count==3&&dock.DisplayHeight==341&&!dock.Moving,"rapidly switching demonstrations restores one stable sample");
        Choose("炭黑时计");Choose("屏幕左侧");
        Check(dock.Palette==SkinKind.Carbon&&dock.Preset==MotionPreset.Ripple&&dock.Rate==1,"dark skin and dock side are previewable");
        Choose("屏幕右侧");Choose("云瓷白");Settle();
        foreach(var (name,mode) in new[]{("O 像素拼合",MotionPreset.Pixel),("P 弧面收放",MotionPreset.Funnel)})
        {
            Choose(name);
            Check(dock.Preset==mode&&toast.Preset==mode&&(!Motion.Enabled||dock.Moving&&!dock.Open),
                $"{mode}: setting reaches dock and notification preview before saving");
            Settle();
            if(mode==MotionPreset.Funnel)SaveImageClone(win,"settings-op.png");
            Click("列表收放");
            bool sawRow=false;
            var elapsed=Stopwatch.StartNew();
            while(dock.Sizing&&elapsed.ElapsedMilliseconds<1000)
            {
                StepLoop(12);
                sawRow|=Nodes<Views.LiveRow>(dock).Any(row=>mode==MotionPreset.Pixel?
                    row.Clip is System.Windows.Media.StreamGeometry:row.RenderTransform is System.Windows.Media.MatrixTransform);
            }
            Settle();
            Check((!Motion.Enabled||sawRow)&&Nodes<Views.LiveRow>(dock).All(row=>row.Clip==null&&row.Opacity==1&&
                row.RenderTransform is System.Windows.Media.TranslateTransform),$"{mode}: partial rows use the chosen effect and recover their live targets");
            Click("任务增减");StepLoop(60);Click("贴边开合");Settle();
            Check(dock.Open&&dock.DisplayHeight==341&&preview.Count==3&&!dock.Moving,$"{mode}: task change interrupted by dock replay restores sample");
        }
        Check(saved==JsonSerializer.Serialize(opt)&&journal==JsonSerializer.Serialize(m.Log)&&m.Running.Count==1&&m.Unread.Count==1&&applied==0,
            "preview leaves settings, tracked tasks, and unread journal unchanged");
        Click("取消");StepLoop(90);
        Check(preview.Disposed&&!preview.Playing&&!win.IsVisible&&applied==0&&saved==JsonSerializer.Serialize(opt),
            "cancel disposes the active render callback and discards edits");
        win=Settings();preview=Nodes<LivePreview>(win).Single();dock=Nodes<DockSurface>(preview).Single();
        Check(dock.Preset==MotionPreset.Silk&&dock.Palette==SkinKind.Cloud&&dock.Rate==1,"reopen uses saved preferences");
        Click("贴边开合");StepLoop(95);Click("完成通知");StepLoop(95);Click("图标入场");StepLoop(65);dialogs.Close();StepLoop(400);
        Check(preview.Disposed&&!preview.Playing&&!Nodes<ToastSurface>(preview).Single().Listening&&app.Windows.Count==0&&applied==0,
            "close mid-playback leaves no timer or extra window");
        Console.WriteLine("Total "+passed);
    }
}
