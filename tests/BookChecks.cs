// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Skin.Spellbook;

internal static partial class Program
{
    private static void BookChecks(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var skin=new Skin(SkinKind.Wizard);
        DrawingVisual Canvas()
        {
            var visual=new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(visual,BitmapScalingMode.HighQuality);
            return visual;
        }
        void Book(DrawingContext dc,int index,double t,double x,double y,double size,bool moving=true)
        {
            dc.PushTransform(new TranslateTransform(x,y));
            skin.DrawGlyph(dc,GlyphRole.Running,new(size,size),index,t,moving);
            dc.Pop();
        }
        int[] At(int row,double t,bool moving=true,int zoom=1)
        {
            int w=48*zoom;
            var visual=Canvas();
            using(var dc=visual.RenderOpen())Book(dc,row,t,8*zoom,8*zoom,32*zoom,moving);
            var data=new int[w*w];
            PaintEmblem(visual,w,w).CopyPixels(data,w*4,0);
            return data;
        }
        if(preview)
        {
            var contact=Canvas();
            using(var dc=contact.RenderOpen())
            {
                dc.DrawRectangle(skin.Paper,null,new Rect(0,0,1248,648));
                for(int i=0;i<24;i++)
                {
                    double t=i*Slot/24;
                    Book(dc,0,t,i%8*156+14,i/8*162+10,128);
                    Book(dc,0,t,i%8*156+62,i/8*46+496,32);
                }
            }
            EmblemPng(PaintEmblem(contact,1248,648),"book-turn");
        }
        var rest=At(0,0);
        var lifted=At(0,Slot/2);
        Check(!lifted.SequenceEqual(rest),"Wizard raises a page");
        for(int row=0;row<10;row++)
        {
            Check(At(row,Period).SequenceEqual(rest)&&At(row,Slot/2,false).SequenceEqual(rest)&&
                Enumerable.Range(0,3).All(i=>At(row,(i+.5)*Slot).SequenceEqual(i==row%3?lifted:rest)),
                $"Wizard row {row+1} takes its turn in order, rests at pause and loop boundary");
        }

        var old=new Sequence();
        var added=new Sequence();
        Check(old.RowAt(0,0)==0&&old.RowAt(1,Slot/2)==0&&added.RowAt(0,Slot/2)==-1&&
            old.RowAt(1,Slot)==1&&added.RowAt(0,Slot)==0&&old.RowAt(0,1.4*Slot)==1&&old.RowAt(0,2*Slot)==0,
            "An insertion and removal wait for the current page to settle before changing the order");

        // One slot at 0.8x and 120 updates/s. Only the paper and its star move.
        int n=(int)Math.Round(Slot*120/.8);
        var frames=Enumerable.Range(0,n+1).Select(i=>At(0,i*.8/120)).ToArray();
        var fixedPixels=Enumerable.Range(0,rest.Length).Where(i=>i/48>=34||i%48 is <10 or >37).ToArray();
        Check(frames.All(p=>fixedPixels.All(i=>p[i]==rest[i])),"Bookmark, cover corners and margins stay fixed");
        Check(frames[0].SequenceEqual(frames[^1])&&frames.Take(6).Concat(frames.TakeLast(6)).All(p=>p.SequenceEqual(rest)),
            "The flat page holds before and after the turn");

        // Track cream paper above the printed page line, clear of the gold star.
        double Tip(double t)
        {
            const int z=4,w=48*z;
            var pixels=At(0,t,zoom:z);
            var paper=Enumerable.Range(11*z*w,5*z*w).Where(i=>{
                int r=(pixels[i]>>16)&255;
                return r>170&&(pixels[i]&255)>.68*r;
            }).ToArray();
            if(paper.Length==0)return double.NaN;
            return paper.TakeWhile(i=>i/w<=paper[0]/w+1).Average(i=>(i%w+.5)/z);
        }
        var tips=Enumerable.Range(-12,25).Select(i=>Tip(Slot/2+i*Turn/48)).ToArray();
        Console.WriteLine("Paper X (DIP): "+string.Join(" ",tips.Select(x=>x.ToString("F2"))));
        Check(tips[0]>29&&tips[^1]<19&&Math.Abs(tips[12]-24)<2&&tips.Zip(tips.Skip(1)).All(p=>
            p.First-p.Second is >=-.15 and <1.8),"The visible edge sweeps from right to left once without reversing or disappearing");
        app.Shutdown();
    }
}
