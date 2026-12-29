// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using static ALsTaskPulse.Motion;
using Shape=System.Windows.Shapes.Path;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    internal readonly JourneyArt? Journey;
    public bool Dark=>Journey?.Paint.Dark==true||Kind is SkinKind.Jade or SkinKind.Carbon or SkinKind.Jester or SkinKind.Wizard or SkinKind.Ghost;
    public readonly SolidColorBrush Paper,Text,Sub,Soft,Blue,Tint,Green,Mint,Orange,Red,Blush,Edge,Track,Off;
    internal readonly SolidColorBrush RequestInk,RequestShade;
    public static readonly FontFamily Font=new("Segoe UI Variable Text, Microsoft YaHei UI, Microsoft YaHei");
    private static readonly FontFamily IconFont=new("Segoe Fluent Icons, Segoe MDL2 Assets");
    internal readonly IconMotion Icons=new();
    private static readonly Lazy<ResourceDictionary> Templates=new(()=>new ResourceDictionary
    {
        Source=new Uri("/ALsTaskPulse;component/Controls.xaml",UriKind.Relative)
    });
    public static ControlTemplate Control(string name)=>(ControlTemplate)Templates.Value[name];
    public static SolidColorBrush ColorOf(string hex)=>Freeze(new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)));
    private static LinearGradientBrush Fade(string a,string b,double degrees=0)=>
        Freeze(new LinearGradientBrush(ColorOf(a).Color,ColorOf(b).Color,degrees));
    private static readonly Brush LogoFill=Fade("#7762FF","#20C6E6",55);
    public Skin(SkinKind kind=Settings.DefaultPalette,double rate=1)
    {
        if(kind.IsBanner())banner=BannerArt.Catalog[kind];
        if(kind.IsJourney())Journey=JourneyCatalog.Get(kind);
        Kind=kind;Rate=rate;Icons.RowSpeed=rate;
        SolidColorBrush Pick(string day,string night)=>ColorOf(Dark?night:day);
        Paper=ColorOf("#FFFFFF");
        Orange=Pick("#A44A0B","#FFBE7A");
        Red=Pick("#BF3450","#FF9CAB");Blush=Pick("#FFE9EF","#4A2836");
        if(kind==SkinKind.Cloud)
        {
            Paper=ColorOf("#F8FBFF");Text=ColorOf("#172B48");Sub=ColorOf("#63738E");Soft=ColorOf("#EAF1FD");
            Blue=ColorOf("#245BE2");Tint=ColorOf("#E4EEFF");Green=ColorOf("#078269");Mint=ColorOf("#DDF8F1");
            Edge=ColorOf("#D5E1F5");Track=ColorOf("#DAE0EE");Off=ColorOf("#909BB1");
        }
        else if(kind==SkinKind.Jade)
        {
            Paper=ColorOf("#101B1C");Text=ColorOf("#E9F2F1");Sub=ColorOf("#91A5AC");Soft=ColorOf("#1B2B2B");
            Blue=ColorOf("#76F5C1");Tint=ColorOf("#203932");Green=ColorOf("#75CCFF");Mint=ColorOf("#1E3640");
            Edge=ColorOf("#324240");Track=ColorOf("#344C4B");Off=ColorOf("#526863");
        }
        else if(kind==SkinKind.Ink)
        {
            Paper=ColorOf("#FFFDF8");Text=ColorOf("#2B2929");Sub=ColorOf("#736F68");Soft=ColorOf("#F1EBE1");
            Blue=ColorOf("#BA3B29");Tint=ColorOf("#FAE6DB");Green=ColorOf("#376350");Mint=ColorOf("#DEEBDE");
            Edge=ColorOf("#D6D0C6");Track=ColorOf("#D9D1C6");Off=ColorOf("#94897D");
        }
        else if(kind==SkinKind.Robot)
        {
            Paper=ColorOf("#FEFEFF");Text=ColorOf("#10233B");Sub=ColorOf("#53657C");Soft=ColorOf("#EDF6FD");
            Blue=ColorOf("#114DC1");Tint=ColorOf("#D6ECFF");Green=ColorOf("#07644E");Mint=ColorOf("#BFF9E7");
            Edge=ColorOf("#BEDDF6");Track=ColorOf("#BCD9EF");Off=ColorOf("#8099B3");
        }
        else if(kind==SkinKind.Orbit)
        {
            Paper=ColorOf("#FEFDFF");Text=ColorOf("#111631");Sub=ColorOf("#5F6481");Soft=ColorOf("#F0EDFF");
            Blue=ColorOf("#3028A7");Tint=ColorOf("#E5DFFF");Green=ColorOf("#695008");Mint=ColorOf("#FFEA96");
            Edge=ColorOf("#D0C8FC");Track=ColorOf("#D0C7F7");Off=ColorOf("#9694B4");
        }
        else if(kind==SkinKind.Silver)
        {
            Paper=ColorOf("#F9F9FA");Text=ColorOf("#191B1D");Sub=ColorOf("#646A72");Soft=ColorOf("#EDEEF0");
            Blue=ColorOf("#C43808");Tint=ColorOf("#FBE5DB");Green=ColorOf("#31353A");Mint=ColorOf("#E6E8EB");
            Edge=ColorOf("#CFD2D6");Track=ColorOf("#D3D5D9");Off=ColorOf("#8A9096");
        }
        else if(kind==SkinKind.Carbon)
        {
            Paper=ColorOf("#151518");Text=ColorOf("#F7F7F7");Sub=ColorOf("#B5B5BB");Soft=ColorOf("#252529");
            Blue=ColorOf("#F2D299");Tint=ColorOf("#393227");Green=ColorOf("#E5CA98");Mint=ColorOf("#373126");
            Edge=ColorOf("#444448");Track=ColorOf("#4C4B50");Off=ColorOf("#64636A");
        }
        else if(Layout==SkinKind.Mango)
        {
            Text=ColorOf("#0D1D39");Sub=ColorOf("#54637A");Soft=ColorOf("#F3F5FA");
            Blue=ColorOf("#144ED6");Tint=ColorOf("#E4EDFF");Green=ColorOf("#16439F");Mint=ColorOf("#FFF0BB");
            Edge=ColorOf("#C5CDDB");Track=ColorOf("#C8D3E8");Off=ColorOf("#8491AC");
        }
        else if(kind==SkinKind.Sand)
        {
            Text=ColorOf("#0E2139");Sub=ColorOf("#495D6B");Soft=ColorOf("#EBF8F5");
            Blue=ColorOf("#006350");Tint=ColorOf("#CAF8EA");Green=ColorOf("#046454");Mint=ColorOf("#D0F9E9");
            Edge=ColorOf("#A0DBCB");Track=ColorOf("#A0D6CB");Off=ColorOf("#65978A");
        }
        else if(kind==SkinKind.Vinyl)
        {
            Paper=ColorOf("#FFF5F5");Text=ColorOf("#401423");Sub=ColorOf("#795D69");Soft=ColorOf("#F6E6E9");
            Blue=ColorOf("#951631");Tint=ColorOf("#FCE1E8");Green=ColorOf("#76233B");Mint=ColorOf("#F4DDE5");
            Edge=ColorOf("#E6B5C1");Track=ColorOf("#DDB0BF");Off=ColorOf("#AC8290");
        }
        else if((story=GetStory(kind))!=null)
        {
            Paper=story.Paper;Text=story.Ink;Sub=story.Sub;Blue=story.Accent;Edge=story.Edge;
            Soft=Pick("#F3F5FA","#2D2B46");Green=Dark?ColorOf("#93F1D2"):ColorOf("#08694F");
            Mint=Pick("#DFF8EF","#1B4040");
            byte Blend(byte a,byte b)=>(byte)(a+(b-a)*(Dark?.17:.10));
            var bg=Paper.Color;var hue=Blue.Color;
            Tint=Freeze(new SolidColorBrush(Color.FromRgb(Blend(bg.R,hue.R),Blend(bg.G,hue.G),Blend(bg.B,hue.B))));
            Track=Pick("#CAD4E5","#524C76");Off=Pick("#8994AE","#777094");
        }
        else throw new ArgumentOutOfRangeException(nameof(kind));
        (RequestInk,RequestShade)=RequestColors();
    }
    public void Palette(FrameworkElement root)
    {
        var r=root.Resources;
        r["Accent"]=Blue;r["SolidAccent"]=ButtonFill;r["Ink"]=Text;r["Muted"]=Sub;
        r["Track"]=Track;r["Off"]=Off;r["Paper"]=Paper;r["Line"]=Edge;
    }

    public TextBlock Label(string text,double size=13,Brush? ink=null,bool bold=false)=>new()
    {
        Text=text,FontFamily=Kind==SkinKind.RoyalSeal||Gilded?Serif:Font,FontSize=size,Foreground=ink??Text,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,
        VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis,TextWrapping=TextWrapping.NoWrap
    };
    public TextBlock Icon(string code,Brush ink,double size=15)
        =>new(){Text=code,FontFamily=IconFont,FontSize=size,Foreground=ink,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
    public Border Box(UIElement content,Brush? fill=null,double radius=10,Thickness padding=default)=>new()
    {Child=content,CornerRadius=new(radius),Background=fill??Brushes.Transparent,Padding=padding,SnapsToDevicePixels=true};

    // Draw the halo once behind the surface. A blur on the entire live subtree
    // would force an offscreen pass for every frame of each activity indicator.
    private static readonly Brush[] Shadow=new[]{"#02203252","#03203252","#04203252","#05203252","#07203252","#0A203252","#0E203252"}.Select(ColorOf).ToArray();
    internal static void DrawHalo(DrawingContext dc,Rect rect,double radius,Skin? drawer=null)
    {
        // The arched caps have transparent shoulders above and beneath
        // the frame. Keep the solid core of the halo under the artwork.
        if(drawer?.Gilded==true)
        {
            double pad=Math.Min(rect.Height*.18,10);
            rect=new Rect(rect.X+3,rect.Y+pad,rect.Width-6,rect.Height-2*pad);
        }
        else if(drawer?.Kind==SkinKind.RoyalSeal)
        {
            double open=Royal.Unfold(rect.Width);
            double top=Math.Min(rect.Height*.18,10+4*open);
            double bottom=Math.Min(rect.Height*.19,13+8*open);
            rect=new Rect(rect.X,rect.Y+top,rect.Width,rect.Height-top-bottom);
        }
        for(int i=0;i<Shadow.Length;i++)
        {
            double d=(Shadow.Length-1-i)*1.55;
            dc.DrawRoundedRectangle(Shadow[i],null,new Rect(rect.X-d,rect.Y+2-d,rect.Width+2*d,rect.Height+2*d),radius+d,radius+d);
        }
    }
    private sealed class Frame:Border
    {
        public Skin? DrawerSkin {get;init;}
        protected override void OnRender(DrawingContext dc)
        {
            DrawHalo(dc,new Rect(RenderSize),CornerRadius.TopLeft,DrawerSkin);
            if(DrawerSkin is { } skin)
                skin.DrawShell(dc,new(new Rect(RenderSize),CornerRadius.TopLeft,CornerRadius.TopLeft));
            base.OnRender(dc);
        }
    }
    public Border Surface(UIElement content,int padding=0,int radius=18,bool shared=false,bool drawer=false)
    {
        Border b=shared?new Border():new Frame{DrawerSkin=drawer?this:null};
        b.Child=content;b.Background=shared||drawer?Brushes.Transparent:PanelFill;
        if(!shared)radius=radius==18?Radius:Math.Min(Radius,radius);
        b.CornerRadius=new(radius);b.Padding=new(padding);
        b.SnapsToDevicePixels=true;b.VerticalAlignment=VerticalAlignment.Top;
        Palette(b);
        return b;
    }
    public static StackPanel Stack(params UIElement[] items)
    {
        var s=new StackPanel();
        foreach(var item in items)s.Children.Add(item);
        return s;
    }
    public static StackPanel Line(params UIElement[] items)
    {
        var s=Stack(items);s.Orientation=Orientation.Horizontal;s.VerticalAlignment=VerticalAlignment.Center;return s;
    }
    public static DockPanel Row(UIElement? left,UIElement middle,UIElement? right=null)
    {
        var d=new DockPanel{LastChildFill=true,VerticalAlignment=VerticalAlignment.Center};
        if(left!=null){DockPanel.SetDock(left,Dock.Left);d.Children.Add(left);}
        if(right!=null){DockPanel.SetDock(right,Dock.Right);d.Children.Add(right);}
        d.Children.Add(middle);return d;
    }
    public static T Gap<T>(T t,double left=0,double top=0,double right=0,double bottom=0) where T:FrameworkElement
    {t.Margin=new Thickness(left,top,right,bottom);return t;}
    public static Shape LineIcon(string path,Brush color,double size=16,double stroke=1.7)=>new()
    {
        Data=Freeze(Geometry.Parse(path)),Stroke=color,StrokeThickness=stroke,StrokeLineJoin=PenLineJoin.Round,
        StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,Width=size,Height=size,
        Stretch=Stretch.Uniform,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center
    };
    public Border Mark(int size=30,bool inHeader=false)
    {
        var view=Box(new PulseGlyph(this,GlyphRole.Logo,size,size){InHeader=inHeader});
        view.Height=size;view.Width=size;view.VerticalAlignment=VerticalAlignment.Center;return view;
    }
    // Reserve space independently of the painted silhouette. The desktop
    // moves one live logo over these slots. Standalone samples draw it here.
    private Border MarkSlot(bool shared,int height,double side,double dy,bool header=false)
    {
        int size=header?30:24;
        var slot=new Border{Width=size,Height=height};
        if(!shared)
        {
            var mark=Mark(size,header);
            double scale=side/size;
            mark.RenderTransformOrigin=new Point(.5,.5);
            mark.RenderTransform=new MatrixTransform(scale,0,0,scale,0,dy);
            slot.Child=mark;
        }
        return slot;
    }
    public Border Banner(string title,UIElement controls,int height=Views.HeaderHeight,bool wide=false,bool shared=false)
    {
        var grid=new Grid{Height=height};
        DecorateHeader(grid,wide);
        var logo=wide?Mark(34,inHeader:true):MarkSlot(shared,30,HeaderMarkSize,HeaderMarkY-29,true);
        var text=Label(title,wide||Kind==SkinKind.Ink||Illustrated?17:NewSkin?16:15,Text,true);
        if(NewSkin)text.FontWeight=FontWeights.Bold;
        if(Story)
        {
            text.Foreground=story!.Title;
            text.FontSize=wide?17:19.5;
            if(!wide&&Kind==SkinKind.Lion){text.FontSize=20;text.FontFamily=Serif;}
        }
        if(Kind is SkinKind.Ink or SkinKind.Vinyl)text.FontFamily=Serif;
        if(Kind==SkinKind.Vinyl)text.FontSize=wide?18:19;
        double inset=wide?20:HeaderMarkX-logo.Width/2;
        double spacing=wide?(Illustrated?14:10):Layout==SkinKind.Mango?22:15;
        if(Gilded&&!wide)
        {
            text.FontFamily=Royal.Wordmark;text.FontSize=18.5;
            text.RenderTransform=new TranslateTransform(0,13);
            controls=new Border{Child=controls,RenderTransform=new TranslateTransform(0,13)};
        }
        if(Kind==SkinKind.RoyalSeal&&!wide)
        {
            text.FontFamily=Royal.Wordmark;text.FontSize=18.5;
            var drop=new TranslateTransform(0,12);
            text.RenderTransform=drop;
            controls=new Border{Child=controls,RenderTransform=drop};
        }
        // Keep the complete wordmark between the emblem and all three tools,
        // including skins with a wide crest or additional edge decoration.
        FrameworkElement caption=wide?text:Gap(new Viewbox{Child=text,StretchDirection=StretchDirection.DownOnly,
            HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center},right:4);
        var line=Row(Gap(logo,right:spacing),caption,controls);
        grid.Children.Add(Gap(line,inset,0,wide?18:Kind==SkinKind.RoyalSeal||Gilded?19:Kind==SkinKind.Ghost?25:12));
        var fill=!shared&&Illustrated&&wide?Cover:Brushes.Transparent;
        if(Kind==SkinKind.RoyalSeal&&wide)fill=Royal.Velvet;
        return new Border{Background=fill,CornerRadius=new(Radius,Radius,0,0),Child=grid};
    }
    public Button HeaderButton(string glyph,string tip,Action click,bool selected=false)
    {
        var face=NewHeaderButton(glyph,selected);
        face.Width=face.Height=30;
        var button=Action(face,click,tip,Blue);
        if(face.Child is ToolGlyph tool)
        {
            button.MouseEnter+=(_,_)=>Icons.Replay(tool);
            button.GotKeyboardFocus+=(_,_)=>Icons.Replay(tool);
        }
        return button;
    }
    internal static readonly SolidColorBrush FailureBadge=ColorOf("#B82245");
    public Border HandleFace(int running,int results,bool shared=false,bool hasFailures=false)
    {
        string Count(int n)=>n>99?"99+":n.ToString();
        TextBlock Digit(int n,Brush ink)
        {
            var l=Label(Count(n),n>99?13:16,ink,true);
            l.HorizontalAlignment=HorizontalAlignment.Center;
            if(Kind==SkinKind.Sand)UseGridDigits(l,n>99?12:14);
            if(Kind==SkinKind.Vinyl)UseRecordDigits(l,n>99?13:16);
            if(Kind==SkinKind.RoyalSeal||Gilded)l.FontFamily=Gilded?VellumNumbers:Royal.Figures;
            l.LineStackingStrategy=LineStackingStrategy.BlockLineHeight;
            l.LineHeight=22;
            return l;
        }
        // The wheel relies on a direct TextBlock child for glyph positions.
        // The first line keeps its exact position when results arrive.
        var label=running>0?Gap(Digit(running,Story?BadgeInk(false):Illustrated||Kind==SkinKind.Silver?Text:Blue),top:2):null;
        var content=shared&&label!=null?new RunningWheel(label,running):Stack();
        if(label!=null)
        {
            content.Children.Add(MarkSlot(shared,BadgeBand,BadgeMarkSize,0));
            content.Children.Add(label);
        }
        if(results>0)
        {
            if(running>0)
            {
                var line=new Border{Height=1,Background=Story?BadgeRule:Illustrated?InnerRim.Brush:Edge};
                content.Children.Add(Gap(line,4,2,4,3));
            }
            if(hasFailures)
            {
                var digit=Label(Count(results),results>99?12:14,Brushes.White,true);
                digit.HorizontalAlignment=HorizontalAlignment.Center;
                var alert=Box(digit,FailureBadge,12);
                alert.Height=running>0?19:22;alert.Width=results<10?alert.Height:30;
                alert.HorizontalAlignment=HorizontalAlignment.Center;
                if(Layout is SkinKind.Knight or SkinKind.Lion or SkinKind.RoyalSeal or SkinKind.Vinyl)
                {
                    alert.BorderBrush=Brushes.White;alert.BorderThickness=new(1);
                }
                content.Children.Add(alert);
            }
            else content.Children.Add(Digit(results,Story?BadgeInk(true):Kind==SkinKind.Vinyl?Ivory:Illustrated?Text:NewSkin?Sub:Green));
        }
        var badge=Surface(content,0,15,shared,drawer:true);
        badge.Width=HandleWidth;
        badge.Height=running==0?40:BadgeBand+(results>0?2:1)*CountPitch;
        badge.Padding=new(5,0,5,0);
        content.VerticalAlignment=running==0?VerticalAlignment.Center:VerticalAlignment.Top;
        if(Kind==SkinKind.Vinyl&&results>0)
        {
            badge.Background=running>0?RecordBadge():Wine;
            badge.BorderBrush=FrameBrush;badge.BorderThickness=new(1);badge.Padding=new(4,0,4,0);
            if(running>0)content.Margin=new(0,-1,0,0);
        }
        return badge;
    }

    public Border Activity()=>NewSkin?RowGlyph(false):
        Tile(new PulseGlyph(this,GlyphRole.Running,22,20),Kind==SkinKind.Jade?Brushes.Transparent:Tint);
    internal Border RowGlyph(bool done,bool reversed=false)
    {
        int size=Kind switch{SkinKind.Silver=>done?17:12,SkinKind.Carbon=>30,SkinKind.Sand=>30,
            SkinKind.Vinyl=>done?25:24,_=>32};
        return Box(new PulseGlyph(this,done?GlyphRole.Complete:GlyphRole.Running,size,size){Reversed=reversed});
    }
    private Border Tile(UIElement icon,Brush fill)
    {
        var box=Box(icon,fill,Kind switch{SkinKind.Cloud=>16,SkinKind.Ink=>4,_=>10});
        box.Height=box.Width=Kind==SkinKind.Jade?23:32;box.VerticalAlignment=VerticalAlignment.Center;return box;
    }
    public (Brush ink,Brush shade,string desc) Style(Signal signal)=>signal switch
    {
        Signal.Success=>(Green,Mint,"已完成"),Signal.Error=>(Red,Blush,"执行失败"),
        Signal.Approval=>(RequestInk,RequestShade,"等待授权"),_=>(RequestInk,RequestShade,"等待回复")
    };
    public Border Symbol(Signal signal,bool toast=false,bool reverse=false,double stagger=0,bool still=false)
    {
        int size=Layout switch
        {
            SkinKind.Jade=>signal==Signal.Success?23:26,SkinKind.Ink=>signal==Signal.Success?25:28,
            SkinKind.Silver=>signal==Signal.Success?19:26,SkinKind.Carbon or SkinKind.Sand=>30,
            SkinKind.Vinyl=>signal==Signal.Success?25:29,SkinKind.Knight or SkinKind.RoyalSeal=>signal==Signal.Success?32:36,_=>32
        };
        if(still&&signal==Signal.Success&&(Illustrated||Kind==SkinKind.Vinyl))return RowGlyph(true,reverse);
        var symbol=Box(still
            ?new Image{Source=TaskArt.Get(Kind,TaskArt.For(signal)),Stretch=Stretch.Uniform,IsHitTestVisible=false}
            :new StatusGlyph(this,signal,size,toast,reverse,stagger));
        symbol.Width=symbol.Height=size;symbol.VerticalAlignment=VerticalAlignment.Center;
        return symbol;
    }

    public Button Action(UIElement content,Action click,string? tip=null,Brush? feedback=null,Button? existing=null)
    {
        var button=existing??new Button();
        button.Template=Control("Hit");button.Content=content;button.Cursor=Cursors.Hand;
        button.ToolTip=tip;button.Background=feedback??Blue;
        button.VerticalContentAlignment=VerticalAlignment.Center;
        button.FocusVisualStyle=null;button.Padding=new(0);button.BorderThickness=new(0);
        if(tip!=null)System.Windows.Automation.AutomationProperties.SetName(button,tip);
        // The task highlight goes behind the text and clock. Only the
        // mouse-down feedback is drawn on top of a task row.
        button.Click+=(_,_)=>click();
        if(button is Views.TaskButton){button.Background=null;return button;}
        void Shade(bool inside)
        {
            if(!Motion.Enabled||button.IsPressed||button.Template.FindName("Feedback",button) is not Border layer)return;
            var from=inside?0:.085;var to=inside?.085:0;
            if(layer.HasAnimatedProperties&&layer.Opacity>0&&layer.Opacity<.085)from=layer.Opacity;
            layer.BeginAnimation(UIElement.OpacityProperty,Motion.Tween(from,to,inside?88:116));
        }
        button.MouseEnter+=(_,_)=>Shade(true);
        button.MouseLeave+=(_,_)=>Shade(false);
        button.PreviewMouseLeftButtonDown+=(_,_)=>{
            if(button.Template.FindName("Feedback",button) is Border layer)
                layer.BeginAnimation(UIElement.OpacityProperty,null);
        };
        ToolTipService.SetInitialShowDelay(button,430);
        return button;
    }
    public Button Pill(string text,Action click,Brush? fill=null,Brush? color=null,string? tip=null)
    {
        var l=Label(text,12.5,color??Blue,true);l.HorizontalAlignment=HorizontalAlignment.Center;
        var face=Box(l,fill??Tint,9,new Thickness(14,0,14,0));face.Height=34;
        return Action(face,click,tip??text,color??Blue);
    }
    public static SmoothScroll Scroll(UIElement content,double maxHeight)
        =>new(){Content=content,MaxHeight=Math.Max(1,maxHeight)};
}
