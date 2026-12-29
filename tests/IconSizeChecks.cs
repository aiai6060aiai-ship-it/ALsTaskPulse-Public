// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

internal static partial class Program
{
    private static double LogoSide(DockSurface dock)=>dock.Logo.RenderTransform.Value.M11*dock.Logo.Width;

    private static void IconSizeChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var settings=JsonSerializer.Deserialize<Settings>("""{"Palette":23,"IconFrameRate":120}""")!;
        settings.Validate();
        Check(settings.IconSize==32&&!JsonSerializer.SerializeToElement(settings).TryGetProperty("IconSize",out _),
            "existing profiles get a shared size with no write required");
        foreach(int size in new[]{-1,16,23,32,39,40,800})
        {
            settings.CustomIconSize=size;
            settings.Validate();
            var saved=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(settings))!;
            Check(saved.IconSize==Math.Clamp(size,16,40)&&saved.IconFps==120&&saved.Palette==SkinKind.HeartRocket,
                $"size {size} survives validation and reload independently");
        }
        foreach(var kind in SkinCatalog.All)
        {
            var skin=new Skin(kind);
            double period=kind.IsJourney()?JourneyArt.Period:kind.IsBanner()?BannerArt.Period:kind.IsHeart()?HeartArt.Period:
                kind==SkinKind.WingedAce?WingedAceArt.Period:Skin.EmblemPeriod;
            // Leave overscan around the artwork. Measuring the clipped slot
            // alone would incorrectly pass oversized emblems.
            const int side=128,pad=32,n=side+2*pad,steps=48;
            var pixels=new byte[4*n*n];
            double atRest=0,mean=0;
            Rect bounds=Rect.Empty;
            for(int i=-1;i<steps;i++)
            {
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen())
                {
                    dc.PushTransform(new TranslateTransform(pad,pad));
                    skin.DrawGlyph(dc,GlyphRole.Logo,new(side,side),0,Math.Max(i,0)*period/steps,i>=0);
                    dc.Pop();
                }
                PaintEmblem(visual,n,n).CopyPixels(pixels,n*4,0);
                int l=n,t=n,r=0,b=0;
                for(int y=0;y<n;y++)
                for(int x=0;x<n;x++)
                {
                    if(pixels[(y*n+x)*4+3]<96)continue;
                    l=Math.Min(l,x);t=Math.Min(t,y);r=Math.Max(r,x+1);b=Math.Max(b,y+1);
                }
                var ink=new Rect((l-n/2d)/side,(t-n/2d)/side,(r-l)/(double)side,(b-t)/(double)side);
                bounds.Union(ink);
                double edge=Math.Max(ink.Width,ink.Height)*Settings.DefaultIconSize;
                if(i<0)atRest=edge;
                else mean+=edge/steps;
            }
            Check(Math.Abs(atRest-32)<=.65&&Math.Abs(mean-32)<=.5,
                $"{kind} visible long edge, resting {atRest:F2}, cycle average {mean:F2}");
            bool aligned=true;
            for(int size=16;size<=40;size++)
            {
                skin.IconSize=size;
                foreach(var (running,results,failed) in new[]{(8,0,false),(99,100,false),(100,100,true),(0,100,true)})
                {
                    var face=skin.HandleFace(running,results,true,failed);
                    face.Measure(new Size(100,160));
                    var expected=new Size(34+(size+1)/2,running==0?40:size+(results==0?44:74));
                    face.Arrange(new Rect(expected));face.UpdateLayout();
                    aligned&=face.DesiredSize==expected;
                    foreach(var text in Nodes<TextBlock>(face))
                    {
                        var pos=text.TranslatePoint(new Point(),face);
                        aligned&=Math.Abs(pos.X+text.ActualWidth/2-expected.Width/2)<1&&
                            pos.Y>=0&&pos.Y+text.ActualHeight<=expected.Height&&
                            text.ActualWidth>=text.DesiredSize.Width;
                    }
                }
            }
            Check(aligned,kind+" shared outline and centered counters across all 25 sizes and four states");
            foreach(int size in new[]{16,32,40})
            {
                var options=new Settings{IconSize=size,Palette=kind,Left=size!=32,Pinned=false};
                var theme=Skin.From(options);
                using var dock=new DockSurface(null,theme);
                var badge=theme.HandleFace(8,0,true);
                dock.SetBadge(badge,true);
                var work=new System.Drawing.Rectangle(0,0,DockSurface.Span,460);
                dock.Present(work,1,options,false,false);
                dock.Measure(new Size(work.Width,work.Height));
                dock.Arrange(new Rect(0,0,work.Width,work.Height));dock.UpdateLayout();
                var center=dock.Logo.RenderTransform.Transform(new Point(15,15))-dock.Outline.TopLeft;
                var digits=Nodes<TextBlock>(badge).Single();
                var top=digits.TranslatePoint(new Point(),badge).Y;
                double width=34+size/2;
                Check(dock.Outline.Size==new Size(width,size+44)&&
                    Math.Abs(LogoSide(dock)-size)<.01&&Math.Abs(center.X-dock.BadgeWidth/2)<.01&&
                    Math.Abs(center.Y-(size*.5+7))<.01&&top==size+16&&
                    center.X+bounds.Left*size>0&&center.X+bounds.Right*size<dock.BadgeWidth&&
                    center.Y+bounds.Top*size>0&&center.Y+bounds.Bottom*size<top-2&&
                    top+digits.ActualHeight<=dock.BadgeHeight+.01,
                    $"{kind} {size} badge, bottom {center.Y+bounds.Bottom*size:F1}, count line {top:F1}");
                dock.Present(work,1,options,true,false);
                Check(Math.Abs(LogoSide(dock)-size*1.2)<.01,$"{kind} {size} expanded title");
                var mixed=theme.HandleFace(100,100,true,true);
                dock.SetBadge(mixed,true);
                dock.Present(work,1,options,false,false);
                dock.UpdateLayout();
                var counts=Nodes<TextBlock>(mixed).ToArray();
                Check(dock.Outline.Size==new Size(width,size+74)&&counts.Length==2&&
                    counts[0].TranslatePoint(new Point(),mixed).Y==top&&counts.All(c=>c.Text=="99+"&&c.ActualWidth>=c.DesiredSize.Width),
                    $"{kind} {size} two 99+ counters share the same geometry");
                dock.SetBadge(theme.HandleFace(0,100,true,true),false);
                dock.Present(work,1,options,false,false);
                Check(dock.Logo.Opacity==0&&dock.BadgeHeight==40&&dock.BadgeWidth==width,
                    $"{kind} {size} results-only counter stays compact");
            }
        }
        SizeDialogChecks(app);
        app.Shutdown();
        Console.WriteLine("Total "+passed);
    }

    private static void SizeDialogChecks(Application app)
    {
        var model=Model();var opt=model.Options;
        opt.Palette=SkinKind.HeartRocket;opt.Pinned=false;opt.IconFps=120;opt.Position=AwayFromPointer(opt);
        model.Apply(Snap([TaskAt(0)]));
        using var desktop=new Overlay(model,Skin.From(opt));
        desktop.Refresh();StepLoop(470);
        var actual=app.Windows.OfType<Flyout>().SelectMany(w=>Nodes<DockSurface>(w)).Single();
        var dialogs=new Dialogs(model,new()){Apply=()=>desktop.Theme(Skin.From(opt)),Status=()=>"已连接本机 Codex"};
        Window Open()
        {
            dialogs.Settings();
            var window=ParkSettings(app);StepLoop(300);return window;
        }
        var win=Open();
        Slider Slider()=>Nodes<Slider>(win).Single(c=>AutomationProperties.GetName(c)=="图标大小");
        TextBox Edit()=>Nodes<TextBox>(win).Single(c=>AutomationProperties.GetName(c)=="自定义图标大小");
        DockSurface Preview()=>Nodes<DockSurface>(win).Single();
        var original=JsonSerializer.Serialize(opt);
        var logo=Preview().Logo;
        SaveImageClone(win,"icon-size-settings.png");
        foreach(int n in Enumerable.Range(16,25))
        {
            Slider().Value=n;
            Check(Edit().Text==n.ToString()&&Preview().Logo==logo&&Math.Abs(LogoSide(Preview())-n*1.2)<.01&&
                LogoSide(actual)==32&&Preview().Icons.Fps==120,"preview-only size "+n);
        }
        StepLoop(90);SaveImageClone(win,"icon-size-max.png");
        foreach(string invalid in new[]{"","15","41","22.5","-2","abc"})
        {
            Edit().Text=invalid;InvokeButton(win,"保存设置");
            Check(win.IsVisible&&Slider().Value==40&&JsonSerializer.Serialize(opt)==original,"reject size "+invalid);
        }
        InvokeButton(win,"恢复默认图标大小");
        Check(Edit().Text=="32"&&Slider().Value==32,"reset clears invalid input");
        Nodes<CheckBox>(win).Single(c=>Equals(c.Content,"有任务时播放图标动画")).IsChecked=false;
        Edit().Text="26";
        Check(Slider().Value==26&&!Preview().Icons.Playing&&Math.Abs(LogoSide(Preview())-31.2)<.01,
            "size remains editable with animation paused");
        var gallery=OpenGallery(win);
        InvokeButton(gallery,"赤羽骑士");
        Check(Nodes<DockSurface>(gallery).All(d=>Math.Abs(LogoSide(d)-(d.Open?31.2:26))<.01),
            "the skin editor uses the draft on both live surfaces");
        InvokeButton(gallery,"确定");
        Check(Edit().Text=="26"&&Preview().Palette==SkinKind.Knight,"changing skin preserves size");
        InvokeButton(win,"管理动效");
        var motion=app.Windows.OfType<MotionGallery>().Single();
        motion.Left=SystemParameters.VirtualScreenLeft-motion.Width-48;
        Check(Math.Abs(LogoSide(Nodes<DockSurface>(motion).Single())-31.2)<.01,"motion preview shares the size");
        InvokeButton(motion,"取消");
        InvokeButton(win,"取消");
        Check(JsonSerializer.Serialize(opt)==original&&LogoSide(actual)==32,"cancel discards size and skin draft");
        win=Open();Edit().Text="39";InvokeButton(win,"保存设置");StepLoop(200);
        Check(opt.IconSize==39&&LogoSide(actual)==39&&actual.Palette==SkinKind.HeartRocket&&actual.Icons.Fps==120,
            "size-only save updates the running desktop");
        win=Open();
        Check(Edit().Text=="39"&&Slider().Value==39,"settings reopen with the saved size");
        InvokeButton(win,"恢复默认图标大小");InvokeButton(win,"保存设置");StepLoop(170);
        Check(JsonSerializer.Serialize(opt)==original&&LogoSide(actual)==32,"reset survives save");
    }
}
