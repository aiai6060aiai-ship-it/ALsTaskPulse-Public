// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static System.Math;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // All coordinates are DIPs relative to the centre of the mark. Keep the
    // original 2.8 s cycle and start on the same frame as the gallery artwork.
    internal const double Period=2.8;
    internal const double Cover=.056;
    // The dock supplies the scale for both logo slots. They differ only in
    // decoration. Slots 2–4 are running rows and slot 5 is the completed row.
    private const int HeaderSlot=0,BadgeSlot=1;
    internal sealed record Theme(string Name,string Rail,string Accent,int Group,int Index,
        Action<DrawingContext,int,int,double> Paint)
    {
        internal bool Gilded=>Group is 29 or 30;
        internal string Asset(string role)=>$"Banners/G{Group}-{role}-{Index}";
        internal BitmapSource Image(string role)=>Skin.SkinArt(Asset(role));
        internal readonly SolidColorBrush Flag=Skin.ColorOf(Rail);

        internal void Draw(DrawingContext d,GlyphRole role,int index,double t,bool highlights)
        {
            int slot=role==GlyphRole.Logo?(highlights?HeaderSlot:BadgeSlot):role==GlyphRole.Complete?5:2+Max(0,index)%3;
            // The dock interpolates the same 30-unit logo between the two
            // anchors. Work in the header coordinate system throughout.
            At(d,16,16,0,role==GlyphRole.Logo?32.0/(Gilded?74:59):1);
            Paint(d,Index,slot,Frac(Cover+Frac(t/Period)));
            d.Pop();
        }
    }
    internal static readonly IReadOnlyDictionary<SkinKind,Theme> Catalog=new Dictionary<SkinKind,Theme>
    {
        [SkinKind.CrownWax]=new("赤蜡王冠","#95102E","#B40824",27,0,Court.Draw),
        [SkinKind.SilverSteed]=new("蓝蜡银驹","#123D89","#134FA8",27,1,Court.Draw),
        [SkinKind.EmeraldDrake]=new("翡翠幼龙","#045844","#006555",27,2,Court.Draw),
        [SkinKind.VioletKnight]=new("紫翼圣骑","#54278F","#6526A7",27,3,Court.Draw),
        [SkinKind.RedCastle]=new("红顶王城","#154994","#104DB7",28,0,Adventure.Draw),
        [SkinKind.GaleGriffin]=new("烈风狮鹫","#A41D26","#BD151C",28,1,Adventure.Draw),
        [SkinKind.FoxBard]=new("吟游诗狐","#005A4D","#006557",28,2,Adventure.Draw),
        [SkinKind.RoseQueen]=new("蔷薇女王","#72205D","#941A70",28,3,Adventure.Draw),
        [SkinKind.GoldGriffin]=new("苍金狮鹫","#203F72","#173A70",29,0,Heraldry.Draw),
        [SkinKind.VineManor]=new("翠藤酒庄","#234F34","#1B512F",29,1,Heraldry.Draw),
        [SkinKind.SwordPact]=new("赤银剑盟","#942822","#8E1D19",29,2,Heraldry.Draw),
        [SkinKind.ScribeAcademy]=new("紫绶书院","#482967","#52266B",29,3,Heraldry.Draw),
        [SkinKind.FrostWolf]=new("霜狼北境","#1E3E5C","#1C4163",30,0,Northern.Draw),
        [SkinKind.SwanCourt]=new("天鹅王庭","#7A1936","#891934",30,1,Northern.Draw),
        [SkinKind.SerpentApothecary]=new("翠蛇药坊","#11533F","#14563E",30,2,Northern.Draw),
        [SkinKind.SunSanctum]=new("金日圣堂","#282528","#6B3E13",30,3,Northern.Draw),
        [SkinKind.SilverPegasus]=new("银翼飞马","#134C94","#0C51B5",31,0,Legends.Draw),
        [SkinKind.ForgeDwarf]=new("炉火矮人","#A52120","#BB170E",31,1,Legends.Draw),
        [SkinKind.RabbitRanger]=new("绿林兔侠","#00584B","#006756",31,2,Legends.Draw),
        [SkinKind.StarMage]=new("星月法师","#532589","#6424AD",31,3,Legends.Draw),
        [SkinKind.NorthBear]=new("北海战熊","#0D5089","#0755A5",32,0,Guilds.Draw),
        [SkinKind.FlamePhoenix]=new("赤焰凤凰","#901935","#C20E2B",32,1,Guilds.Draw),
        [SkinKind.PotionCat]=new("药剂黑猫","#00604E","#006452",32,2,Guilds.Draw),
        [SkinKind.CourtFool]=new("宫廷弄臣·北海","#5D247C","#7122A3",32,3,Guilds.Draw),
        [SkinKind.StarSteed]=new("蓝蜡星驹","#133E89","#0B4FC8",33,0,Seals.Draw),
        [SkinKind.SealLion]=new("赤蜡狮王","#941432","#C6102A",33,1,Seals.Draw),
        [SkinKind.SealDragon]=new("翠蜡金龙","#005945","#006853",33,2,Seals.Draw),
        [SkinKind.SnowOwl]=new("紫蜡雪鸮","#512484","#6922B4",33,3,Seals.Draw),
        [SkinKind.Ringmaster]=new("红鼻团长","#A31834","#C1132C",34,0,Theatre.Draw),
        [SkinKind.Pierrot]=new("月泪小丑","#123E88","#124FC5",34,1,Theatre.Draw),
        [SkinKind.CardFool]=new("花牌弄臣","#005848","#006653",34,2,Theatre.Draw),
        [SkinKind.StarMagician]=new("星帽魔术","#582185","#7722AB",34,3,Theatre.Draw),
        [SkinKind.Juggler]=new("杂耍小丑","#124599","#1152D1",35,0,Carnival.Draw),
        [SkinKind.ClockFool]=new("发条小丑","#B31D2D","#CF1932",35,1,Carnival.Draw),
        [SkinKind.CandyFool]=new("糖果小丑","#AB2562","#C12268",35,2,Carnival.Draw),
        [SkinKind.NightCat]=new("夜猫弄臣","#00665B","#007265",35,3,Carnival.Draw),
        [SkinKind.QueenBee]=new("赤蜡蜂后","#95102E","#C51C32",36,0,Tales.Draw),
        [SkinKind.BlueVoyage]=new("蓝蜡远航","#123D89","#134FC5",36,1,Tales.Draw),
        [SkinKind.FrogKing]=new("金球蛙王","#045844","#006552",36,2,Tales.Draw),
        [SkinKind.BatCount]=new("月夜蝠爵","#54278F","#7523AC",36,3,Tales.Draw),
        [SkinKind.BellWax]=new("赤蜡金钟","#95102E","#C51C32",37,0,Chimes.Draw),
        [SkinKind.SwanWax]=new("蓝蜡天鹅","#123D89","#134FC5",37,1,Chimes.Draw),
        [SkinKind.AcornKnight]=new("橡果骑士","#045844","#006552",37,2,Chimes.Draw),
        [SkinKind.GemMole]=new("紫晶鼹鼠","#54278F","#7523AC",37,3,Chimes.Draw),
    };

    // Each source sheet is packed as individually addressable transparent
    // tiles. Opening the gallery only decodes the small set of portraits.
    private sealed class Atlas(int group)
    {
        private readonly BitmapSource?[,] tiles=new BitmapSource[5,4];
        public BitmapSource this[int sheet,int cell]=>tiles[sheet,cell]??=
            Skin.SkinArt($"Banners/G{group}-{sheet}-{cell}");

        public double WidthAt(int i,int part,double w,double maxHeight)
        {
            var bit=this[i,part];
            double side=Max(bit.PixelWidth,bit.PixelHeight);
            return Min(w*side/bit.PixelWidth,maxHeight*side/bit.PixelHeight);
        }
        public void Tile(DrawingContext d,int i,int part,double x,double y,double side,double angle=0,double ax=.5,double ay=.5)
        {
            var a=this[i,part];
            double factor=side/Max(a.PixelWidth,a.PixelHeight);
            double w=a.PixelWidth*factor,h=a.PixelHeight*factor;
            At(d,x,y,angle);d.DrawImage(a,new Rect(-ax*w,-ay*h,w,h));d.Pop();
        }
    }
    static Color Hex(string hex)=>((SolidColorBrush)Ink(hex)).Color;
    static readonly Dictionary<string,Brush> colors=[];
    static Brush Ink(string hex)
    {
        if(!colors.TryGetValue(hex,out var b))colors[hex]=b=Skin.ColorOf(hex);
        return b;
    }
    static readonly Brush Night=Ink("#0A1935"), Gold=Ink("#FFD442"), Light=Ink("#FFFBC9"), White=Brushes.White,
        Red=Ink("#ED1830");
    static Pen Line(Brush b,double w)=>new(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
    static Brush Shade(string a,string b,double angle=90)=>
        Freeze(new LinearGradientBrush(((SolidColorBrush)Ink(a)).Color,((SolidColorBrush)Ink(b)).Color,angle));
    static void At(DrawingContext d,double x,double y,double angle=0,double scale=1)
    {
        var m=Matrix.Identity;
        m.Scale(scale,scale);m.Rotate(angle);m.Translate(x,y);
        d.PushTransform(new MatrixTransform(m));
    }
    static double Frac(double p)=>p-Floor(p);
    static double Ease(double v){v=Clamp(v,0,1);return v*v*(3-2*v);}
    static double Bump(double p,double midpoint,double halfwidth)
    {
        double q=Abs(p-midpoint);return Ease(1-Min(q,1-q)/halfwidth);
    }
    static readonly Geometry Spark=Freeze(Geometry.Parse("M0 -1 Q.15 -.16 1 0 Q.16 .14 0 1 Q-.14 .15 -1 0 Q-.16 -.14 0 -1Z"));
    static void Star(DrawingContext d,double x,double y,double r,Brush? fill=null,double a=0)
    {
        if(r<.12)return;
        At(d,x,y,a,r);
        d.DrawGeometry(fill??White,Line(Gold,.15),Spark);d.Pop();
    }
    static void Slash(DrawingContext d,Brush ink,double weight,double x1,double y1,double x2,double y2)=>
        d.DrawLine(Line(ink,weight),new Point(x1,y1),new Point(x2,y2));
    static readonly Brush Honey=Shade("#FFFA8F","#FFAC00",72), Amber=Shade("#FFDF23","#FD780A",70),
        Steel=Shade("#FFFFFF","#98B1DC",70), Scarlet=Shade("#FF6127","#DB0023"),
        Sky=Shade("#32DCFF","#0351D7",72), Emerald=Shade("#50DE71","#00885C",110),
        Violet=Shade("#B85BFF","#521BBD",85), Pale=Ink("#FFF3D5");
    static readonly Dictionary<string,Geometry> paths=[];
    static Geometry PathOf(string shape)
    {
        if(!paths.TryGetValue(shape,out var g)){g=Geometry.Parse(shape);g.Freeze();paths.Add(shape,g);}
        return g;
    }
    static void Curve(DrawingContext d,string path,Brush? fill,Brush? edge=null,double w=1.4)
        =>d.DrawGeometry(fill,edge==null?null:Line(edge,w),PathOf(path));
    static readonly Brush Brass=Shade("#FFF99A","#E67E02",72),Glint=Ink("#FFFCEA"),China=Shade("#245BFF","#001980",90);
    static void Gem(DrawingContext d,double x,double y,double r,Brush fill,double w=1.09)
    {
        d.DrawEllipse(fill,Line(Night,w),new Point(x,y),r,r);
        d.DrawEllipse(White,null,new Point(x-.26*r,y-.35*r),.28*r,.2*r);
    }
    static void Gleam(DrawingContext d,double x,double y,double c,double r,double angle=0)
    {
        if(c<.04)return;
        Star(d,x,y,c*r,White,angle);
        if(c>.47)Star(d,x-2.77,y-1.98,1.81*(c-.47),Glint,angle+7);
    }
    static void Rays(DrawingContext d,double x,double y,double a,double k,double r=3.14)
    {
        if(k<.06)return;
        At(d,x,y,a);
        for(int i=-1;i<=1;i++)
        {
            At(d,0,0,36*i);
            var len=k*r*(i==0?1.27:.9);
            Slash(d,Night,2.21*k,0,-1.73,0,-1.73-len);
            Slash(d,Gold,1.41*k,0,-1.73,0,-1.73-len);
            d.Pop();
        }
        d.Pop();
    }
}
