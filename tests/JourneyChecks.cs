// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

internal static partial class Program
{
    private static void JourneyChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var settings=new Settings{Palette=SkinKind.Express,IconSize=38,IconFps=120,
            DeletedSkins=[SkinKind.Vinyl],PermanentlyDeletedSkins=[SkinKind.Silver,SkinKind.Carbon]};
        var kinds=SkinCatalog.All.Where(k=>k.IsJourney()).ToArray();
        Check(kinds.Length==42&&kinds.Count(k=>k.Group()=="漫游")==24&&kinds.Count(k=>k.Group()=="太空")==18&&
            kinds.Count(k=>new Skin(k).Dark)==14,"28 light and 14 dark journey designs");
        var logos=new HashSet<string>();
        static string Render(Skin skin,GlyphRole role,int index,double time,bool moving=true,bool header=false)
        {
            var v=new DrawingVisual();
            using(var d=v.RenderOpen())
            {
                d.PushTransform(new TranslateTransform(6,6));
                skin.DrawGlyph(d,role,new Size(48,48),index,time,moving,inHeader:header);
                d.Pop();
            }
            var pixels=new byte[60*60*4];
            PaintEmblem(v,60,60).CopyPixels(pixels,60*4,0);
            if(!pixels.Any(b=>b>96))throw new Exception("Empty "+role+" for "+skin.Kind);
            return Convert.ToBase64String(pixels);
        }
        var previous=new Skin(SkinKind.Express);
        foreach(var kind in kinds)
        {
            var desktop=Render(previous,GlyphRole.Logo,0,.75);
            var draft=new SkinSelection(settings);
            draft.Select(kind);draft.Commit(settings);
            var read=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(settings))!;
            read.Validate();
            Check(read.Palette==kind&&new SkinSelection(read).Count==SkinCatalog.All.Length-3&&
                read.DeletedSkins!.SetEquals([SkinKind.Vinyl])&&read.PermanentlyDeletedSkins!.SetEquals([SkinKind.Carbon,SkinKind.Silver])&&
                read.IconSize==38&&read.IconFps==120,kind+" persists with existing deletions and preferences");
            var skin=Skin.From(read);
            var art=skin.Journey!;
            Check(art.Link(true).IsFrozen&&art.Link(false).IsFrozen&&art.Link(false)==skin.Journey!.Link(false)&&
                skin.Paper.Color==art.Paint.Night.Color&&skin.DoneSub==art.Paint.Soft&&skin.FrameBrush==art.Frame.Brush&&
                logos.Add(Render(skin,GlyphRole.Logo,0,0,false))&&desktop==Render(previous,GlyphRole.Logo,0,.75),
                kind+" distinct emblem, frozen rail halves and independent desktop palette");
            const double period=JourneyArt.Period;
            var peaks=new HashSet<string>();
            for(int row=0;row<3;row++)
            {
                var still=Render(skin,GlyphRole.Running,row,0);
                var peak=Render(skin,GlyphRole.Running,row,period*row/3);
                var quiet=Render(skin,GlyphRole.Running,row,period*(row+.5*3)/3);
                Check(peak!=quiet&&still==Render(skin,GlyphRole.Running,row+3,1,false)&&
                    still==Render(skin,GlyphRole.Running,row,period),kind+" running marker "+row+" loops and pauses");
                peaks.Add(Render(skin,GlyphRole.Running,0,period*row/3)+Render(skin,GlyphRole.Running,1,period*row/3));
            }
            Check(peaks.Count==3&&Render(skin,GlyphRole.Complete,0,0)==Render(skin,GlyphRole.Complete,0,2),
                kind+" staggered activity and stable completion stamp");
            foreach(int size in new[]{16,32,40})
            {
                skin.IconSize=size;
                var badge=new Size(skin.HandleWidth,size+74);
                for(int step=0;step<=20;step++)
                {
                    double t=step/20d;
                    var box=new Rect(0,0,badge.Width+(300-badge.Width)*t,badge.Height+(395-badge.Height)*t);
                    var visual=new DrawingVisual();
                    using(var d=visual.RenderOpen())skin.DrawShell(d,new RectangleGeometry(box,18,18),true,badge);
                    if(visual.ContentBounds.IsEmpty)throw new Exception("Empty transition for "+kind);
                }
            }
            Check(Render(skin,GlyphRole.Logo,0,.8,header:true)!=Render(skin,GlyphRole.Logo,0,0,header:true),
                kind+" shell opens at all three sizes and header animates");
            previous=skin;
        }
        app.Shutdown();
        Console.WriteLine("Total "+passed);
    }
}
