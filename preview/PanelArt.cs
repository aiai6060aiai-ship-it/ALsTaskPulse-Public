// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal sealed record Palette(double Radius,string Ink,string Sub,string Action,string Done,string Line,string Fold,string Key,string Accent)
{
    public static readonly CatalogItems<Palette> All=new(
        new(24,"#172B48","#63738E","#245BE2","#078269","#D5E1F5","#E4EEFF","#E8F0FF","#DDF8F1"),
        new(13,"#E9F2F1","#91A5AC","#76F5C1","#75CCFF","#324240","#20332F","#223936","#1E3640"),
        new(7,"#2B2929","#736F68","#BA3B29","#376350","#D6D0C6","#F3ECE0","#FAE6DB","#DEEBDE"),
        new(25,"#FFFFFF","#D0CDED","#F5D5FF","#78F3DA","#35FFFFFF","#32EBD8FF","#42E8C0FF","#296AFFE7")
    );
}

// The preview and the recorded comparison both use these same vector layers.
// Coordinates are in device-independent pixels, with a fixed 300-DIP type layout.
internal static partial class PanelArt
{
    private static readonly Geometry Pulse=Geometry.Parse("M0,10 L5,10 8,2 12,18 15,10 20,10");
    public static Rect Bounds(Pose s,double centerX,double centerY,bool left)
    {
        var edge=150+9*(1-Smooth(0,1,s.WidthProgress));
        double w=s.BodyWidth,h=s.BodyHeight;
        double x=left?centerX-edge:centerX+edge-w,y=centerY-h*.5;
        if(s.Mode==Catalog.Glider)
        {
            double lift=WingLift(s.Travel);
            x+=(left?1:-1)*(300-w)*.46*lift;
            y-=24*lift;
        }
        if(s.Mode==Catalog.Speech)y-=13*BubbleLift(s.Travel);
        if(s.Mode==Catalog.Bookmark)
        {
            double free=Smooth(.006,.492,s.Travel)*(1-Smooth(.442,.896,s.Travel));
            x+=(left?1:-1)*(300-w)*.454*free;
            y-=18*free;
        }
        if(s.Mode==Catalog.Scroll)
            y=centerY-42-(s.FullHeight*.5-42)*Smooth(0,.52,s.Y.Value);
        if(s.Mode==Catalog.Tide)
            y=centerY+42+(s.FullHeight*.5-42)*Smooth(.014,.334,s.Y.Value)-h;
        if(s.Mode==Catalog.Capsule)
            y=centerY-42-(s.FullHeight*.5-42)*Smooth(.12,.938,s.Y.Value);
        if(s.Mode==Catalog.Elevation)
            y+=Math.Min(51,(s.FullHeight-84)*.16)*Smooth(0,.403,s.Y.Value)*(1-Smooth(.441,.914,s.Y.Value));
        if(s.Mode==Catalog.Float)
            y+=32*(1-s.X.Value)*Smooth(0,.34,s.X.Value);
        if(s.Mode==Catalog.Drop)
        {
            double arc=Math.Sin(Math.PI*s.Pull);
            x=centerX+(left?-1:1)*(138*(1-s.Pull)-8*arc)-w*.5;
            y-=24*arc;
        }
        return new Rect(x,y,w,h);
    }
    public static void Draw(DrawingContext d,Pose s,int skin,double cx,double cy,bool left=false,int hover=-1,double now=0,bool darkStage=false)
    {
        var pal=Palette.All[skin];
        if(s.Mode is >=Catalog.PixelWave and <=Catalog.PixelSwirl)
        {
            DrawPixelAssembly(d,s,skin,cx,cy,left,hover,now);
            return;
        }
        var rect=Bounds(s,cx,cy,left);
        if(s.Mode>=Catalog.Capsule)
        {
            DrawContinuousPanel(d,s,skin,rect,left,hover,now,darkStage);
            return;
        }
        if(s.Mode>=Catalog.Satin)
        {
            DrawLayeredPanel(d,s,skin,rect,cx,cy,left,hover,now);
            return;
        }
        if(s.Mode>=Catalog.Zip)
        {
            DrawSixthSet(d,s,skin,rect,cx,cy,left,hover,now);
            return;
        }
        if(s.Mode>=Catalog.Louvers)
        {
            DrawFifthSet(d,s,skin,rect,cx,cy,left,hover,now);
            return;
        }
        if(s.Mode>=Catalog.Hinge)
        {
            DrawFourthSet(d,s,skin,rect,cx,cy,left,hover,now);
            return;
        }
        if(s.Mode>=Catalog.Float)
        {
            DrawThirdSet(d,s,skin,rect,cx,cy,left,hover,now);
            return;
        }
        if(s.Mode>=Catalog.Slide)
        {
            DrawSecondSet(d,s,skin,rect,cx,cy,left,hover,now);
            return;
        }
        double w=rect.Width,h=rect.Height;
        double x=s.X.Value,y=s.HeightProgress;
        double f=Smooth(0,1,x);
        double bell=Math.Sin(Math.PI*f);
        double radius=15+(pal.Radius-15)*f+(s.Mode switch {2=>-6,3=>23,4=>34,_=>5})*bell;
        double lift=s.Mode switch
        {
            3=>Math.Clamp(s.Lines.Velocity*.21,-5,5),
            4=>Math.Clamp((s.Y.Value-s.Trail[2].Value)*11,-8,8),
            _=>0
        };
        d.At(rect.X,rect.Y);
        d.Shadow(0,0,w,h,radius);
        d.Clip(0,0,w,h,radius);
        double cap=h+(58-h)*Smooth(.015,.48,Math.Min(x,y));
        Surface(d,skin,w,h,now);
        var bodyAlpha=Smooth(.24,.88,Math.Min(x,y+.1));
        if(bodyAlpha>0)
        {
            double offset=Math.Max(0,w-300)*.5;
            bool across=w<299.8,down=h<s.FullHeight-.2;
            d.Alpha(bodyAlpha);
            if(across)
            {
                double depth=Math.Min(43,(300-w)*2.4);
                d.PushOpacityMask(new LinearGradientBrush(Colors.Black,Colors.Transparent,0)
                    {MappingMode=BrushMappingMode.Absolute,StartPoint=new(w-depth,0),EndPoint=new(w,0)});
            }
            if(down)
            {
                double depth=Math.Min(32,(s.FullHeight-h)*2.4);
                d.PushOpacityMask(new LinearGradientBrush(Colors.Black,Colors.Transparent,90)
                    {MappingMode=BrushMappingMode.Absolute,StartPoint=new(0,h-depth),EndPoint=new(0,h)});
            }
            d.At(offset,cap-58);
            DrawContent(d,skin,pal,s,hover,now,left);
            d.Pop();d.Pop();
            if(down)d.Pop();
            if(across)d.Pop();
        }
        Heading(d,skin,w,hover,Smooth(.31,.82,x)*Smooth(.04,.38,y),Smooth(.70,.99,x)*Smooth(.1,.58,y));
        var logo=24+6*f+bell*(s.Mode==3?5:1);
        double lx=21+9*f+Math.Min(0,w-42)/2;
        double ly=19+10*f+Math.Min(0,h-84)/2+lift;
        Mark(d,skin,lx-logo/2,ly-logo/2,logo);
        Counter(d,pal,skin,s.Target.Count,w,1-Smooth(.025,.32,Math.Max(x,y)));
        d.Pop();
        Border(d,skin,w,h,radius);
        d.Pop();
    }
    private static void Heading(DrawingContext d,int skin,double w,int hover,double titleAlpha,double buttonAlpha)
    {
        var pal=Palette.All[skin];
        if(titleAlpha>0)
        {
            d.Alpha(titleAlpha);
            var title=skin==4?"#FFFFFF":pal.Ink;
            d.Text("ALsTaskPulse",55,29,skin==3?17:15.7,title,skin==3?700:650,0,skin==3?Serif:UI);
            d.Pop();
            d.Alpha(buttonAlpha);
            for(int i=0;i<2;i++)
            {
                var hx=w-(i==0?63:27);
                var bg=skin switch{1=>"#AFFFFFFF",2=>"#152A2A",3=>"#00000000",_=>"#2CFFFFFF"};
                if(hover==10+i)bg=skin switch{1 or 3=>"#150D3870",_=>"#56FFFFFF"};
                d.Box(hx-14,15,28,28,skin switch{1=>14,3=>3,4=>11,_=>8},bg,
                    skin switch{1=>"#DDFFFFFF",2=>"#34514D",4=>"#49FFFFFF",_=>null});
                d.Icon(i==0?"\uE718":"\uE713",hx,29,14,skin==2&&i==0?pal.Action:title);
            }
            d.Pop();
        }
    }
    private static void Counter(DrawingContext d,Palette pal,int skin,int count,double w,double badge)
    {
        if(badge>0)
        {
            d.Alpha(badge);
            d.Text(count.ToString(),w/2,43,14,pal.Action,700,.5,skin==2?Mono:UI);
            d.Line(w/2-11,54.5,w/2+11,54.5,pal.Line);
            d.Text("1",w/2,66.5,14,pal.Done,700,.5,skin==2?Mono:UI);
            d.Pop();
        }
    }
    private static void Border(DrawingContext d,int skin,double w,double h,double radius)
    {
        var stroke=skin switch{1=>"#FCFFFFFF",2=>"#49605D",3=>"#B7AB99",4=>"#99DAD5FF",_=>"#38FFFFFF"};
        d.Box(.55,.55,w-1.1,h-1.1,radius-.5,(Brush?)null,stroke,skin is 1 or 4?1.35:1);
    }
    public static void Mark(DrawingContext d,int skin,double x,double y,double size)
    {
        if(skin==1){d.Brand(x,y,size);return;}
        d.At(x,y);
        d.PushTransform(new ScaleTransform(size/30,size/30));
        var fill=skin switch{2=>Tint("#ADFFD3","#54EAB6",48),3=>Fill("#BD412B"),_=>Tint("#BBFFFFFF","#50EEE3FF",65)};
        d.Box(0,0,30,30,skin==3?4:skin==4?12:8,fill,skin==4?"#C6FFFFFF":null);
        d.At(5,5);d.DrawGeometry(null,Edge(skin==2?"#092720":"#FFFFFF",2.25),Pulse);
        d.Pop();d.Pop();d.Pop();
    }
    public static void Surface(DrawingContext d,int style,double w,double h,double time,double detail=1)
    {
        switch(style)
        {
            case 1:
                d.Box(0,0,w,h,0,Tint("#DFEAFF","#F7FAFE",62));
                d.DrawEllipse(Glow("#BEBAEDFF"),null,new(w*.88,0),150,118);
                d.DrawEllipse(Glow("#FAFFFFFF"),null,new(36,62),170,126);
                d.DrawEllipse(Glow("#7EC9BEFE"),null,new(w*.13,h),170,108);
                break;
            case 2:
                d.Box(0,0,w,h,0,Tint("#14231F","#0D1219",70));
                d.DrawEllipse(Glow("#2231E1AE"),null,new(130,-44),180,120);
                if(detail<1)d.Alpha(detail);
                if(w>98)d.Line(15,57.5,w-15,57.5,"#384943");
                if(w>225)
                {
                    for(int i=0;i<10;i++)
                    {
                        var amp=1+8*Math.Pow(Math.Sin(i*.43+time*2.2),2)*Math.Cos(i*.23+.15);
                        var px=168+4*i;
                        d.Line(px,29-amp,px,29+amp,"#916DEDB2",1.75);
                    }
                }
                if(detail<1)d.Pop();
                break;
            case 3:
                d.Box(0,0,w,h,0,Tint("#FFFCF6","#F4EFE5",84));
                if(detail<1)d.Alpha(detail);
                if(w>98)
                {
                    d.Line(15,54.5,w-15,54.5,"#443F37",1.4);
                    d.Line(15,57.5,w-15,57.5,"#A49A8D",.8);
                }
                if(detail<1)d.Pop();
                break;
            case 4:
                d.Box(0,0,w,h,0,Tint("#211B53","#39265C",68));
                d.DrawEllipse(Glow("#CA906FFF"),null,new(0,0),302,220);
                d.DrawEllipse(Glow("#A5D550AE"),null,new(w,0),208,244);
                d.DrawEllipse(Glow("#9D376EDA"),null,new(4,h),213,252);
                d.DrawEllipse(Glow("#7358DBEF"),null,new(w*.76,h+34),237,165);
                break;
        }
    }
    private static void DrawContent(DrawingContext d,int skin,Palette p,Pose s,int hover,double time,bool left)
    {
        double live=s.LiveHeight;
        double y=94;
        double fh=s.FoldHeight;
        var art=skin==3?Serif:UI;
        double follow=s.Mode==4?s.Trail[0].Value:1;
        d.Alpha(Smooth(.04,.78,follow)*FocusExposure(s,68,22));
        bool tiled=s.Mode is >=Catalog.PixelWave and <=Catalog.PixelSwirl;
        bool numbers=s.Mode<Catalog.Capsule;
        SectionTitle(d,p,skin,79,false,s.Target.Count,numbers);
        d.Pop();
        if(skin==1)d.Box(10,y,280,live,16,"#CFFFFFFF","#FBFFFFFF");
        if(skin==4)d.Box(10,y,280,live,17,"#341A174B","#2EF7EAFF");
        d.Clip(10,y,280,live,skin is 1 or 4?15:0);
        for(int id=0;id<6;id++)
        {
            double top=(s.Count.Value-1-id)*54;
            if(top<=-54||top>=live)continue;
            int slot=Math.Clamp(s.Target.Count-1-id,0,5);
            double wave=s.Mode==4?s.Trail[5-id].Value:1;
            double visible=Math.Min(54,Math.Min(live-top,top+54));
            double reveal=Smooth(0,44,visible);
            if(tiled)
            {
                AssemblyRow(d,s.Mode,skin,p,id,slot,hover==id,time,top,visible,left);
                continue;
            }
            if(s.Mode>=Catalog.Capsule)
            {
                ContinuousRow(d,s,skin,p,id,slot,hover==id,time,top,visible,left);
                continue;
            }
            if(s.Mode>=Catalog.Satin)
            {
                DrawClippedRow(d,s,skin,p,id,slot,hover==id,time,top,visible,left);
                continue;
            }
            if(s.Mode>=Catalog.Zip)
            {
                SixthRow(d,s,skin,p,id,slot,hover==id,time,top,visible,left);
                continue;
            }
            if(s.Mode>=Catalog.Louvers)
            {
                FifthRow(d,s,skin,p,id,slot,hover==id,time,top,visible,left);
                continue;
            }
            if(s.Mode>=Catalog.Hinge)
            {
                FourthRow(d,s,skin,p,id,slot,hover==id,time,top,visible,left);
                continue;
            }
            if(s.Mode>=Catalog.Float)
            {
                MovingRow(d,s,skin,p,id,slot,hover==id,time,top,visible,left);
                continue;
            }
            if(s.Mode==Catalog.Pleat&&visible<53.999)
            {
                if(visible<.5)continue;
                var page=new DrawingGroup();
                using(var face=page.Open())
                {
                    face.Alpha(Smooth(5,21,visible));
                    Row(face,skin,p,id,slot,hover==id,time,0);
                    face.Pop();
                }
                d.At(0,y+Math.Max(0,top));
                d.Alpha(Smooth(0,13,visible));
                Fold(d,page,10,280,54,visible,2,left,0);
                d.Pop();d.Pop();
                continue;
            }
            double lag=0;
            if(s.Mode==4)
            {
                lag=(1-wave)*58+(s.Count.Value-s.Drift[5-id].Value)*18;
                if(slot>=3)lag+=(1-reveal)*50;
            }
            else if(s.Mode==2)lag=(1-reveal)*-13;
            else if(s.Mode==3)lag=(s.Lines.Velocity*.25)*(slot%2==0?1:-1);
            else if(s.Mode==Catalog.Slide)lag=142*(1-Smooth(0,54,visible));
            else if(s.Mode==Catalog.Drop)lag=(1-reveal)*20+s.ListMotion*5*Math.Exp(-slot*.65);
            double opacity=Smooth(.02,.77,wave)*(.15+.85*reveal);
            if(s.Mode is Catalog.Drop or Catalog.Slide)opacity*=Smooth(14,43,visible);
            if(opacity<.006)continue;
            d.Alpha(opacity);
            d.At((left?-1:1)*lag,y+top);
            Row(d,skin,p,id,slot,hover==id,time,s.Mode==Catalog.Slide?0:(left?-1:1)*lag);
            d.Pop();d.Pop();
        }
        if(s.Mode==Catalog.Scroll)
        {
            double edge=Math.Abs(s.ListMotion)*s.HeightProgress;
            bool topEdge=Math.Abs(s.Count.Velocity)>.03;
            if(topEdge)Roll(d,skin,10,280,y+12,edge,12);
            if(!topEdge||Math.Abs(s.Lines.Velocity-s.Count.Velocity)>.03)Roll(d,skin,10,280,y+live,edge,12);
        }
        d.Pop();
        y+=live;
        if(fh>1)
        {
            d.Alpha(Smooth(5,29,fh)*(s.Mode==4?Smooth(.12,.85,s.Trail[4].Value):1)*FocusExposure(s,y,fh));
            d.Clip(0,y,300,fh);
            var face=hover==8?(skin==2?"#305246":skin==4?"#52FFFFFF":p.Key):p.Fold;
            if(skin==3)
            {
                d.Line(17,y+19,84,y+19,p.Line);
                d.Line(216,y+19,283,y+19,p.Line);
            }
            else d.Box(12,y+4,276,30,skin switch{2=>6,4=>14,1=>11,_=>9},face,skin==4?"#27FFFFFF":null);
            d.Clip(12,y+6,276,25);
            double angle=s.Arrow.Value,percent=Math.Clamp(angle,0,1);
            double more=(1-percent),less=percent,travel=24;
            if(s.Mode>=Catalog.Slide)
            {
                more=1-Smooth(.06,.50,percent);
                less=Smooth(.50,.94,percent);
                travel=12;
            }
            var fg=skin==4?"#F8F3FF":p.Action;
            d.Alpha(more);
            d.Text($"展开其余 {Math.Max(1,(int)Math.Round(s.Count.Value)-3)} 项",141,y+19-travel*angle,12.2,fg,600,.5,art);
            d.Pop();
            d.Alpha(less);
            d.Text("收起列表",141,y+19+travel*(1-angle),12.2,fg,600,.5,art);
            d.Pop();
            double ex=191-15*percent;
            d.PushTransform(new RotateTransform(180*angle,ex,y+19.5));
            d.Icon("\uE70D",ex,y+19.5,10.5,fg);
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
        y+=fh;
        double trail=s.Mode==4?s.Trail[5].Value:1;
        d.Alpha(Smooth(0,.85,trail)*FocusExposure(s,y,96));
        d.At((left?-1:1)*(1-trail)*58,0);
        if(skin is not(1 or 4))d.Line(17,y+6.5,283,y+6.5,p.Line);
        SectionTitle(d,p,skin,y+27.5,true,1,numbers);
        y+=42;
        if(skin==1)d.Box(10,y,280,54,15,"#DEFFFFFF","#FFFFFF");
        if(skin==4)d.Box(10,y,280,54,17,"#241E1040","#3FFFFFFF");
        d.At(0,y);Row(d,skin,p,6,0,hover==6,time,(left?-1:1)*(1-trail)*58);d.Pop();
        d.Pop();d.Pop();
    }
    private static void SectionTitle(DrawingContext d,Palette p,int skin,double y,bool done,int count,bool showNumber=true)
    {
        string accent=done?p.Done:p.Action;
        var label=done?"已完成 · 未读":"进行中";
        string tip=done?"完成时间":"用时";
        if(skin==1||skin==4)
        {
            d.Text(label,17,y,12.8,skin==4?"#FFFFFF":p.Ink,650);
            if(showNumber)
            {
                var x=done?105:68;
                d.Box(x-10,y-8,21,16,8,skin==4?"#36FFFFFF":done?"#BBF0E4":"#D4DFFF");
                d.Text(count.ToString(),x+.5,y,11.4,skin==4?"#FFFFFF":accent,700,.5);
            }
        }
        else if(skin==2)
        {
            d.Dot(19,y,3,accent);
            d.Text(label,30,y,12.4,accent,650);
            if(showNumber)d.Text(count.ToString("00"),done?111:78,y,12.2,accent,600,0,Mono);
        }
        else d.Text(showNumber?label+"  "+count:label,17,y,skin==3?13:12.5,accent,700,0,skin==3?Serif:UI);
        d.Text(tip,282,y,11.5,p.Sub,400,1);
    }
    private static void Row(DrawingContext d,int skin,Palette p,int id,int number,bool hover,double seconds,double shift)
    {
        var (title,project,timer)=Catalog.Rows[id];
        bool done=id==6;
        string highlight=done?p.Done:p.Action;
        var x=skin switch{1=>61,2=>47,3=>53,_=>54};
        if(hover)d.Box(11,1,278,52,10,skin is 4 or 2?"#12FFFFFF":"#0F12479C");
        if(number!=0)d.Line(skin==3?17:x,0,282,0,p.Line,.78);
        if(skin==3)
        {
            if(done)
            {
                d.Box(18,15,24,24,3,"#00000000",highlight,1);
                d.Icon("\uE73E",30,27,14,highlight);
            }
            else d.Text((number+1).ToString("00"),17,26,18,highlight,500,0,Serif);
        }
        else if(skin==4)
        {
            if(number>0&&!done)d.Line(32,-14,32,16,"#68E2C3FF",1.2);
            d.Dot(32,27,11,done?"#357BF5D6":"#2CFFE9FE",done?"#8DFFE3":"#A8F1DBFF",.9);
            if(done)d.Icon("\uE73E",32,27.5,12.5,p.Done);
            else
            {
                d.Dot(32,27,4.2,"#FBDEFF");
                double speed=seconds*3+id;
                d.Dot(32+Math.Cos(speed)*11,27+Math.Sin(speed)*11,2.2,"#FFD6FB");
            }
        }
        else
        {
            double cx=skin==2?26:33;
            if(skin!=2)d.Box(cx-16,11,32,32,skin==1?16:10,done?p.Accent:p.Key);
            if(done)d.Icon("\uE73E",cx,27,skin==2?17:15,highlight);
            else
            {
                int n=skin==2?5:4;
                for(int i=0;i<n;i++)
                {
                    double a=3+5.6*Math.Pow(Math.Sin(i*.82+id*.43+seconds*4),2);
                    double xx=cx+(i-(n-1)*.5)*4;
                    d.Line(xx,27-a,xx,27+a,highlight,skin==2?1.7:2.4);
                }
            }
        }
        d.Text(title,x,17.5,skin==3?14.8:14.1,p.Ink,skin==3?700:650,0,skin==3?Serif:UI);
        d.Text(project,x,36,11.5,p.Sub);
        var color=done?p.Sub:highlight;
        // Keep the time column aligned as the ripple carries the label in.
        // It becomes readable only after the title has made room for it.
        d.At(-shift,0);
        d.Alpha(1-Smooth(4,24,Math.Abs(shift)));
        if(hover)d.Icon("\uE76C",274,27,14,color);
        else if(skin==2)
        {
            d.Box(222,15,62,24,5,done?p.Accent:p.Key);
            d.Text(timer,253,27,13,highlight,550,.5,Mono);
        }
        else d.Text(timer,282,27,skin==3?13.5:12.7,color,skin==3?500:600,1,skin==3?Serif:UI);
        d.Pop();d.Pop();
    }
}

