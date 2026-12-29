// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.IO;
using System.Linq;
using System.Windows.Controls;

internal static partial class Program
{
    private static void CheckLegalDocuments()
    {
        var files=LegalDocuments.Index.Select(d=>d.File).ToArray();
        Check(files.Length==15&&files.Distinct(StringComparer.OrdinalIgnoreCase).Count()==files.Length,
              "license index contains each document once");
        foreach(var file in files)
        {
            var text=LegalDocuments.Read(file);
            var dir=Path.Combine(AppContext.BaseDirectory,"Legal");
            if(file.EndsWith(".txt",StringComparison.Ordinal))dir=Path.Combine(dir,"licenses");
            Check(!string.IsNullOrWhiteSpace(text)&&text==File.ReadAllText(Path.Combine(dir,file)),
                  "bundled notice matches published copy: "+file);
        }
        Check(LegalDocuments.Read("LICENSE").StartsWith("Mozilla Public License Version 2.0",StringComparison.Ordinal)
           && LegalDocuments.Read("CC-BY-4.0.txt").Contains("Attribution 4.0 International")
           && LegalDocuments.Read("Apache-2.0.txt").Contains("END OF TERMS AND CONDITIONS"),
              "code, image and third party license texts present");
        var version=typeof(LegalDocuments).Assembly.GetName().Version!.ToString(3);
        Check(LegalDocuments.Read("SOURCE.md").Contains("ALsTaskPulse-"+version+"-source.zip"),
              "source offer identifies this release");
    }

    private static void CheckLicenseWindow()
    {
        var window=new LicenseWindow();
        try
        {
            window.Show();
            var panel=(DockPanel)window.Content;
            var list=panel.Children.OfType<ComboBox>().Single();
            var page=panel.Children.OfType<TextBox>().Single();
            Check(list.SelectedIndex==0&&page.IsReadOnly,"source information is the read-only default");
            for(int i=0;i<LegalDocuments.Index.Length;i++)
            {
                list.SelectedIndex=i;
                window.UpdateLayout();
                var raw=LegalDocuments.Read(LegalDocuments.Index[i].File);
                Check(page.Text.ReplaceLineEndings()==raw.ReplaceLineEndings()&&page.ActualHeight>100,
                      "offline viewer displays "+LegalDocuments.Index[i].Title);
            }
        }
        finally{window.Close();}
    }
}
