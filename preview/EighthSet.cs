// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // AC · Map the sheet to an annular sector. Each pair of panels shares
    // one rib, with the ridge of the fold slightly closer to the viewer.
    private static void LandscapeFan(DrawingContext d,Drawing page,Palette p,int skin,double h,double t,bool left)
    {
        const int ribs=12,columns=ribs*2;
        double lift=Smooth(.01,.421,t),bloom=Smooth(.126,.563,t);
        double flat=Smooth(.507,.949,t),paper=1-Smooth(.491,.87,t);
        double hand=left?1:-1;
        double length=73+(Math.Min(155,h*.58)-73)*lift;
        double halfAngle=.114+1.155*bloom;
        double axis=hand*.57*(1-lift);
        Point hub=new(150-hand*138*(1-lift),h/2+35+Math.Min(46,h*.135)*lift);
        Point Map(double u,double v)
        {
            double a=axis+halfAngle*(2*u-1),r=length*(1-v*.675);
            double x=hub.X+r*Math.Sin(a),y=hub.Y-r*Math.Cos(a);
            return new(x+(300*u-x)*flat,y+(h*v-y)*flat);
        }
        var outline=new StreamGeometry();
        using(var g=outline.Open())
        {
            g.BeginFigure(Map(0,0),true,true);
            for(int i=1;i<=columns;i++)g.LineTo(Map(i/(double)columns,0),true,true);
            for(int i=columns;i>=0;i--)g.LineTo(Map(i/(double)columns,1),true,true);
        }
        d.Alpha(flat);
        d.Shadow(0,0,300,h,p.Radius);d.Pop();
        d.Alpha(1-flat);
        d.At(0,4);
        d.DrawGeometry(Fill("#21163155"),Edge("#0A123059",13),outline);
        d.DrawGeometry(null,Edge("#10163059",6),outline);
        d.Pop();d.Pop();

        double hardware=1-Smooth(.512,.722,t);
        if(hardware>0)
        {
            d.Alpha(hardware);
            for(int i=0;i<=ribs;i++)
            {
                var end=Map(i/(double)ribs,.88);
                d.Line(hub.X,hub.Y+1,end.X,end.Y+1,"#4D132951",5.8);
                d.Line(hub.X,hub.Y,end.X,end.Y,"#5D3F36",4.1);
                d.Line(hub.X,hub.Y,end.X,end.Y,"#EDB76E",2);
            }
            d.Pop();
        }
        var art=new DrawingGroup();
        using(var g=art.Open())
        {
            if(paper<1)g.DrawDrawing(page);
            if(paper>0)
            {
                g.Alpha(paper);
                string[] shades=skin switch
                {
                    2=>["#E3FDF3","#82DEBE","#3D958E","#176769","#0B3A41"],
                    3=>["#FFF4D8","#F6D2AC","#DA8B6E","#AE5042","#6C2835"],
                    4=>["#FEE1FE","#D3A8FF","#8C7CD5","#6152AF","#292961"],
                    _=>["#F2FBFF","#A8E3EE","#4DAEC5","#276EAD","#173E80"]
                };
                g.Box(0,0,300,h,0,Tint(shades[0],shades[1]));
                double sx=left?103:197;
                g.DrawEllipse(Fill("#FFFFD5"),null,new(sx,h*.298),15.6,h*.144);
                g.DrawEllipse(Fill("#FF965B"),null,new(sx,h*.298),14,h*.126);
                for(int band=0;band<3;band++)
                {
                    var ridge=new StreamGeometry();
                    using(var path=ridge.Open())
                    {
                        path.BeginFigure(new(-1,h+1),true,true);
                        for(int x=-1;x<=301;x+=2)
                        {
                            double a=.042*x+2.14*band;
                            double y=.395+band*.184+.123*Math.Sin(a)+.061*Math.Cos(a*2.46+.2)
                                +.024*Math.Sin(a*5.2)+.012*Math.Cos(a*12.4);
                            path.LineTo(new(x,h*y),true,true);
                        }
                        path.LineTo(new(301,h+1),true,true);
                    }
                    g.DrawGeometry(Tint(shades[band+2],shades[band+1],78),null,ridge);
                }
                for(int i=0;i<columns;i++)
                {
                    double dx=300d/columns;
                    g.Box(dx*i,0,dx+.1,h,0,Tint("#36FFFFFF","#3611295F",i%2==0?0:180));
                }
                g.Box(0,0,300,h*.024,0,shades[4]);
                g.Box(0,h*.027,300,h*.016,0,"#FFE4A6");
                g.Box(0,h*.929,300,h*.071,0,shades[4]);
                g.Box(0,h*.94,300,h*.013,0,"#FFDF92");
                g.Pop();
            }
        }
        var mesh=new MeshGeometry3D();
        for(int i=0;i<=columns;i++)
        {
            double u=i/(double)columns;
            for(int j=0;j<=1;j++)
            {
                var v=Map(u,j);
                double z=(i%2)*6*(1-flat)*(j==0?1:.35);
                mesh.Positions.Add(new(v.X-150,h*.5-v.Y,z));
                mesh.TextureCoordinates.Add(new(u,j));
            }
            int n=i*2;
            if(i!=0)FaceQuad(mesh,n-2,n-1,n,n+1);
        }
        if(flat>=1)d.DrawDrawing(page);
        else TexturedMesh(d,art,h,mesh,new Rect(-10,-8,320,h+16));
        if(hardware<=0)return;
        d.Alpha(hardware);
        foreach(double u in new[]{0d,1d})
        {
            var v=Map(u,0);
            d.Line(hub.X,hub.Y,v.X,v.Y,"#493135",6);
            d.Line(hub.X,hub.Y,v.X,v.Y,"#DA974F",3.9);
            d.Line(hub.X,hub.Y,v.X,v.Y,"#FFE8AD",1.55);
        }
        d.Dot(hub.X,hub.Y,7,"#633C32","#F9C581",1.6);
        d.Dot(hub.X,hub.Y,3.1,"#FFDB94");
        d.Pop();
    }

    private static void FanRow(DrawingContext d,Drawing art,Palette p,double t,bool left)
    {
        double x=left?20:280,hand=left?1:-1,open=Smooth(.035,.954,t);
        double weight=Math.Sin(Math.PI*open);
        for(int j=2;j>=0;j--)
        {
            double spread=18*(1-open)-j*4.1*weight;
            d.PushTransform(new RotateTransform(hand*spread,x,41));
            if(j==0)
            {
                d.Alpha(Smooth(.12,.78,t));d.DrawDrawing(art);d.Pop();
            }
            else
            {
                d.Alpha(weight*.42);
                d.Box(17,9,266,34,6,j==1?p.Action:p.Done);
                d.Pop();
            }
            d.Pop();
        }
        d.Alpha(weight);
        d.Dot(x,41,3.7,"#FFD088","#805334",1.15);d.Pop();
    }

    // AD · The free surface moves independently of the page below it. Keep
    // the page pinned to its final baseline, refracting just the shallow band.
    private static void RisingWater(DrawingContext d,Drawing page,Palette p,int skin,double w,double h,
        double sourceHeight,double t,bool left,bool row)
    {
        double amount=Smooth(.003,.18,t)*(1-Smooth(.681,.931,t));
        double rise=row?h*(1-Smooth(.026,.815,t)):0;
        double k=row?.235:Math.Min(1,h/132);
        double radius=row?0:p.Radius;
        double x0=left?0:w-300,y0=h-sourceHeight;
        string[] water=skin switch
        {
            2=>["#47DDBB","#0F8197","#06BAA4","#B8FFEF"],
            3=>["#6BBFAC","#27758B","#38ADAA","#F4FFF3"],
            4=>["#A8AEFF","#5E49CB","#688AFF","#EAECFF"],
            _=>["#53DAD6","#1676DB","#14B3E6","#DCFDFE"]
        };
        double Wave(double x,int layer)
        {
            double u=(left?x:w-x)/300;
            double phase=2*Math.PI*(u*(1.17+layer*.137)-t*(1.06+layer*.223))+.84*layer;
            double y=16+layer*9.2+10.7*Math.Sin(phase)+3.9*Math.Cos(phase*2-.7)+1.1*Math.Sin(phase*4+.35);
            return rise+amount*k*y;
        }
        Geometry Crest(int layer,bool fill)
        {
            var path=new StreamGeometry();
            using(var g=path.Open())
            {
                g.BeginFigure(new(0,Wave(0,layer)),fill,fill);
                for(int i=1;i<=72;i++)
                {
                    double x=w*i/72;
                    g.LineTo(new(x,Wave(x,layer)),true,true);
                }
                if(fill){g.LineTo(new(w,h+1),true,true);g.LineTo(new(0,h+1),true,true);}
            }
            path.Freeze();
            return path;
        }
        if(!row)
        {
            d.Alpha(Smooth(.38,.872,t));
            d.Shadow(0,0,w,h,radius);d.Pop();
        }
        if(amount<=.0001&&rise==0)
        {
            d.At(x0,y0);d.DrawDrawing(page);d.Pop();
            return;
        }
        d.Clip(0,0,w,h,radius);
        for(int j=0;j<2;j++)
        {
            d.Alpha(amount*(j==0?.56:.79));
            d.DrawGeometry(Tint(water[j],water[2]),null,Crest(j,true));
            d.DrawGeometry(null,Edge(water[3],row?.8:1.4),Crest(j,false));
            d.Pop();
        }
        d.PushClip(Crest(2,true));
        d.At(x0,y0);d.DrawDrawing(page);d.Pop();
        d.Alpha(amount);
        double top=rise+k*23;
        d.Clip(0,rise,w,Math.Max(0,k*62));
        d.PushTransform(new MatrixTransform(1,0,.066,1.17,-2+6*Math.Sin(t*9),-top*.17-3*k));
        d.At(x0,y0);d.DrawDrawing(page);d.Pop();
        d.Pop();d.Pop();
        var wash=new LinearGradientBrush
        {
            MappingMode=BrushMappingMode.Absolute,StartPoint=new(0,top),EndPoint=new(0,top+k*146)
        };
        wash.GradientStops.Add(new(Ink.Color(water[2]),0));
        wash.GradientStops.Add(new(Ink.Color(water[0]) with {A=139},.24));
        wash.GradientStops.Add(new(Ink.Color(water[1]) with {A=38},.7));
        wash.GradientStops.Add(new(Ink.Color(water[1]) with {A=10},1));
        d.Box(0,0,w,h,0,wash);
        d.Pop();d.Pop();

        d.Alpha(amount);
        d.DrawGeometry(null,Edge("#5BFFFFFF",row?2:5),Crest(2,false));
        d.DrawGeometry(null,Edge("#F1FFFFFF",row?.95:2),Crest(2,false));
        for(int i=0;i<(row?9:29);i++)
        {
            double u=((i*41+13)%97+1)/99d;
            double x=u*w+Math.Sin(t*9.2+i*1.72)*6.4;
            double speed=.47+(i*13%23)/26d;
            double age=t*speed+.134*((i*7)%9);
            age-=Math.Floor(age);
            double y=h-age*sourceHeight;
            double line=Wave(x,2);
            double size=(row?.46:1)*(1.3+4.2*Math.Pow(Math.Sin(i*3.9+.34),2))*(.79+age*.41);
            if(y<=line-size*4||x<2||x>w-2)continue;
            d.Alpha(.92*Smooth(line-size*4,line,y)*Smooth(0,.08,age));
            d.Dot(x,y,size,"#483ECDEE","#E8FFFFFF",row?.65:1.15);
            d.Dot(x-size*.26,y-size*.35,size*.27,"#FFFFFF");
            d.Pop();
        }
        for(int i=0;i<(row?2:7);i++)
        {
            double x=w*(.09+.805*((i*11)%17)/16)+6*Math.Sin(t*8+i);
            double y=Wave(x,0);
            double arc=Math.Max(0,Math.Sin(11*t+i*3.85));
            d.Dot(x,y-k*(2+9*arc),k*(1.05+1.14*arc),water[2],"#F8FFFFFF",.7);
        }
        d.Pop();d.Pop();
    }

    // AE · All traces are measured along their segments so the light keeps
    // the same velocity through a 45-degree bend and down a straight track.
    private static string[] BoardInk(int skin)=>skin switch
    {
        2=>["#102C28","#071A21","#2A6862","#53F8BF","#91F4FF"],
        3=>["#522D2A","#241824","#955044","#FFAC65","#FFE997"],
        4=>["#322161","#151535","#5C5093","#CE96FF","#60EAF8"],
        _=>["#163972","#0D173D","#32528D","#42E9F3","#98ADFF"]
    };

    private static void TraceSignal(DrawingContext d,Point[] path,string rail,string light,double progress)
    {
        double total=0;
        for(int i=1;i<path.Length;i++)total+=(path[i]-path[i-1]).Length;
        double front=progress*total,offset=0;
        Point tip=path[0];
        for(int i=1;i<path.Length;i++)
        {
            Point a=path[i-1],b=path[i];
            var v=b-a;
            double length=v.Length;
            if(length<.01)continue;
            d.DrawLine(Edge(rail,2.25),a,b);
            if(front>offset)
            {
                tip=a+v*Math.Min(1,(front-offset)/length);
                d.Alpha(.14);
                d.DrawLine(Edge(light,9),a,tip);d.Pop();
                d.DrawLine(Edge(light,1.65),a,tip);
                if(front-offset<length+46)
                {
                    var tail=a+v*Math.Max(0,(front-offset-46)/length);
                    d.DrawLine(Edge("#DFFFFFFF",1.2),tail,tip);
                }
            }
            offset+=length;
        }
        Point end=path[^1];
        d.Dot(end.X,end.Y,5.8,"#152754",progress>.984?light:rail,1.6);
        d.Dot(end.X,end.Y,2.5,progress>.984?"#FFFFFF":rail);
        if(progress<=0)return;
        d.DrawEllipse(Glow(light),null,tip,15,15);
        d.Dot(tip.X,tip.Y,3.4,"#FFFFFF",light,1.1);
    }

    private static void Switchboard(DrawingContext d,Drawing page,Pose s,Palette p,int skin,double h,double t,bool left)
    {
        var tone=BoardInk(skin);
        double X(double u)=>left?u:300-u;
        double width=s.BodyWidth,height=s.BodyHeight;
        double x=left?0:300-width,mid=h*.5,y=mid-height*.5;
        double hub=17+19*Smooth(.016,.358,t);
        double dissolve=Smooth(.769,.944,t);
        d.Shadow(x,y,width,height,p.Radius);
        d.Clip(x,y,width,height,p.Radius);
        d.Alpha(1-dissolve);
        d.Box(x,y,width,height,0,Tint(tone[0],tone[1],left?23:157));
        for(int r=-15;r<=15;r++)
        for(int c=0;c<17;c++)
            d.Dot(X(c*18+6),mid+r*18,.85,"#40BCD2FF");

        var bands=new List<(double top,double bottom,double pad)>{(0,94,30)};
        double liveEnd=94+s.LiveHeight;
        for(double top=94;top<liveEnd-.01;top+=54)
        {
            double end=Math.Min(liveEnd,top+54);
            bands.Add((top,end,(top+end)*.5));
        }
        if(s.FoldHeight>3)bands.Add((liveEnd,liveEnd+s.FoldHeight,liveEnd+s.FoldHeight*.5));
        bands.Add((liveEnd+(s.FoldHeight>3?s.FoldHeight:0),h,h-36));
        double Order(double pad)=>Math.Abs(pad-mid)/mid;
        double Delay(int i)=>.17*Order(bands[i].pad)+(i%2)*.012;

        // The most distant rows take the inner lanes, leaving the short
        // routes unobstructed. A new row gets a terminal at its own centre.
        for(int i=0;i<bands.Count;i++)
        {
            var (start,end,pad)=bands[i];
            double f=Order(pad);
            double port=mid+28*(i/(bands.Count-1d)-.5);
            double lane=78+69*(1-f);
            double bend=Math.Sign(pad-port)*Math.Min(16,Math.Abs(pad-port)*.5);
            double jog=Math.Min(10,(end-start)*.2)*(i%2==0?1:-1);
            double terminal=i%2==0?265:247;
            double delay=Delay(i);
            Point[] track=[new(X(hub+19),port),new(X(lane-Math.Abs(bend)),port),
                new(X(lane),port+bend),new(X(lane),pad-bend),new(X(lane+Math.Abs(bend)),pad),
                new(X(188),pad),new(X(188+Math.Abs(jog)),pad+jog),
                new(X(213),pad+jog),new(X(213+Math.Abs(jog)),pad),new(X(terminal),pad)];
            d.Alpha(Smooth(1,20,end-start));
            double q=Smooth(.124+delay*.57,.474+delay,t);
            TraceSignal(d,track,tone[2],tone[3+i%2],q);
            if(end-start>=32)
            {
                double offset=pad+(i==0?19:-15);
                d.Line(X(178),offset,X(terminal-24),offset,tone[2],1.2);
                d.Dot(X(178),offset,2.5,tone[2]);
                for(int j=0;j<3;j++)d.Box(X(terminal-12+j*7)-1.8,offset-2,3.6,4,1,
                    q>.89?i%2==0?tone[3]:tone[4]:tone[2]);
            }
            d.Pop();
        }
        d.At(X(hub),mid);
        double scale=.52+.48*Smooth(.018,.34,t);
        d.PushTransform(new ScaleTransform(scale,scale));
        for(int i=0;i<4;i++)
        {
            d.PushTransform(new RotateTransform(i*90));
            for(int pin=-3;pin<=3;pin++)
                d.Box(20,pin*5-1.25,7,2.5,1,Tint("#80AAD5","#FFF3C6",0));
            d.Pop();
        }
        d.Box(-22,-22,44,44,7,Tint(tone[2],tone[1]),tone[3],1.1);
        d.Box(-17,-17,34,34,6,"#ECFFFFFF","#F0FFFFFF",1);
        Mark(d,skin,-15,-15,30);
        d.Pop();d.Pop();
        d.Box(x+.8,y+.8,width-1.6,height-1.6,p.Radius,(Brush?)null,tone[4],1.6);
        d.Pop();

        // A returning front travels from each lit terminal to the processor.
        // Use the complete drawing once the lines meet to keep the type crisp.
        if(dissolve>=1)d.DrawDrawing(page);
        else for(int i=0;i<bands.Count;i++)
        {
            var band=bands[i];
            double q=Smooth(.464+Delay(i),.751+Delay(i),t);
            if(q<=0)continue;
            double span=300*q;
            d.Clip(left?300-span:0,band.top,span,band.bottom-band.top+.24);
            d.DrawDrawing(page);
            if(q<1)
            {
                double lead=X(300-span);
                d.Box(left?lead:lead-19,band.top,19,band.bottom-band.top,0,
                    Tint("#9459EFFF","#0059EFFF",left?0:180));
                d.Line(lead,band.top,lead,band.bottom,"#ECFFFFFF",3);
            }
            d.Pop();
        }
        d.Pop();
    }

    private static void SignalRow(DrawingContext d,Drawing art,int skin,double t,bool left)
    {
        double X(double u)=>left?u:300-u;
        var tone=BoardInk(skin);
        double fade=Smooth(.37,.94,t);
        d.Alpha(Smooth(.01,.18,t)*(1-fade));
        d.Box(14,6,272,42,10,Tint(tone[0],tone[1],0));
        TraceSignal(d,[new(X(29),27),new(X(75),27),new(X(86),16),new(X(121),16),
            new(X(143),38),new(X(177),38),new(X(188),27),new(X(266),27)],tone[2],tone[3],Smooth(.01,.64,t));
        d.Pop();
        d.Clip(left?0:300*(1-fade),0,300*fade,54);
        d.DrawDrawing(art);d.Pop();
    }

    // AF · The flap rotates about the top crease. Draw its lining behind
    // the letter after it passes edge-on, keeping the front pocket in front.
    private static void Letter(DrawingContext d,Drawing page,Palette p,int skin,double h,double t,bool left,bool row)
    {
        string[] paper=skin switch
        {
            2=>["#A6F2D8","#38BFAC","#228283","#134F62","#0B3F56"],
            3=>["#FFE1AA","#F5936D","#D66349","#A23C35","#67232F"],
            4=>["#FEDDFD","#E592DA","#C968CE","#8845B9","#512D8C"],
            _=>["#E9E2FF","#AD9AFF","#9173ED","#6646CD","#402696"]
        };
        double hand=left?1:-1;
        double arrive=Smooth(.013,.332,t),lift=Smooth(.208,.432,t);
        double pull=Smooth(.23,.736,t),unfold=Smooth(row?.34:.53,.928,t);
        double down=Smooth(.509,.862,t),fade=1-Smooth(row?.5:.661,.869,t);
        double cx=150-hand*(row?0:138)*(1-arrive);
        double w=row?38+28*arrive:40+194*arrive;
        double height=w*(row?.5:.582);
        double seam=h*.5-height*(row?.39:.365-.269*arrive);
        double top=seam+down*(row?17:Math.Min(76,h*.195));
        double x0=cx-w*.5;
        double angle=hand*(1-arrive)*14;
        double opacity=fade*(row?Smooth(.006,.215,t):1);
        var (sn,cs)=Math.SinCos(lift*Math.PI);
        double depth=1/(1-.23*sn);

        void EnvelopeSpace()
        {
            d.Alpha(opacity);
            d.At(x0,top);
            d.PushTransform(new RotateTransform(angle,w*.5,height*.5));
        }
        void Lid()
        {
            double tip=cs*height*.654*depth;
            if(Math.Abs(tip)<.12)return;
            var flap=SoftHull([new(0,0),new(w,0),new(.5*w+.058*w*depth,tip*.929),
                new(.5*w,tip),new(.5*w-.058*w*depth,tip*.929)],w*.038);
            if(tip>0)
            {
                d.At(0,height*.024);
                d.DrawGeometry(Fill("#46201F52"),null,flap);
                d.Pop();
            }
            d.DrawGeometry(tip>0?Tint(paper[0],paper[1],76):Tint(paper[1],paper[4],87),
                Edge("#90FFFFFF",row?.7:1.45),flap);
            if(tip<0&&!row)
            {
                d.PushClip(flap);
                d.Line(.04*w,0,.5*w,tip*.89,"#76FFFFFF",1.15);
                d.Line(.96*w,0,.5*w,tip*.89,"#76FFFFFF",1.15);
                d.Pop();
            }
        }
        if(opacity>0)
        {
            EnvelopeSpace();
            if(!row)d.Shadow(0,0,w,height,w*.057,8);
            if(cs<=0)Lid();
            d.Box(0,0,w,height,w*.05,Tint(paper[4],paper[2]));
            d.Line(.021*w,0,.979*w,0,paper[3],row?.7:2);
            d.Pop();d.Pop();d.Pop();
        }
        if(t>.29)
        {
            double size=w*.899/300;
            double zoom=size+(1-size)*unfold;
            double y=(seam+height*.115)*(1-pull);
            double center=cx+hand*5*Math.Sin(Math.PI*pull);
            double twist=hand*(row?9:3.65)*Math.Sin(Math.PI*Smooth(.273,.848,t));
            double limit=top+height*.938;
            limit+=Math.Max(0,h+16-limit)*Smooth(.598,.837,t);
            d.Clip(-17,-13,334,limit+13);
            d.Alpha(Smooth(.29,.406,t));
            d.At(center,y);
            d.PushTransform(new RotateTransform(twist));
            d.PushTransform(new ScaleTransform(zoom,zoom));
            d.At(-150,0);
            if(!row)d.Shadow(0,0,300,h,p.Radius);
            d.DrawDrawing(page);
            d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
        }
        if(opacity<=0)return;
        EnvelopeSpace();
        var pouch=SoftHull([new(0,0),new(.5*w,height*.569),new(w,0),
            new(w,height),new(0,height)],w*.058);
        d.At(0,-height*.036);
        d.DrawGeometry(Fill("#2C141039"),null,pouch);d.Pop();
        d.PushClip(pouch);
        d.Box(0,0,w,height,0,Tint(paper[1],paper[3],32));
        var far=SoftHull([new(w,0),new(w,height),new(.41*w,height*.66)],w*.008);
        d.DrawGeometry(Tint(paper[0],paper[2],121),null,far);
        var apron=SoftHull([new(-.05*w,1.02*height),new(w*.5,height*.426),
            new(w*1.05,height*1.02)],w*.065);
        d.DrawGeometry(Tint(paper[1],paper[2],79),Edge("#BAFFFFFF",row?.55:1.5),apron);
        if(!row)
        {
            d.Alpha(arrive);
            for(int i=0;i<17;i++)
            {
                double x=w*(.057+.054*i);
                d.Line(x,height*.96,x+w*.014,height*.923,i%2==0?paper[0]:paper[3],3.6);
            }
            d.Pop();
        }
        d.Pop();
        d.DrawGeometry(null,Edge("#B6FFFFFF",row?.66:1.4),pouch);
        if(cs>0)Lid();
        double badge=w*(row?.09:.096);
        double by=height*(.638+.062*lift);
        d.Dot(w*.5,by+badge*.087,badge,"#5B251B53");
        d.Dot(w*.5,by,badge,"#FDFAFF",paper[0],row?.7:1.7);
        Mark(d,skin,w*.5-badge*.676,by-badge*.676,badge*1.352);
        d.Pop();d.Pop();d.Pop();
    }
}
