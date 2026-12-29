// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Data.Sqlite;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

// Only the window owns this list. Browsing or filtering it never adds a chat
// to Tracker, acknowledges a result, or starts another polling loop.
internal sealed class HistoryView:Grid
{
    private readonly Skin skin;
    private readonly Func<string,Task<bool>> open;
    private readonly TextBox search;
    private readonly HistoryProjectFilter projects;
    private readonly HistoryMarks marks;
    private readonly Button favorites;
    private readonly Button refresh;
    private readonly TextBlock heading,count,message;
    private readonly TaskRows rows;
    private readonly double viewport;
    private TaskRows.Item[]? all;
    private HistoryChat? first;
    private bool opening,onlyFavorites;

    private FrameworkElement Star(bool filled,double size)
    {
        var star=LineIcon("M12,2.3 L15,8.45 21.8,9.43 16.9,14.2 18.05,21 12,17.77 5.95,21 7.1,14.2 2.2,9.43 9,8.45 Z",
            filled?(skin.Dark?ColorOf("#FFE293"):ColorOf("#A85B04")):skin.Sub,size,1.45);
        if(filled)star.Fill=ColorOf("#FFBE32");
        return star;
    }

    private void ShowFavoriteFilter()
    {
        var text=skin.Label("只看收藏",12,onlyFavorites?skin.Blue:skin.Sub,onlyFavorites);
        var face=skin.Box(Line(Gap(Star(onlyFavorites,13),right:5),text),onlyFavorites?skin.Tint:null,8,new Thickness(8,0,8,0));
        face.Height=26;
        favorites.Content=face;
        favorites.ToolTip=onlyFavorites?"取消收藏筛选":"只看收藏的聊天";
        AutomationProperties.SetItemStatus(favorites,onlyFavorites?"已开启":"已关闭");
    }

    internal static (Border Field,TextBox Input) SearchBox(Skin skin,string hint,string clearLabel)
    {
        var search=new TextBox{FontSize=13.5,BorderThickness=new(0),Padding=new(0),Background=Brushes.Transparent,
            Foreground=skin.Text,CaretBrush=skin.Blue,VerticalContentAlignment=VerticalAlignment.Center};
        AutomationProperties.SetName(search,hint);
        var placeholder=skin.Label(hint,13.5,skin.Sub);
        placeholder.IsHitTestVisible=false;
        var clear=skin.HeaderButton("\uE894",clearLabel,()=>{search.Clear();search.Focus();});
        clear.Visibility=Visibility.Hidden;
        var field=skin.Box(Row(Gap(skin.Icon("\uE721",skin.Sub,15),0,0,9),
            new Grid{Children={placeholder,search}},clear),skin.Soft,10,new Thickness(12,0,3,0));
        field.Height=38;field.BorderThickness=new(1);
        field.MouseLeftButtonDown+=(_,_)=>search.Focus();
        search.IsKeyboardFocusedChanged+=(_,_)=>field.BorderBrush=search.IsKeyboardFocused?skin.Blue:null;
        search.TextChanged+=(_,_)=>{
            bool empty=search.Text.Length==0;
            placeholder.Visibility=empty?Visibility.Visible:Visibility.Hidden;
            clear.Visibility=empty?Visibility.Hidden:Visibility.Visible;
        };
        return (field,search);
    }

    internal HistoryView(Skin skin,double capacity,Func<string,Task<bool>> open,HistoryMarks marks)
    {
        this.skin=skin;this.open=open;this.marks=marks;
        var body=Stack();
        var (field,input)=SearchBox(skin,"搜索聊天标题或项目名","清空搜索");
        search=input;
        search.TextChanged+=(_,_)=>Filter();
        projects=new(skin,marks,()=>{Filter();search.Focus();});
        Children.Add(body);
        Children.Add(projects);
        search.KeyDown+=async (_,e)=>{
            if(e.Key!=Key.Enter||first==null)return;
            e.Handled=true;await Jump(first);
        };
        var refreshFace=skin.Box(skin.Icon("\uE72C",skin.Blue,16),skin.Tint);
        refreshFace.Width=refreshFace.Height=38;
        refresh=skin.Action(refreshFace,async ()=>await Load(),"刷新聊天记录");
        body.Children.Add(Row(Gap(projects.Trigger,right:9),field,Gap(refresh,9)));

        heading=skin.Label("全部聊天",13,skin.Text,true);
        count=skin.Label("",12,skin.Blue,true);
        count.HorizontalAlignment=HorizontalAlignment.Center;
        var badge=skin.Box(count,skin.Tint,11,new Thickness(8,1,8,2));
        badge.MinWidth=24;
        favorites=skin.Action(new Border(),()=>{
            onlyFavorites=!onlyFavorites;
            ShowFavoriteFilter();Filter();
        },"只看收藏");
        ShowFavoriteFilter();
        var summary=Row(Line(heading,Gap(badge,7),Gap(favorites,10)),new Grid(),skin.Label("最近活动",12,skin.Sub));
        body.Children.Add(Gap(summary,7,9,30,5));
        body.Children.Add(new Border{Height=1,Background=skin.Edge});

        viewport=TaskRows.Pitch*Math.Clamp(Math.Floor((capacity-88)/TaskRows.Pitch),1,8);
        rows=new(t=>t.Name,item=>RowButton(item.History!));
        rows.Set([],viewport);
        rows.Scroll.VerticalAlignment=VerticalAlignment.Top;
        rows.Scroll.ScrollChanged+=(_,_)=>summary.Margin=new(7,9,rows.Scroll.ScrollableHeight>0?40:30,5);
        message=skin.Label("",13,skin.Sub);
        message.IsHitTestVisible=false;
        message.HorizontalAlignment=HorizontalAlignment.Center;
        body.Children.Add(Gap(new Grid{Height=viewport,Children={rows.Scroll,message}},top:4));
        Loaded+=async (_,_)=>{search.Focus();await Load();};
    }

    internal bool CloseProjects()=>projects.Close();

    private async Task Load()
    {
        if(!refresh.IsEnabled)return;
        refresh.IsEnabled=projects.Trigger.IsEnabled=false;
        all=null;first=null;count.Text="…";
        rows.Scroll.Visibility=Visibility.Collapsed;
        rows.Set([],viewport,resetScroll:true);
        message.Text="正在读取聊天记录…";
        try
        {
            var chats=await Task.Run(()=>CodexReader.ReadHistory(CodexReader.Home));
            if(!IsLoaded)return;
            projects.Set(chats);
            projects.Trigger.IsEnabled=chats.Count>0;
            all=chats.Select(t=>new TaskRows.Item(null,History:t)).ToArray();
            Filter();
        }
        catch(Exception e) when(e is SqliteException or IOException or InvalidCastException or UnauthorizedAccessException)
        {
            count.Text="–";
            message.Text="暂时无法读取本机 Codex 记录，请稍后刷新。";
        }
        finally{refresh.IsEnabled=true;}
    }

    private void Filter(bool resetScroll=true)
    {
        if(all==null)return;
        var term=search.Text.Trim();
        var selected=projects.Selected;
        bool Matches(HistoryChat t)=>(!onlyFavorites||marks.Favorites.Contains(t.Id))&&(selected==null||selected==t.Project)&&
            (term.Length==0||t.Name.Contains(term,StringComparison.OrdinalIgnoreCase)||
             t.Project.Name.Contains(term,StringComparison.OrdinalIgnoreCase));
        var list=!onlyFavorites&&term.Length==0&&selected==null?all:all.Where(item=>Matches(item.History!)).ToArray();
        first=list.FirstOrDefault()?.History;
        heading.Text=term.Length>0?"搜索结果":onlyFavorites?"我的收藏":selected==null?"全部聊天":"项目聊天";
        count.Text=list.Length.ToString();
        rows.Scroll.Visibility=list.Length>0?Visibility.Visible:Visibility.Collapsed;
        message.Text=list.Length>0?"":all.Length==0?"暂无本机聊天记录":
            onlyFavorites?term.Length>0?"没有匹配的收藏聊天。":selected!=null?"这个项目还没有收藏的聊天。":"关闭「只看收藏」后，点聊天左侧的星标即可收藏。":
            selected!=null?"此项目下没有匹配的聊天。":"没有匹配的聊天，换个标题或项目名试试。";
        rows.Set(list,viewport,resetScroll:resetScroll);
    }

    private async Task Jump(HistoryChat chat)
    {
        if(opening||!IsLoaded)return;
        opening=true;
        try
        {
            if(await open(chat.Id)&&IsLoaded)Window.GetWindow(this)?.Close();
        }
        finally{opening=false;}
    }

    private FrameworkElement RowButton(HistoryChat chat)
    {
        var project=projects.Label(chat.Project);
        var time=DateLabel(chat.Updated);
        var info=Gap(skin.Label(chat.Name,14,skin.Text,true),bottom:19);
        var stamp=skin.Label(time,12,skin.Sub);
        Typography.SetNumeralAlignment(stamp,FontNumeralAlignment.Tabular);
        var right=Line(stamp,Gap(skin.Icon("\uE76C",skin.Sub,11),11));
        var face=skin.Box(Row(null,info,Gap(right,12)),null,9,new Thickness(8,0,8,0));
        face.Height=TaskRows.Pitch-2;
        var button=skin.Action(face,async ()=>await Jump(chat));
        button.Tag=chat;
        button.ToolTip=new TextBlock{Text=$"{chat.Name}\n{project}  ·  {time}",TextWrapping=TextWrapping.Wrap,MaxWidth=380};
        AutomationProperties.SetName(button,$"打开聊天，{chat.Name}，{project}，{time}");
        // Separate hit targets so clicking the project cannot bubble up to the
        // chat launch action. The rest of the row still opens the conversation.
        var folder=Row(Gap(skin.Icon("\uE8B7",skin.Blue,12),right:5),skin.Label(project,12,skin.Sub));
        var link=skin.Action(skin.Box(folder,padding:new Thickness(6,2,6,2)),()=>projects.Select(chat.Project),
            "只看此项目，"+project);
        link.HorizontalAlignment=HorizontalAlignment.Left;link.VerticalAlignment=VerticalAlignment.Bottom;
        link.MaxWidth=245;
        var entry=new Grid{Children={button,Gap(link,2,0,0,5)}};
        var star=new Button{Width=32,Height=34};
        void PaintStar()
        {
            bool selected=marks.Favorites.Contains(chat.Id);
            star.Content=Star(selected,16);
            star.ToolTip=selected?"取消收藏":"收藏聊天";
            AutomationProperties.SetName(star,$"{star.ToolTip}，{chat.Name}，{project}");
            AutomationProperties.SetItemStatus(star,selected?"已收藏":"未收藏");
        }
        skin.Action(new Border(),()=>{
            marks.ToggleFavorite(chat);
            PaintStar();
            if(onlyFavorites)Filter(resetScroll:false);
        },existing:star);
        PaintStar();
        return Row(star,entry);
    }

    private static string DateLabel(long ms)
    {
        if(ms<=0||ms>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())return "";
        var date=DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime;
        var today=DateTime.Today;
        return date.ToString(date.Date==today?"今天 HH:mm":date.Date==today.AddDays(-1)?"昨天 HH:mm":
            date.Year==today.Year?"MM月dd日 HH:mm":"yyyy年MM月dd日 HH:mm");
    }
}
