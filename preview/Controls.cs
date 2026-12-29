// SPDX-License-Identifier: MPL-2.0
using System.Windows.Automation;
using System.Windows.Controls.Primitives;

namespace PulsePreview;

internal sealed class Tile:Button
{
    public delegate void Painter(DrawingContext d,double w,double h,bool hot);
    private readonly Painter paint;
    public Tile(string name,double w,double h,Action click,Painter paint)
    {
        AutomationProperties.SetName(this,name);
        Width=w;Height=h;Template=new ControlTemplate(typeof(Button));
        Cursor=Cursors.Hand;FocusVisualStyle=null;
        this.paint=paint;
        Click+=(_,_)=>click();
        MouseEnter+=(_,_)=>InvalidateVisual();MouseLeave+=(_,_)=>InvalidateVisual();
        IsEnabledChanged+=(_,_)=>InvalidateVisual();
        IsKeyboardFocusedChanged+=(_,_)=>InvalidateVisual();
    }
    protected override void OnRender(DrawingContext d)
    {
        double w=ActualWidth,h=ActualHeight;
        d.Box(0,0,w,h,0,Brushes.Transparent);
        d.Alpha(!IsEnabled?.35:IsPressed?.74:1);
        paint(d,w,h,IsMouseOver&&IsEnabled);
        d.Pop();
        if(IsKeyboardFocused)d.Box(1,1,w-2,h-2,8,(Brush?)null,Primary,1.7);
    }
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if(e.Property==IsPressedProperty)InvalidateVisual();
    }
}
internal sealed class RateSlider:Slider
{
    public RateSlider(Player player)
    {
        Minimum=.25;Maximum=2;SmallChange=.05;LargeChange=.25;TickFrequency=.05;IsSnapToTickEnabled=true;
        Width=186;Height=42;
        Template=new ControlTemplate(typeof(Slider));
        Value=player.Speed;Cursor=Cursors.Hand;FocusVisualStyle=null;
        AutomationProperties.SetName(this,"动画速率");
        ToolTip="拖动实时调速，也可以用方向键微调";
        ValueChanged+=(_,_)=>{player.Speed=Value;player.Notify();InvalidateVisual();};
        MouseEnter+=(_,_)=>InvalidateVisual();MouseLeave+=(_,_)=>InvalidateVisual();
        IsKeyboardFocusedChanged+=(_,_)=>InvalidateVisual();
    }
    private void Seek(double x)=>Value=Math.Clamp(Math.Round((.25+1.75*(x-9)/(ActualWidth-18))*20)/20,.25,2);
    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        Focus();CaptureMouse();Seek(e.GetPosition(this).X);e.Handled=true;
    }
    protected override void OnPreviewMouseMove(MouseEventArgs e)
    {
        if(IsMouseCaptured&&e.LeftButton==MouseButtonState.Pressed){Seek(e.GetPosition(this).X);e.Handled=true;}
    }
    protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if(IsMouseCaptured){Seek(e.GetPosition(this).X);ReleaseMouseCapture();e.Handled=true;}
    }
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        double? next=e.Key switch
        {
            Key.Home=>Minimum,Key.End=>Maximum,Key.Left or Key.Down=>Value-SmallChange,
            Key.Right or Key.Up=>Value+SmallChange,Key.PageUp=>Value+LargeChange,Key.PageDown=>Value-LargeChange,_=>null
        };
        if(next.HasValue){Value=Math.Round(Math.Clamp(next.Value,Minimum,Maximum),2);e.Handled=true;}
        else base.OnPreviewKeyDown(e);
    }
    protected override void OnRender(DrawingContext d)
    {
        var w=ActualWidth-18;double cx=9+w*(Value-.25)/1.75;
        d.Box(0,0,ActualWidth,ActualHeight,0,Brushes.Transparent);
        d.Box(9,19,w,4,2,"#DAE1EF");
        d.Box(9,19,cx-9,4,2,Primary);
        foreach(double tick in new[]{.25,.5,1,1.5,2})
        {
            var x=9+w*(tick-.25)/1.75;
            d.Dot(x,21,2.6,x<=cx?Primary:"#B6C1D4");
        }
        d.Text("0.25×",3,38,10.5,Muted,500);
        d.Text("1×",9+w*3/7,38,10.5,Muted,500,.5);
        d.Text("2×",ActualWidth-3,38,10.5,Muted,500,1);
        if(IsMouseOver||IsKeyboardFocused)d.Dot(cx,21,13,"#1C364FE5");
        d.Dot(cx,21.8,8.5,"#20364FE5");d.Dot(cx,21,7.5,"#FFFFFF",Primary,2.2);
    }
}
internal sealed class Graphic:FrameworkElement
{
    private readonly Action<DrawingContext,double,double> paint;
    public Graphic(double width,double height,Action<DrawingContext,double,double> paint)
    {
        Width=width;Height=height;this.paint=paint;IsHitTestVisible=false;
    }
    protected override void OnRender(DrawingContext d)=>paint(d,ActualWidth,ActualHeight);
}

internal static class Cards
{
    private static readonly CatalogItems<string> Accent=new("#386DEF","#08685A","#B64228","#854ACA");
    private static readonly Dictionary<int,(Geometry x,Geometry y)> Charts=[];
    private static Geometry Graph(int i,bool second)
    {
        var path=new StreamGeometry();
        using(var ctx=path.Open())
        {
            var s=new Pose(i,Scene.Rest with{Open=false}){Target=Scene.Rest};
            ctx.BeginFigure(new(0,24),false,false);
            for(int k=1;k<=110;k++)
            {
                s.Advance(.006);
                var value=second?(i==4?s.Trail[4].Value:s.HeightProgress):s.WidthProgress;
                ctx.LineTo(new(k,24-value*18),true,false);
            }
        }
        path.Freeze();return path;
    }
    public static void Motion(DrawingContext d,int i,bool chosen,bool hot,double w,double h)
    {
        d.Box(1,1,w-2,h-2,12,chosen?"#EEF2FF":hot?"#F4F6FC":"#FAFBFE",
            chosen?Primary:hot?"#A0ACD5":Rule,chosen?1.7:1);
        d.Text(Catalog.Letters[i],20,21,14.2,chosen?Primary:Muted,650,.5,Mono);
        d.Text(Catalog.Moves[i],37,21,13.2,Deep,600);
        if(chosen)d.Icon("\uE73E",w-18,21,12,Primary);
        if(!Charts.TryGetValue(i,out var charts))Charts[i]=charts=(Graph(i,false),Graph(i,true));
        d.At(15,h-36);
        d.PushTransform(new ScaleTransform((w-30)/110,1));
        d.Line(0,24,110,24,"#DBE1EF",.8);
        d.DrawGeometry(null,Edge("#B7C6EF",2),charts.y);
        d.DrawGeometry(null,Edge(chosen?Primary:"#5B70B8",1.9),charts.x);
        d.Pop();d.Pop();
    }
    public static void Skin(DrawingContext d,int i,bool chosen,bool hot,double w,double h)
    {
        var p=Palette.All[i];
        d.Box(1,1,w-2,h-2,12,chosen?"#ECF1FF":hot?"#F1F5FF":"#FAFBFE",
            chosen?Primary:hot?"#A0ACD5":Rule,chosen?1.7:1);
        double sh=h-38;
        d.At(6,6);
        d.Clip(0,0,w-12,sh,8);
        PanelArt.Surface(d,i,w-12,sh,0);
        PanelArt.Mark(d,i,10,sh/2-11,22);
        d.Text("ALsTaskPulse",39,sh/2,11.4,i==4?"#FFFFFF":p.Ink,650,0,i==3?Serif:UI);
        d.Pop();d.Pop();
        d.Text(Catalog.Numbers[i],14,h-16,11.5,Accent[i],600,0,Mono);
        d.Text(Catalog.Skins[i],38,h-16,13.3,Deep,600);
        if(chosen)d.Icon("\uE73E",w-18,h-16,12,Primary);
    }
}

