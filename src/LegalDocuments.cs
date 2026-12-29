// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Automation;
using System.Windows.Media;

namespace ALsTaskPulse;

// Always read our assembly, including when running from a single-file bundle.
// No dependency on the working directory, a browser, or a running tracker.
internal static class LegalDocuments
{
    private const string Prefix="ALsTaskPulse.Legal.";
    internal static readonly (string Title,string File)[] Index=
    [
        ("许可与源码","SOURCE.md"),
        ("MPL 2.0 · 代码与字体","LICENSE"),
        ("图片与署名","ASSETS.md"),
        ("CC BY 4.0 · 图片","CC-BY-4.0.txt"),
        ("品牌说明","TRADEMARKS.md"),
        ("第三方软件声明","THIRD_PARTY_NOTICES.md"),
        (".NET 与 SQLite · MIT","DotNet-MIT.txt"),
        ("SQLitePCLRaw · Apache 2.0","Apache-2.0.txt"),
        ("SQLite · 公有领域","SQLite-Public-Domain.txt"),
        (".NET 第三方声明","DotNet-Third-Party-Notices.txt"),
        ("WPF 第三方声明","WPF-Third-Party-Notices.txt"),
        ("Windows Forms 第三方声明","WinForms-Third-Party-Notices.txt"),
        ("Microsoft .NET Library","Microsoft-NET-Library.txt"),
        ("Microsoft Windows SDK","Microsoft-Windows-SDK.txt"),
        ("C#/WinRT · MIT","CsWinRT-MIT.txt")
    ];

    internal static string Read(string file)
    {
        using var stream=typeof(LegalDocuments).Assembly.GetManifestResourceStream(Prefix+file)
            ?? throw new InvalidDataException("Missing legal document "+file);
        using var reader=new StreamReader(stream,Encoding.UTF8);
        return reader.ReadToEnd();
    }
}

internal sealed class LicenseWindow:Window
{
    private readonly ComboBox choices=new(){MinHeight=32,VerticalContentAlignment=VerticalAlignment.Center};
    private readonly TextBox page=new()
    {
        IsReadOnly=true,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,
        VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Padding=new Thickness(14),
        IsReadOnlyCaretVisible=true,FontFamily=new FontFamily("Segoe UI, Microsoft YaHei UI"),
        FontSize=14,Margin=new Thickness(0,12,0,0)
    };

    internal LicenseWindow()
    {
        Title="许可与源码 · ALsTaskPulse";
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        Width=Math.Min(780,SystemParameters.WorkArea.Width);
        Height=Math.Min(610,SystemParameters.WorkArea.Height);
        MinWidth=Math.Min(350,Width);MinHeight=Math.Min(280,Height);
        Background=SystemColors.WindowBrush;
        var layout=new DockPanel{Margin=new Thickness(18)};
        var heading=new TextBlock
        {
            Text="ALsTaskPulse",FontSize=20,FontWeight=FontWeights.SemiBold,
            Margin=new Thickness(0,0,0,12),Foreground=SystemColors.WindowTextBrush
        };
        AutomationProperties.SetName(choices,"选择许可或声明");
        AutomationProperties.SetName(page,"许可或声明正文");
        DockPanel.SetDock(heading,Dock.Top);layout.Children.Add(heading);
        DockPanel.SetDock(choices,Dock.Top);layout.Children.Add(choices);
        layout.Children.Add(page);Content=layout;
        foreach(var doc in LegalDocuments.Index)choices.Items.Add(doc.Title);
        choices.SelectionChanged+=(_,_)=>{
            if(choices.SelectedIndex<0)return;
            var selected=LegalDocuments.Index[choices.SelectedIndex];
            page.Text=LegalDocuments.Read(selected.File);
            page.Select(0,0);page.ScrollToHome();
        };
        choices.SelectedIndex=0;
        PreviewKeyDown+=(_,ev)=>{if(ev.Key==Key.Escape&&!choices.IsDropDownOpen)Close();};
    }
}
