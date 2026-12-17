// Rezimy na pozadi (port z jobs.py): bezi, dokud je uzivatel nevypne. Sleduji vyber v SolidWorks casovacem
// na hlavnim vlakne SolidWorks (doplnek bezi primo v procesu SW, takze je to rychle a bez COM mezi procesy).
// Najednou bezi nejvys jeden rezim.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Inv = Inventor;


namespace AvInv.Modeling
{
    public abstract class Job : IDisposable
    {
        public abstract string Title { get; }
        public bool Running { get; private set; }
        public int Count { get; protected set; }
        public string Message { get; protected set; }
        public bool IsError { get; private set; }
        public event Action Changed;

        protected Inv.Application Sw;
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        bool inTick;

        protected Job(int intervalMs)
        {
            timer.Interval = intervalMs;
            timer.Tick += (s, e) => Tick();
        }

        public void Start(Inv.Application sw)
        {
            Sw = sw;
            Count = 0;
            IsError = false;
            try
            {
                Begin();
                Running = true;
                timer.Start();
            }
            catch (Exception ex) { Fail(ex); }
            Raise();
        }

        public void Stop(string msg = null)
        {
            timer.Stop();
            if (!Running && msg == null) return;
            Running = false;
            Message = msg ?? "Vypnuto.";
            Raise();
        }

        public int TickCount {get;private set;}
        void Tick()
        {
            if (inTick || !Running) return;
            TickCount++; inTick = true;
            try
            {
                string end = Step();
                if (end != null) Stop(end);
            }
            catch (Exception ex) { timer.Stop(); Running = false; Fail(ex); Raise(); }
            finally { inTick = false; }
        }

        void Fail(Exception ex)
        {
            IsError = true;
            Message = ex is UserError ? ex.Message : ex.GetType().Name + ": " + ex.Message;
        }

        protected void Say(string msg) { Message = msg; Raise(); }

        protected void Add(int n, string msg)
        {
            Count += n;
            if (msg != null) Message = msg;
            Raise();
        }

        protected void Raise()
        {
            var h = Changed;
            if (h != null) h();
        }

        public void Dispose() { Stop(); timer.Dispose(); }
        protected abstract void Begin();

        /// <summary>Jedno kolo. Vrati text = rezim konci s touto hlaskou.</summary>
        protected abstract string Step();
    }

    public static class JobHost
    {
        public static Job Current { get; private set; }

        public static void Start(Job job, Inv.Application sw)
        {
            if (Current != null && Current != job && Current.Running) Current.Stop("Vypnuto, spustil se " + job.Title.ToLowerInvariant() + ".");
            Current = job;
            job.Start(sw);
        }

        public static void StopAll()
        {
            if (Current != null && Current.Running) Current.Stop();
        }
    }


    public class BrushJob : Job
    {
        public readonly BrushOpts Opts;
        Inv.Document doc;

        public BrushJob(BrushOpts opts) : base(180) { Opts = opts; }
        public override string Title => "Chytrý štětec";
        protected override void Begin()
        {
            doc = InvUtil.ModelDoc(Sw);
            doc.SelectSet.Clear();
            Message = "Klikej na prvky v Inventoru.";
        }

        protected override string Step()
        {
            if (!InvUtil.Same(doc, Sw.ActiveDocument)) return "Aktivní dokument se změnil, štětec se vypnul.";
            var items = InvUtil.Selection(doc);
            if (items.Count == 0) return null;
            int painted = 0;
            try
            {
                if (Opts.Target == "face")
                {
                    foreach (object item in items)
                    {
                        if (item is Inv.FaceProxy proxy)
                        {
                            if (Opts.FaceLevel == "asm")
                                InvUtil.Change(Sw, doc, "AV Barva plochy sestavy", () => { ColorFeatures.SetAssemblyFace(Sw, (Inv.AssemblyDocument)doc, proxy, Opts.Color); return true; });
                            else
                            {
                                var part = (Inv.Document)proxy.ContainingOccurrence.Definition.Document;
                                InvUtil.Change(Sw, part, "AV Barva plochy dílu", () => { proxy.NativeObject.Appearance = ColorFeatures.Appearance(Sw, part, Opts.Color); return true; });
                            }
                            painted++;
                        }
                        else if (item is Inv.Face face && doc is Inv.PartDocument)
                        {
                            InvUtil.Change(Sw, doc, "AV Barva plochy", () => { face.Appearance = ColorFeatures.Appearance(Sw, doc, Opts.Color); return true; });
                            painted++;
                        }
                    }
                }
                else if (doc is Inv.PartDocument part)
                {
                    if (Opts.Target == "component") Say("Cíl Díl v sestavě potřebuje sestavu.");
                    else
                    {
                        InvUtil.Change(Sw, doc, "AV Barva dílu", () => { ColorFeatures.SetPart(Sw, part, Opts.Color); return true; });
                        painted++;
                    }
                }
                else
                {
                    var occurrences = items.Select(InvUtil.Occurrence).Where(o => o != null).GroupBy(InvUtil.Path).Select(g => g.First()).ToList();
                    foreach (var o in occurrences)
                    {
                        if (Opts.Target == "component")
                            InvUtil.Change(Sw, doc, "AV Barva součásti", () => { o.Appearance = ColorFeatures.Appearance(Sw, doc, Opts.Color); return true; });
                        else
                        {
                            if (!(o.Definition.Document is Inv.PartDocument p)) continue;
                            InvUtil.Change(Sw, (Inv.Document)p, "AV Barva dílu", () => { ColorFeatures.SetPart(Sw, p, Opts.Color); return true; });
                            o.AppearanceSourceType = Inv.AppearanceSourceTypeEnum.kPartAppearance;
                        }
                        painted++;
                    }
                }
                if (painted > 0) Add(painted, "Obarveno " + painted + "×.");
                else Say("Vyber prvek odpovídající cíli štětce.");
            }
            finally { doc.SelectSet.Clear(); InvUtil.Redraw(Sw); }
            return null;
        }
    }

}
