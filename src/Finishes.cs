// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    public SkinKind Kind {get;}
    // The hearts and winged ace share Mango's rail, typography and controls.
    // Kind remains the persisted identity used for artwork and motion.
    internal SkinKind Layout=>Kind.LayoutKind();
    public double Rate {get;}
    public static Skin From(Settings settings)=>new(settings.Palette,settings.Rate){IconSize=settings.IconSize};
    public bool Illustrated=>Story||Layout is SkinKind.Robot or SkinKind.Orbit or SkinKind.Mango or SkinKind.Sand;
    internal bool AccentLayout=>Story||Layout is SkinKind.Mango or SkinKind.Sand or SkinKind.Vinyl;
    public bool NewSkin=>Illustrated||Kind is SkinKind.Silver or SkinKind.Carbon or SkinKind.Vinyl;
    internal int IconSize {get;set;}=Settings.DefaultIconSize;
    internal double BadgeMarkSize=>IconSize;
    internal double HeaderMarkSize=>IconSize*1.2;
    // All skins reserve the same area for the icon and the same pitch for
    // each counter. Keep a 99+ label legible even at the smallest setting.
    internal int HandleWidth=>34+(IconSize+1)/2;
    private int BadgeBand=>IconSize+14;
    private const int CountPitch=30;
    private int ResultBand=>BadgeBand+CountPitch-2;
    internal double BadgeMarkY=>BadgeBand*.5;
    internal double HeaderMarkY=>Gilded?41:Layout switch
    {
        SkinKind.Calico=>33, _ when Story=>30,_=>29
    };
    internal double HeaderMarkX=>Gilded?34:Layout switch{SkinKind.Calico=>49,SkinKind.Ghost=>44,_ when Story=>39,SkinKind.Mango=>29,SkinKind.Sand or SkinKind.Vinyl=>36,_=>Illustrated?34:30};
    public int Radius=>Story?24:Layout switch{SkinKind.Cloud=>24,
        SkinKind.Robot or SkinKind.Orbit or SkinKind.Sand=>23,SkinKind.Mango=>24,SkinKind.Vinyl=>20,
        SkinKind.Silver=>19,SkinKind.Carbon=>22,_=>18};
    public static readonly FontFamily Mono=new("Cascadia Mono, Consolas, Microsoft YaHei UI");
    public static readonly FontFamily Serif=new("Georgia, Noto Serif SC, STZhongsong, SimSun");
    private static readonly Brush CloudButton=ColorOf("#C0FFFFFF");
    private static readonly Brush Cloud=PaintPanel();
    private static readonly FontFamily GildedWordmark=new("Times New Roman");
    // The frame follows the material, independently of the ink used by text
    // and glyphs. Reuse frozen brushes throughout the opening animation.
    internal static Pen TrimLine(string light,string shade,double width=1.35)=>Stroke(Fade(light,shade,90),width);
    private static readonly Dictionary<SkinKind,Pen> Frames=new()
    {
        [SkinKind.Cloud]=TrimLine("#FFFFFF","#ACBFEA",1),
        [SkinKind.Robot]=TrimLine("#54BAF7","#318DCE"),
        [SkinKind.Orbit]=TrimLine("#AE93FB","#8063D2"),
        [SkinKind.Silver]=TrimLine("#D4DAE3","#9CA6B3",1),
        [SkinKind.Carbon]=TrimLine("#C6A373","#77634E",1),
        [SkinKind.Mango]=TrimLine("#FFDD77","#DA8A18"),
        [SkinKind.Sand]=TrimLine("#52DABD","#139C89"),
        [SkinKind.Vinyl]=TrimLine("#F3B1BF","#B15D77",1),
        [SkinKind.Cinema]=TrimLine("#FFAB84","#DE5039"),
        [SkinKind.Express]=TrimLine("#FF8393","#CD2646"),
        [SkinKind.Calico]=TrimLine("#FF9CB9","#E76390"),
        [SkinKind.Honey]=TrimLine("#FFE477","#D68A0B"),
        [SkinKind.Knight]=TrimLine("#A6BBDC","#667FA5",1.5),
        [SkinKind.Jester]=TrimLine("#E3AC59","#A16AD0",1.5),
        [SkinKind.Lion]=TrimLine("#FFE393","#C98420",1.5),
        [SkinKind.Wizard]=TrimLine("#D4B9FF","#8663D4",1.5),
        [SkinKind.Ghost]=TrimLine("#8BC6D5","#5679A8",1.5),
        // The shield and scroll have their own gilded artwork. Use this
        // line only on the rectangular notification and detail cards.
        [SkinKind.SwordPact]=TrimLine("#DCB365","#AC7639",1)
    };
    private Pen FrameLine=>Journey?.Frame??Frames[Layout];
    internal Brush FrameBrush=>Gilded?Frames[SkinKind.SwordPact].Brush:FrameLine.Brush;

    public Brush ButtonFill=>Journey!=null&&Dark?Journey.Paint.Bottom:Kind switch{SkinKind.Carbon=>Bronze,SkinKind.Jester=>Bronze,SkinKind.Wizard=>Spell,SkinKind.Ghost=>JadePrimary,_=>Blue};
    private static readonly Brush Bronze=ColorOf("#815B2C"),Sky=ColorOf("#8AD7FF"),Violet=ColorOf("#C4B6FF");
    private static readonly Pen SkyRim=Stroke(ColorOf("#4BA8E7"),1.1),VioletRim=Stroke(ColorOf("#9473E8"),1.1);
    private Brush Cover=>story?.Header??Layout switch{SkinKind.Mango=>Sun,SkinKind.Sand=>Seafoam,SkinKind.Robot=>Sky,_=>Violet};
    private Pen InnerRim=>Layout switch{SkinKind.Mango=>SunRim,SkinKind.Sand=>SeafoamRim,SkinKind.Robot=>SkyRim,_=>VioletRim};
    internal Brush FoldText=>Kind switch{SkinKind.Silver=>Text,SkinKind.Carbon=>Sub,_=>Blue};
    private static readonly Brush JadePrimary=ColorOf("#087457");
    private Brush MarkFill=>LogoFill;
    public Brush PanelFill=>Kind==SkinKind.Cloud?Cloud:Paper;
    public Brush FoldFill=>Kind==SkinKind.Jester?Stage:Kind==SkinKind.Wizard?Spell:Kind is SkinKind.Cloud or SkinKind.Robot?Tint:Brushes.Transparent;

    // The panel and badge share the same normalized brush. No bitmaps,
    // capture operations, or per-frame background blur are needed.
    private static Brush PaintPanel()
    {
        var bounds=new Rect(0,0,300,395);
        var drawing=new DrawingGroup{ClipGeometry=new RectangleGeometry(bounds)};
        using(var dc=drawing.Open())
        {
            void Light(string rgb,Point center,double w,double h)
            {
                var c=ColorOf(rgb).Color;
                dc.DrawEllipse(new RadialGradientBrush(c,Color.FromArgb(0,c.R,c.G,c.B)),null,center,w,h);
            }
            dc.DrawRectangle(Fade("#DFEAFF","#F7FAFE",62),null,bounds);
            Light("#BEBAEDFF",new(264,0),150,118);
            Light("#FAFFFFFF",new(36,62),170,126);
            Light("#7EC9BEFE",new(39,395),170,108);
        }
        return Freeze(new DrawingBrush(drawing){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=bounds,Stretch=Stretch.Fill});
    }
    public void DrawShell(DrawingContext dc,RectangleGeometry mask,bool? badgeLogo=null,Size? badgeSize=null)
    {
        var r=mask.Rect;
        // Width is shared by the live drawer and projected skins. A change
        // of direction should always reuse the same blend at the same width.
        var badge=badgeSize??new Size(HandleWidth,r.Height);
        double progress=(r.Width-badge.Width)/(Views.Width-badge.Width);
        double panel=RevealMotion.Smooth(.13,.45,progress);
        if(Gilded){DrawGildedShell(dc,r,progress);return;}
        dc.PushClip(mask);
        if(Story)StoryShell(dc,r,mask.RadiusX,badgeLogo,badge,progress,panel);
        else if(Illustrated)
        {
            dc.DrawRectangle(Cover,null,r);
            if(panel>0)
            {
                if(panel<1)dc.PushOpacity(panel);
                DrawPanel(dc,r,mask.RadiusX);
                if(panel<1)dc.Pop();
            }
        }
        else dc.DrawRectangle(PanelFill,null,r);
        var pen=FrameLine;
        double inset=pen.Thickness/2;
        r.Inflate(-inset,-inset);
        dc.DrawRoundedRectangle(null,pen,r,mask.RadiusX-inset,mask.RadiusY-inset);
        dc.Pop();
    }
    private void DrawPanel(DrawingContext dc,Rect r,double radius)
    {
        double inset=Math.Clamp(r.Width*.06,2.6,6);
        var rim=r;rim.Inflate(-inset,-inset);
        double round=Math.Max(0,radius-inset);
        dc.DrawRoundedRectangle(null,InnerRim,rim,round,round);
        double y=r.Top+Views.HeaderHeight;
        if(Layout==SkinKind.Mango&&r.Width>MangoRail)
            dc.DrawRectangle(Paper,null,new Rect(r.Left+MangoRail,r.Top,r.Width-MangoRail,r.Height));
        else if(Kind==SkinKind.Sand&&y+inset<r.Bottom)
            DrawScreen(dc,new(r.X+inset,y,r.Width-2*inset,r.Bottom-inset-y));
        else if(Kind==SkinKind.Robot&&y<r.Bottom)
        {
            dc.DrawRectangle(Paper,null,new Rect(r.Left,y,r.Width,r.Bottom-y));
            dc.DrawLine(SkyRim,new(r.Left,y),new(r.Right,y));
        }
        else if(Kind==SkinKind.Orbit&&r.Bottom>y+inset)
        {
            double h=r.Bottom-y-inset;
            dc.DrawRoundedRectangle(Paper,VioletRim,new Rect(r.X+inset,y,r.Width-2*inset,h),12,12);
        }
    }
    private void DecorateHeader(Grid grid,bool wide)
    {
        void Rule(double h,int bottom,Brush ink)
        {
            var line=new Border{Height=h,Background=ink,VerticalAlignment=VerticalAlignment.Bottom,IsHitTestVisible=false};
            grid.Children.Add(Gap(line,Layout==SkinKind.Mango&&!wide?62:15,0,15,bottom));
        }
        if(Kind==SkinKind.Silver||Layout==SkinKind.Mango&&!wide)Rule(1,0,Edge);
        if(Kind==SkinKind.Vinyl)for(int i=0;i<3;i++)Rule(.65,i*3,Grooves.Brush);
    }
    private Border NewHeaderButton(string glyph,bool selected)
    {
        if(glyph is "\uE718" or "\uE713" or "\uE81C")
        {
            bool pin=glyph=="\uE718";
            int size=Illustrated?23:21;
            ImageSource art=glyph=="\uE81C"?TaskArt.Get(Kind,TaskArt.Mark.History):
                TaskArt.Get(Kind,pin?TaskArt.Mark.Pin:TaskArt.Mark.Gear);
            var icon=new ToolGlyph(this,art,pin,selected,size);
            return Box(icon,selected?Alpha(Story?story!.Title:Blue,44):Brushes.Transparent,8);
        }
        if(Story)
        {
            var color=Kind==SkinKind.Ghost?Blue:story!.Title;
            return Box(Icon(glyph,color,19),selected?Alpha(color,36):Brushes.Transparent,8);
        }
        var ink=selected?Blue:Kind==SkinKind.Carbon?Sub:Text;
        if(NewSkin)return Box(Icon(glyph,ink,Illustrated?18:16),selected?Tint:Brushes.Transparent,9);
        var background=Kind==SkinKind.Cloud?CloudButton:Brushes.Transparent;
        var box=Box(Icon(glyph,ink,15),background,Kind==SkinKind.Cloud?15:8);
        box.BorderBrush=selected?Blue:Kind==SkinKind.Cloud?Brushes.White:Edge;
        box.BorderThickness=new(1);
        return box;
    }
    public Border FoldFace(FoldCaption caption)
    {
        UIElement content=caption;
        if(Kind is SkinKind.Orbit or SkinKind.Sand or SkinKind.Vinyl)
        {
            Border Hairline(HorizontalAlignment side)=>new(){Height=1,Width=66,Background=RowRule(false),HorizontalAlignment=side};
            content=new Grid{Children={Hairline(HorizontalAlignment.Left),Hairline(HorizontalAlignment.Right),caption}};
        }
        if(Kind==SkinKind.Honey)
        {
            var trail=new Image{Source=SkinArt("Trail"),Width=57,HorizontalAlignment=HorizontalAlignment.Left,Stretch=Stretch.Uniform};
            var dots=new Grid{Children={trail,caption}};
            for(int x=58;x<267;x+=5)
                if(x<78||x>197)dots.Children.Add(Gap(new Border{Width=2,Height=1,Background=Blue,
                    VerticalAlignment=VerticalAlignment.Top,HorizontalAlignment=HorizontalAlignment.Left},x,19));
            content=dots;
        }
        if(Kind==SkinKind.Wizard)
        {
            var stars=new Grid{Children={caption}};
            foreach(var side in new[]{HorizontalAlignment.Left,HorizontalAlignment.Right})
            {
                var star=Label("✦",13,Gilt);star.HorizontalAlignment=side;stars.Children.Add(Gap(star,59,0,59));
            }
            content=stars;
        }
        var face=Box(content,FoldFill,Kind switch{SkinKind.Wizard or SkinKind.Jester=>14,SkinKind.Cloud=>11,SkinKind.Robot=>15,_=>9});
        face.Height=30;
        return face;
    }
    public sealed class SectionLabel:StackPanel
    {
        // On the ink skin the number is inline with its label.
        internal FrameworkElement? Counter=>digit==null?null:(FrameworkElement)Children[^1];
        private readonly string title;
        private readonly TextBlock label;
        private readonly TextBlock? digit;
        private readonly Skin skin;
        public SectionLabel(Skin skin,bool done)
        {
            this.skin=skin;title=done?"已完成 · 未读":"进行中";
            var color=done?skin.Green:skin.Blue;
            Orientation=Orientation.Horizontal;VerticalAlignment=VerticalAlignment.Center;
            label=skin.Label(title,skin.NewSkin?13.5:12.5,skin.Kind==SkinKind.Silver?skin.Sub:
                skin.Kind==SkinKind.Cloud||skin.NewSkin?skin.Text:color,true);
            if(done)label.Foreground=skin.DoneText;
            if(skin.Story){label.FontSize=15;label.FontWeight=FontWeights.Bold;}
            Children.Add(label);
            if(skin.NewSkin)
            {
                var fg=skin.Layout switch
                {
                    SkinKind.Robot=>done?skin.Green:Brushes.White,
                    SkinKind.Orbit=>done?skin.Text:skin.Blue,
                    SkinKind.Silver=>done?skin.Text:Vermilion,
                    SkinKind.Mango=>done?Brushes.White:skin.Text,
                    SkinKind.Sand=>skin.Text,
                    SkinKind.Vinyl=>done?Ivory:skin.Blue,
                    _=>skin.Blue
                };
                var bg=skin.Layout switch
                {
                    SkinKind.Mango=>done?skin.Blue:Sun,
                    SkinKind.Sand=>done?Apricot:SandCount,
                    _=>done?skin.Mint:skin.Kind==SkinKind.Robot?skin.Blue:Violet
                };
                if(skin.story is { } colors)
                {
                    bg=done?colors.Done:colors.Live;
                    fg=skin.Gilded?skin.story.Title:done?skin.Layout is SkinKind.Knight or SkinKind.Jester or SkinKind.Lion?Brushes.White:Night
                        :skin.Journey?.Paint.Dark==false||skin.Kind is SkinKind.Express?Brushes.White:Night;
                }
                digit=skin.Label("",skin.Story?13:skin.Illustrated?12:14,fg,true);
                if(skin.Kind==SkinKind.Vinyl)UseRecordDigits(digit,15);
                digit.HorizontalAlignment=HorizontalAlignment.Center;
                var box=skin.Box(digit,skin.Illustrated?bg:Brushes.Transparent,skin.Kind==SkinKind.Sand?5:10,new Thickness(4,0,4,0));
                box.Height=skin.Illustrated?17:21;box.MinWidth=skin.Illustrated?23:16;
                if(skin.Story)
                {
                    digit.FontWeight=FontWeights.Bold;box.MinWidth=25;box.Height=18;
                    if(skin.Gilded)skin.GildedCount(box,digit);
                    else if(!done&&skin.Kind==SkinKind.Honey||done&&skin.Layout is SkinKind.Lion or SkinKind.Knight)
                        skin.ShapeCount(box);
                }
                Children.Add(Gap(box,left:5));
            }
            else if(skin.Kind==SkinKind.Cloud)
            {
                digit=skin.Label("",11.5,color,true);digit.HorizontalAlignment=HorizontalAlignment.Center;
                var badge=skin.Box(digit,done?skin.Mint:skin.Tint,8,new Thickness(5,0,5,0));
                badge.Height=17;badge.MinWidth=21;
                Children.Add(Gap(badge,left:5));
            }
        }
        public void Set(int count,bool compact=false)
        {
            Visibility=count>0?Visibility.Visible:Visibility.Collapsed;
            string caption=compact?"未读":title;
            label.Text=caption;
            if(digit!=null)digit.Text=count.ToString("0");
            else label.Text=$"{caption}  {count}";
        }
    }
}
