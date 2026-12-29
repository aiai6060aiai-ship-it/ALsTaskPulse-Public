// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Text.Json;

internal static partial class Program
{
    // Render real glyphs on the same 54-DIP pitch as task rows. No calls
    // into the preview projects, local user settings, or live task history.
    private static void BannerChecks()
    {
        var saved=new Settings{Palette=SkinKind.Express,PermanentlyDeletedSkins=[SkinKind.Jade,SkinKind.Ink,SkinKind.RoyalSeal]};
        foreach(var kind in SkinCatalog.All.Where(k=>k.IsBanner()))
        {
            var draft=new SkinSelection(saved);
            draft.Select(kind);draft.Commit(saved);
            var read=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(saved))!;
            read.Validate();
            Check(new SkinSelection(read).Count==SkinCatalog.All.Length-3&&read.Palette==kind&&read.PermanentlyDeletedSkins!.SetEquals(
                [SkinKind.Jade,SkinKind.Ink,SkinKind.RoyalSeal]),kind+" saves without restoring older removals");
            var skin=Skin.From(read);
            int[] Frame(int row,double t,bool run=true)
            {
                const int size=54;
                var view=new DrawingVisual();
                using(var d=view.RenderOpen())
                {
                    d.PushTransform(new TranslateTransform(11,11));
                    skin.DrawGlyph(d,GlyphRole.Running,new Size(32,32),row,t,run);
                    d.Pop();
                }
                var image=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);
                image.Render(view);
                var buffer=new int[size*size];image.CopyPixels(buffer,size*4,0);
                return buffer;
            }
            var unique=new HashSet<string>();
            for(int row=0;row<3;row++)
            {
                var poster=Frame(row,0);
                Check(poster.SequenceEqual(Frame(row+3,1.4,false))&&poster.SequenceEqual(Frame(row,BannerArt.Period)),
                    kind+" row "+row+" returns to poster when paused, restarted or repeated");
                bool animated=false,contained=true;
                int visible=int.MaxValue,maxWidth=0;
                for(int i=0;i<28;i++)
                {
                    var frame=Frame(row,BannerArt.Period*i/28);
                    animated|=!frame.SequenceEqual(poster);
                    int count=0;
                    for(int j=0;j<frame.Length;j++)
                    {
                        if((uint)frame[j]>>24<112)continue;
                        count++;
                        maxWidth=Math.Max(maxWidth,Math.Abs(2*(j%54)-53));
                        if(j/54<2||j/54>51)contained=false;
                    }
                    visible=Math.Min(count,visible);
                }
                Check(animated&&contained&&visible>=32&&maxWidth<=(kind.IsGilded()?46:36),
                    $"{kind} row {row} moving, visible {visible}, within rail {maxWidth}");
                unique.Add(Convert.ToBase64String(System.Runtime.InteropServices.MemoryMarshal.AsBytes(poster.AsSpan())));
            }
            Check(unique.Count==3,kind+" separate designs for each running row");
        }
    }
}
