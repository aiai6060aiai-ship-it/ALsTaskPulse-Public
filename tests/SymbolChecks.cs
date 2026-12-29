// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static ALsTaskPulse.Skin;

internal static partial class Program
{
    private static void SymbolChecks(SkinGallery gallery)
    {
        static double Ratio(SolidColorBrush a,SolidColorBrush b)
        {
            static double L(Color c)=>.2126*c.ScR+.7152*c.ScG+.0722*c.ScB+.05;
            var factor=L(a.Color)/L(b.Color);
            return Math.Max(factor,1/factor);
        }
        var sample=Nodes<SkinSample>(gallery).Single();
        InvokeButton(gallery,"图标预览");
        var repeat=NamedButton(gallery,"重播图标动效");
        if(repeat.IsEnabled)
        {
            var previous=Nodes<DockSurface>(sample).First().Icons;
            InvokeButton(gallery,"重播图标动效");
            Check(!previous.Playing&&Nodes<DockSurface>(sample).First().Icons!=previous,
                "replaying the sample drops the old clock and starts the sequence anew");
        }
        var art=new HashSet<string>();
        var ordered=SkinCatalog.All.OrderBy(k=>k.Group() switch{"简约"=>0,"插画"=>1,_=>2}).ToArray();
        int page=0;
        foreach(var group in SkinPages())
        {
            int height=((group.Length+2)/3)*450;
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen())
            {
                dc.DrawRectangle(ColorOf("#E7ECF4"),null,new Rect(0,0,1188,height));
                int i=0;
                foreach(var kind in group)
                {
                    InvokeButton(gallery,kind.Name());
                    var labels=Nodes<TextBlock>(sample).Where(t=>t.IsVisible).ToArray();
                    var palette=new Skin(kind);
                    double contrast=Math.Min(Ratio(palette.RequestInk,palette.RequestShade),Ratio(palette.RequestInk,palette.Paper));
                    Check(contrast>=4.5,$"request text and button contrast: {kind} {contrast:F2}");
                    var titles=labels.Where(t=>t.Text is "确认展示尺寸" or "允许写入文件" or "检查页面布局" or "更新导航图标")
                        .Select(t=>t.TranslatePoint(new(),sample).X).ToArray();
                    Check(titles.Length==4&&titles.Max()-titles.Min()<=1.2,"aligned titles in all four rows: "+kind);
                    var images=Nodes<StatusGlyph>(sample).Where(im=>im.IsVisible).ToArray();
                    var names=new[]{"等待回复","等待授权","执行失败"};
                    var marks=new[]{TaskArt.Mark.Reply,TaskArt.Mark.Authorize,TaskArt.Mark.Failure};
                    var at=Clock.Now;
                    var chat=new Chat("sample","确认展示尺寸","简报","sample",Phase.Running,at-5000,0);
                    bool Inside(FrameworkElement el)
                    {
                        var p=el.TranslatePoint(new(0,0),sample);
                        return p.X>=0&&p.Y>=0&&p.X+el.ActualWidth<=396&&p.Y+el.ActualHeight<=450;
                    }
                    Check(names.All(s=>labels.Any(t=>t.Text==s&&Inside(t)))&&
                        Nodes<Views.LiveRow>(sample).Count()==1&&Nodes<Views.CompletedRow>(sample).Count()==1,
                        "five task states visible in isolated preview: "+kind);
                    foreach(var mark in marks)
                    {
                        var drawing=TaskArt.Get(kind,mark);
                        var match=images.Single(im=>ReferenceEquals(im.Artwork,drawing));
                        var signal=mark switch{TaskArt.Mark.Reply=>Signal.Input,TaskArt.Mark.Authorize=>Signal.Approval,_=>Signal.Error};
                        var detail=palette.DetailCard(chat,signal);
                        Check(Nodes<Image>(detail).Any(im=>ReferenceEquals(im.Source,drawing)),
                            $"hover card matches the task artwork: {kind} {signal}");
                        var raw=new DrawingVisual();
                        using(var pen=raw.RenderOpen())pen.DrawImage(drawing,new Rect(0,0,32,32));
                        var raster=new RenderTargetBitmap(32,32,96,96,PixelFormats.Pbgra32);raster.Render(raw);
                        var bytes=new byte[4096];raster.CopyPixels(bytes,128,0);
                        Check(drawing.IsFrozen&&Inside(match)&&match.ActualWidth>=24&&
                            bytes.Where((b,n)=>n%4==3&&b>64).Count()>90&&art.Add(Convert.ToBase64String(bytes)),
                            $"visible, unique, cached artwork: {kind} {mark}");
                    }
                    var screen=new RenderTargetBitmap(396,450,96,96,PixelFormats.Pbgra32);
                    screen.Render(sample);
                    dc.DrawImage(screen,new Rect((i%3)*396,(i/3)*450,396,450));i++;
                    if(kind==SkinKind.Knight)SaveImageClone(gallery,"icons-knight.png");
                }
            }
            var sheet=new RenderTargetBitmap(396*Math.Min(3,group.Length),height,96,96,PixelFormats.Pbgra32);sheet.Render(visual);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(sheet));
            using var stream=File.Create(Path.Combine(Dir,$"symbols-{++page}.png"));encoder.Save(stream);
        }
        InvokeButton(gallery,"返回面板");
        Check(!repeat.IsVisible&&art.Count==3*SkinCatalog.All.Length&&Nodes<Views.LiveRow>(sample).Count()==3&&
            !Nodes<TextBlock>(sample).Any(t=>t.Text=="执行失败"),"normal sample restored after all task drawings");
        var columns=Line();
        var theme=new Skin(SkinKind.Cloud);
        Border Cell(UIElement item,double width=55)=>new(){Child=item,Width=width,Height=48,
            HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
        foreach(var list in ordered.Chunk((ordered.Length+1)/2))
        {
            var column=Stack();
            var header=Line();
            foreach(var label in new[]{"皮肤","回复","授权","失败","进行中","完成","固定","设置"})
            {
                var text=theme.Label(label,13,theme.Sub,true);text.HorizontalAlignment=HorizontalAlignment.Center;
                header.Children.Add(Cell(text,label=="皮肤"?112:55));
            }
            column.Children.Add(theme.Box(header,theme.Soft,8));
            foreach(var kind in list)
            {
                var skin=new Skin(kind);
                var label=skin.Label(kind.Name(),14,skin.Text,true);
                label.HorizontalAlignment=HorizontalAlignment.Center;
                var live=kind==SkinKind.Ink?Cell(skin.Label("01",18,skin.Blue),25):skin.Activity();
                var strip=Line(Cell(label,112),Cell(skin.Symbol(Signal.Input)),Cell(skin.Symbol(Signal.Approval)),
                    Cell(skin.Symbol(Signal.Error)),Cell(live),Cell(skin.Symbol(Signal.Success)),
                    Cell(skin.HeaderButton("\uE718","固定",()=>{})),Cell(skin.HeaderButton("\uE713","设置",()=>{})));
                if(skin.Story||kind is SkinKind.Robot or SkinKind.Sand or SkinKind.Orbit)
                    foreach(var tool in strip.Children.OfType<Border>().Skip(6))tool.Background=skin.Swatch;
                column.Children.Add(Gap(skin.Box(strip,skin.Paper,6),top:2));
            }
            column.VerticalAlignment=VerticalAlignment.Top;
            columns.Children.Add(Gap(column,6,12,6,12));
        }
        SaveImage(theme.Box(columns,ColorOf("#DFE7F3"),0,new Thickness(7,0,7,0)),"symbols-all.png");
    }
}
