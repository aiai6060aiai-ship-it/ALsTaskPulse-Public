// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

internal static class SkinCatalog
{
    internal static readonly SkinKind[] All=SkinSelection.All;
    internal static bool IsHeart(this SkinKind kind)=>kind is SkinKind.WingedHeart or SkinKind.HeartRocket or SkinKind.LoveLetter;
    internal static bool IsBanner(this SkinKind kind)=>kind is >=SkinKind.CrownWax and <=SkinKind.GemMole;
    internal static bool IsJourney(this SkinKind kind)=>kind is >=SkinKind.CitrusBus and <=SkinKind.SproutPlanet;
    internal static bool IsGilded(this SkinKind kind)=>kind is >=SkinKind.GoldGriffin and <=SkinKind.SunSanctum;
    internal static SkinKind LayoutKind(this SkinKind kind)=>
        kind.IsHeart()||kind==SkinKind.WingedAce?SkinKind.Mango:kind.IsBanner()?SkinKind.Knight:
        kind.IsJourney()?SkinKind.Express:kind;
    internal static string Name(this SkinKind kind)=>kind switch
    {
        SkinKind.Cloud=>"云瓷白",SkinKind.Jade=>"黑曜青",SkinKind.Ink=>"纸墨朱",
        SkinKind.Robot=>"晴空助手",SkinKind.Orbit=>"星环漫游",SkinKind.Silver=>"雾银刻度",
        SkinKind.Carbon=>"炭黑时计",SkinKind.Mango=>"芒果速递",SkinKind.Sand=>"薄荷流沙",
        SkinKind.Vinyl=>"绯色唱片",SkinKind.Cinema=>"橘光放映",SkinKind.Express=>"樱桃快线",
        SkinKind.Calico=>"蜜桃猫爪",SkinKind.Honey=>"蜂蜜巡航",SkinKind.Polar=>"极地邮局",
        SkinKind.Knight=>"赤羽骑士",SkinKind.Jester=>"宫廷弄臣",SkinKind.Lion=>"金狮战旗",
        SkinKind.Wizard=>"黑猫学徒",SkinKind.Ghost=>"烛影幽灵",SkinKind.RoyalSeal=>"赤狮王印",
        SkinKind.WingedHeart=>"飞翼心跳",SkinKind.HeartRocket=>"心动火箭",SkinKind.LoveLetter=>"怦然来信",
        SkinKind.WingedAce=>"黑桃飞翼",
        _ when kind.IsJourney()=>JourneyCatalog.Get(kind).Paint.Name,
        _ when kind.IsBanner()=>BannerArt.Catalog[kind].Name,
        _=>throw new ArgumentOutOfRangeException(nameof(kind))
    };
    internal static string Group(this SkinKind kind)=>kind switch
    {
        SkinKind.Cloud or SkinKind.Jade or SkinKind.Ink or SkinKind.Silver or SkinKind.Carbon=>"简约",
        SkinKind.Knight or SkinKind.Jester or SkinKind.Lion or SkinKind.Wizard or SkinKind.Ghost or SkinKind.RoyalSeal=>"中世纪",
        >=SkinKind.Ringmaster and <=SkinKind.NightCat=>"小丑",
        _ when kind.IsBanner()=>"中世纪",
        >=SkinKind.CitrusBus and <=SkinKind.BearParachute=>"漫游",
        >=SkinKind.Spacewalk and <=SkinKind.SproutPlanet=>"太空",
        _=>"插画"
    };
}

internal sealed class SkinSelection(SkinKind selected,IEnumerable<SkinKind>? removed,IEnumerable<SkinKind>? permanent)
    :GallerySelection<SkinKind>(selected,removed,permanent??[])
{
    public SkinSelection(Settings options):this(options.Palette,options.DeletedSkins,options.PermanentlyDeletedSkins){}
    public SkinSelection(SkinSelection source):this(source.Selected,source.Deleted,source.PermanentlyDeleted){}

    // The gallery may have moved this skin to trash only moments ago.
    // It can still be active on the desktop or in the parent form.
    public SkinSelection WithPermanentDeletion(SkinKind id,SkinKind fallback)=>
        new(Selected==id?fallback:Selected,Deleted,[..PermanentlyDeleted!,id]);
    public void Commit(Settings options)
    {
        // A draft opened before a permanent deletion cannot undo it on Save.
        var permanent=new HashSet<SkinKind>(PermanentlyDeleted!);
        if(options.PermanentlyDeletedSkins!=null)permanent.UnionWith(options.PermanentlyDeletedSkins);
        options.DeletedSkins=Deleted.Count>0?[..Deleted]:null;
        options.PermanentlyDeletedSkins=permanent.Count>0?permanent:null;
        options.Palette=Normalize(Selected,options.DeletedSkins,permanent);
        if(options.DeletedSkins?.Count==0)options.DeletedSkins=null;
    }
}
