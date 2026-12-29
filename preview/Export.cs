// SPDX-License-Identifier: MPL-2.0
using System.IO;
using System.Text;
namespace PulsePreview;
internal static partial class Program
{
    private static void ExportMotion()
    {
        // Sample at 50 Hz and display at 25 fps. No frozen holds or splices.
        IEnumerable<(BitmapSource image,double ms)> Frames(bool shortLoop)
        {
            foreach(var (poses,time) in TakeFrames(50,shortLoop))
                yield return (TakeSheet(poses,time,shortLoop,false),40);
        }
        bool joined=Catalog.Latest is Catalog.PixelWave or >=Catalog.Facet;
        SaveAnimation(Frames(true),"贴边开合_"+ExportTag+".gif",0,joined?20:37);
        SaveAnimation(Frames(false),"四套动效_"+ExportTag+".gif",joined?40:29,joined?62:54);
    }
    private static void CheckFrames()
    {
        var closed=Scene.Rest with{Open=false};
        void Inspect(string tag,Scene start,Scene target,int skin,bool left,double[] sample)
        {
            var set=Enumerable.Range(Catalog.Latest,4).Select(i=>new Pose(i,start){Target=target}).ToArray();
            double stride=target.Expanded||start.Expanded?598:440;
            var board=Render(1344,sample.Length*stride,.87,d=>{
                d.Box(0,0,1344,sample.Length*stride,0,"#DDE7F7");
                for(int j=0;j<sample.Length;j++)
                {
                    for(int i=0;i<4;i++)
                    {
                        var s=set[i];s.Advance(sample[j]-(j==0?0:sample[j-1]));
                        PanelArt.Draw(d,s,skin,168+i*336,(j+.5)*stride,left,-1,sample[j]);
                    }
                    d.Text($"{sample[j]*1000:F0} ms",8,j*stride+14,12,Muted,500);
                }
            });
            using var file=File.Create($".build/preview-{ExportTag}-{tag}.png");
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(board));png.Save(file);
        }
        Inspect("open",closed,Scene.Rest,1,false,[.035,.08,.125,.173,.23,.32,.5]);
        if(Catalog.Latest>=Catalog.Facet)
        {
            Inspect("shapes",closed,Scene.Rest,1,false,[.16,.24,.32,.38,.425,.47,.52,.57,.61,.68]);
            Inspect("return",Scene.Rest,closed,2,true,[.12,.21,.29,.36,.425,.5,.57,.645,.717]);
        }
        if(Catalog.Latest==Catalog.PixelWave)
            Inspect("flow",closed,Scene.Rest,1,false,[.24,.32,.40,.48,.56,.64,.72,.80]);
        if(Catalog.Latest==Catalog.Bookmark)
            Inspect("flow",closed,Scene.Rest,1,false,[.202,.281,.304,.324,.341,.363,.396,.426,.478]);
        Inspect("close",Scene.Rest,closed,2,true,[.052,.09,.13,.18,.265,.47]);
        Inspect("expand",Scene.Rest,new(true,5,true),1,false,[.06,.137,.23,.45]);
        Inspect("add",new(true,5,true),new(true,6,true),3,true,[.06,.122,.196,.58]);
        Inspect("remove",new(true,6,true),new(true,5,true),1,false,[.06,.122,.196,.58]);
        Inspect("shut",new(true,5,true),Scene.Rest,4,false,[.075,.125,.187,.46]);
        var poses=Enumerable.Range(Catalog.Latest,4).Select(i=>new Pose(i,closed){Target=Scene.Rest}).ToArray();
        double instant=Catalog.Latest==Catalog.PixelWave?.40:.16;
        foreach(var s in poses)s.Advance(instant);
        SaveImage("展开过程",Sheet(true,poses,instant,1));
    }
    // Opaque Pbgra32 captures. Use one palette for the whole animation so
    // stationary areas don't shimmer as WIC picks new colours each frame.
    private readonly record struct Swatch(byte Base,byte Tint,byte Amount);
    private static readonly byte[] Matrix4=[0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5];
    // A screen-locked pattern keeps the metal gradients smooth without
    // diffusing colour errors across a moving glyph or into the background.
    private static Swatch Mix(BitmapPalette palette,int r,int g,int b,byte nearest,int error)
    {
        var match=new Swatch(nearest,nearest,0);
        if(error<5||Catalog.Latest<Catalog.Quicksilver)return match;
        var a=palette.Colors[nearest];
        double score=error;
        for(int i=0;i<palette.Colors.Count-1;i++)
        {
            var c=palette.Colors[i];
            int x=c.R-a.R,y=c.G-a.G,z=c.B-a.B;
            int span=x*x+y*y+z*z;
            if(span==0||span>4800)continue;
            int projection=(r-a.R)*x+(g-a.G)*y+(b-a.B)*z;
            if(projection<=0)continue;
            double q=Math.Round(16d*projection/span)/16;
            double loss=error-2*q*projection+q*q*span+.106*q*(1-q)*span;
            if(loss>=score)continue;
            score=loss;
            match=new(nearest,(byte)i,(byte)(16*q));
        }
        return match;
    }
    private static BitmapSource IndexedFrame(BitmapSource image,BitmapPalette palette,Dictionary<int,Swatch> lookup,
        byte[] previous,bool first)
    {
        int w=image.PixelWidth,h=image.PixelHeight;
        int[] pixels=new int[w*h];
        image.CopyPixels(pixels,w*4,0);
        byte[] indices=new byte[pixels.Length];
        for(int i=0;i<pixels.Length;i++)
        {
            int value=pixels[i];
            if(!lookup.TryGetValue(value,out var swatch))
            {
                byte pick=0;
                int r=(value>>16)&255,g=(value>>8)&255,b=value&255;
                int distance=int.MaxValue;
                for(int k=0;k<palette.Colors.Count-1;k++)
                {
                    var c=palette.Colors[k];
                    int dr=r-c.R,dg=g-c.G,db=b-c.B;
                    int d=dr*dr+dg*dg+db*db;
                    if(d>=distance)continue;
                    pick=(byte)k;distance=d;
                    if(d==0)break;
                }
                swatch=Mix(palette,r,g,b,pick,distance);
                lookup.Add(value,swatch);
            }
            byte best=swatch.Amount>0&&Matrix4[((i/w&3)<<2)+(i%w&3)]<swatch.Amount?swatch.Tint:swatch.Base;
            indices[i]=!first&&previous[i]==best?(byte)(palette.Colors.Count-1):best;
            previous[i]=best;
        }
        return BitmapSource.Create(w,h,96,96,PixelFormats.Indexed8,palette,indices,w);
    }

    // WPF preview rendered at fixed intervals so UI load cannot change the comparison.
    private static void SaveAnimation(IEnumerable<(BitmapSource image,double ms)> frames,string name,int actionFrame,int restFrame)
    {
        var encoder=new GifBitmapEncoder();
        // Only buffer the start of the take while building the common palette.
        using var stream=frames.GetEnumerator();
        var lead=new Queue<(BitmapSource image,double ms)>();
        while(lead.Count<=Math.Max(actionFrame,restFrame)&&stream.MoveNext())lead.Enqueue(stream.Current);
        bool studio=Catalog.Latest>=Catalog.Quicksilver;
        var colors=new BitmapPalette(lead.ElementAt(restFrame).image,studio?73:110).Colors.ToList();
        colors.AddRange(new BitmapPalette(lead.ElementAt(actionFrame).image,studio?153:104).Colors);
        colors.AddRange(new[]{"#DFE8F8","#FFFFFF","#172B48","#63738E","#245BE2","#078269","#D5E1F5","#E4EEFF",
            "#E8F0FF","#DDF8F1","#D4DFFF","#BBF0E4","#364FE5","#20C6E6","#7762FF","#182037","#DFEAFF"}
            .Select(Ink.Color));
        // Preserve the shallow steps of the shadow and the porcelain highlights.
        if(studio)colors.AddRange(new[]{"#1B2533","#F5F7FA","#B3BFCD","#B8D8FF","#EACAA1","#9DDECA",
            "#E7BFA7","#192330","#1A2432","#1A2431","#182230","#172130"}.Select(Ink.Color));
        else for(int i=1;i<=12;i++)
        {
            colors.Add(System.Windows.Media.Color.FromRgb((byte)(223-4*i),(byte)(232-4*i),(byte)(248-3*i)));
            colors.Add(System.Windows.Media.Color.FromRgb((byte)(255-2*i),(byte)(255-i),255));
        }
        var palette=new BitmapPalette(colors.Distinct().Append(Colors.Magenta).ToList());
        var previous=new byte[lead.Peek().image.PixelWidth*lead.Peek().image.PixelHeight];
        byte transparent=(byte)(palette.Colors.Count-1);
        var lookup=new Dictionary<int,Swatch>();
        List<int> delays=[];
        double total=0;int emitted=0;
        while(lead.Count>0||stream.MoveNext())
        {
            var (image,ms)=lead.Count>0?lead.Dequeue():stream.Current;
            total+=ms;
            int target=2*(int)Math.Round(total/20);
            if(target<=emitted)continue;
            delays.Add(target-emitted);emitted=target;
            var indexed=IndexedFrame(image,palette,lookup,previous,delays.Count==1);
            encoder.Frames.Add(BitmapFrame.Create(indexed));
        }
        using var buffer=new MemoryStream();
        encoder.Save(buffer);
        var gif=buffer.ToArray();
        int start=13+((gif[10]&128)==0?0:3*(2<<(gif[10]&7)));
        // Keep the previous canvas for unchanged pixels. Every new loop begins opaque.
        using var file=File.Create(Path.Combine(Dir,name));
        file.Write(gif,0,start);
        file.Write([0x21,0xff,0x0b]);
        file.Write(Encoding.ASCII.GetBytes("NETSCAPE2.0"));
        file.Write([3,1,0,0,0]);
        int index=0;
        for(int i=start;i<gif.Length&&gif[i]!=0x3b;)
        {
            int block=i;
            if(gif[i]==0x21)
            {
                i+=2;
            }
            else if(gif[i]==0x2c)
            {
                int flags=gif[i+9];
                i+=11+((flags&128)==0?0:3*(2<<(flags&7)));
            }
            else throw new InvalidDataException("Unrecognized GIF block");
            while(gif[i]!=0)i+=1+gif[i];
            i++;
            if(gif[block]!=0x2c)continue;
            int delay=delays[index++];
            file.Write([0x21,0xf9,4,index==1?(byte)4:(byte)5,(byte)delay,(byte)(delay>>8),transparent,0]);
            file.Write(gif,block,i-block);
        }
        if(index!=delays.Count)throw new InvalidDataException("Incorrect preview frame count");
        file.WriteByte(0x3b);
    }
}


