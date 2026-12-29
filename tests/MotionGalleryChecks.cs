// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static MotionGallery MotionWindow(Window? owner=null)
    {
        if(owner!=null)InvokeButton(owner,"管理动效");
        var window=Application.Current.Windows.OfType<MotionGallery>().Single();
        window.Topmost=false;window.Left=SystemParameters.VirtualScreenLeft-window.Width-48;
        window.UpdateLayout();
        return window;
    }
    private static void ChooseMotion(Window settings,string name)
    {
        var window=MotionWindow(settings);
        InvokeButton(window,name);InvokeButton(window,"确定");
    }
    private static void MotionGalleryChecks(bool record)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var tracker=Model();var options=tracker.Options;
        options.Palette=SkinKind.Calico;options.Left=true;options.IconFps=37;options.DeletedSkins=[SkinKind.Robot];
        options.PermanentlyDeletedSkins=[SkinKind.Honey];
        var baseline=JsonSerializer.Serialize(options);
        var log=JsonSerializer.Serialize(tracker.Log);
        var dialogs=new Dialogs(tracker,new());
        int submits=0;dialogs.Apply=()=>submits++;
        var broken=new Settings{Animation=(MotionPreset)2,DeletedMotions=[(MotionPreset)0,MotionPreset.Silk,(MotionPreset)88]};
        broken.Validate();
        Check(broken.Animation==MotionPreset.Jelly&&broken.DeletedMotions!.SetEquals([MotionPreset.Silk]),"removed legacy and invalid IDs cannot become active");
        broken.Animation=MotionPreset.Funnel;broken.DeletedMotions=[..MotionSelection.All];broken.Validate();
        int total=MotionSelection.All.Length;
        Check(broken.DeletedMotions?.Count==total-1&&!broken.DeletedMotions.Contains(broken.Animation),"a damaged list of removed presets retains a valid choice");
        dialogs.Motions();dialogs.Motions();
        var g=MotionWindow();
        StepLoop(180);
        int Count()=>Nodes<Button>(g).Count(b=>b.Tag is MotionPreset);
        LivePreview Sample()=>Nodes<LivePreview>(g).Single();
        DockSurface Panel()=>Nodes<DockSurface>(g).Single();
        void Press(string name)=>InvokeButton(g,name);
        void Settle()
        {
            var watch=System.Diagnostics.Stopwatch.StartNew();
            while(Sample().Playing&&watch.ElapsedMilliseconds<6000)StepLoop(15);
            if(Sample().Playing||!Panel().Open)throw new Exception("preview did not return to expanded state");
        }
        Check(total==9&&Count()==total&&Nodes<MotionDiagram>(g).Count()==total&&!Nodes<ComboBox>(g).Any()&&
            g.Width<=SystemParameters.WorkArea.Width&&g.Height<=SystemParameters.WorkArea.Height,"nine diagrams, no dropdown, one standalone editor");
        var controls=Nodes<Button>(g).Where(b=>b.Tag is MotionPreset||Equals(b.ToolTip,"应用更改")||Equals(b.ToolTip,"完成通知"));
        Check(controls.Count()==total+2&&controls.All(b=>{
            var p=b.TranslatePoint(new Point(b.ActualWidth,b.ActualHeight),g);
            return b.IsVisible&&p.X<=g.ActualWidth&&p.Y<=g.ActualHeight;
        }),"cards, preview controls and apply button fit the window");
        SaveImageClone(g,"motions-1618.png");
        System.Collections.Generic.List<(BitmapSource image,double ms)> frames=[];
        foreach(var mode in MotionSelection.All)
        {
            Press(mode.Name());
            Check(Panel().Preset==mode&&Nodes<ToastSurface>(g).Single().Preset==mode&&
                Panel().Palette==SkinKind.Calico&&Panel().Icons.Fps==37&&(!Motion.Enabled||Sample().Playing),
                mode+" starts a preview with the active skin and FPS");
            if(record&&Motion.Enabled)
            {
                var watch=System.Diagnostics.Stopwatch.StartNew();
                Nodes<MotionDiagram>(NamedButton(g,mode.Name())).Single().Play(1);
                while(watch.ElapsedMilliseconds<4500)
                {
                    var at=watch.Elapsed.TotalMilliseconds;
                    double scale=Math.Min(1,754/g.ActualWidth);
                    int width=(int)Math.Ceiling(g.ActualWidth*scale),height=(int)Math.Ceiling(g.ActualHeight*scale);
                    var bitmap=new RenderTargetBitmap(width,height,96*scale,96*scale,PixelFormats.Pbgra32);
                    var background=new DrawingVisual();
                    using(var dc=background.RenderOpen())
                        dc.DrawRectangle(Skin.ColorOf("#E5EBF5"),null,new Rect(0,0,width/scale,height/scale));
                    bitmap.Render(background);bitmap.Render(g);bitmap.Freeze();
                    if(!Sample().Playing&&at>660){frames.Add((bitmap,420));break;}
                    StepLoop(Math.Max(8,65-(int)(watch.Elapsed.TotalMilliseconds-at)));
                    frames.Add((bitmap,watch.Elapsed.TotalMilliseconds-at));
                }
            }
            Settle();
        }
        if(frames.Count>0)SaveAnimation(frames,"motions-161.gif");
        Press("经典");Check(Count()==3&&Panel().Preset==MotionPreset.QuarterTurn,"category browsing does not change the selection");
        Press("特效");Check(Count()==2,"pixel and funnel grouped under effects");
        Press("P 弧面收放");
        Press("一镜到底");
        Check(Count()==4&&new[]{"BI 斜弧舒展","BL 悬面回正","BW 脉线舒展","CK 横旋展页"}.All(n=>NamedButton(g,n).IsVisible),
            "all four continuous motion presets grouped together");
        Press("CK 横旋展页");StepLoop(100);
        Check(Panel().Preset==MotionPreset.QuarterTurn,"CK selected in continuous category");
        SaveImageClone(g,"motions-CK.png");
        Press("特效");Press("P 弧面收放");
        Press("全部");Press("1.5×");
        var speed=Nodes<MotionSpeed>(g).Single();
        Check(speed.Value==1.5&&Panel().Rate==1.5&&options.Rate==1,"quick rate changes affect preview only");
        speed.Value=.25;Check(Panel().Rate==.25,"minimum preview speed");
        speed.Value=2;Check(Panel().Rate==2,"maximum preview speed");
        Press("恢复 1.00 倍速");Settle();
        foreach(var action in new[]{"贴边开合","列表收放","任务增减","完成通知","图标入场"})
        {
            Press(action);Check(!Motion.Enabled||Sample().Playing,action+" plays");Settle();
        }
        Press("删除动效");Press("已删除");
        Check(!Nodes<Button>(g).Any(b=>Equals(b.ToolTip,"永久删除")),"permanent removal is limited to skins");
        Check(Count()==1&&Panel().Preset==MotionPreset.Funnel&&NamedButton(g,"恢复动效").IsEnabled,"preview a removed item in trash");
        StepLoop(60);SaveImageClone(g,"motions-deleted-161.png");
        Press("恢复动效");Check(Count()==0&&!NamedButton(g,"恢复动效").IsEnabled,"restored preset leaves the trash");
        Press("全部");Press("C 果冻回弹");Press("删除动效");Press("0.75×");
        var sample=Sample();Press("取消");
        Check(sample.Disposed&&!sample.Playing&&submits==0&&baseline==JsonSerializer.Serialize(options),"cancel releases clocks and discards edits");

        dialogs.Motions();g=MotionWindow();
        Press("C 果冻回弹");Press("删除动效");
        Check(Panel().Preset==MotionPreset.Silk,"removing a trial choice returns to the previous preset");
        Press("D 层叠涟漪");Press("1.5×");Press("应用更改");
        var store=new Store(Path.Combine(Dir,"motion-gallery"));
        store.Save("settings.json",options);store.Flush();
        var read=new Store(store.DirectoryPath).Load<Settings>("settings.json");read.Validate();
        Check(submits==1&&read.Animation==MotionPreset.Ripple&&read.DeletedMotions!.SetEquals([MotionPreset.Jelly])&&
            read.Rate==1.5&&read.Palette==SkinKind.Calico&&read.DeletedSkins!.SetEquals([SkinKind.Robot])&&
            read.PermanentlyDeletedSkins!.SetEquals([SkinKind.Honey])&&read.IconFps==37,
            "save and reopen preserves other appearance preferences");
        dialogs.Settings();var settings=ParkSettings(app);StepLoop(270);
        SaveImageClone(settings,"settings-161.png");
        Check(!Nodes<RadioButton>(settings).Any(r=>r.GroupName=="动效")&&Nodes<MotionField>(settings).Single().Value.Selected==MotionPreset.Ripple,
            "settings has one motion field showing the saved preset");
        ChooseSkin(settings,"赤羽骑士");
        g=MotionWindow(settings);
        Check(!settings.IsEnabled&&Count()==total-1&&Panel().Palette==SkinKind.Knight&&Panel().Rate==1.5,"nested preview uses pending skin and speed");
        Press("已删除");Press("恢复动效");Press("全部");Press("C 果冻回弹");Press("0.5×");Press("确定");
        var behind=Nodes<DockSurface>(settings).Single();
        Check(settings.IsEnabled&&behind.Preset==MotionPreset.Jelly&&behind.Rate==.5&&submits==1&&
            options.DeletedMotions!.Contains(MotionPreset.Jelly),"nested confirm stages motion, speed and restoration");
        InvokeButton(settings,"取消");
        Check(options.Animation==MotionPreset.Ripple&&options.Rate==1.5&&options.Palette==SkinKind.Calico&&
            options.DeletedMotions!.Contains(MotionPreset.Jelly)&&submits==1,"cancel settings discards both editors' drafts");
        dialogs.Settings();settings=ParkSettings(app);g=MotionWindow(settings);
        Press("已删除");Press("恢复动效");Press("全部");Press("C 果冻回弹");Press("0.75×");Press("确定");
        InvokeButton(settings,"保存设置");
        Check(submits==2&&options.DeletedMotions==null&&options.Animation==MotionPreset.Jelly&&options.Rate==.75,
            "confirmed settings retain restored preset and rate");
        dialogs.Motions();g=MotionWindow();
        for(int i=0;i<total-1;i++)Press("删除动效");
        Check(Count()==1&&!NamedButton(g,"删除动效").IsEnabled,"last usable preset protected");
        Press("应用更改");
        Check(submits==3&&options.DeletedMotions!.Count==total-1&&!options.DeletedMotions.Contains(options.Animation)&&
            options.DeletedSkins!.SetEquals([SkinKind.Robot])&&log==JsonSerializer.Serialize(tracker.Log),"replacement active, skin choices and tracker journal untouched");
        Check(app.Windows.Count==0,"all gallery and preview windows closed");
        Console.WriteLine($"Total {passed}");
    }
}
