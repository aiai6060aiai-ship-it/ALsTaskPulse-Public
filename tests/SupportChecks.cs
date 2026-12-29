// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

internal static partial class Program
{
    private static void SupportChecks()
    {
        const string link="https://www.ifdian.net/a/AL1001",title="去爱发电打赏";
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var model=Model();
        var opt=model.Options;
        opt.Pinned=false;opt.Letters=18;opt.Rows=10;opt.Seconds=30;opt.IconFps=120;
        var calls=new List<string>();
        int saves=0;
        string status="已连接本机 Codex";
        var dialogs=new Dialogs(model,new()){
            Status=()=>status,Apply=()=>saves++,
            Launch=uri=>{calls.Add(uri.AbsoluteUri);return true;}
        };
        foreach(var palette in new[]{SkinKind.BlueFerry,SkinKind.CrescentCat,SkinKind.RoyalSeal})
        {
            opt.Palette=palette;
            var before=JsonSerializer.Serialize(opt);
            dialogs.Settings();
            var win=ParkSettings(app);
            StepLoop(350);
            var button=NamedButton(win,title);
            var cancel=NamedButton(win,"取消");
            var save=NamedButton(win,"保存设置");
            var field=Nodes<SkinField>(win).Single();
            var value=Nodes<Slider>(win).Single(s=>AutomationProperties.GetName(s)=="标题显示长度");
            double Right(FrameworkElement e)=>e.TranslatePoint(new Point(e.ActualWidth,0),win).X;
            double Center(FrameworkElement e)=>e.TranslatePoint(new Point(0,e.ActualHeight/2),win).Y;
            Check(button.Focusable&&button.IsEnabled&&AutomationProperties.GetHelpText(button).Contains(link)&&
                button.ActualWidth==154&&button.ActualHeight==34&&Math.Abs(Center(button)-Center(save))<1,
                palette+" support link is keyboard accessible and aligned with Save");
            Check(new[]{16,77,139}.All(x=>button.InputHitTest(new Point(x,17))!=null)&&calls.Count==0,
                palette+" heart, caption and arrow share a single target with no launch on display");
            SaveImageClone(win,"support-"+palette+".png");
            var detail=new DrawingVisual();
            using(var dc=detail.RenderOpen())
                dc.DrawRectangle(new VisualBrush(button){AutoLayoutContent=false},null,new Rect(0,0,308,68));
            EmblemPng(PaintEmblem(detail,308,68),"button-"+palette);
            var heart=(ScaleTransform)Nodes<Canvas>(button).Single().RenderTransform;
            button.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice,Environment.TickCount){RoutedEvent=Mouse.MouseEnterEvent});
            bool animated=heart.HasAnimatedProperties;
            StepLoop(350);
            Check(animated==Motion.Enabled&&heart.ScaleX==1&&heart.ScaleY==1&&calls.Count==0,
                palette+" hover respects Windows animation settings, settles and never navigates");
            double edge=Right(save);
            status="已连接本机 Codex   ·   通知已授权";
            dialogs.Refresh();win.UpdateLayout();
            Check(Math.Abs(Right(button)-Right(field))<1.1, palette+" support ends at the settings column edge");
            status="本地追踪中，活动索引暂不可用   ·   未获授权，在 Windows 设置中允许通知访问后重试";
            dialogs.Refresh();win.UpdateLayout();
            var message=Nodes<TextBlock>(win).Single(t=>t.Text==status);
            Check(Right(message)<button.TranslatePoint(new Point(),win).X&&Right(button)<cancel.TranslatePoint(new Point(),win).X&&
                Math.Abs(Right(save)-edge)<1, palette+" long status leaves the link and actions unobstructed");
            status="已连接本机 Codex";
            dialogs.Refresh();win.UpdateLayout();
            value.Value=11;
            win.Topmost=true;
            InvokeButton(win,title);
            Check(calls.SequenceEqual(new[]{link})&&!win.Topmost&&win.IsVisible&&value.Value==11&&
                JsonSerializer.Serialize(opt)==before&&saves==0,palette+" opens the exact URL once and keeps the draft");
            InvokeButton(win,"取消");
            Check(!win.IsVisible&&JsonSerializer.Serialize(opt)==before&&calls.Count==1,palette+" Cancel discards the draft");
            calls.Clear();
        }
    }
}
