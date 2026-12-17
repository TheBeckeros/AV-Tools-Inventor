// Stavebni kameny panelu: sloupec s automatickou vyskou, zalamovane popisky, vzorniky barev.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace AvInv.Modeling
{
    public static class Theme
    {
        public static readonly Color Accent = Color.FromArgb(0, 112, 190);         // SOLIDWORKS-style selection blue
        public static readonly Color AccentSoft = Color.FromArgb(219, 236, 250);
        public static readonly Color Faint = Color.FromArgb(110, 110, 110);
        public static readonly Color Error = Color.FromArgb(190, 40, 30);
        public static readonly Color Line = Color.FromArgb(195, 199, 205);
        public static readonly Color Header = Color.FromArgb(233, 236, 240);
        public static readonly Color Ink = SystemColors.ControlText;
        public static readonly Color Paper = SystemColors.Window;
        public static readonly Color Glyph = Color.FromArgb(43, 105, 149);
        public static readonly Color Gold = Color.FromArgb(236, 183, 54);
        public static float S = 1f;                                                // meritko DPI

        public static int Px(float v) { return (int)Math.Round(v * S); }

        public static Color FromHex(string h)
        {
            var c = Colors.HexToRgb(h);
            return Color.FromArgb(c[0], c[1], c[2]);
        }

        public static string ToHex(Color c) { return Colors.RgbToHex(c.R, c.G, c.B); }
    }

    /// <summary>Ovladac, ktery umi rict svou vysku pro danou sirku.</summary>
    public interface IFlexHeight
    {
        int HeightFor(int width);
    }

    /// <summary>Svisly sloupec: deti pod sebou na celou sirku, vlastni vyska = soucet.</summary>
    public class Column : Panel, IFlexHeight
    {
        public Column() { Margin = new Padding(0); }
        bool layingOut;

        public int HeightFor(int width)
        {
            int y = Padding.Vertical, w = Math.Max(1, width - Padding.Horizontal);
            foreach (Control c in Controls)
            {
                if (!c.Visible) continue;
                y += c.Margin.Vertical + ChildHeight(c, w - c.Margin.Horizontal);
            }
            return y;
        }

        static int ChildHeight(Control c, int w)
        {
            var f = c as IFlexHeight;
            if (f != null) return f.HeightFor(w);
            var flow = c as FlowLayoutPanel;
            if (flow != null) return flow.GetPreferredSize(new Size(Math.Max(1, w), 0)).Height;
            return c.Height;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            if (layingOut) return;
            layingOut = true;
            try
            {
                int y = Padding.Top, w = Math.Max(1, ClientSize.Width - Padding.Horizontal);
                foreach (Control c in Controls)
                {
                    if (!c.Visible) continue;
                    y += c.Margin.Top;
                    int cw = Math.Max(10, w - c.Margin.Horizontal);
                    int h = ChildHeight(c, cw);
                    var bounds = new Rectangle(Padding.Left + c.Margin.Left, y, cw, h);
                    if (c.Bounds != bounds) c.Bounds = bounds;
                    y += h + c.Margin.Bottom;
                }
                int total = y + Padding.Bottom;
                if (Dock != DockStyle.Fill && Height != total) Height = total;
                base.OnLayout(e);
            }
            finally { layingOut = false; }
        }

        public T Add<T>(T c) where T : Control
        {
            Controls.Add(c);
            return c;
        }
    }

    /// <summary>Oddil: nadpis a obsah, nahore tenka cara.</summary>
    public class Section : Column
    {
        public readonly Column Body;

        public Section(string title)
        {
            Padding = new Padding(0, 0, 0, Theme.Px(6));
            var head = new WrapLabel(title) {
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                BackColor = Theme.Header, ForeColor = Theme.Ink,
                Padding = new Padding(Theme.Px(6), Theme.Px(3), Theme.Px(4), Theme.Px(3)),
                Margin = new Padding(0, Theme.Px(2), 0, Theme.Px(3))
            };
            Controls.Add(head);
            Body = new Column { Padding = new Padding(Theme.Px(3), 0, Theme.Px(3), 0) };
            Controls.Add(Body);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var p = new Pen(Theme.Line)) e.Graphics.DrawLine(p, 0, 0, Width, 0);
        }
    }

    /// <summary>Popisek, ktery zalamuje text a ma vysku podle sirky.</summary>
    public class WrapLabel : Label, IFlexHeight
    {
        public WrapLabel(string text = "")
        {
            AutoSize = false;
            Text = text;
            Margin = new Padding(0, Theme.Px(2), 0, Theme.Px(2));
            UseMnemonic = false;
        }

        public int HeightFor(int width)
        {
            if (string.IsNullOrEmpty(Text)) return 0;
            var sz = TextRenderer.MeasureText(Text, Font, new Size(Math.Max(10, width - Padding.Horizontal), int.MaxValue), TextFormatFlags.WordBreak);
            return sz.Height + Padding.Vertical + Theme.Px(1);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (Parent != null) Parent.PerformLayout();
        }
    }

    /// <summary>Zaskrtavatko se zalamovanym textem.</summary>
    public class WrapCheck : CheckBox, IFlexHeight
    {
        public WrapCheck(string text, bool value)
        {
            AutoSize = false;
            Text = text;
            Checked = value;
            TextAlign = ContentAlignment.TopLeft;
            CheckAlign = ContentAlignment.TopLeft;
            Margin = new Padding(0, Theme.Px(1), 0, Theme.Px(1));
        }

        public int HeightFor(int width)
        {
            var sz = TextRenderer.MeasureText(Text, Font, new Size(Math.Max(10, width - Theme.Px(22)), int.MaxValue), TextFormatFlags.WordBreak);
            return Math.Max(Theme.Px(19), sz.Height + Theme.Px(3));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
            var state = Checked
                ? (Enabled ? System.Windows.Forms.VisualStyles.CheckBoxState.CheckedNormal : System.Windows.Forms.VisualStyles.CheckBoxState.CheckedDisabled)
                : (Enabled ? System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedNormal : System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedDisabled);
            CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(1, Theme.Px(2)), state);
            var textBounds = new Rectangle(Theme.Px(20), Theme.Px(1), Math.Max(1, Width - Theme.Px(20)), Math.Max(1, Height - Theme.Px(1)));
            TextRenderer.DrawText(e.Graphics, Text, Font, textBounds, Enabled ? ForeColor : SystemColors.GrayText,
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            if (Focused) ControlPaint.DrawFocusRectangle(e.Graphics, textBounds);
        }
    }

    /// <summary>Radek tlacitek nebo ikon, ktery se zalamuje.</summary>
    public class WrapFlow : FlowLayoutPanel
    {
        public WrapFlow()
        {
            WrapContents = true;
            FlowDirection = FlowDirection.LeftToRight;
            Margin = new Padding(0, Theme.Px(2), 0, Theme.Px(2));
            Padding = new Padding(0);
        }
    }

    public sealed class PanelComboBox : ComboBox
    {
        protected override void WndProc(ref Message message)
        {
            base.WndProc(ref message);
            if ((message.Msg == 0x317 || message.Msg == 0x318) && message.WParam != IntPtr.Zero && SelectedIndex >= 0)
            {
                // Native combo text is skipped by Windows in offscreen previews.
                using (var graphics = Graphics.FromHdc(message.WParam))
                {
                    var area = new Rectangle(3, 2, Math.Max(1, Width - SystemInformation.VerticalScrollBarWidth - 6), Math.Max(1, Height - 4));
                    graphics.FillRectangle(SystemBrushes.Window, area);
                    TextRenderer.DrawText(graphics, Text, Font, area, ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
            }
        }
    }

    public static class UiMake
    {
        public static ComboBox Combo(string[][] choices, string value, Action<string> changed)
        {
            var cb = new PanelComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, Theme.Px(1), 0, Theme.Px(4)) };
            foreach (var c in choices) cb.Items.Add(c[1]);
            int idx = Array.FindIndex(choices, c => c[0] == value);
            cb.SelectedIndex = idx < 0 ? 0 : idx;
            cb.Height = cb.PreferredHeight;
            cb.SelectedIndexChanged += (s, e) => changed(choices[cb.SelectedIndex][0]);
            return cb;
        }

        public static Button Button(string text, Action click, bool primary = false, string icon = null)
        {
            var b = new Button
            {
                Text = text, Height = Theme.Px(28), Margin = new Padding(0, Theme.Px(4), 0, Theme.Px(2)),
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false, Cursor = Cursors.Hand
            };
            Style(b, primary);
            if (icon != null) SetIcon(b, icon);
            b.Click += (s, e) => click();
            return b;
        }

        public static void Style(Button b, bool primary)
        {
            b.BackColor = primary ? Theme.AccentSoft : Theme.Header;
            b.ForeColor = Theme.Ink;
            b.FlatAppearance.BorderColor = primary ? Theme.Accent : Theme.Line;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(208, 227, 243);
            b.FlatAppearance.MouseDownBackColor = Theme.AccentSoft;
            b.Font = new Font("Segoe UI", 9f, primary ? FontStyle.Bold : FontStyle.Regular);
        }

        public static Button SmallButton(string text, Action click, string icon = null)
        {
            var b = new Button
            {
                Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = new Padding(0, 0, Theme.Px(4), Theme.Px(4)),
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false, BackColor = SystemColors.Control, Cursor = Cursors.Hand,
                Padding = new Padding(Theme.Px(4), 0, Theme.Px(4), 0)
            };
            Style(b, false);
            if (icon != null) SetIcon(b, icon);
            b.Click += (s, e) => click();
            return b;
        }

        public static void SetIcon(Button button, string key)
        {
            if (Equals(button.Tag, key) && button.Image != null) return;
            if (button.Image != null) button.Image.Dispose();
            else button.Disposed += (s, e) => { if (button.Image != null) button.Image.Dispose(); };
            button.Tag = key;
            button.Image = MiniIcon.Create(key, Theme.Px(16));
            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.TextAlign = ContentAlignment.MiddleCenter;
        }

        public static NumericUpDown Number(double value, double min, double max, int decimals, Action<double> changed)
        {
            var n = new NumericUpDown
            {
                Minimum = (decimal)min, Maximum = (decimal)max, DecimalPlaces = decimals,
                Increment = decimals > 0 ? 0.1m : 1m, Margin = new Padding(0, Theme.Px(1), 0, Theme.Px(4))
            };
            n.Value = (decimal)Math.Max(min, Math.Min(max, value));
            n.Height = n.PreferredHeight;
            n.ValueChanged += (s, e) => changed((double)n.Value);
            return n;
        }

        public static WrapLabel Faint(string text)
        {
            return new WrapLabel(text) { ForeColor = Theme.Faint };
        }

        public static WrapLabel Caption(string text)
        {
            return new WrapLabel(text) { ForeColor = Theme.Ink, Margin = new Padding(0, Theme.Px(4), 0, Theme.Px(1)) };
        }

        /// <summary>Vypis vysledku: cerne = hotovo, cervene = chyba.</summary>
        public static void Show(WrapLabel l, string msg, bool error)
        {
            l.ForeColor = error ? Theme.Error : SystemColors.ControlText;
            l.Text = msg;
        }
    }

    /// <summary>Rada barevnych ctverecku, ktera se zalamuje. Klik a prave tlacitko hlasi index.</summary>
    public class SwatchStrip : Control, IFlexHeight
    {
        List<string> colors = new List<string>();
        public int Cell = Theme.Px(20), Gap = Theme.Px(4);
        public string Selected;
        public event Action<int> Clicked, RightClicked;
        readonly ToolTip tip = new ToolTip();
        int hover = -1;

        public SwatchStrip()
        {
            DoubleBuffered = true;
            Margin = new Padding(0, Theme.Px(2), 0, Theme.Px(4));
        }

        public List<string> ColorsList
        {
            get { return colors; }
            set { colors = value ?? new List<string>(); if (Parent != null) Parent.PerformLayout(); Invalidate(); }
        }

        int PerRow(int width) { return Math.Max(1, (width + Gap) / (Cell + Gap)); }

        public int HeightFor(int width)
        {
            if (colors.Count == 0) return Theme.Px(4);
            int rows = (colors.Count + PerRow(width) - 1) / PerRow(width);
            return rows * (Cell + Gap);
        }

        Rectangle CellRect(int i)
        {
            int pr = PerRow(Width);
            return new Rectangle((i % pr) * (Cell + Gap), (i / pr) * (Cell + Gap), Cell, Cell);
        }

        int HitTest(Point p)
        {
            for (int i = 0; i < colors.Count; i++) if (CellRect(i).Contains(p)) return i;
            return -1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < colors.Count; i++)
            {
                var r = CellRect(i);
                using (var br = new SolidBrush(Theme.FromHex(colors[i]))) g.FillRectangle(br, r);
                bool sel = Selected != null && string.Equals(Selected, colors[i], StringComparison.OrdinalIgnoreCase);
                using (var p = new Pen(sel ? Theme.Accent : (i == hover ? Color.Gray : Color.FromArgb(60, 0, 0, 0)), sel ? 2.5f : 1f))
                    g.DrawRectangle(p, r.X, r.Y, r.Width - 1, r.Height - 1);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int h = HitTest(e.Location);
            if (h != hover)
            {
                hover = h;
                Cursor = h >= 0 && (Clicked != null || RightClicked != null) ? Cursors.Hand : Cursors.Default;
                tip.SetToolTip(this, h >= 0 ? colors[h] : null);
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            int h = HitTest(e.Location);
            if (h < 0) return;
            if (e.Button == MouseButtons.Left && Clicked != null) Clicked(h);
            if (e.Button == MouseButtons.Right && RightClicked != null) RightClicked(h);
        }
    }

    /// <summary>Plynuly prechod pres kotevni barvy.</summary>
    public class GradientBar : Control
    {
        List<string> anchors = new List<string>();

        public GradientBar()
        {
            DoubleBuffered = true;
            Height = Theme.Px(12);
            Margin = new Padding(0, Theme.Px(2), 0, Theme.Px(2));
        }

        public List<string> Anchors { set { anchors = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (anchors.Count < 2 || Width < 2) return;
            var r = new Rectangle(0, 0, Width, Height);
            using (var br = new LinearGradientBrush(r, Color.Black, Color.White, 0f))
            {
                var blend = new ColorBlend(anchors.Count)
                {
                    Colors = anchors.Select(Theme.FromHex).ToArray(),
                    Positions = Enumerable.Range(0, anchors.Count).Select(i => (float)i / (anchors.Count - 1)).ToArray()
                };
                br.InterpolationColors = blend;
                e.Graphics.FillRectangle(br, r);
            }
        }
    }

    /// <summary>Posuvnik s popiskem a hodnotou.</summary>
    public class SliderRow : Column
    {
        readonly TrackBar bar;
        readonly WrapLabel lbl;
        readonly string label, unit;
        readonly bool pm;
        public event Action<int> Changed;

        public SliderRow(string label, int min, int max, int value, string unit, bool plusMinus = false)
        {
            this.label = label; this.unit = unit; pm = plusMinus;
            lbl = Add(new WrapLabel());
            bar = Add(new TrackBar { Minimum = min, Maximum = max, Value = Math.Max(min, Math.Min(max, value)), TickStyle = TickStyle.None, Height = Theme.Px(28), AutoSize = false });
            bar.ValueChanged += (s, e) => { ShowValue(); if (Changed != null) Changed(bar.Value); };
            ShowValue();
        }

        public int Value { get { return bar.Value; } set { bar.Value = Math.Max(bar.Minimum, Math.Min(bar.Maximum, value)); ShowValue(); } }

        void ShowValue() { lbl.Text = label + ": " + (pm ? "±" : "") + bar.Value + unit; }
    }

}
