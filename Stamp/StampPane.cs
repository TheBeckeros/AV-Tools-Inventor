using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using I = Inventor;

namespace AvInv
{
    public sealed class StampPane : UserControl
    {
        private readonly I.Application app;
        private readonly Dictionary<string, TextBox> edits = new();
        private readonly ComboBox format = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckBox uppercase = new() { Text = "Velká písmena", AutoSize = true };
        private readonly Label context = new() { AutoSize = true, ForeColor = Color.SteelBlue, Padding = new Padding(3) };
        private readonly Label automatic = new() { AutoSize = true, ForeColor = Color.SteelBlue, Padding = new Padding(3) };
        private readonly Label status = new() { AutoSize = true, ForeColor = Color.SteelBlue, Padding = new Padding(3) };
        private readonly ToolTip tips = new();
        private I.DrawingDocument loaded;
        private I.Sheet loadedSheet;
        private bool originalCaps;
        private readonly Dictionary<string, string> originals = new();

        public StampPane(dynamic app)
        {
            this.app = (I.Application)app;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            AutoScroll = true;
            var grid = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(5) };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(grid);
            AddWide(grid, context);
            foreach (string field in AvTitle.Fields)
            {
                var label = new Label { Text = field, AutoSize = true, Anchor = AnchorStyles.Left };
                var box = new TextBox { Dock = DockStyle.Fill };
                edits.Add(field, box);
                grid.Controls.Add(label, 0, grid.RowCount);
                grid.Controls.Add(box, 1, grid.RowCount++);
            }
            AddWide(grid, uppercase);
            AddWide(grid, automatic);
            var apply = Button("Použít razítko", Apply);
            apply.BackColor = Color.FromArgb(0,120,199);
            apply.ForeColor = Color.White;
            AddWide(grid, apply);
            AddWide(grid, Button("Načíst aktivní list", () => LoadDocument(true)));
            AddWide(grid, new Label { Text = "Formát listu AV Standard • AV 04 / 02", AutoSize = true, Padding = new Padding(0,10,0,0) });
            format.Items.AddRange(AvTitle.Formats);
            format.SelectedIndex = 2;
            grid.Controls.Add(new Label { Text = "Formát", AutoSize = true, Anchor = AnchorStyles.Left }, 0, grid.RowCount);
            grid.Controls.Add(format, 1, grid.RowCount++);
            AddWide(grid, Button("Použít formát AV na list", Format));
            AddWide(grid, Button("Profil ISO výkresu", Profile));
            AddWide(grid, status);
            RefreshDocument();
        }
        private static void AddWide(TableLayoutPanel grid, Control control)
        {
            grid.Controls.Add(control, 0, grid.RowCount++);
            grid.SetColumnSpan(control, 2);
        }
        private Button Button(string label, Action action)
        {
            var button = new Button { Text = label, AutoSize = true, Dock = DockStyle.Fill, Height = 29, FlatStyle = FlatStyle.System };
            button.Click += (_, _) => { try { action(); } catch (Exception ex) { Message(ex.Message, true); } };
            return button;
        }
        private void Message(string text, bool error = false)
        {
            status.Text = text;
            status.ForeColor = error ? Color.Firebrick : Color.SteelBlue;
        }
        public static bool HasAvTitle(dynamic document) => AvTitle.HasAvTitle(document);
        public static void SetTolerance(dynamic document, string value) => AvTitle.SetTolerance(document, value);
        public void StageTolerance(string value) { Guard(); edits[AvTitle.Tolerance].Text = value; }
        public void ShowProfile() { try { Profile(); } catch (Exception ex) { Message(ex.Message,true); } }
        public void RefreshDocument()
        {
            try { LoadDocument(false); } catch (Exception ex) { Message(ex.Message, true); }
        }
        private bool Dirty() => loaded != null && (uppercase.Checked != originalCaps || edits.Any(kv => originals.TryGetValue(kv.Key,out var old) && old != kv.Value.Text));
        private void LoadDocument(bool force)
        {
            var doc = app.ActiveDocument as I.DrawingDocument;
            var sheet = doc?.ActiveSheet;
            if (!force && Dirty())
            {
                if (doc != loaded || sheet?.InternalName != loadedSheet?.InternalName)
                    Message("Aktivní list se změnil. Před načtením nového listu jsou zachovány rozpracované údaje.", true);
                return;
            }
            if (force && Dirty() && MessageBox.Show(this,"Nahradit rozpracované údaje aktuálním stavem výkresu?","Razítko AV",MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            loaded = doc;
            loadedSheet = sheet;
            context.Text = doc == null ? "Bez aktivního výkresu" : doc.DisplayName + " • " + sheet.Name;
            foreach (var kv in edits)
            {
                kv.Value.Enabled = doc != null;
                kv.Value.Text = doc == null ? "" : AvTitle.Read(doc, kv.Key);
                kv.Value.PlaceholderText = doc == null ? "" : AvTitle.Value(doc, sheet, kv.Key);
                originals[kv.Key] = kv.Value.Text;
                tips.SetToolTip(kv.Value, kv.Value.PlaceholderText.Length == 0 ? kv.Key : "Automatická hodnota: " + kv.Value.PlaceholderText);
            }
            uppercase.Checked = doc != null && (AvTitle.Read(doc,"Verzálky") == "1" || AvTitle.Read(doc,"Verzálky") == "" && AvPreferences.DefaultCaps);
            originalCaps = uppercase.Checked;
            automatic.Text = doc == null ? "Otevři výkres." : "Materiál  " + AvTitle.Value(doc,sheet,"Materiál") + "\nHmotnost  " + AvTitle.Value(doc,sheet,"Čistá hmotnost") + " kg\nMěřítko  " + AvTitle.Value(doc,sheet,"Měřítko");
            if (sheet != null)
            {
                var names = new Dictionary<I.DrawingSheetSizeEnum,string>{{I.DrawingSheetSizeEnum.kA0DrawingSheetSize,"A0"},{I.DrawingSheetSizeEnum.kA1DrawingSheetSize,"A1"},{I.DrawingSheetSizeEnum.kA2DrawingSheetSize,"A2"},{I.DrawingSheetSizeEnum.kA3DrawingSheetSize,"A3"},{I.DrawingSheetSizeEnum.kA4DrawingSheetSize,sheet.Orientation==I.PageOrientationTypeEnum.kPortraitPageOrientation?"A4 V":"A4 H"}};
                if (names.TryGetValue(sheet.Size,out string name)) format.SelectedItem = name;
            }
            Message(doc==null?"Otevři výkres.":AvTitle.IsAvTitle(sheet)?"Razítko AV načteno.":"Použij formát AV na aktivním listu.");
        }
        private I.DrawingDocument Guard()
        {
            var doc = AvTitle.Require(app);
            if (loaded != doc || loadedSheet?.InternalName != doc.ActiveSheet.InternalName) throw new InvalidOperationException("Aktivní výkres nebo list se změnil. Načti jej znovu.");
            foreach (var field in originals)
                if (AvTitle.Read(doc, field.Key) != field.Value && edits[field.Key].Text != field.Value)
                    throw new InvalidOperationException("Pole „" + field.Key + "“ bylo změněno mimo panel. Načti aktuální výkres.");
            return doc;
        }
        private void SaveFields(I.DrawingDocument doc)
        {
            foreach (var kv in edits)
            {
                // Preserve values written by the prescription generator since the last refresh.
                if (AvTitle.Read(doc, kv.Key) != originals[kv.Key] && kv.Value.Text == originals[kv.Key]) continue;
                string data = kv.Value.Text.Trim();
                if (kv.Key == "Ks na sestavu" && data != "" && (!int.TryParse(data,out int qty) || qty < 1))
                    throw new InvalidOperationException("Počet kusů na sestavu zadej celým kladným číslem.");
                if (data.IndexOfAny(new[] {'\r','\n'}) >= 0) throw new InvalidOperationException("Pole razítka musí být jednořádkové.");
                if (uppercase.Checked && kv.Key != AvTitle.Tolerance) data = PreserveUnitsUppercase(data);
                AvTitle.Write(doc, kv.Key, data);
            }
            AvTitle.Write(doc,"Verzálky",uppercase.Checked?"1":"0");
        }
        private static string PreserveUnitsUppercase(string input)
        {
            return System.Text.RegularExpressions.Regex.Replace(input,@"[\p{L}]+", match => {
                string t=match.Value;
                return new[] {"mm","cm","kg","m","g","ks","MPa","Pa","Nm","N","Ra","Rz","µm","Hz"}.Contains(t) ? t : t.ToUpperInvariant();
            });
        }
        private void ReloadAfterChange()
        {
            originals.Clear();
            originalCaps = uppercase.Checked;
            LoadDocument(false);
        }
        private void Apply()
        {
            var doc = Guard();
            if (!AvTitle.IsAvTitle(doc.ActiveSheet)) throw new InvalidOperationException("Nejdřív použij formát listu AV.");
            AvTitle.Transaction(app, doc, "AV – razítko", () => { SaveFields(doc); AvTitle.UpdateTitles(doc); });
            ReloadAfterChange();
            Message("Razítko AV aktualizováno na všech listech AV.");
        }
        private void Format()
        {
            var doc = Guard(); var sheet = doc.ActiveSheet;
            if (MessageBox.Show(this,"Změnit rozměr aktivního listu, rámeček a razítko? Rozložení stávajících pohledů zkontroluj po změně.","Formát AV",MessageBoxButtons.YesNo,MessageBoxIcon.Question) != DialogResult.Yes) return;
            AvTitle.Transaction(app,doc,"AV – formát listu",() => { AvTitle.ApplyFormat(app,doc,sheet,format.Text); SaveFields(doc); AvTitle.UpdateTitles(doc); });
            ReloadAfterChange();
            Message("Formát a razítko AV vytvořeny nativně v Inventoru.");
        }
        private void Profile()
        {
            var doc = Guard();
            var style = doc.StylesManager.ActiveStandardStyle;
            using var win = new Form { Text = "Výkresový profil AV ČSN ISO", StartPosition = FormStartPosition.CenterParent, Width = 480, Height = 220, Font = Font, Padding = new Padding(12) };
            var summary = new Label { Dock = DockStyle.Fill, Text = "Aktivní standard: " + style.Name + "\nPromítání: " + (style.FirstAngleProjection ? "1. kvadrant" : "3. kvadrant") + "\nJednotky: " + style.LinearUnits + "\n\nProfil AV sjednotí výkres s nastavením ČSN ISO." };
            var apply = new Button { Dock=DockStyle.Bottom, Height=34, Text="Použít profil AV ČSN ISO" };
            win.Controls.Add(summary); win.Controls.Add(apply);
            apply.Click += (_,_) => {
                try { AvInv.Profile.Apply(app,doc); win.Close(); Message("Profil AV ČSN ISO použit. Zkontroluj stávající pohledy a kóty."); }
                catch(Exception ex) { MessageBox.Show(win,ex.Message,"Profil AV",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
            };
            win.ShowDialog(this);
        }
    }
}
