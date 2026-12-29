// SPDX-License-Identifier: MPL-2.0
namespace PulsePreview;
internal sealed class Stage:FrameworkElement
{
    public const double Wide=1344,High=678,Rail=370;
    private readonly Player player;
    private int hover=-1,hoverPanel=-1;
    private bool wasInside;
    private bool GridView=>player.View!=ViewMode.Mix;
    private double Space=>Wide-Rail;
    private int N=>GridView?4:1;
    private (double x,double y,int move,int style) AtIndex(int i)
    {
        return (GridView?Wide/4*(i+.5):Space/2,GridView?High/2+21:High/2,
            player.View==ViewMode.Motion?i+player.First:player.Move,
            player.View==ViewMode.Style?i+1:player.Style);
    }
    public Stage(Player player)
    {
        Width=Wide;Height=High;this.player=player;ClipToBounds=true;
        MouseLeave+=(_,_)=>{wasInside=false;hover=hoverPanel=-1;Cursor=Cursors.Arrow;InvalidateVisual();};
        MouseMove+=(_,e)=>{
            var (i,part)=Find(e.GetPosition(this));
            if(!wasInside&&part==9&&!player.Playing&&!player.Target.Open)player.Dock();
            wasInside=i>=0;hover=part;hoverPanel=i;
            Cursor=part>=8?Cursors.Hand:Cursors.Arrow;
        };
        MouseLeftButtonDown+=(_,e)=>{
            var (i,part)=Find(e.GetPosition(this));
            if(i<0)return;
            wasInside=true;
            if(part==8)player.Expand();
            else if(part==9||part==10)player.Dock();
            else if(part==11)player.Switch(GridView?ViewMode.Mix:ViewMode.Style);
            else return;
            e.Handled=true;
        };
    }
    internal (int i,int part) Find(Point where)
    {
        for(int i=0;i<N;i++)
        {
            var (cx,cy,m,_)=AtIndex(i);
            var s=player.PoseFor(m);
            var r=PanelArt.Bounds(s,cx,cy,player.Left);
            var position=GridView?new Point(cx+(where.X-cx)/.89,cy+(where.Y-cy)/.89):where;
            if(!r.Contains(position))continue;
            var x=position.X-r.X;var y=position.Y-r.Y;
            if(!player.Target.Open||r.Width<210)return(i,9);
            if(y<58)return(i,x>r.Width-45?11:10);
            y-=94;
            if(y>=0&&y<s.LiveHeight)
            {
                int id=(int)Math.Ceiling(s.Count.Value-y/54)-1;
                return(i,id>=0&&id<player.Target.Count?id:-1);
            }
            y-=s.LiveHeight;
            if(y>=4&&y<s.FoldHeight&&player.Target.Fold)return(i,8);
            y-=s.FoldHeight+42;
            if(y>=0&&y<54)return(i,6);
            return(i,-1);
        }
        return(-1,-1);
    }
    protected override void OnRender(DrawingContext d)
    {
        Dpi=VisualTreeHelper.GetDpi(this).PixelsPerDip;
        d.Box(0,0,Wide,High,0,Brushes.Transparent);
        bool compare=GridView;
        if(compare)
        {
            for(int k=1;k<4;k++)
                d.Line(336*k,104,336*k,High-68,"#32FFFFFF",1.2);
        }
        else
        {
            d.Box(26,22,29,27,8,Deep);
            d.Text(Catalog.Letters[player.Move],40.5,35,14,"#FFFFFF",650,.5);
            d.Text(Catalog.Moves[player.Move],65,35,15.3,Deep,660);
            d.Line(147,27,147,44,"#A6B3C9");
            d.Text(Catalog.Numbers[player.Style]+"  "+Catalog.Skins[player.Style],162,35,14,Muted,600);
        }
        for(int i=0;i<N;i++)
        {
            var (cx,cy,m,k)=AtIndex(i);
            var s=player.PoseFor(m);
            double scale=compare?.89:1;
            d.PushTransform(new ScaleTransform(scale,scale,cx,cy));
            PanelArt.Draw(d,s,k,cx,cy,player.Left,hoverPanel==i?hover:-1,player.Time);
            d.Pop();
            if(compare)
            {
                string desc=player.View==ViewMode.Style?Catalog.Materials[k]:Catalog.Descriptions[m];
                d.Text(desc,cx,High-35,13,"#435674",500,.5);
            }
        }
        if(!compare)
        {
            var text=player.Playing?(player.Paused?"演示已暂停":player.Note):player.Note;
            d.Text(text,Space/2,High-32,13,"#465A7B",500,.5);
        }
        else
        {
            var note=player.Playing?(player.Paused?"已暂停":player.Note):
                player.View==ViewMode.Motion?"按 1–4 单独查看，F5 重播":"点名称选择，回到自由搭配查看";
            d.Text(note,Wide/2,29,13.3,"#465A7B",500,.5);
        }
        if(player.Playing)
        {
            // The selected panel drives the meter in the continuous loop.
            // The bar slides back with the panel instead of jumping to zero.
            double position=player.DockOnly&&player.First==Catalog.PixelWave
                ?player.PoseFor(player.Move).Travel:player.Progress;
            d.Box(0,High-3,compare?Wide:Space,3,0,"#18000000");
            d.Box(0,High-3,(compare?Wide:Space)*position,3,0,Tint("#375AFF","#6C98FF",0));
        }
    }
}

