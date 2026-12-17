// Cista logika bez SolidWorks a bez COM (port z SOLIDWROKS4Ai: logic.py, automations.py, index.html).
// Da se testovat samostatne (tests\LogicTests.cs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AvInv.Modeling
{
    /// <summary>Chyba s hlaskou pro uzivatele (ne programova chyba).</summary>
    public class UserError : Exception
    {
        public UserError(string msg) : base(msg) { }
    }

    public static class Fmt
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>Cislo cesky: desetinna carka, bez zbytecnych nul. Num(2.50) -> "2,5".</summary>
        public static string Num(double x, int dec = 2)
        {
            string s = x.ToString("F" + dec, Inv);
            if (s.Contains(".")) s = s.TrimEnd('0').TrimEnd('.');
            if (s == "-0") s = "0";
            return s.Replace(".", ",");
        }

        /// <summary>Objem barvy: pod 0,1 l v mililitrech (male dily by jinak ukazaly 0 l).</summary>
        public static string Liters(double l)
        {
            return l > 0 && l < 0.1 ? Num(l * 1000, 1) + " ml" : Num(l, 2) + " l";
        }

        public static string Plural(int n, string one, string few, string many)
        {
            return n == 1 ? one : (n >= 2 && n <= 4) ? few : many;
        }
    }

    // ------------------------------------------------------------------ barvy

    public static class Colors
    {
        /// <summary>Ladici palety: kazda je par odstinu, ktere k sobe sedi.</summary>
        public static readonly List<KeyValuePair<string, Tuple<string, string[]>>> Palettes = new List<KeyValuePair<string, Tuple<string, string[]>>>
        {
            P("zeme", "Zemitá", "#B2A78A", "#796D58", "#2E210B", "#685454", "#EED57A", "#EFEAE1"),
            P("technicka", "Technická šedá", "#2B3440", "#4A5868", "#7D8B99", "#B8C2CC", "#E3E7EB", "#E07B39"),
            P("nord", "Severská", "#2E3440", "#4C566A", "#5E81AC", "#88C0D0", "#D8DEE9", "#EBCB8B"),
            P("terakota", "Terakota", "#3D405B", "#81B29A", "#F2CC8F", "#E07A5F", "#F4F1DE", "#6B705C"),
        };

        static KeyValuePair<string, Tuple<string, string[]>> P(string key, string title, params string[] colors)
        {
            return new KeyValuePair<string, Tuple<string, string[]>>(key, Tuple.Create(title, colors));
        }

        public static string[] PaletteColors(string key)
        {
            foreach (var p in Palettes) if (p.Key == key) return p.Value.Item2;
            return Palettes[0].Value.Item2;
        }

        public static string PaletteTitle(string key)
        {
            foreach (var p in Palettes) if (p.Key == key) return p.Value.Item1;
            return key;
        }

        public static bool IsHex(string h)
        {
            if (h == null || h.Length != 7 || h[0] != '#') return false;
            for (int i = 1; i < 7; i++) if (!Uri.IsHexDigit(h[i])) return false;
            return true;
        }

        public static int[] HexToRgb(string h)
        {
            return new[] { Convert.ToInt32(h.Substring(1, 2), 16), Convert.ToInt32(h.Substring(3, 2), 16), Convert.ToInt32(h.Substring(5, 2), 16) };
        }

        public static string RgbToHex(int r, int g, int b)
        {
            return "#" + r.ToString("X2") + g.ToString("X2") + b.ToString("X2");
        }

        /// <summary>Hodnoty materialu pro SolidWorks: R, G, B, ambient, diffuse, specular, shininess, transparency, emission.</summary>
        public static double[] MaterialValues(int[] rgb)
        {
            return new double[] { rgb[0] / 255.0, rgb[1] / 255.0, rgb[2] / 255.0, 1, 1, .5, .4, 0, 0 };
        }

        public static int[] RgbOf(double[] values)
        {
            return new[] { (int)Math.Round(values[0] * 255), (int)Math.Round(values[1] * 255), (int)Math.Round(values[2] * 255) };
        }

        /// <summary>n barev: zamichane a cyklene, sousedni skupiny se lisi.</summary>
        public static List<int[]> Cycle(IList<string> hex, int n, Random rnd)
        {
            var list = hex.Select(HexToRgb).ToList();
            for (int i = list.Count - 1; i > 0; i--) { int j = rnd.Next(i + 1); var t = list[i]; list[i] = list[j]; list[j] = t; }
            var outp = new List<int[]>();
            for (int i = 0; i < n; i++) outp.Add(list[i % list.Count]);
            return outp;
        }

        // ---- OKLab (stejne jako scaleColors v index.html) ----

        static double ToLin(double c) { c /= 255; return c <= .04045 ? c / 12.92 : Math.Pow((c + .055) / 1.055, 2.4); }

        static int ToSrgb(double c)
        {
            double v = c <= .0031308 ? 12.92 * c : 1.055 * Math.Pow(c, 1 / 2.4) - .055;
            return (int)Math.Round(255 * Math.Min(1, Math.Max(0, v)), MidpointRounding.AwayFromZero);
        }

        static double Cbrt(double x) { return x < 0 ? -Math.Pow(-x, 1 / 3.0) : Math.Pow(x, 1 / 3.0); }

        public static double[] HexToLab(string h)
        {
            var rgb = HexToRgb(h);
            double r = ToLin(rgb[0]), g = ToLin(rgb[1]), b = ToLin(rgb[2]);
            double l = Cbrt(.4122214708 * r + .5363325363 * g + .0514459929 * b);
            double m = Cbrt(.2119034982 * r + .6806995451 * g + .1073969566 * b);
            double s = Cbrt(.0883024619 * r + .2817188376 * g + .6299787005 * b);
            return new[] { .2104542553 * l + .7936177850 * m - .0040720468 * s, 1.9779984951 * l - 2.4285922050 * m + .4505937099 * s,
                           .0259040371 * l + .7827717662 * m - .8086757660 * s };
        }

        public static string LabToHex(double[] lab)
        {
            double L = lab[0], A = lab[1], B = lab[2];
            double l = Math.Pow(L + .3963377774 * A + .2158037573 * B, 3);
            double m = Math.Pow(L - .1055613458 * A - .0638541728 * B, 3);
            double s = Math.Pow(L - .0894841775 * A - 1.2914855480 * B, 3);
            return RgbToHex(ToSrgb(4.0767416621 * l - 3.3077115913 * m + .2309699292 * s),
                            ToSrgb(-1.2684380046 * l + 2.6097574011 * m - .3413193965 * s),
                            ToSrgb(-.0041960863 * l - .7034186147 * m + 1.7076147010 * s));
        }

        /// <summary>Barva uprostred dvou barev (v OKLab), pro pridani kotvy doprostred prechodu.</summary>
        public static string Mid(string a, string b)
        {
            var x = HexToLab(a); var y = HexToLab(b);
            return LabToHex(new[] { (x[0] + y[0]) / 2, (x[1] + y[1]) / 2, (x[2] + y[2]) / 2 });
        }
    }

    /// <summary>Skala barev: prechod pres kotevni barvy v OKLab (plynuly, bez sedeho stredu).</summary>
    public class ColorScale
    {
        public const int MaxAnchors = 8;
        public List<string> Anchors = new List<string>();
        public int Count = 6;    // pocet odstinu 3..16
        public int Spread = 0;   // rozptyl svetlosti 0..30 %
        public int Sat = 100;    // sytost 30..130 %

        /// <summary>Predvolba jako skala: kotvy = barvy palety, pocet = jejich pocet, takze nahled je presne ta paleta.</summary>
        public static ColorScale FromPreset(string[] colors)
        {
            return new ColorScale { Anchors = colors.ToList(), Count = colors.Length, Spread = 0, Sat = 100 };
        }

        public ColorScale Clone()
        {
            return new ColorScale { Anchors = Anchors.ToList(), Count = Count, Spread = Spread, Sat = Sat };
        }

        public bool IsValid()
        {
            return Anchors != null && Anchors.Count >= 2 && Anchors.Count <= MaxAnchors && Anchors.All(Colors.IsHex)
                && Count >= 1 && Count <= 64 && Spread >= 0 && Spread <= 100 && Sat >= 0 && Sat <= 300;
        }

        /// <summary>Count barev rovnomerne po prechodu; sytost se nasobi, svetlost se strida 0 / + / -.</summary>
        public List<string> Generate()
        {
            var labs = Anchors.Select(Colors.HexToLab).ToList();
            int n = labs.Count - 1;
            var outp = new List<string>();
            int[] shift = { 0, 1, -1 };
            for (int i = 0; i < Count; i++)
            {
                double t = Count == 1 ? 0 : (double)i / (Count - 1) * n;
                int k = Math.Min(n - 1, (int)Math.Floor(t));
                double f = t - k;
                double[] lab = new double[3];
                for (int j = 0; j < 3; j++) lab[j] = labs[k][j] + (labs[k + 1][j] - labs[k][j]) * f;
                double L = Math.Min(.97, Math.Max(.05, lab[0] + shift[i % 3] * Spread / 100.0));
                outp.Add(Colors.LabToHex(new[] { L, lab[1] * Sat / 100.0, lab[2] * Sat / 100.0 }));
            }
            return outp;
        }

        /// <summary>Text pro ulozeni: "#A,#B,...|count|spread|sat".</summary>
        public string Serialize()
        {
            return string.Join(",", Anchors) + "|" + Count + "|" + Spread + "|" + Sat;
        }

        public static ColorScale Parse(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            var p = s.Split('|');
            if (p.Length != 4) return null;
            try
            {
                var sc = new ColorScale
                {
                    Anchors = p[0].Split(',').ToList(),
                    Count = int.Parse(p[1], CultureInfo.InvariantCulture),
                    Spread = int.Parse(p[2], CultureInfo.InvariantCulture),
                    Sat = int.Parse(p[3], CultureInfo.InvariantCulture)
                };
                return sc.IsValid() ? sc : null;
            }
            catch { return null; }
        }
    }

    // ------------------------------------------------------------------ skupiny pro barveni

    public class PartInfo
    {
        public string Id, File, Config, Top;
        public bool Instance; // instance pole nebo zrcadleni
    }

    public static class Grouping
    {
        /// <summary>Soucasti -> skupiny se stejnou barvou (port _group z automations.py).</summary>
        public static List<List<string>> GroupParts(IList<PartInfo> parts, bool partLevel, bool patterns, bool sameParts,
            bool bySubasm, ISet<string> mirrorFiles)
        {
            if (partLevel) { sameParts = true; bySubasm = false; } // jeden soubor dilu muze mit jen jednu barvu
            var patterned = new HashSet<string>();
            foreach (var p in parts)
            {
                if ((patterns && p.Instance) || mirrorFiles.Contains(p.File)) patterned.Add(p.File + "|" + p.Config);
            }
            var groups = new Dictionary<string, List<string>>();
            var order = new List<string>();
            foreach (var p in parts)
            {
                string key;
                if (bySubasm && p.Top != p.Id) key = "sub|" + p.Top;
                else if (sameParts || patterned.Contains(p.File + "|" + p.Config)) key = "file|" + p.File + "|" + p.Config;
                else key = "comp|" + p.Id;
                List<string> g;
                if (!groups.TryGetValue(key, out g)) { g = new List<string>(); groups[key] = g; order.Add(key); }
                g.Add(p.Id);
            }
            return order.Select(k => groups[k]).ToList();
        }

        /// <summary>Klic pro shodna telesa: objem, povrch a pocet ploch zaokrouhlene (instance pole a zrcadleni je maji stejne).</summary>
        public static string BodyKey(double volume, double area, int faces)
        {
            return Math.Round(volume * 1e9, 1).ToString(CultureInfo.InvariantCulture) + "|" +
                   Math.Round(area * 1e6, 2).ToString(CultureInfo.InvariantCulture) + "|" + faces;
        }

        /// <summary>bodies = (id, objem m3, povrch m2, pocet ploch) -> skupiny id v poradi prvniho vyskytu.</summary>
        public static List<List<string>> GroupBodies(IList<Tuple<string, double, double, int>> bodies, bool same)
        {
            var groups = new Dictionary<string, List<string>>();
            var order = new List<string>();
            foreach (var b in bodies)
            {
                string key = same ? "same|" + BodyKey(b.Item2, b.Item3, b.Item4) : "body|" + b.Item1;
                List<string> g;
                if (!groups.TryGetValue(key, out g)) { g = new List<string>(); groups[key] = g; order.Add(key); }
                g.Add(b.Item1);
            }
            return order.Select(k => groups[k]).ToList();
        }
    }

    // ------------------------------------------------------------------ nastroje

    public static class ToolsLogic
    {
        /// <summary>docs = (nazev, cesta); vrati (zavrit, preskocit (nazev, duvod)).</summary>
        public static void ClosePlan(IList<Tuple<string, string>> docs, string active, IEnumerable<string> referenced, bool closeRefs,
            out List<string> close, out List<Tuple<string, string>> skip)
        {
            close = new List<string>();
            skip = new List<Tuple<string, string>>();
            var refs = new HashSet<string>(referenced.Where(r => r != null).Select(r => r.ToLowerInvariant()));
            foreach (var d in docs)
            {
                if (d.Item1 == active) continue;
                if (!closeRefs && !string.IsNullOrEmpty(d.Item2) && refs.Contains(d.Item2.ToLowerInvariant()))
                    skip.Add(Tuple.Create(d.Item1, "používá ho aktivní sestava"));
                else close.Add(d.Item1);
            }
        }

        /// <summary>Litry = plocha x vrstvy / vyteznost x (1 + rezerva); nadoby zaokrouhlene nahoru.</summary>
        public static void PaintEstimate(double areaM2, double coverage, double layers, double reservePct, double canL,
            out double liters, out int cans)
        {
            if (coverage <= 0 || canL <= 0) throw new UserError("Výtěžnost i velikost nádoby musí být kladné.");
            liters = areaM2 * layers / coverage * (1 + reservePct / 100);
            cans = liters > 0 ? (int)Math.Ceiling(liters / canL - 1e-9) : 0;
        }

        /// <summary>Valcova plocha s normalou dovnitr (dira, ne cep) a prumerem pod limitem.</summary>
        public static bool IsSmallHole(bool isCylinder, bool inward, double diameterM, double limitMm)
        {
            return limitMm > 0 && isCylinder && inward && diameterM * 1000 < limitMm;
        }
    }

}
