// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ALsTaskPulse;

internal static class Motion
{
    private static readonly CubicEase Out=Freeze(new CubicEase{EasingMode=EasingMode.EaseOut});
    public static T Freeze<T>(T resource) where T:Freezable {resource.Freeze();return resource;}
    public static bool Enabled=>SystemParameters.ClientAreaAnimation;
    // Only WPF visual clocks use this multiplier. Tracker, uptime, and the
    // grace period for pointer movement always run on the real clock.
    public static double Rate {get;private set;}=1;
    public static void Configure(Settings options)=>Rate=options.Rate;
    public static DoubleAnimation Tween(double from,double to,double ms)=>
        new(from,to,TimeSpan.FromMilliseconds(ms/Rate)){EasingFunction=Out,FillBehavior=FillBehavior.Stop};

    public static void Appear(FrameworkElement view)
    {
        if(!Enabled)return;
        var move=new TranslateTransform();
        view.RenderTransform=move;
        move.BeginAnimation(TranslateTransform.YProperty,Tween(7,0,155));
        view.BeginAnimation(UIElement.OpacityProperty,Tween(0,1,120));
    }
    public static void MoveRow(FrameworkElement view,int previous,int current)
    {
        if(previous==current||!Enabled)return;
        var shift=view.RenderTransform as TranslateTransform??new TranslateTransform();
        view.RenderTransform=shift;
        // A short offset communicates direction without covering a neighbouring row.
        double distance=Math.Clamp(shift.Y+(previous-current)*12,-18,18);
        shift.BeginAnimation(TranslateTransform.YProperty,Tween(distance,0,145));
    }
}

// Keep wheel input cumulative, including high-resolution wheels. A thumb drag,
// keyboard navigation or a change in list length takes over immediately.
internal sealed class SmoothScroll:ScrollViewer
{
    private static readonly DependencyProperty OffsetProperty=DependencyProperty.Register(
        "Offset",typeof(double),typeof(SmoothScroll),new PropertyMetadata(0d,
            (sender,e)=>((SmoothScroll)sender).ScrollToVerticalOffset((double)e.NewValue)));
    private double? goal;
    private void StopScroll()
    {
        if(!goal.HasValue)return;
        goal=null;
        SetValue(OffsetProperty,VerticalOffset);
        BeginAnimation(OffsetProperty,null);
    }
    public SmoothScroll()
    {
        HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled;
        VerticalScrollBarVisibility=ScrollBarVisibility.Auto;
        PanningMode=PanningMode.VerticalOnly;
        Template=Skin.Control("ListScroll");
        PreviewMouseDown+=(_,_)=>StopScroll();
        PreviewKeyDown+=(_,_)=>StopScroll();
        Unloaded+=(_,_)=>StopScroll();
        ScrollChanged+=(_,e)=>{if(e.ExtentHeightChange!=0||e.ViewportHeightChange!=0)StopScroll();};
    }
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        if(e.Handled||ScrollableHeight<=0)return;
        int lines=SystemParameters.WheelScrollLines;
        if(lines==0)return;
        double step=lines<0?ViewportHeight:Math.Min(lines*18,ViewportHeight);
        double target=Math.Clamp((goal??VerticalOffset)-e.Delta*step/120d,0,ScrollableHeight);
        e.Handled=true;
        if(!Motion.Enabled||Math.Abs(target-VerticalOffset)<3)
        {
            StopScroll();ScrollToVerticalOffset(target);return;
        }
        if(target==goal)return;
        var animation=Motion.Tween(VerticalOffset,target,122);
        goal=target;
        animation.Completed+=(_,_)=>goal=null;
        // Use the destination as the base value so the clock can be released at rest.
        BeginAnimation(OffsetProperty,animation);
        SetValue(OffsetProperty,target);
    }
}
