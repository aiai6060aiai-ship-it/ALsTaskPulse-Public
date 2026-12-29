// SPDX-License-Identifier: MPL-2.0
namespace PulsePreview;
internal enum ViewMode {Mix,Motion,Style}
internal sealed class Player
{
    public int Style {get;private set;}=1;
    public int Move {get;private set;}=Catalog.Latest;
    public int First {get;private set;}=Catalog.Latest;
    public ViewMode View;
    public readonly Pose[] Poses=Enumerable.Range(1,Catalog.Moves.Count).Select(i=>new Pose(i,Scene.Rest)).ToArray();
    public Pose PoseFor(int id)=>Poses[id-1];
    public Scene Target=>Poses[0].Target;
    public bool Left,Playing,Paused,Loop,DockOnly;
    private double speed=1;
    public double Speed
    {
        get=>speed;
        set=>speed=Math.Clamp(Math.Round(value*20)/20,.25,2);
    }
    public double Time {get;private set;}
    private double demoTime;
    private int next;
    private bool assemblyLoop;
    private double Duration=>assemblyLoop?2*Demo.AssemblyHalf:DockOnly?3.15:Demo.Duration;
    public double Progress=>Playing?demoTime/Duration:0;
    public string Note {get;private set;}="点标题收回面板，点贴边条展开";
    public string Selection=>$"动效 {Catalog.Letters[Move]} {Catalog.Moves[Move]} · 皮肤 {Catalog.Numbers[Style]} {Catalog.Skins[Style]} · 速率 {Speed:0.00}×";
    public event Action? Updated;
    public void Notify()=>Updated?.Invoke();
    public void Advance(double dt)
    {
        if(Paused||dt<=0)return;
        double remaining=dt*Speed;
        if(Playing&&assemblyLoop)
        {
            // Preserve the part of the display frame after the turning point.
            while(remaining>0)
            {
                double boundary=next==1?Demo.AssemblyHalf:Duration;
                double step=Math.Min(remaining,boundary-demoTime);
                Tick(step);remaining-=step;demoTime+=step;
                if(demoTime<boundary)break;
                if(next==1)next=2;
                else if(Loop){demoTime=0;next=1;}
                else {Stop("演示结束，试试其他搭配");break;}
                AimAssembly(!Target.Open);
            }
            return;
        }
        while(Playing&&next<Demo.Steps.Length&&Demo.Steps[next].at<Duration&&demoTime+remaining>=Demo.Steps[next].at)
        {
            var cue=Demo.Steps[next++];
            double delta=cue.at-demoTime;
            Tick(delta);
            remaining-=delta;demoTime=cue.at;
            Aim(cue.scene,cue.label);
        }
        Tick(remaining);
        if(Playing)
        {
            demoTime+=remaining;
            if(demoTime>=Duration)
            {
                if(Loop)DemoStart();
                else Stop("演示结束，试试其他搭配");
            }
        }
    }
    private void Tick(double dt)
    {
        if(dt<=0)return;
        Time+=dt;
        foreach(var p in Poses)p.Advance(dt);
    }
    private void Aim(Scene scene,string message)
    {
        Note=message;
        foreach(var s in Poses)s.Target=scene;
        Notify();
    }
    private void Stop(string message)
    {
        Paused=Playing=false;Note=message;Notify();
    }
    private void AimAssembly(bool open)=>Aim(Scene.Rest with{Open=open},open?"从贴边条展开":"收回贴边条");
    public void DemoStart()
    {
        Playing=true;Paused=false;
        demoTime=0;next=1;
        assemblyLoop=DockOnly&&First==Catalog.PixelWave;
        if(assemblyLoop){AimAssembly(PoseFor(Move).Travel<.5);return;}
        Aim(Scene.Rest,DockOnly?"仅演示贴边开合":"准备播放贴边、列表和任务增减");
    }
    public void Play()
    {
        if(!Playing){DemoStart();return;}
        Paused=!Paused;
        Notify();
    }
    public void Reset()
    {
        Speed=1;Left=false;
        Manual(Scene.Rest,"已恢复初始任务和正常速度");
    }
    private void Manual(Scene scene,string label)
    {
        Playing=Paused=false;
        Aim(scene,label);
    }
    public void Dock()=>Manual(Target with {Open=!Target.Open},Target.Open?"收回贴边条":"从贴边条展开");
    public void Expand()
    {
        bool open=!Target.Expanded||!Target.Fold;
        Manual(new(true,Target.Fold?Target.Count:5,open),!Target.Fold?"已补到 5 项以演示展开":open?"展开列表":"收起列表");
    }
    public void Change(int n)
    {
        int count=Math.Clamp(Target.Count+n,1,6);
        if(count==Target.Count)return;
        bool expanded=count>3&&(Target.Expanded||n>0);
        Manual(new Scene(true,count,expanded),n>0?"新增一项":"减少一项");
    }
    public void SelectMotion(int id,bool show)
    {
        if(id<1||id>Catalog.Moves.Count)throw new ArgumentOutOfRangeException(nameof(id));
        First=1+4*((id-1)/4);
        Move=id;
        if(Playing&&DockOnly&&assemblyLoop!=(First==Catalog.PixelWave))
        {
            bool wasPaused=Paused;DemoStart();Paused=wasPaused;Notify();return;
        }
        if(show&&!Playing&&SystemParameters.ClientAreaAnimation)DemoStart();
        else Notify();
    }
    public void SelectGroup(int first)
    {
        if(first==First)return;
        int index=Move-First;
        SelectMotion(first+index,true);
    }
    public void SelectStyle(int id)
    {
        if(id<1||id>Catalog.Skins.Count)throw new ArgumentOutOfRangeException(nameof(id));
        Style=id;
        if(View!=ViewMode.Motion&&!Playing&&!Target.Open)Manual(Target with{Open=true},"查看面板外观");
        else Notify();
    }
    public void Switch(ViewMode view)
    {
        View=view;
        if(view==ViewMode.Motion&&!Playing&&SystemParameters.ClientAreaAnimation)DemoStart();
        else Notify();
    }
}

