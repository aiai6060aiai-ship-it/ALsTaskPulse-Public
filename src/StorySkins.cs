// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    // Title, task and completion areas are independent. The header can be
    // light even when the list below it uses a dark palette.
    private sealed class StoryColors(string header,string title,string line,string accent,string count,string read,
        string footer,string timer,string? end=null,string text="#0C1D35",string sub="#50617A",
        string paper="#FFFFFF")
    {
        public readonly SolidColorBrush Header=ColorOf(header),Title=ColorOf(title),Edge=ColorOf(line),
            Accent=ColorOf(accent),Live=ColorOf(count),Done=ColorOf(read),Footer=ColorOf(footer),
            Timer=ColorOf(timer),End=ColorOf(end??timer),Ink=ColorOf(text),Sub=ColorOf(sub),Paper=ColorOf(paper);
    }
    private static readonly Dictionary<SkinKind,StoryColors> Stories=new()
    {
        [SkinKind.Cinema]=new("#FF7658","#0D1C36","#C7CFDB","#C53012","#FF5836","#FFC536","#FFF6F3","#101C33"),
        [SkinKind.Express]=new("#FFFFFF","#091E35","#BDCCDE","#D50025","#DC0027","#FFEC18","#0C2847","#071D38","#FFEF22"),
        [SkinKind.Calico]=new("#FFA6C1","#380F21","#FFCCD9","#B41548","#FF97B6","#FFAF53","#FFEDF2","#19121B",text:"#261220",sub:"#695868"),
        [SkinKind.Honey]=new("#FFCF32","#121119","#CACFD5","#914400","#FFBF00","#96DDFF","#FFFAEF","#13131B",text:"#13131B"),
        [SkinKind.Polar]=new("#FFFFFF","#071E49","#A7D3FF","#0755CD","#0057E5","#F12233","#E2F3FF","#061E48",text:"#081E48",sub:"#405C82"),
        [SkinKind.Knight]=new("#DCE0ED","#0B1933","#B8C2D5","#B30916","#FFC936","#BA0917","#FFFFFF","#0B1933"),
        [SkinKind.Jester]=new("#FFF6E6","#291447","#9565BA","#FFDB49","#FFCA29","#EE2937","#412963","#FFD21D","#FFF9FF","#FFFBFF","#D6C4EF","#291646"),
        [SkinKind.Lion]=new("#A60018","#FFF9EA","#D1D2D7","#AA0016","#FFBA15","#AF1026","#FFFFFF","#9E0011",
            text:"#151B26",sub:"#595D67"),
        [SkinKind.Wizard]=new("#B29CFB","#171432","#665691","#D5BEFF","#FFD34E","#FFCE42","#1C193F","#C5ADFF","#FFDF64","#FFFFFF","#D3CAEF","#171330"),
        [SkinKind.Ghost]=new("#283B59","#FFF6E2","#7395B8","#95F3D0","#96F7D4","#FFEE91","#19263A","#FFEB80",
            text:"#F8FCFF",sub:"#BFD7F1",paper:"#131E32"),
        [SkinKind.RoyalSeal]=new("#881125","#FFF5DF","#BA905C","#8C0E15","#8F0B19","#8F0B19",
            "#F8EDDC","#870C12",text:"#341907",sub:"#765334",paper:"#FAF0E2")
    };
    private readonly BannerArt.Theme? banner;
    internal bool Gilded=>banner?.Gilded==true;
    private static readonly Dictionary<SkinKind,StoryColors> BannerColors=[];
    private StoryColors? GetStory(SkinKind kind)
    {
        if(Journey?.Paint is {} paint)
        {
            if(!Stories.TryGetValue(kind,out var colors))
                Stories[kind]=colors=new(paint.Base,paint.Ink,paint.Rule,paint.Accent,paint.Count,paint.Light,
                    paint.Foot,paint.Ink,paint.Light,text:paint.Ink,sub:paint.Sub,paper:paint.Base);
            return colors;
        }
        if(banner==null)return Stories.GetValueOrDefault(kind);
        if(BannerColors.TryGetValue(kind,out var c))return c;
        string ink=banner.Accent;
        return BannerColors[kind]=Gilded?
            new(banner.Rail,"#FFF3D3","#C4A47D",ink,ink,ink,"#FAF3E6",ink,
                text:"#301F19",sub:"#644835",paper:"#FBF5EA"):
            new("#DCE0ED","#0B1933","#B8C2D5",ink,"#FFC936",ink,"#FFFFFF","#0B1933");
    }
    private readonly StoryColors? story;
    private Brush BadgeInk(bool done)=>Gilded?story!.Title:Layout switch
    {
        SkinKind.RoyalSeal=>story!.Title,
        SkinKind.Knight or SkinKind.Lion=>done?Gilt:Brushes.White,
        SkinKind.Polar when done=>Ruby,
        SkinKind.Ghost=>done?story!.End:Blue,
        SkinKind.Jester=>done?Text:Gilt,
        SkinKind.Express when Journey!=null&&done=>story!.End,
        SkinKind.Wizard or SkinKind.Express when done=>Gilt,
        _=>Text
    };
    private Brush BadgeRule=>Layout switch
    {
        SkinKind.RoyalSeal=>ColorOf("#E8B553"),
        SkinKind.Knight or SkinKind.Lion=>Gilt,
        SkinKind.Polar=>Brushes.Transparent,
        SkinKind.Express when Journey!=null=>Journey.Paint.Route,
        SkinKind.Cinema=>Night,
        SkinKind.Jester or SkinKind.Wizard=>Lilac,
        _=>Blue
    };
    internal bool Story=>story!=null;
    internal int BodyTop=>Kind==SkinKind.RoyalSeal||Gilded?74:65;
    internal int DividerHeight=>Kind==SkinKind.RoyalSeal?17:13;
    internal int BottomInset=>Gilded?25:Kind switch{SkinKind.Ghost=>34,SkinKind.RoyalSeal=>21,_=>9};
    internal SolidColorBrush DoneText=>Layout==SkinKind.Express?Brushes.White:Kind==SkinKind.Vinyl?Ivory:Text;
    internal SolidColorBrush DoneSub=>Journey!=null?Journey.Paint.Soft:Kind==SkinKind.Express?ExpressSub:Kind==SkinKind.Vinyl?Rose:Sub;
    internal SolidColorBrush FailureInk=>Layout is SkinKind.Express or SkinKind.Vinyl?ColorOf("#FFD9D9"):Red;
    internal SolidColorBrush TimerInk(bool done)=>done?story!.End:story!.Timer;
    internal Brush Swatch=>story?.Header??(Illustrated?Cover:Kind==SkinKind.Vinyl?Wine:PanelFill);
    private void ShapeCount(System.Windows.Controls.Border box)
    {
        box.CornerRadius=new(0);box.Height=Kind==SkinKind.Honey?18:22;
        box.MinWidth=Kind==SkinKind.Honey?27:22;
        box.Padding=new(Layout==SkinKind.Knight?7:5,0,Layout==SkinKind.Knight?7:5,0);
        box.SizeChanged+=(_,_)=>{
            double w=box.ActualWidth,h=box.ActualHeight;
            if(w<=0||h<=0)return;
            Point[] points=Kind switch
            {
                SkinKind.Honey=>[new(5,0),new(w-5,0),new(w,h/2),new(w-5,h),new(5,h),new(0,h/2)],
                SkinKind.Lion=>[new(0,0),new(w,0),new(w,h),new(w/2,h-3),new(0,h)],
                _=>[new(10,0),new(w-10,0),new(w,h/2),new(w-10,h),new(10,h),new(0,h/2)]
            };
            var shape=new StreamGeometry();
            using(var ctx=shape.Open())
            {
                ctx.BeginFigure(points[0],true,true);
                ctx.PolyLineTo(points[1..],false,false);
            }
            box.Clip=Freeze(shape);
        };
    }
    private static readonly SolidColorBrush ExpressSub=ColorOf("#B8DFF5"),Ribbon=ColorOf("#B6141B"),
        Gilt=ColorOf("#FFD039"),Night=ColorOf("#0E1930"),Ruby=ColorOf("#FE213C"),Mail=ColorOf("#0557CF");
    private static readonly Brush Armor=Fade("#F3F5FC","#CCD3E6",90),Stage=ColorOf("#4B2E6D"),
        Spell=ColorOf("#30295B"),Peony=ColorOf("#FFBDD1"),HoneyRim=ColorOf("#D89204"),
        SoftCoral=ColorOf("#DC412F"),Pink=ColorOf("#ED5182"),Lilac=ColorOf("#A585FC");
    private static readonly Dictionary<string,BitmapSource> ArtCache=[];
    // Each embedded strip contains the original emblem, three running
    // phases and a completion stamp. Decode once, never on animation ticks.
    internal static BitmapSource SkinArt(string name,int cell=-1)
    {
        string key=cell<0?name:name+cell;
        if(ArtCache.TryGetValue(key,out var image))return image;
        if(cell>=0)
        {
            var strip=SkinArt(name);
            int w=strip.PixelHeight;
            return ArtCache[key]=Freeze(new CroppedBitmap(strip,new Int32Rect(cell*w,0,w,w)));
        }
        var bmp=new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption=BitmapCacheOption.OnLoad;
        bmp.UriSource=new Uri("pack://application:,,,/ALsTaskPulse;component/Assets/Skins/"+name+".png");
        bmp.EndInit();
        return ArtCache[key]=Freeze(bmp);
    }
    private readonly BitmapSource?[] sprites=new BitmapSource?[5];
    private void StoryGlyph(DrawingContext dc,GlyphRole role,int index,double t,bool moving)
    {
        if(role==GlyphRole.Logo)
        {
            var emblem=sprites[0]??=SkinArt(Kind.ToString(),0);
            if(moving)DrawEmblem(dc,emblem,t);
            else
            {
                if(Kind==SkinKind.Knight)dc.PushClip(Emblem.HelmCrop);
                dc.DrawImage(emblem,new Rect(0,0,32,32));
                if(Kind==SkinKind.Knight)dc.Pop();
            }
            return;
        }
        bool done=role==GlyphRole.Complete;
        if(Kind==SkinKind.Wizard&&!done)
        {
            Spellbook.Draw(dc,index,moving?t:0);
            return;
        }
        int frame=done?4:1+Math.Max(0,index)%3;
        moving&=!done;
        double phase=moving?t*Math.Tau/2.1+index*.82:0;
        double wave=Math.Sin(phase),lift=moving?(1-Math.Cos(phase))*.5:0;
        if(Kind==SkinKind.Express&&!done)
        {
            dc.DrawEllipse(Paper,PenFor(Text,3.3),new(16,16),9.7,9.7);
            if(index==0)dc.DrawEllipse(Blue,null,new(16,16),4.45+wave,4.45+wave);
            else if(moving)
            {
                double r=4.4*Math.Max(0,Math.Cos(phase*1.6-index*2));
                if(r>.01)dc.DrawEllipse(Blue,null,new(16,16),r,r);
            }
            return;
        }
        double size=(Kind,done) switch
        {
            (SkinKind.Cinema,false)=>33,(SkinKind.Calico,false)=>31,
            (SkinKind.Knight,_) or (SkinKind.Lion,true) or (SkinKind.Wizard,true) or (SkinKind.Jester,true)=>36,
            (SkinKind.Express,true)=>30,
            (SkinKind.Ghost,false)=>37,
            (SkinKind.RoyalSeal,false)=>44,(SkinKind.RoyalSeal,true)=>39,
            _=>33
        };
        double tilt=0,y=0;
        double clock=t+index*.39;
        double u=Cycle(clock/3.4);
        if(moving)
        {
            if(StoryAction(dc,frame,clock,size))return;
            switch(Kind)
            {
                case SkinKind.Cinema:
                    tilt=66*clock;break;
                case SkinKind.Calico:
                    double step=Beat(Cycle(clock/1.86));
                    y=-3.4*step;tilt=(index%2==0?-8:8)*step;break;
                case SkinKind.Knight:
                    tilt=1.6*wave;y=-.67*lift;break;
                case SkinKind.Jester:
                    double jump=Beat(Cycle(clock/2.4));
                    tilt=15*jump-7*Beat(Cycle(clock/2.4-.12));y=-3.25*jump;break;
                case SkinKind.RoyalSeal: tilt=-3*Beat(u);y=-1.23*Beat(u);break;
            }
        }
        dc.PushTransform(new RotateTransform(tilt,16,16));
        dc.PushTransform(new TranslateTransform(0,y));
        double origin=(32-size)/2;
        dc.DrawImage(sprites[frame]??=SkinArt(Kind.ToString(),frame),new Rect(origin,origin,size,size));
        dc.Pop();dc.Pop();
    }
}
