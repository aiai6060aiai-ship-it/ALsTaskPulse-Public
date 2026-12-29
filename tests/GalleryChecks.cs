// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static Button NamedButton(Window window,string title)=>Nodes<Button>(window)
        .Single(b=>AutomationProperties.GetName(b)==title);
    private static void InvokeButton(Window window,string title)
    {
        var button=NamedButton(window,title);
        if(!button.IsEnabled)throw new InvalidOperationException(title+" disabled");
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        window.UpdateLayout();
    }
    private static SkinGallery FindGallery()
    {
        var gallery=Application.Current.Windows.OfType<SkinGallery>().Single();
        gallery.Topmost=false;gallery.Left=SystemParameters.VirtualScreenLeft-gallery.Width-48;
        gallery.UpdateLayout();
        return gallery;
    }
    private static SkinGallery OpenGallery(Window settings)
    {
        InvokeButton(settings,"管理皮肤");
        return FindGallery();
    }
    private static void ChooseSkin(Window settings,string label)
    {
        var gallery=OpenGallery(settings);
        InvokeButton(gallery,label);
        InvokeButton(gallery,"确定");
    }
    private static void GalleryChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var model=Model();var opt=model.Options;
        var dialogs=new Dialogs(model,new());
        var original=JsonSerializer.Serialize(opt);
        int applied=0;
        dialogs.Apply=()=>applied++;
        var corrupt=new Settings{DeletedSkins=[..SkinCatalog.All,(SkinKind)0,(SkinKind)900],Palette=SkinKind.Express};
        corrupt.Validate();
        Check(corrupt.DeletedSkins?.Count==SkinCatalog.All.Length-1&&!corrupt.DeletedSkins.Contains(corrupt.Palette),"invalid and all-deleted preference recovery");
        corrupt.DeletedSkins=[SkinKind.Express,Settings.DefaultPalette];corrupt.Validate();
        Check(corrupt.Palette==SkinKind.Robot,"missing active theme falls back to an available ID");
        dialogs.Skins();dialogs.Skins();
        var g=FindGallery();
        StepLoop(180);
        int Count()=>Nodes<Button>(g).Count(b=>b.Tag is SkinKind);
        Check(Count()==100&&Nodes<TextBlock>(g).Any(t=>t.Text=="全部 100")&&
            !Nodes<ComboBox>(g).Any()&&g.Width<=SystemParameters.WorkArea.Width&&g.Height<=SystemParameters.WorkArea.Height,
            "standalone gallery shows exactly 100 tiles and the matching total");
        Check(BannerArt.Catalog.Count==37&&SkinCatalog.All.Select(k=>k.Name()).Distinct().Count()==100,
            "42 journeys, 37 banners and 21 other designs have distinct labels");
            InvokeButton(g,"简约");Check(Count()==3,"all three minimal skins");
            InvokeButton(g,"全部");StepLoop(70);g.UpdateLayout();
        var last=NamedButton(g,"流光沙漏");
        var scroll=Nodes<ScrollViewer>(g).Single(x=>x.Content is UniformGrid);
        Check(scroll.ScrollableHeight>0,"oversized catalog scrolls independently");
        scroll.ScrollToBottom();StepLoop(70);g.UpdateLayout();
        Check(last.TranslatePoint(new(0,0),scroll).Y>=0&&
            last.TranslatePoint(new(0,last.ActualHeight),scroll).Y<=scroll.ActualHeight+.1,
            "last space skin is fully visible at the bottom");
        InvokeButton(g,"流光沙漏");
        SaveImageClone(g,"gallery-new-end.png");
        InvokeButton(g,"小丑");SaveImageClone(g,"gallery-clowns.png");
        InvokeButton(g,"全部");StepLoop(85);g.UpdateLayout();
        scroll=Nodes<ScrollViewer>(g).Single(x=>x.Content is UniformGrid);
        last=NamedButton(g,"流光沙漏");
        Check(scroll.VerticalOffset>0&&last.TranslatePoint(new(0,last.ActualHeight),scroll).Y<=scroll.ActualHeight+.1,
            "returning from another tab scrolls to the selected item");
        scroll.ScrollToTop();StepLoop(70);g.UpdateLayout();
        last=NamedButton(g,"黑桃飞翼");
        Check(last.TranslatePoint(new(0,last.ActualHeight),g).Y<NamedButton(g,"应用更改").TranslatePoint(new(0,0),g).Y,
            "last row of skins clears the action bar");
        var hearts=Skin.Line();
        foreach(var kind in SkinCatalog.All)
        {
            InvokeButton(g,kind.Name());
            var sample=Nodes<SkinSample>(g).Single();
            var pair=Nodes<DockSurface>(sample).ToArray();
            var panel=pair.Single(d=>d.Open);var badge=pair.Single(d=>!d.Open);
            Check(Nodes<PulseGlyph>(panel.Logo).Single().InHeader&&!Nodes<PulseGlyph>(badge.Logo).Single().InHeader,
                kind+" shared clock keeps the badge quiet beside the decorated header");
            Check(panel.Palette==kind&&badge.Palette==kind&&panel.Outline.Width==300&&badge.Outline.Width==BadgeWidth(badge)&&
                panel.TranslatePoint(panel.Outline.BottomRight,sample).X<badge.TranslatePoint(badge.Outline.TopLeft,sample).X&&
                badge.TranslatePoint(badge.Outline.BottomRight,sample).X<=sample.RenderSize.Width&&
                panel.Outline.Height==(kind.IsGilded()||kind is SkinKind.Ghost?420:395)&&
                Nodes<Views.LiveRow>(sample).Count()==3&&Nodes<Views.CompletedRow>(sample).Count()==1&&
                panel.Icons==badge.Icons&&panel.Icons.Playing==Motion.Enabled,"live panel, badge and shared clock: "+kind);
            if(kind==SkinKind.CrownWax)SaveImageClone(g,"gallery-crown.png");
            if(kind==SkinKind.Knight)SaveImageClone(g,"gallery-knight.png");
            var bitmap=new RenderTargetBitmap(792,900,192,192,PixelFormats.Pbgra32);
            bitmap.Render(sample);
            if(kind.IsHeart())
                hearts.Children.Add(new Image{Source=bitmap,Width=396,Height=450});
            if(!kind.IsGilded())
            {
                // Sample one physical pixel inside each vertical edge, away
                // from the rounded corners, text, decorations and shadow.
                bool TintedEdges(DockSurface dock)
                {
                    var box=dock.Outline;
                    var pixel=new byte[4];
                    foreach(double x in new[]{box.Left+.75,box.Right-.75})
                    {
                        var p=dock.TranslatePoint(new(x,box.Top+box.Height*.5),sample);
                        bitmap.CopyPixels(new Int32Rect((int)(p.X*2),(int)(p.Y*2),1,1),pixel,4,0);
                        if(pixel[3]<240||pixel.Take(3).Max()<96)return false;
                    }
                    return true;
                }
                Check(TintedEdges(panel)&&TintedEdges(badge),"visible colored frame on panel and handle: "+kind);
            }
            var result=new PngBitmapEncoder();result.Frames.Add(BitmapFrame.Create(bitmap));
            using var stream=File.Create(Path.Combine(Dir,"sample-"+kind+".png"));result.Save(stream);
            if(kind==SkinKind.Calico)SaveImageClone(g,"gallery.png");
            if(kind==SkinKind.LoveLetter)SaveImageClone(g,"gallery-hearts.png");
            if(kind==SkinKind.WingedAce)SaveImageClone(g,"gallery-winged-ace.png");
        }
        SaveImage(new Border{Child=hearts,Background=Skin.ColorOf("#E7ECF4")},"heart-panels.png");
        InvokeButton(g,"漫游");
        Check(Count()==24&&NamedButton(g,"蜜橙巴士").IsVisible&&NamedButton(g,"小熊飞伞").IsVisible,
            "all six travel sets are available");
        InvokeButton(g,"松林列车");SaveImageClone(g,"gallery-roam.png");
        InvokeButton(g,"太空");
        Check(Count()==18&&NamedButton(g,"太空漫步").IsVisible&&NamedButton(g,"流光沙漏").IsVisible,
            "all 18 space skins are available");
        InvokeButton(g,"星际邮差");SaveImageClone(g,"gallery-space.png");
        InvokeButton(g,"插画");
        Check(Count()==13&&new[]{"飞翼心跳","心动火箭","怦然来信","黑桃飞翼"}.All(n=>NamedButton(g,n).IsVisible),
            "the hearts and winged ace are available together under Illustration");
        InvokeButton(g,"全部");
        SymbolChecks(g);
        InvokeButton(g,"小丑");Check(Count()==8&&NamedButton(g,"糖果小丑").IsVisible&&NamedButton(g,"夜猫弄臣").IsVisible,"both clown collections");
        InvokeButton(g,"中世纪");Check(Count()==34&&NamedButton(g,"赤银剑盟").IsVisible,"all 34 medieval skins including SwordPact");
        InvokeButton(g,"赤银剑盟");
        SaveImageClone(g,"gallery-medieval.png");
        InvokeButton(g,"赤羽骑士");InvokeButton(g,"删除皮肤");InvokeButton(g,"已删除");
        Check(Count()==1&&NamedButton(g,"赤羽骑士").IsVisible,"deleted tile available for restoration");
        SaveImageClone(g,"gallery-deleted.png");
        InvokeButton(g,"永久删除");
        Check(!NamedButton(g,"应用更改").IsEnabled&&!NamedButton(g,"恢复皮肤").IsEnabled&&
            Nodes<TextBlock>(g).Any(b=>b.Text=="永久删除「赤羽骑士」？"),"confirmation names the skin and blocks the gallery");
        SaveImageClone(g,"gallery-confirm.png");
        InvokeButton(g,"保留皮肤");
        Check(Count()==1&&NamedButton(g,"恢复皮肤").IsEnabled,"keep leaves the deleted item intact");
        InvokeButton(g,"永久删除");
        g.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice,PresentationSource.FromVisual(g)!,0,Key.Escape)
            {RoutedEvent=Keyboard.PreviewKeyDownEvent});
        Check(g.IsVisible&&Count()==1&&NamedButton(g,"恢复皮肤").IsEnabled,"escape cancels only the prompt");
        InvokeButton(g,"恢复皮肤");Check(Count()==0,"restore removes it from deleted items");
        Check(!NamedButton(g,"永久删除").IsVisible&&!NamedButton(g,"永久删除").IsEnabled,"no purge action for empty trash");
        InvokeButton(g,"取消");
        Check(applied==0&&JsonSerializer.Serialize(opt)==original,"gallery cancel preserves desktop settings");
        dialogs.Skins();g=FindGallery();
        InvokeButton(g,"删除皮肤");InvokeButton(g,"黑猫学徒");InvokeButton(g,"应用更改");
        var store=new Store(Path.Combine(Dir,"skins"));
        store.Save("settings.json",opt);store.Flush();
        var read=new Store(store.DirectoryPath).Load<Settings>("settings.json");read.Validate();
        Check(applied==1&&read.Palette==SkinKind.Wizard&&read.DeletedSkins!.SetEquals([SkinKind.Cloud]),
            "apply and reopen preserves selection and deleted ID on disk");
        dialogs.Settings();var settings=ParkSettings(app);StepLoop(240);
        SaveImageClone(settings,"settings-wizard.png");
        g=OpenGallery(settings);
        Check(!settings.IsEnabled&&Count()==SkinCatalog.All.Length-1&&!Nodes<Button>(g).Any(b=>b.Tag is SkinKind.Cloud),"hidden tile absent on reopen");
        InvokeButton(g,"已删除");InvokeButton(g,"恢复皮肤");InvokeButton(g,"全部");
        InvokeButton(g,"烛影幽灵");InvokeButton(g,"确定");
        Check(settings.IsEnabled&&Nodes<DockSurface>(settings).Single().Palette==SkinKind.Ghost&&opt.Palette==SkinKind.Wizard&&applied==1,
            "settings previews selection, desktop unchanged");
        InvokeButton(settings,"取消");
        Check(opt.DeletedSkins!.SetEquals([SkinKind.Cloud])&&applied==1,"settings cancellation discards restoration");
        dialogs.Settings();settings=ParkSettings(app);g=OpenGallery(settings);
        InvokeButton(g,"已删除");InvokeButton(g,"恢复皮肤");InvokeButton(g,"全部");
        InvokeButton(g,"云瓷白");InvokeButton(g,"确定");InvokeButton(settings,"保存设置");
        Check(applied==2&&opt.Palette==SkinKind.Cloud&&opt.DeletedSkins==null,"restoring and saving returns to original ID");
        dialogs.Skins();g=FindGallery();
        foreach(var extra in SkinCatalog.All.Where(k=>k>SkinKind.Lion))
        {
            InvokeButton(g,extra.Name());
            InvokeButton(g,"删除皮肤");
        }
        InvokeButton(g,"云瓷白");
        for(int i=Count();i>1;i--)InvokeButton(g,"删除皮肤");
        Check(Count()==1&&!NamedButton(g,"删除皮肤").IsEnabled,"cannot delete final available skin");
        InvokeButton(g,"应用更改");
        Check(opt.Palette==SkinKind.Lion&&opt.DeletedSkins!.Count==SkinCatalog.All.Length-1&&applied==3,"deleting active skin selects visible replacement");
        store.Save("settings.json",opt);store.Flush();
        read=new Store(store.DirectoryPath).Load<Settings>("settings.json");read.Validate();
        Check(read.Palette==SkinKind.Lion&&read.Palette.Name()=="金狮战旗","persist and reload the last remaining medieval skin");
        dialogs.Settings();settings=ParkSettings(app);StepLoop(240);
        Check(Nodes<DockSurface>(settings).Single().Palette==SkinKind.Lion&&NamedButton(settings,"管理皮肤").IsEnabled,
            "settings reopens with the lion and can reach the gallery");
        SaveImageClone(settings,"settings-lion.png");
        InvokeButton(settings,"取消");
        PurgeChecks(app);
        BannerChecks();
        Check(!app.Windows.Cast<Window>().Any(),"no remaining gallery, settings or sample windows");
        Console.WriteLine($"Total {passed}");
    }
    private static void PurgeChecks(Application app)
    {
        var store=new Store(Path.Combine(Dir,"permanent-skins"));
        Settings Reload()
        {
            var saved=new Store(store.DirectoryPath).Load<Settings>("settings.json");
            saved.Validate();
            return saved;
        }
        var model=Model();var options=model.Options;
        options.Palette=SkinKind.Express;
        options.DeletedSkins=[SkinKind.Lion,SkinKind.Silver];
        options.DeletedMotions=[MotionPreset.Jelly];
        var original=JsonSerializer.Serialize(options);
        var journal=JsonSerializer.Serialize(model.Log);
        int saves=0,restyles=0;
        var dialogs=new Dialogs(model,new()){
            TrySaveSettings=store.TrySaveSettings,
            Apply=()=>{saves++;store.Save("settings.json",options);store.Flush();},
            ApplyAppearance=()=>restyles++
        };
        Check(store.TrySaveSettings(options),"seed a pre-upgrade settings file with two recoverable skins");
        dialogs.Skins();var g=FindGallery();
        void Press(string name)=>InvokeButton(g,name);
        bool Has(SkinKind id)=>Nodes<Button>(g).Any(b=>b.Tag is SkinKind k&&k==id);
        void Purge(string label)
        {
            Press(label);Press("永久删除");Press("确认永久删除");
        }
        Check(!NamedButton(g,"永久删除").IsVisible&&!original.Contains("PermanentlyDeletedSkins"),
            "no permanent action on available skins, no extra field in old settings");
        Press("炭黑时计");Press("删除皮肤");Press("已删除");
        Check(Has(SkinKind.Carbon)&&Has(SkinKind.Silver)&&Has(SkinKind.Lion),"show the three skins including a new unsaved deletion");
        Press("炭黑时计");Press("永久删除");
        Check(Nodes<TextBlock>(g).Any(t=>t.Text.Contains("立即生效")),"warn that confirmation takes effect immediately");
        SaveImageClone(g,"purge-immediate.png");
        Press("保留皮肤");
        Check(JsonSerializer.Serialize(Reload())==original&&Has(SkinKind.Carbon),"keeping the skin leaves saved preferences untouched");
        Press("全部");Press("晴空助手");Press("删除皮肤");Press("黑猫学徒");Press("已删除");
        Purge("炭黑时计");
        var read=Reload();
        Check(!Has(SkinKind.Carbon)&&Has(SkinKind.Robot)&&read.Palette==SkinKind.Express&&
            read.PermanentlyDeletedSkins!.SetEquals([SkinKind.Carbon])&&read.DeletedSkins!.SetEquals([SkinKind.Silver,SkinKind.Lion]),
            "tray confirmation writes only the named skin before Apply, leaving other edits cancellable");
        Press("关闭");
        Check(saves==0&&restyles==0&&JsonSerializer.Serialize(options)==JsonSerializer.Serialize(read),
            "closing the tray gallery keeps the purge without applying a preview or another soft deletion");

        dialogs.Settings();var settings=ParkSettings(app);
        ChooseSkin(settings,"晴空助手");
        Nodes<Slider>(settings).Single(x=>AutomationProperties.GetName(x)=="动画速率").Value=1.6;
        g=OpenGallery(settings);Press("已删除");
        Press("金狮战旗");Press("恢复皮肤");Purge("雾银刻度");
        read=Reload();
        Check(saves==0&&read.Palette==SkinKind.Express&&read.Rate==1&&read.DeletedSkins!.SetEquals([SkinKind.Lion])&&
            read.PermanentlyDeletedSkins!.SetEquals([SkinKind.Carbon,SkinKind.Silver]),"nested confirmation excludes a pending restore, rate and palette");
        Press("取消");g=OpenGallery(settings);Press("已删除");
        Check(!Has(SkinKind.Silver)&&Has(SkinKind.Lion)&&Nodes<SkinField>(settings).Single().Value.Selected==SkinKind.Robot,
            "cancelling the child drops the restore but the parent remembers the purge and its own preview");
        Press("确定");InvokeButton(settings,"取消");
        Check(saves==0&&JsonSerializer.Serialize(options)==JsonSerializer.Serialize(read),"outer cancellation cannot resurrect the confirmed skin");

        dialogs.Settings();settings=ParkSettings(app);g=OpenGallery(settings);Press("已删除");
        var path=Path.Combine(store.DirectoryPath,"settings.json");
        using(File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read))
        {
            Purge("金狮战旗");
            Check(Has(SkinKind.Lion)&&NamedButton(g,"确认永久删除").IsEnabled&&
                Nodes<TextBlock>(g).Any(t=>t.IsVisible&&t.Text.Contains("保存失败"))&&
                JsonSerializer.Serialize(options)==JsonSerializer.Serialize(read)&&JsonSerializer.Serialize(Reload())==JsonSerializer.Serialize(read)&&
                Nodes<SkinField>(settings).Single().Value.Deleted.Contains(SkinKind.Lion),
                "a locked file keeps the tile, saved data and parent intact and offers retry");
            SaveImageClone(g,"purge-retry.png");
        }
        Press("确认永久删除");
        Check(!NamedButton(g,"恢复皮肤").IsEnabled&&!NamedButton(g,"永久删除").IsVisible,
            "retry succeeds and empties trash");
        SaveImageClone(g,"purge-empty.png");
        Press("关闭");InvokeButton(settings,"保存设置");
        read=Reload();
        Check(saves==1&&restyles==0&&read.DeletedSkins==null&&read.PermanentlyDeletedSkins!.SetEquals([SkinKind.Carbon,SkinKind.Silver,SkinKind.Lion])&&
            read.DeletedMotions!.SetEquals([MotionPreset.Jelly])&&JsonSerializer.Serialize(model.Log)==journal,
            "saving the parent after closing its child preserves all three purges, motion and task records");
        var restarted=new Dialogs(new Tracker(read,new Journal()),new()){TrySaveSettings=store.TrySaveSettings};
        restarted.Skins();g=FindGallery();
        foreach(string name in new[]{"全部","简约","中世纪","已删除"})
        {
            Press(name);
            Check(!Has(SkinKind.Carbon)&&!Has(SkinKind.Silver)&&!Has(SkinKind.Lion),"permanent deletions survive restart in "+name);
        }
        Press("取消");

        var stale=new SkinSelection(SkinKind.Silver,[SkinKind.Carbon,SkinKind.Lion],null);
        stale.Commit(read);
        Check(read.PermanentlyDeletedSkins!.SetEquals([SkinKind.Carbon,SkinKind.Silver,SkinKind.Lion])&&
            read.DeletedSkins==null&&!read.PermanentlyDeletedSkins.Contains(read.Palette),
            "even a stale draft cannot reactivate a permanent deletion or put it back in trash");

        dialogs.Settings();settings=ParkSettings(app);g=OpenGallery(settings);
        Press("删除皮肤");Press("已删除");Purge("樱桃快线");Press("取消");
        var replacement=Reload().Palette;
        Check(restyles==1&&replacement!=SkinKind.Express&&options.Palette==replacement&&
            Nodes<SkinField>(settings).Single().Value.Selected==replacement&&Nodes<DockSurface>(settings).Single().Palette==replacement,
            "purging the active skin reselects a valid skin on the desktop and in settings");
        InvokeButton(settings,"取消");
        dialogs.Skins();g=FindGallery();
        Press("晴空助手");Press("删除皮肤");Press("赤羽骑士");Press("删除皮肤");Press("已删除");
        Purge("晴空助手");Purge("赤羽骑士");Press("取消");
        read=Reload();
        Check(read.DeletedSkins==null&&read.PermanentlyDeletedSkins!.SetEquals([SkinKind.Carbon,SkinKind.Silver,SkinKind.Lion,
            SkinKind.Express,SkinKind.Robot,SkinKind.Knight]),"successive purges survive tray cancellation without a later Apply");
        var draft=new SkinSelection(options);
        draft.Purge(replacement);draft.Select(SkinKind.Knight);draft.Delete(SkinKind.Knight,SkinKind.Carbon);
        Check(draft.Selected==replacement&&draft.Deleted.Count==0&&draft.Count==SkinCatalog.All.Length-6,
            "available IDs cannot be purged, purged IDs cannot be selected or soft-deleted");
        draft.Delete(replacement,SkinKind.Knight);
        Check(draft.IsAvailable(draft.Selected)&&draft.Selected!=SkinKind.Knight,"a purged fallback cannot become active");
        var broken=new Settings{Palette=SkinKind.Cloud,DeletedSkins=[..SkinCatalog.All,(SkinKind)999],
            PermanentlyDeletedSkins=[..SkinCatalog.All.Where(id=>id!=SkinKind.Knight),(SkinKind)0]};
        broken.Validate();
        Check(broken.Palette==SkinKind.Knight&&broken.DeletedSkins==null&&broken.PermanentlyDeletedSkins!.Count==SkinCatalog.All.Length-1,
            "overlap, invalid IDs and an empty library recover a soft-deleted skin first");
        draft=new SkinSelection(broken);draft.Delete(SkinKind.Knight,SkinKind.Cloud);
        Check(draft.Count==1&&draft.Selected==SkinKind.Knight&&draft.Deleted.Count==0,"last skin protected after permanent deletions");
        broken.PermanentlyDeletedSkins=[..SkinCatalog.All];broken.Validate();
        Check(!broken.PermanentlyDeletedSkins!.Contains(broken.Palette)&&new SkinSelection(broken).Count==1,
            "damaged all-permanent settings preserve one working skin");
    }
}
