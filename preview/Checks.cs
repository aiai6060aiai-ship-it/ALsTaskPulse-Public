// SPDX-License-Identifier: MPL-2.0
using System.IO;
using static PulsePreview.Stage;
namespace PulsePreview;
internal sealed partial class Desk
{
    internal void Verify(string dir)
    {
        ShowInTaskbar=false;ShowActivated=false;Opacity=0;IsHitTestVisible=true;
        Show();UpdateLayout();
        var log=new List<string>();
        void Check(bool ok,string label)
        {
            if(!ok)throw new InvalidOperationException(label);
            log.Add($"PASS {log.Count+1:00}  {label}");
        }
        void Layout()
        {
            page.Measure(new(Wide,Total));page.Arrange(new(0,0,Wide,Total));page.UpdateLayout();
        }
        void Hit(string name)
        {
            var b=actions[name];
            Layout();
            var pt=b.TranslatePoint(new(b.ActualWidth/2,b.ActualHeight/2),page);
            if(!b.IsEnabled||page.InputHitTest(pt)!=b)throw new InvalidOperationException($"Missing hit area {name} {pt}, visible={b.IsVisible}, hit={page.InputHitTest(pt)}");
            b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        void Wait(double dt)
        {
            for(int i=0;i<Math.Round(dt*240);i++)model.Advance(1d/240);
            Layout();
        }
        Layout();
        Check(model.Move==Catalog.Latest&&model.Style==1&&!model.Playing&&model.Speed==1,"默认最新组首项与云瓷白，模拟数据就绪");
        Check(Catalog.Moves.Count==Catalog.Letters.Count&&Catalog.Moves.Count==Catalog.Groups.Length*4&&
            Catalog.Groups.SelectMany(first=>Enumerable.Range(first,4)).SequenceEqual(Enumerable.Range(1,Catalog.Moves.Count))&&
            Catalog.Skins.Count==4&&model.Poses.All(p=>p.Mode>0)&&!actions.Keys.Any(s=>s.Contains("原版")),
            $"全部 {Catalog.Moves.Count} 种动效和 01 至 04 皮肤");
        for(int i=1;i<=Catalog.Moves.Count;i++)
        {
            if(Catalog.Groups.Contains(i))Hit(Catalog.Range(i));
            Hit(Catalog.Moves[i]);Hit("复位");
            for(int j=1;j<=Catalog.Skins.Count;j++)
            {
                Hit(Catalog.Skins[j]);
                Check(model.Style==j&&model.Move==i&&model.Selection.Contains(Catalog.Skins[j])&&model.Selection.Contains(Catalog.Moves[i]),
                    $"自由搭配  {Catalog.Moves[i]} × {Catalog.Skins[j]}");
            }
        }
        Hit("对比动效");Hit("重播");Wait(.95);
        Check(model.View==ViewMode.Motion&&model.First==Catalog.Latest&&
            model.Poses.Skip(model.First-1).Select(p=>(Math.Round(p.BodyWidth),Math.Round(p.BodyHeight))).Distinct().Count()==4,
            "最新组同屏同步，四种轨迹不同");
        Hit("演示");var frozen=model.Poses.Select(p=>(p.BodyWidth,p.BodyHeight)).ToArray();Wait(.33);
        Check(model.Paused&&frozen.SequenceEqual(model.Poses.Select(p=>(p.BodyWidth,p.BodyHeight))),"暂停锁定所有面板");
        Hit("A–D");Check(model.Move==4&&model.Paused,"暂停切到 A–D，保留选中列");
        Hit("E–H");Check(model.Move==8&&model.Paused,"暂停切回 E–H，保留进度与选中列");
        Hit("I–L");Check(model.Move==12&&model.Paused&&frozen.SequenceEqual(model.Poses.Select(p=>(p.BodyWidth,p.BodyHeight))),"暂停切回 I–L，保留全部轨迹和选中列");
        Hit("M–P");Check(model.Move==16&&model.Paused&&frozen.SequenceEqual(model.Poses.Select(p=>(p.BodyWidth,p.BodyHeight))),"暂停切回 M–P，保留全部轨迹和选中列");
        Hit("演示");Wait(.5);
        Check(!model.Paused&&model.PoseFor(Catalog.Hinge).BodyWidth!=frozen[Catalog.Hinge-1].BodyWidth,"继续播放");
        Hit("循环播放");Hit("只看开合");Wait(3.4);
        Check(model.DockOnly&&model.Loop&&model.Playing&&model.Progress<.15&&model.Target==Scene.Rest,"只看开合循环回到起点");
        Hit("循环播放");Wait(3.5);
        Check(!model.Loop&&!model.Playing,"关闭循环，播完本次后停止");
        Hit("只看开合");
        Check(!model.DockOnly&&model.Playing,"切回完整演示");
        Hit("选中第2列");Hit("切换共用方案");
        Check(model.Move==Catalog.Split&&model.Style==1,"共用皮肤从 04 回到 01 并选择 N");
        Hit("对比皮肤");Hit("选中第3列");Hit("切换共用方案");Hit("自由搭配");
        Check(model.Move==Catalog.Pixel&&model.Style==3&&model.View==ViewMode.Mix,"对比中更换共用动效并带回 O");
        rate.Value=.25;Check(model.Speed==.25,"0.25 倍速");
        rate.Value=1.35;Check(model.Speed==1.35&&model.Selection.Contains("1.35"),"0.05 倍精度，展示自定义速率");
        var pos=model.PoseFor(model.Move).BodyWidth;rate.Value=2;
        Check(model.Speed==2&&model.PoseFor(model.Move).BodyWidth==pos,"播放中变速不跳帧");
        Hit("恢复正常速度");Check(model.Speed==1,"恢复正常速率");
        Hit("复位");Wait(1.4);
        foreach(var speed in new[]{.25,.5,1.0,1.5,2.0})
        {
            var a=new Player{Speed=speed};var b=new Player();a.DemoStart();b.DemoStart();
            for(int i=0;i<200;i++){a.Advance(.012/speed);b.Advance(.012);}
            Check(a.Poses.Zip(b.Poses).All(pair=>Math.Abs(pair.First.BodyWidth-pair.Second.BodyWidth)<.001&&
                Math.Abs(pair.First.BodyHeight-pair.Second.BodyHeight)<.001),$"相同动画时间下 {speed:F2} 倍速位置一致");
        }
        Hit("贴边开合");Wait(.05);
        var previous=model.Poses.Select(p=>(p.X.Value,p.Y.Value,p.X.Velocity,p.Y.Velocity)).ToList();
        Hit("贴边开合");
        Check(previous.SequenceEqual(model.Poses.Select(p=>(p.X.Value,p.Y.Value,p.X.Velocity,p.Y.Velocity))),"贴边条反向保持位移和速度");
        Wait(1.5);Hit("列表收放");Wait(.06);
        previous=model.Poses.Select(p=>(p.Lines.Value,p.Lines.Velocity,p.Arrow.Value,p.Arrow.Velocity)).ToList();
        Hit("列表收放");
        Check(previous.SequenceEqual(model.Poses.Select(p=>(p.Lines.Value,p.Lines.Velocity,p.Arrow.Value,p.Arrow.Velocity))),"列表反向保持位移和速度");
        Hit("左侧");Hit("贴边开合");Wait(1.7);
        var rect=PanelArt.Bounds(model.PoseFor(model.Move),Side/2,High/2,true);
        Check(model.Left&&rect.Width==42&&stage.Find(new Point(rect.X+10,rect.Y+16)).part==9,"左侧贴边条点击范围");
        Hit("右侧");Hit("贴边开合");Wait(1.7);
        rect=PanelArt.Bounds(model.PoseFor(model.Move),Side/2,High/2,false);
        Check(!model.Left&&rect.Width==300&&stage.Find(new Point(rect.X+150,rect.Y+94+162+18)).part==8,"右侧面板展开，折叠按钮命中");
        for(int i=0;i<4;i++){Hit("减一项");Wait(.10);}
        Wait(1.5);
        Check(!actions["减一项"].IsEnabled&&model.Poses.All(p=>p.FullHeight==253),"减至 1 项，隐藏折叠按钮");
        for(int i=0;i<5;i++){Hit("加一项");Wait(.14);}
        Wait(1.5);
        Check(!actions["加一项"].IsEnabled&&model.Poses.All(p=>p.FullHeight==557),"增至 6 项，保持末行可见");
        Hit("复位");Hit("重播");Wait(13.5);
        Check(!model.Playing&&model.Poses.All(p=>p.Target==Scene.Rest&&p.Resting),"完整演示回归初始状态");
        foreach(int mode in Enumerable.Range(1,Catalog.Moves.Count))
        {
            Hit("对比动效");Hit("复位");
            if(mode>26)Hit(Catalog.Range(1+(mode-1)/4*4));
            var key=mode<=26?Key.A+(mode-1):Key.D1+(mode-1)%4;
            RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice,PresentationSource.FromVisual(this)!,0,key)
                {RoutedEvent=Keyboard.PreviewKeyDownEvent});
            Check(model.View==ViewMode.Mix&&model.Move==mode&&model.Selection.Contains(Catalog.Letters[mode]),
                $"按 {key} 单独查看{Catalog.Moves[mode]}");
            Hit("复位");
            foreach(bool left in new[]{true,false})
            {
                Hit(left?"左侧":"右侧");Hit("贴边开合");Wait(1.65);
                var handle=PanelArt.Bounds(model.PoseFor(mode),Side/2,High/2,left);
                bool handleHit=stage.Find(new(handle.X+21,handle.Y+42)).part==9;
                Hit("贴边开合");Wait(1.65);
                var body=PanelArt.Bounds(model.PoseFor(mode),Side/2,High/2,left);
                Check(handleHit&&handle.Width==42&&handle.Height==84&&body.Width==300&&body.Height==395&&
                    stage.Find(new(body.X+33,body.Y+25)).part==10&&stage.Find(new(body.X+140,body.Y+275)).part==8&&
                    stage.Find(new(body.X+100,body.Y+360)).part==6,
                    $"{key} {(left?"左":"右")}侧贴边条、标题、展开按钮、未读行命中");
            }
        }
        Hit("对比皮肤");Hit("切换共用方案");
        Check(model.Move==Catalog.Latest&&model.First==Catalog.Latest,"共用动效从最新组末项回到本组首项");
        for(int i=1;i<=Catalog.Moves.Count;i++)
        {
            var a=new Pose(i,Scene.Rest);
            var random=new Random(706);
            for(int k=0;k<640;k++)
            {
                a.Target=new Scene(k%3!=1,random.Next(1,7),k%4!=1);
                a.Advance(random.NextDouble()*.082);
                var r=PanelArt.Bounds(a,Side/2,High/2,false);
                var mirrored=PanelArt.Bounds(a,Side/2,High/2,true);
                if(!double.IsFinite(r.Height+r.Width)||r.Top<=38||r.Bottom>=High-38||r.Width<35||r.Width>332||
                    Math.Abs(r.Left+mirrored.Right-Side)>.0001||Math.Max(r.Right-Side/2,Side/2-r.Left)*.89>Wide/8)
                    throw new InvalidOperationException("Envelope "+i+" "+r);
            }
            a.Target=Scene.Rest;for(int k=0;k<240;k++)a.Advance(.01);
            Check(a.Resting&&a.BodyHeight==395&&a.BodyWidth==300,$"{Catalog.Moves[i]} 640 次混合切换无越界并停稳");
        }
        log.Add($"共 {log.Count} 项通过");
        File.WriteAllLines(Path.Combine(dir,"预览测试.txt"),log);
        Close();
    }
}

