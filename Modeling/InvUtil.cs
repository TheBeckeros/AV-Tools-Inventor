using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Inv = Inventor;
namespace AvInv.Modeling
{
    internal static class InvUtil
    {
        public static Inv.Document ModelDoc(Inv.Application app)
        {
            var d = app?.ActiveDocument as Inv.Document;
            if (d == null || (d.DocumentType != Inv.DocumentTypeEnum.kPartDocumentObject && d.DocumentType != Inv.DocumentTypeEnum.kAssemblyDocumentObject))
                throw new UserError("Otevři díl nebo sestavu.");
            return d;
        }

        public static bool Same(object a, object b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a == null || b == null) return false;
            if (!Marshal.IsComObject(a) || !Marshal.IsComObject(b)) return a.Equals(b);
            IntPtr pa = Marshal.GetIUnknownForObject(a), pb = Marshal.GetIUnknownForObject(b);
            try { return pa == pb; }
            finally { Marshal.Release(pa); Marshal.Release(pb); }
        }

        public static List<object> Items(object collection)
        {
            var result = new List<object>();
            if (collection is IEnumerable list) foreach (object o in list) result.Add(o);
            return result;
        }

        public static List<object> Selection(Inv.Document doc) => Items(doc.SelectSet);

        public static Inv.ComponentOccurrence Occurrence(object item)
        {
            if (item is Inv.ComponentOccurrence occurrence) return occurrence;
            try { return (Inv.ComponentOccurrence)((dynamic)item).ContainingOccurrence; }
            catch { return null; }
        }

        public static IEnumerable<Inv.ComponentOccurrence> Leaves(object collection, bool includeHidden = true)
        {
            foreach (object item in Items(collection))
            {
                if (!(item is Inv.ComponentOccurrence occurrence)) continue;
                if (occurrence.Suppressed || (!includeHidden && !occurrence.Visible)) continue;
                if (occurrence.DefinitionDocumentType == Inv.DocumentTypeEnum.kAssemblyDocumentObject)
                {
                    foreach (var child in Leaves(occurrence.SubOccurrences, includeHidden)) yield return child;
                }
                else if (occurrence.DefinitionDocumentType == Inv.DocumentTypeEnum.kPartDocumentObject)
                    yield return occurrence;
            }
        }

        public static string Path(Inv.ComponentOccurrence o)
        {
            var chain = Items(o.OccurrencePath).Cast<Inv.ComponentOccurrence>().Select(c => c.Name).ToList();
            return chain.Count > 0 ? string.Join("/", chain) : o.Name;
        }

        public static T Change<T>(Inv.Application app, Inv.Document doc, string caption, Func<T> operation)
        {
            if (!doc.IsModifiable) throw new UserError("Dokument nelze upravovat.");
            var transaction = app.TransactionManager.StartTransaction((Inv._Document)doc, caption);
            try { T result = operation(); transaction.End(); return result; }
            catch { transaction.Abort(); throw; }
        }

        public static void Redraw(Inv.Application app) => app.ActiveView?.Update();
    }
}

namespace AvInv
{
    public sealed class ModelPane : Modeling.Pane
    {
        public ModelPane(dynamic app) : base((Inv.Application)app) {}
    }
}
