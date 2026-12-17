using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using I = Inventor;

namespace AvInv
{
    public static class DrawingPdf
    {
        public static void Export(dynamic app, bool choosePath = false)
        {
            var application = (I.Application)app;
            var doc = AvTitle.Require(application);
            string folder = Path.GetDirectoryName(doc.FullFileName ?? "");
            string title = AvTitle.Value(doc,doc.ActiveSheet,"Číslo");
            if (string.IsNullOrWhiteSpace(title)) title = Path.GetFileNameWithoutExtension(doc.DisplayName);
            string rev = AvTitle.Value(doc,doc.ActiveSheet,"Revize");
            if (!string.IsNullOrWhiteSpace(rev)) title += " - Rev " + rev;
            foreach (char character in Path.GetInvalidFileNameChars()) title = title.Replace(character, '_');
            title = title.TrimEnd(' ','.');
            if (string.IsNullOrWhiteSpace(title)) title = "Výkres";
            string file = Path.Combine(folder ?? "",title + ".pdf");
            if (choosePath || string.IsNullOrWhiteSpace(folder) || File.Exists(file))
            {
                using var dialog = new SaveFileDialog { Title = "Export všech listů PDF", Filter = "PDF (*.pdf)|*.pdf", FileName = title+".pdf", InitialDirectory = folder??"", AddExtension=true, DefaultExt="pdf",OverwritePrompt=true };
                if (dialog.ShowDialog() != DialogResult.OK) return;
                file = dialog.FileName;
            }
            ExportTo(application,doc,file);
            MessageBox.Show("PDF uloženo.\n" + file,"AV Tools",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        public static void ExportTo(I.Application app, I.DrawingDocument doc, string file)
        {
            file = Path.GetFullPath(file);
            if (!Path.GetExtension(file).Equals(".pdf",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Zvol soubor PDF.");
            if (doc.Sheets.Cast<I.Sheet>().Any(AvTitle.IsAvTitle)) AvTitle.Transaction(app,doc,"AV – aktualizace razítka pro PDF",()=>AvTitle.UpdateTitles(doc));
            var translator = (I.TranslatorAddIn)app.ApplicationAddIns.ItemById["{0AC6FD96-2F4D-42CE-8BE0-8AEA580399E4}"];
            if (!translator.Activated) translator.Activate();
            var context = app.TransientObjects.CreateTranslationContext();
            context.Type = I.IOMechanismEnum.kFileBrowseIOMechanism;
            var options = app.TransientObjects.CreateNameValueMap();
            var output = app.TransientObjects.CreateDataMedium();
            if (!translator.HasSaveCopyAsOptions[doc, context, options]) throw new InvalidOperationException("Inventor nenabízí nastavení exportu PDF.");
            options.Value["Sheet_Range"] = (int)I.PrintRangeEnum.kPrintAllSheets;
            options.Value["All_Color_AS_Black"] = 0;
            options.Value["Remove_Line_Weights"] = 0;
            options.Value["Vector_Resolution"] = 600;
            bool excluded = doc.Sheets.Cast<I.Sheet>().Any(s=>s.ExcludeFromPrinting);
            var excludedKey = Enumerable.Range(1,options.Count).Select(i=>options.Name[i]).FirstOrDefault(n=>n.Equals("Print_Excluded_Sheets",StringComparison.OrdinalIgnoreCase));
            if (excludedKey != null) options.Value[excludedKey] = 1;
            else if (excluded) throw new InvalidOperationException("Výkres obsahuje listy vyloučené z tisku. Povol je, aby export zahrnoval všechny listy.");
            string temp = Path.Combine(Path.GetDirectoryName(file),".AV-"+Guid.NewGuid().ToString("N")+".pdf");
            try
            {
                output.FileName = temp;
                translator.SaveCopyAs(doc,context,options,output);
                if (!File.Exists(temp) || new FileInfo(temp).Length < 5) throw new IOException("Inventor nevytvořil PDF.");
                using (var stream = File.OpenRead(temp))
                {
                    var header = new byte[5];
                    if (stream.Read(header,0,5)!=5 || System.Text.Encoding.ASCII.GetString(header)!="%PDF-") throw new IOException("Neplatný výstup PDF.");
                }
                if (File.Exists(file)) File.Replace(temp,file,null);
                else File.Move(temp,file);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }
}
