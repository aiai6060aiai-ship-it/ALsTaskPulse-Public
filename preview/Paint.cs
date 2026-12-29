// SPDX-License-Identifier: MPL-2.0
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Windows;
global using System.Windows.Controls;
global using System.Windows.Media;
global using System.Windows.Media.Imaging;
global using System.Windows.Input;
global using static PulsePreview.Ink;
using System.Globalization;

namespace PulsePreview;
internal static class Ink
{
    public const string UI="Segoe UI Variable Text, Microsoft YaHei UI";
    public const string Mono="Cascadia Mono, Consolas, Microsoft YaHei UI";
    public const string Serif="Georgia, Noto Serif SC, STZhongsong";
    public const string Symbols="Segoe Fluent Icons, Segoe MDL2 Assets";
    public const string Primary="#364FE5", Deep="#182037", Muted="#67718A", Subtle="#9099AD", Rule="#E0E4EF";
    public static readonly BitmapImage Logo=new(new Uri("pack://application:,,,/Logo.png"));
    private static readonly Dictionary<string,Brush> Paints=[];
    private static readonly Dictionary<(string,double),Pen> Pens=[];
    private static readonly Dictionary<(string,double,string,string,int,double),FormattedText> Labels=[];
    private static readonly Dictionary<(string,int),Typeface> Faces=[];
    private static readonly CultureInfo Zh=CultureInfo.GetCultureInfo("zh-CN");
    public static double Dpi=1;
    public static Color Color(string value)=>(Color)ColorConverter.ConvertFromString(value);
    private static Brush Cache(string key,Func<Brush> create)
    {
        if(!Paints.TryGetValue(key,out var b)){b=create();b.Freeze();Paints[key]=b;}
        return b;
    }
    public static Brush Fill(string value)=>Cache(value,()=>new SolidColorBrush(Color(value)));
    public static Brush Tint(string a,string b,double angle=90)=>Cache(a+b+angle,()=>new LinearGradientBrush(Color(a),Color(b),angle));
    public static Brush Glow(string hex)=>Cache("glow"+hex,()=>{
        var c=Color(hex);
        return new RadialGradientBrush(c,System.Windows.Media.Color.FromArgb(0,c.R,c.G,c.B));
    });
    public static Pen Edge(string value,double width=1)
    {
        var key=(value,width);
        if(!Pens.TryGetValue(key,out var p))
        {
            p=new(Fill(value),width){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            p.Freeze();Pens[key]=p;
        }
        return p;
    }
    public static void Box(this DrawingContext d,double x,double y,double w,double h,double r,Brush? brush,string? edge=null,double weight=1)
    {
        if(w<=0||h<=0)return;
        d.DrawRoundedRectangle(brush,edge==null?null:Edge(edge,weight),new(x,y,w,h),r,r);
    }
    public static void Box(this DrawingContext d,double x,double y,double w,double h,double r,string hex,string? edge=null,double weight=1)=>
        Box(d,x,y,w,h,r,Fill(hex),edge,weight);
    public static void Dot(this DrawingContext d,double x,double y,double r,string fill,string? edge=null,double weight=1)=>
        d.DrawEllipse(Fill(fill),edge==null?null:Edge(edge,weight),new(x,y),r,r);
    public static void Line(this DrawingContext d,double x,double y,double u,double v,string color,double w=1)=>
        d.DrawLine(Edge(color,w),new(x,y),new(u,v));
    public static FormattedText Format(string text,double size,string color,int weight=400,string font=UI)
    {
        var key=(text,size,color,font,weight,Dpi);
        if(Labels.TryGetValue(key,out var old))return old;
        if(!Faces.TryGetValue((font,weight),out var face))
        {
            face=new(new FontFamily(font),FontStyles.Normal,FontWeight.FromOpenTypeWeight(weight),FontStretches.Normal);
            Faces[(font,weight)]=face;
        }
        var label=new FormattedText(text,Zh,FlowDirection.LeftToRight,face,size,Fill(color),Dpi);
        if(Labels.Count>3200)Labels.Clear();
        Labels[key]=label;return label;
    }
    public static void Text(this DrawingContext d,string text,double x,double midY,double size,string color,int weight=400,double align=0,string font=UI)
    {
        var label=Format(text,size,color,weight,font);
        d.DrawText(label,new(x-align*label.Width,midY-label.Height/2));
    }
    public static void Icon(this DrawingContext d,string glyph,double x,double y,double size,string color)=>
        d.Text(glyph,x,y,size,color,400,.5,Symbols);
    public static void At(this DrawingContext d,double x,double y)=>d.PushTransform(new TranslateTransform(x,y));
    public static void Alpha(this DrawingContext d,double alpha)=>d.PushOpacity(Math.Clamp(alpha,0,1));
    public static void Clip(this DrawingContext d,double x,double y,double w,double h,double r=0)=>
        d.PushClip(new RectangleGeometry(new(x,y,Math.Max(0,w),Math.Max(0,h)),r,r));
    public static void Shadow(this DrawingContext d,double x,double y,double w,double h,double r,int levels=12)
    {
        for(int i=levels;i>=0;i--)
        {
            double s=i*1.15;
            d.Box(x-s,y+4-s,w+s*2,h+s*2,r+s,i>=8?"#02111D40":i>=4?"#04111D40":"#07111D40");
        }
    }
    public static void Brand(this DrawingContext d,double x,double y,double size)=>d.DrawImage(Logo,new(x,y,size,size));
    public static void Backdrop(this DrawingContext d,double w,double h,bool plain=false)
    {
        d.Box(0,0,w,h,0,Tint("#E9EEFA","#DAE5F5",80));
        d.Clip(0,0,w,h);
        d.DrawEllipse(Glow("#9AB9D7FC"),null,new(.1*w,.92*h),w*.59,h*.82);
        d.DrawEllipse(Glow("#80D4C5F8"),null,new(.86*w,.12*h),w*.49,h*.86);
        d.DrawEllipse(Glow("#C0FAFDFF"),null,new(.5*w,.43*h),w*.44,h*.7);
        if(!plain)
        {
            for(int x=20;x<w;x+=24)
                for(int y=18;y<h;y+=24)d.Dot(x,y,.8,"#188093B5");
        }
        d.Pop();
    }
}

