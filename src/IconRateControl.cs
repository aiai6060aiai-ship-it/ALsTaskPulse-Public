// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Threading;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

internal sealed class IconRateControl:StackPanel
{
    private readonly IconNumber editor;
    private readonly Action<bool,int> preview;
    private readonly TextBlock display;
    private readonly List<(int fps,Border face,TextBlock text,Button button)> choices=[];
    private readonly Skin skin;
    private int hz;
    public int ManualFps {get;private set;}
    public bool Follow {get;private set;}
    public int Value=>editor.Value;
    public IconRateControl(Skin s,double width,Settings settings,Action<bool,int> preview)
    {
        this.preview=preview;skin=s;
        hz=DisplayRefresh.Read(Desktop.ScreenFor(settings));
        ManualFps=settings.IconFps;Follow=settings.FollowScreenRate;
        int initial=settings.TargetFps(hz);
        string help=$"可输入 {Settings.MinFps} 至 {Settings.MaxFps} 的整数，方向键每次调整 1 帧。实际帧率受屏幕刷新率和系统负载限制。";
        editor=new IconNumber(s,width,"图标帧率","FPS",Settings.MinFps,Settings.MaxFps,initial,help,n=>{
            ManualFps=n;Follow=false;UpdateChoices();preview(IsEnabled,n);
        });
        Children.Add(editor);
        display=s.Label("",12,s.Sub);
        display.ToolTip="贴边条所在屏幕的当前刷新率";
        var strip=Line();
        foreach(int rate in new[]{0,120,240,300,360})
        {
            string caption=rate==0?"跟随屏幕":rate.ToString();
            var text=s.Label(caption,12);
            text.HorizontalAlignment=HorizontalAlignment.Center;
            var face=s.Box(text,s.Soft,7);face.Height=27;face.Width=rate==0?width-4*64:58;
            var button=s.Action(face,()=>SelectRate(rate),rate==0?caption:$"{rate} FPS");
            button.ToolTip=rate==0?$"跟随贴边条所在屏幕，最高 {Settings.MaxFps} FPS。再次点击恢复手动帧率。":$"设为 {rate} FPS";
            choices.Add((rate,face,text,button));
            strip.Children.Add(Gap(button,rate==0?0:6));
        }
        Children.Add(Gap(Row(null,display,strip),0,7,0,1));
        UpdateChoices();
        var monitor=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromSeconds(1)};
        monitor.Tick+=(_,_)=>RefreshDisplay(DisplayRefresh.Read(Desktop.ScreenFor(settings)));
        Loaded+=(_,_)=>monitor.Start();
        Unloaded+=(_,_)=>monitor.Stop();
    }
    private void UpdateChoices()
    {
        display.Text=hz>1?$"屏幕  {hz} Hz":"屏幕刷新率未知";
        foreach(var (fps,face,text,button) in choices)
        {
            bool chosen=Follow?fps==0:fps==ManualFps;
            face.Background=chosen?skin.Tint:skin.Soft;
            face.BorderBrush=chosen?skin.Blue:null;
            face.BorderThickness=new(1);
            text.Foreground=chosen?skin.Blue:skin.Sub;
            text.FontWeight=chosen?FontWeights.SemiBold:FontWeights.Normal;
            AutomationProperties.SetItemStatus(button,chosen?"已选中":"");
        }
    }
    private void SelectRate(int rate)
    {
        Follow=rate==0&&!Follow;
        if(rate!=0)ManualFps=rate;
        ApplyChoice();
    }
    private void ApplyChoice()
    {
        int value=Follow&&hz>1?Math.Min(hz,Settings.MaxFps):ManualFps;
        editor.SetValue(value);
        UpdateChoices();preview(IsEnabled,value);
    }
    internal void RefreshDisplay(int current)
    {
        if(hz==current)return;
        hz=current;
        if(Follow)ApplyChoice();
        else{UpdateChoices();preview(IsEnabled,Value);}
    }
    public void Enable(bool on)
    {
        IsEnabled=on;Opacity=on?1:.46;
        if(!on)editor.SetValue(Value);
        preview(on,Value);
    }
    public bool Commit()=>editor.Commit();
}
