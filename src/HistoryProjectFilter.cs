// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

// The picker is an overlay inside the history window, so moving or scaling
// the window keeps it aligned with the trigger.
internal sealed class HistoryProjectFilter:Grid
{
    private readonly Skin skin;
    private readonly HistoryMarks marks;
    private readonly Action changed;
    private readonly TextBlock caption;
    private readonly Dictionary<HistoryProject,string> labels=[];
    private readonly List<(HistoryProject Project,int Count)> choices=[];
    private int total;
    public Button Trigger {get;}
    public HistoryProject? Selected {get;private set;}

    public HistoryProjectFilter(Skin skin,HistoryMarks marks,Action changed)
    {
        this.skin=skin;this.marks=marks;this.changed=changed;
        Visibility=Visibility.Collapsed;
        caption=skin.Label("全部项目",13,skin.Blue,true);
        var face=skin.Box(Row(Gap(skin.Icon("\uE8B7",skin.Blue,15),right:8),caption,
            Gap(skin.Icon("\uE70D",skin.Blue,11),6)),skin.Tint,10,new Thickness(11,0,11,0));
        face.Width=149;face.Height=38;
        Trigger=skin.Action(face,Show,"项目筛选");
        KeyboardNavigation.SetTabNavigation(this,KeyboardNavigationMode.Cycle);
    }

    public string Label(HistoryProject project)=>labels[project];
    public void Set(List<HistoryChat> chats)
    {
        Close();
        total=chats.Count;
        labels.Clear();choices.Clear();
        // GroupBy preserves the most recently active project first.
        foreach(var group in chats.GroupBy(t=>t.Project))choices.Add((group.Key,group.Count()));
        foreach(var group in choices.GroupBy(c=>c.Project.Name,StringComparer.OrdinalIgnoreCase))
        {
            bool duplicate=group.Count()>1;
            foreach(var (project,_) in group)
            {
                var parent=Path.GetDirectoryName(project.Folder);
                labels[project]=duplicate?project.Name+" · "+(string.IsNullOrEmpty(parent)?project.Key:parent):project.Name;
            }
        }
        // Refresh can rename a project or remove its last visible chat.
        Selected=choices.FirstOrDefault(c=>StringComparer.OrdinalIgnoreCase.Equals(c.Project.Key,Selected?.Key)).Project;
        UpdateCaption();
    }
    private void UpdateCaption()
    {
        caption.Text=Selected==null?"全部项目":Label(Selected);
        Trigger.ToolTip="项目筛选 · "+caption.Text;
        AutomationProperties.SetItemStatus(Trigger,caption.Text);
    }
    public void Select(HistoryProject? project)
    {
        Selected=project;UpdateCaption();Close();changed();
    }
    public bool Close()
    {
        if(Visibility!=Visibility.Visible)return false;
        Visibility=Visibility.Collapsed;
        Children.Clear();
        Trigger.Focus();
        return true;
    }

    private Button Option(HistoryProject? project,int count)
    {
        bool selected=project==Selected;
        string name=project==null?"全部项目":Label(project);
        var marker=skin.Icon(selected?"\uE73E":project==null?"\uE8A9":"\uE8B7",selected?skin.Blue:skin.Sub,14);
        var text=skin.Label(name,13,selected?skin.Blue:skin.Text,selected);
        var line=Row(Gap(marker,right:10),text,Gap(skin.Label(count.ToString(),12,skin.Sub),9));
        var face=skin.Box(line,selected?skin.Tint:null,8,new Thickness(10,0,11,0));
        face.Height=34;
        var option=skin.Action(face,()=>Select(project),name);
        if(selected)AutomationProperties.SetItemStatus(option,"已选中");
        if(project is {Folder.Length:>0})option.ToolTip=project.Name+"\n"+project.Folder;
        return option;
    }
    private FrameworkElement ProjectRow(HistoryProject project,int count,Action reorder)
    {
        var option=Option(project,count);
        if(project.Key.Length==0)return Gap(option,right:34);
        bool pinned=marks.PinnedProjects.Contains(project.Key);
        var pin=LineIcon("M13,2 L22,11 19,11 14,16 13,21 3,11 8,10 13,5 Z M8,16 L2,22",
            pinned?skin.Blue:skin.Sub,15,1.45);
        if(pinned)pin.Fill=skin.Blue;
        var face=skin.Box(pin,pinned?skin.Tint:null,8);
        face.Width=face.Height=30;
        var button=skin.Action(face,()=>{
            marks.TogglePin(project);
            reorder();
        },(pinned?"取消置顶，":"置顶项目，")+Label(project));
        button.ToolTip=pinned?"取消置顶":"置顶项目";
        AutomationProperties.SetItemStatus(button,pinned?"已置顶":"未置顶");
        return Row(null,option,Gap(button,4));
    }
    private void Show()
    {
        if(Visibility==Visibility.Visible){Close();return;}
        var outside=new Border{Background=Brushes.Transparent};
        outside.MouseLeftButtonDown+=(_,e)=>{e.Handled=true;Close();};
        var (field,find)=HistoryView.SearchBox(skin,"搜索项目","清空项目搜索");
        field.Height=34;
        var options=Stack();
        // Leave room for eight complete rows after fractional DPI rounding.
        var scroll=Scroll(options,Math.Clamp(((FrameworkElement)Parent).ActualHeight-150,34,276));
        var noResults=skin.Label("没有匹配的项目",12,skin.Sub);
        noResults.HorizontalAlignment=HorizontalAlignment.Center;
        var panel=Stack(field,Gap(Option(null,total),0,5),Gap(new Border{Height=1,Background=skin.Edge},4,4,4,4),
            scroll,Gap(noResults,0,8,0,8));
        var surface=skin.Surface(panel,9,14);
        surface.Width=310;surface.HorizontalAlignment=HorizontalAlignment.Left;
        surface.BorderThickness=new(1);surface.BorderBrush=skin.Edge;
        Children.Add(outside);Children.Add(Gap(surface,top:44));
        // Keep the activity order inside both groups. Filtering and Enter follow
        // exactly the same order as the visible options, even after a pin changes.
        var ordered=choices.ToArray();
        void Search()
        {
            var term=find.Text.Trim();
            int matches=0;
            for(int i=0;i<ordered.Length;i++)
            {
                bool match=Label(ordered[i].Project).Contains(term,StringComparison.OrdinalIgnoreCase);
                options.Children[i].Visibility=match?Visibility.Visible:Visibility.Collapsed;
                if(match)matches++;
            }
            noResults.Visibility=matches>0?Visibility.Collapsed:Visibility.Visible;
            scroll.ScrollToTop();
        }
        void Reorder()
        {
            ordered=choices.OrderByDescending(c=>marks.PinnedProjects.Contains(c.Project.Key)).ToArray();
            options.Children.Clear();
            foreach(var (project,count) in ordered)options.Children.Add(ProjectRow(project,count,Reorder));
            Search();
            find.Focus();
        }
        Reorder();
        find.TextChanged+=(_,_)=>Search();
        find.KeyDown+=(_,e)=>{
            if(e.Key!=Key.Enter)return;
            e.Handled=true;
            var match=ordered.FirstOrDefault(c=>Label(c.Project).Contains(find.Text.Trim(),StringComparison.OrdinalIgnoreCase));
            if(match.Project!=null)Select(match.Project);
        };
        Visibility=Visibility.Visible;
        UpdateLayout();
        find.Focus();
    }
}
