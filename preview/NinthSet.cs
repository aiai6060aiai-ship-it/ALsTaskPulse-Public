// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // AG · Keep the roller position and its markings tied to the distance
    // travelled by the receipt, even if the user reverses the gesture.
    private static void ReceiptPrinter(DrawingContext d,Drawing page,Palette p,int skin,double h,double t,bool left)
    {
        string[] body=skin switch
        {
            2=>["#97E9D7","#3EB5A1","#217774","#16454E"],
            3=>["#FFE7B8","#EDA36C","#C9603A","#893727"],
            4=>["#FFE5FA","#EA97DA","#A954B1","#612B80"],
            _=>["#FFE6AC","#FFB252","#FC7B39","#C64925"]
        };
        double deploy=Smooth(.014,.321,t),release=Smooth(.666,.945,t);
        double show=1-Smooth(.708,.904,t),feed=Smooth(.152,.715,t);
        double cx=150+(left?-138:138)*(1-deploy);
        double w=43+229*deploy,k=w/272;
        double zoom=(k*.78)*(1-release)+release;
        double slot=h*.5-13+(h*.5-62)*Smooth(.022,.437,t)+release*76;
        double length=h*zoom*feed;
        double top=(slot-length)*(1-release);
        double roll=length/(9*k);
        void Machine()
        {
            d.Alpha(show);d.At(cx,slot);
            d.PushTransform(new ScaleTransform(k,k));
        }
        if(show>0)
        {
            Machine();
            d.Shadow(-136,-30,272,101,21,9);
            d.Box(-136,-30,272,101,21,Tint(body[2],body[3],83));
            d.Box(-135,-32,270,93,20,Tint(body[0],body[1],76),"#E3FFFFFF",1.4);
            d.Box(-127,-20,254,36,12,body[3]);
            d.Box(-124,-17,248,28,10,Tint("#121933","#414558"));
            for(int j=0;j<2;j++)
            {
                double x=j==0?-100:70;
                d.Box(x,-23,30,26,5,Tint("#566275","#1E2739"),"#0D172A",1.3);
                d.Clip(x,-23,30,26,5);
                for(int i=-1;i<6;i++)
                {
                    double y=-23+(i-(roll-Math.Floor(roll)))*6;
                    d.Line(x+2,y,x+28,y,"#80BAC4D3",1.5);
                }
                d.Pop();
            }
            d.Pop();d.Pop();d.Pop();
        }
        if(feed>0)
        {
            double limit=slot+2+release*16;
            d.Clip(-16,-16,332,limit+16);
            d.At(cx,top);
            d.PushTransform(new ScaleTransform(zoom,zoom));
            d.At(-150,0);
            d.Shadow(0,0,300,h,p.Radius);
            d.DrawDrawing(page);
            double contact=(slot-top)/zoom;
            d.Clip(0,0,300,h,p.Radius);
            d.Alpha(show);
            d.Box(0,contact-32,300,34,0,Tint("#00172947","#60172947"));
            d.Box(0,contact-26,300,7,0,Tint("#00FFFFFF","#58FFFFFF"));
            d.Pop();d.Pop();
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
        if(show<=0)return;
        Machine();
        d.Box(-135,0,270,66,18,Tint(body[1],body[2],74),body[3],1.1);
        d.Box(-133,1,266,52,16,Tint(body[0],body[1],98),"#91FFFFFF",1);
        d.Box(-126,-2,252,6,3,"#2B2934");
        var teeth=new StreamGeometry();
        using(var g=teeth.Open())
        {
            g.BeginFigure(new(-119,4),true,true);
            for(int j=0;j<34;j++)
            {
                g.LineTo(new(-115.5+7*j,-1.6),true,true);
                g.LineTo(new(-112+7*j,4),true,true);
            }
        }
        d.DrawGeometry(Fill("#E1E2E7"),Edge("#A7A4AD",.6),teeth);
        d.Box(-112,14,29,29,9,"#F9FFFFFF",body[1]);
        Mark(d,skin,-109.5,16.5,24);
        d.Box(-71,18,101,21,6,"#382B32","#66FFFFFF",1);
        for(int j=0;j<10;j++)
        {
            double v=Math.Clamp(10*feed-j,0,1);
            d.Box(-64+9*j,23,6,11,1.6,"#5D4A4A");
            d.Box(-64+9*j,23,6*v,11,1.6,"#B9FFE2");
        }
        d.Dot(64,29,6,"#176E50","#FFF0BE",1.6);
        d.Dot(64,28,3.7,"#86F7C1");
        d.Box(80,16,33,25,9,body[3],"#77FFFFFF");
        d.Box(81,15,31,22,8,Tint("#FFFBEC",body[0]));
        d.Icon("\uE70E",96.5,26,12,body[3]);
        d.Line(-104,59,104,59,"#4C71302D");
        d.Pop();d.Pop();d.Pop();
    }

    private static void PrintRow(DrawingContext d,Drawing art,Palette p,double q)
    {
        double feed=Smooth(.035,.935,q),slot=31+23*feed;
        d.Clip(10,0,280,slot);
        d.At(0,slot-54*feed);
        d.DrawDrawing(art);d.Pop();
        d.Alpha(Math.Sin(Math.PI*feed));
        d.Box(12,slot-14,276,15,0,Tint("#00202B46","#3F20324C"));
        d.Line(15,slot-1.6,285,slot-1.6,p.Sub,2.4);
        d.Line(15,slot-1.6,15+270*feed,slot-1.6,p.Action,2.6);
        d.Pop();d.Pop();
    }

    // AH · Every grain owns a fixed destination, launch time and trajectory.
    // The opacity front uses the same arrival times as the individual grains.
    private static readonly Geometry StarShape=Geometry.Parse(
        "M 0,-1 C .11,-.22 .16,-.15 .79,0 C .16,.15 .11,.22 0,1 C -.11,.22 -.16,.15 -.79,0 C -.16,-.15 -.11,-.22 0,-1 Z");

    private static void StarStream(DrawingContext d,Drawing page,Palette p,int skin,double h,double t,bool left,bool row)
    {
        string[] tones=skin switch
        {
            2=>["#106F82","#178D91","#2AAE90","#57E3B7","#9EFFF5"],
            3=>["#AF3E31","#D75937","#EF8850","#F8B851","#FFF5CA"],
            4=>["#753FB9","#AE4BCC","#D674E7","#FF92BD","#FFE7FF"],
            _=>["#333ABE","#6257F9","#357EF4","#0FC4E5","#AAF8FF"]
        };
        double X(double u)=>left?u:300-u;
        double k=row?.44:1,hand=left?1:-1;
        double skew=row?.027:.108;
        double EdgeAt(double v)=>300*(1-(t-.261-skew*v)/.492);
        double field=Smooth(.014,.185,t)*(1-Smooth(.737,.939,t));
        if(!row)
        {
            d.Alpha(Smooth(.454,.923,t));
            d.Shadow(0,0,300,h,p.Radius);d.Pop();
        }
        if(t>.191)
        {
            var normal=new Vector(hand,-300*skew/(.492*h));
            Point origin=new(X(EdgeAt(.5)),h/2);
            Vector spread=normal*(42/normal.LengthSquared);
            var mask=new LinearGradientBrush(Colors.Transparent,Colors.Black,0)
            {
                MappingMode=BrushMappingMode.Absolute,StartPoint=origin-spread,EndPoint=origin+spread
            };
            d.PushOpacityMask(mask);
            d.DrawDrawing(page);d.Pop();
            if(field>0)
            {
                var gleam=new LinearGradientBrush
                {
                    MappingMode=BrushMappingMode.Absolute,StartPoint=origin-spread,EndPoint=origin+spread*1.7
                };
                gleam.GradientStops.Add(new(Colors.Transparent,0));
                gleam.GradientStops.Add(new(Ink.Color(tones[2]),.31));
                gleam.GradientStops.Add(new(Ink.Color(tones[4]),.45));
                gleam.GradientStops.Add(new(Colors.Transparent,1));
                d.Alpha(field*.65);
                d.Box(0,0,300,h,row?5:p.Radius,gleam);
                d.Pop();
            }
        }
        if(field<=0)return;
        d.Clip(-10,-10,320,h+20);
        d.Alpha(field);
        double center=h*.5;
        void Spark(Point at,double radius,string color)
        {
            d.DrawEllipse(Glow(color),null,at,1.43*radius,1.43*radius);
            d.At(at.X,at.Y);
            d.PushTransform(new ScaleTransform(radius,radius));
            d.DrawGeometry(Brushes.White,null,StarShape);
            d.Pop();d.Pop();
        }
        // Three very fine filaments separate, crossing in depth before
        // dissolving at the advancing edge of the page.
        for(int band=0;band<3;band++)
        {
            double v=.21+.301*band+.087*Math.Sin(10*t+band*2.9);
            double span=Math.Clamp(EdgeAt(v),12,289);
            double flight=Smooth(.02,.327+band*.049,t);
            var path=new StreamGeometry();
            using(var g=path.Open())
            {
                g.BeginFigure(new(X(12),center),false,false);
                for(int i=1;i<=32;i++)
                {
                    double u=flight*i/32;
                    double y=center+(v*h-center)*u+h*.133*Math.Sin(Math.PI*u)*Math.Sin(band*2.1+u*3+t*7);
                    g.LineTo(new(X(12+(span-12)*u),y),true,true);
                }
            }
            d.Alpha(.16);
            d.DrawGeometry(null,Edge(tones[band+1],row?3:8),path);d.Pop();
            d.Alpha(.55);
            d.DrawGeometry(null,Edge(tones[band+1],row?.6:1.25),path);d.Pop();
        }
        static double Frac(double value)=>value-Math.Floor(value);
        for(int i=1;i<=(row?176:936);i++)
        {
            double u=Frac(.754877666*i),v=Frac(.569840291*i);
            double jitter=Frac(.4382361*i);
            double land=.261+.492*(1-u)+skew*v+.104*(jitter-.5);
            double duration=.185+.119*u+.058*Frac(.218232*i);
            double age=(t-land)/duration+1;
            if(age<=0||age>1.19)continue;
            double phase=Math.Min(1,age);
            double weight=Smooth(0,.14,age)*(1-Smooth(.874,1.19,age));
            double spread=(i%5-2)*.067;
            Point Position(double a)
            {
                double ease=1-(1-a)*(1-a);
                double arc=Math.Sin(Math.PI*a);
                double distance=12+(u*298-11)*ease+24*arc*(jitter-.5);
                double bend=spread*Math.Sin(a*4.15+1.2)+.124*Math.Sin(i%3*2.1+a*4);
                double y=center+(v-.5)*(h-3)*ease+h*arc*bend;
                return new(X(distance),y);
            }
            Point pos=Position(phase);
            double size=k*weight*(.72+2.42*Math.Pow(Frac(i*.131703),2));
            string color=tones[i%5];
            if(i%22==0)Spark(pos,size*3.45,tones[i%4]);
            else
            {
                if(i%4==0&&phase<.91)
                    d.DrawLine(Edge(color,row?.65:1.2),Position(Math.Max(0,phase-.041)),pos);
                d.Dot(pos.X,pos.Y,size,color);
                if(i%8==3)d.Dot(pos.X,pos.Y,size*.52,"#FFFFFF");
            }
        }
        Spark(new(X(12),center),k*15*(1-.35*t),tones[1]);
        d.Pop();d.Pop();
    }

    // AI · First grow the stem, then unfurl the blade at each node. A second
    // set of the same leaf contours grows into a single mask for the page.
    private static void LeafCanopy(DrawingContext d,Drawing page,Palette p,int skin,double h,double t,bool left,bool row)
    {
        string[] leaves=skin switch
        {
            2=>["#0D7C74","#0C9B81","#37C797","#A4F3AC","#E0FFB0"],
            3=>["#44583C","#6C834C","#88A151","#C7CA6C","#FAECB5"],
            4=>["#195F6A","#258B81","#53BCAC","#9AE4C2","#EEFFDA"],
            _=>["#096851","#0A926B","#41BC7B","#9FDE78","#DAF7A7"]
        };
        double X(double u)=>left?u:300-u;
        double center=h*.5;
        double finish=Smooth(.817,.942,t);
        if(!row)
        {
            d.Alpha(Smooth(.538,.893,t));
            d.Shadow(0,0,300,h,p.Radius);d.Pop();
        }
        if(finish>=1){d.DrawDrawing(page);return;}
        var cover=new GeometryGroup{FillRule=FillRule.Nonzero};
        double trunk=Smooth(.004,.284,t),reach=Smooth(.147,.532,t);
        double stemX=row?278:139;
        Point Root(double u)=>new(X(10+(stemX-10)*u),
            center+(row?6:17)*Math.Sin(2*Math.PI*u)*Math.Sin(Math.PI*u));
        Point Stem(double v)=>new(X(stemX+17*Math.Sin((v-.5)*12)),h*v);
        void Sprout(Func<double,Point> path,double length,double width)
        {
            if(length<=0)return;
            var stem=new StreamGeometry();
            using(var g=stem.Open())
            {
                g.BeginFigure(path(0),false,false);
                for(int i=1;i<=36;i++)g.LineTo(path(length*i/36),true,true);
            }
            d.DrawGeometry(null,Edge(leaves[0],width),stem);
            d.At(0,-.75);
            d.DrawGeometry(null,Edge(leaves[3],width*.4),stem);
            d.Pop();
        }
        void Blossom(Point node,double growth,double size)
        {
            if(growth<.01)return;
            d.At(node.X,node.Y);
            d.PushTransform(new RotateTransform(51*growth));
            d.PushTransform(new ScaleTransform(size*growth,size*growth));
            for(int j=0;j<5;j++)
            {
                d.PushTransform(new RotateTransform(j*72));
                d.DrawEllipse(Tint("#FFFFFF","#FFE1AD"),Edge("#F8BB76",.055),new(0,-.53),.415,.602);
                d.Pop();
            }
            d.Dot(0,0,.372,"#FFAC30","#FFF9D6",.074);
            d.Dot(-.074,-.078,.14,"#FFEB8B");
            d.Pop();d.Pop();d.Pop();
        }
        void Blade(Point node,Point tip,double width,double order,int i)
        {
            double open=Smooth(.126+.273*order,.402+.245*order,t);
            if(open<.01)return;
            Vector axis=tip-node;
            Vector normal=new(-axis.Y,axis.X);
            normal.Normalize();
            Vector ray=(axis+normal*(1-open)*(i%2==0?20:-20))*open;
            Vector cross=normal*(width*Math.Pow(open,1.47));
            Point At(double x,double y)=>node+x*ray+y*cross;
            Geometry Shape(double scale,bool half=false)
            {
                Point Map(double u,double v)=>At(.5+(u-.5)*scale,v*scale);
                var path=new StreamGeometry();
                using(var g=path.Open())
                {
                    g.BeginFigure(Map(0,0),true,true);
                    if(half)g.BezierTo(Map(.18,-.15),Map(.63,.06),Map(1,-.076),true,true);
                    else g.BezierTo(Map(.168,-1.29),Map(.526,-1.295),Map(1,-.076),true,true);
                    g.BezierTo(Map(.692,1.16),Map(.28,1.42),Map(0,0),true,true);
                }
                return path;
            }
            int tone=(i%3==1)?0:1;
            var fill=new LinearGradientBrush(Ink.Color(leaves[tone]),Ink.Color(leaves[tone+2]),0)
            {
                MappingMode=BrushMappingMode.Absolute,StartPoint=node,EndPoint=node+ray
            };
            var leaf=Shape(1);
            d.At(0,2);
            d.DrawGeometry(Fill("#19073439"),null,leaf);d.Pop();
            d.DrawGeometry(fill,Edge("#5881CA89",.8),leaf);
            d.DrawGeometry(Fill("#38025045"),null,Shape(1,true));
            d.PushClip(leaf);
            var line=new StreamGeometry();
            using(var g=line.Open())
            {
                g.BeginFigure(node,false,false);
                g.BezierTo(At(.185,-.146),At(.63,.06),At(.955,-.067),true,true);
                for(int a=1;a<=4;a++)
                for(int b=-1;b<=1;b+=2)
                {
                    double x=.158*a+.019*b;
                    g.BeginFigure(At(x,-.025),false,false);
                    g.QuadraticBezierTo(At(x+.145,b*.21),At(x+.245,b*(1.1-x*.667)),true,true);
                }
            }
            d.DrawGeometry(null,Edge("#94F3FFCC",row?.64:1.16),line);
            d.Pop();
            double grow=Smooth(.414+.156*order,.842+.081*order,t);
            if(grow>.0001)cover.Children.Add(Shape(grow*(2.22+grow*2.38)));
        }

        d.Alpha(1-Smooth(.679,.902,t));
        Sprout(Root,trunk,row?2.6:5.3);
        if(row)
        {
            for(int j=0;j<5;j++)
            {
                double u=.102+j*.186;
                Blade(Root(u),new(X(60+u*212),j%2==0?5:49),11,u,j);
            }
            Blossom(Root(.586),Smooth(.28,.588,t),7.1);
        }
        else
        {
            Sprout(a=>Stem(.5-.466*a),reach,4.3);
            Sprout(a=>Stem(.5+.466*a),reach,4.3);
            int count=Math.Clamp((int)Math.Round(h/74),4,7);
            double pitch=h/count;
            for(int j=0;j<count;j++)
            for(int side=0;side<2;side++)
            {
                double v=(j+.5+(side==0?.095:-.095))/count;
                double order=Math.Abs(2*v-1);
                double sign=v<.5?-1:1;
                double tipX=side==0?17+18*(j%2):285-12*((j+1)%2);
                double y=Math.Clamp(h*v+sign*pitch*.409,9,h-9);
                var basePt=Stem(.5+(v-.5)*.937);
                Blade(basePt,new(X(tipX),y),pitch*(side==0?.375:.432),order,j*2+side);
            }
            for(int j=0;j<count-1;j++)
            {
                double v=(j+1d)/count;
                double order=Math.Abs(2*v-1);
                Point a=Stem(v);
                Point b=new(a.X+(j%2==0?22:-26),a.Y-7);
                double q=Smooth(.273+order*.2,.506+order*.204,t);
                Sprout(u=>a+(b-a)*u,q,2.6);
                Blossom(b,q,9+(j%3)*2.1);
            }
        }
        d.Pop();
        if(cover.Children.Count!=0)
        {
            d.PushClip(cover);
            d.DrawDrawing(page);
            d.Pop();
        }
        if(finish>0)
        {
            d.Alpha(finish);d.DrawDrawing(page);d.Pop();
        }
    }

    // AJ · Each display has a stationary lower half and a hinged upper leaf.
    // At 90 degrees the underside of that leaf becomes the new lower half.
    private static void DepartureBoard(DrawingContext d,Drawing page,Palette p,int skin,Pose s,double h,double t,bool left)
    {
        var old=new DrawingGroup();
        double pitch=h/2,faceH=Math.Min(165,pitch-28);
        string live=skin switch{2=>"#8AFFBB",3=>"#FFBA8E",4=>"#E4C4FF",_=>"#FFCC63"};
        string done=skin switch{2=>"#89DFFF",3=>"#F7D8B7",4=>"#79FFDC",_=>"#80EBE0"};
        using(var g=old.Open())
        {
            g.Clip(0,0,300,h,p.Radius);
            g.Box(0,0,300,h,0,Tint("#32415B","#0C1320",65));
            for(int i=0;i<2;i++)
            {
                double cy=pitch*(i+.5);
                string number=(i==0?s.Target.Count:1).ToString("00");
                string accent=i==0?live:done;
                g.Box(6,i*pitch+6,288,pitch-12,13,Tint("#101B2C","#060C16"),"#57617B");
                g.Box(12,cy-faceH*.5,112,faceH,9,Tint("#202F46","#172134"),"#404C61");
                g.Box(47,cy-43,42,42,13,i==0?"#F4F9FF":"#273D49");
                if(i==0)Mark(g,skin,50,cy-40,36);
                else g.Icon("\uE73E",68,cy-22,24,accent);
                g.Text(i==0?"进行中":"已完成 · 未读",68,cy+20,i==0?16:13.2,accent,650,.5);
                for(int j=0;j<2;j++)
                {
                    double x=131+80*j;
                    g.Box(x,cy-faceH*.5,74,faceH,9,Tint("#3B4961","#20293B"),"#59657A");
                    g.Box(x+.8,cy,72.4,faceH*.5-.5,7,Tint("#121B2B","#263145"));
                    g.Text(number[j].ToString(),x+37,cy-1,Math.Min(99,faceH*.84),accent,650,.5,Mono);
                    g.Line(x,cy-1,x+74,cy-1,"#AE070D18",4);
                    g.Line(x,cy+1,x+74,cy+1,"#80677287",1);
                }
                for(int j=0;j<3;j++)
                {
                    double x=127+80*j;
                    g.Box(x-3,cy-10,6,20,2,"#0B1018");
                    g.Box(x-2,cy-7,4,14,1,Tint("#7789A3","#253146"));
                }
            }
            g.Pop();
        }
        double width=s.BodyWidth,height=s.BodyHeight;
        d.At(left?0:300-width,(h-height)*.5);
        d.PushTransform(new ScaleTransform(width/300,height/h));
        d.Shadow(0,0,300,h,p.Radius);
        for(int i=0;i<2;i++)
        {
            double q=Smooth(.279+.159*i,.795+.144*i,t);
            FallingLeaf(d,old,page,h,pitch*i,pitch,q,false);
        }
        d.Pop();d.Pop();
    }

    private static void FallingLeaf(DrawingContext d,Drawing old,Drawing next,double full,
        double top,double height,double q,bool row)
    {
        double half=height*.5,hinge=top+half;
        void Slice(Drawing art,double y,double h)
        {
            d.Clip(0,y,300,h);
            d.DrawDrawing(art);d.Pop();
        }
        if(q<=.001||q>=.999)
        {
            Slice(q<=.001?old:next,top,height);
            return;
        }
        var (sn,cs)=Math.SinCos(Math.PI*q);
        bool front=cs>0;
        double sign=front?-1:1;
        double slope=Math.Abs(cs);
        double open=1-Smooth(.826,.997,q);
        Slice(next,top,half);Slice(old,hinge,half);
        d.Alpha(sn);
        d.Box(0,hinge,300,half,0,Tint("#A30A1222","#100A1222"));
        d.Box(0,top,300,half,0,Tint("#000A1222","#420A1222"));
        d.Pop();
        var art=front?old:next;
        double Scale(double u)=>1/(1-(row?0:.056)*sn*u);
        double far=hinge+sign*half*slope*Scale(1);
        double extra=150*(Scale(1)-1);
        if(slope>.003)
        {
            if(row)
            {
                d.PushTransform(new ScaleTransform(1,slope,150,hinge));
                Slice(art,front?top:hinge,half);
                d.Pop();
            }
            else
            {
                var flap=new MeshGeometry3D();
                for(int i=0;i<=12;i++)
                {
                    double depth=i/12d;
                    double scale=Scale(depth);
                    double y=hinge+sign*depth*half*slope*scale;
                    double v=(hinge+sign*depth*half)/full;
                    for(int j=0;j<2;j++)
                    {
                        flap.Positions.Add(new((j*300-150)*scale,full*.5-y,depth*half*sn));
                        flap.TextureCoordinates.Add(new(j,v));
                    }
                    int n=i*2;
                    if(i>0)FaceQuad(flap,n-2,n,n-1,n+1);
                }
                TexturedMesh(d,art,full,flap,new Rect(-12,-2,324,full+4));
            }
            var bevel=SoftHull([new(0,hinge),new(300,hinge),new(300+extra,far),new(-extra,far)],2);
            d.Alpha(sn);
            d.DrawGeometry(front?Tint("#28071526","#A3071526"):Tint("#6110223E","#22FFFFFF"),null,bevel);
            d.Line(-extra,far,300+extra,far,front?"#96A8C0":"#F0FCFF",row?1:2.4);
            d.Pop();
        }
        d.Alpha(open);
        d.Line(0,hinge,300,hinge,"#BF0C1424",row?1:2.4);
        if(!row)
        {
            foreach(int x in new[]{4,296})
            {
                d.Box(x-3.5,hinge-12,7,24,3,"#101828");
                d.Box(x-2.5,hinge-8,5,16,2,Tint("#BBC8D9","#364358"));
            }
        }
        d.Pop();
    }

    private static void FlipRow(DrawingContext d,Drawing art,int skin,int slot,double t)
    {
        var label=new DrawingGroup();
        using(var g=label.Open())
        {
            g.Box(12,2,276,50,9,Tint("#34445F","#121C2A"));
            g.Text((slot+1).ToString("00"),150,27,32,skin==2?"#98FFDE":"#FFD377",650,.5,Mono);
            g.Line(13,27,287,27,"#0C1422",1.8);
            g.Dot(22,27,2.7,"#A0B4C9");g.Dot(278,27,2.7,"#A0B4C9");
        }
        d.Alpha(Smooth(.01,.196,t));
        FallingLeaf(d,label,art,54,0,54,Smooth(.121,.949,t),true);
        d.Pop();
    }
}
