using System;
using System.Collections.Generic;
using Client.Models.References;

namespace LdoeCustom.Overrides
{
    internal static class ReferenceDictHelpers
    {
        public static IDictionary<string, object> MaterializeSectionShallow(
            IDictionary<string, object> repositories,
            string key)
        {
            if (!repositories.TryGetValue(key, out object raw) || raw == null)
            {
                return null;
            }
            if (raw is ILazyDiskSection existingLazy)
            {
                return existingLazy;
            }
            if (raw is ILazySingleRootNode singleRoot &&
                key != "daily_login" && key != "rfm_offers")
            {
                ILazyDiskSection lazySec = singleRoot.CreateDiskLazySection();
                if (lazySec != null)
                {
                    repositories[key] = lazySec;
                    return lazySec;
                }
            }
            if (raw is ILazyRepositoryNode lazyNode)
            {
                raw = lazyNode.Materialize();
            }
            if (raw is Func<IDictionary<string, object>> loader)
            {
                raw = loader();
            }
            if (raw is IDictionary<string, object> src)
            {
                Dictionary<string, object> copy =
                    new Dictionary<string, object>(src.Count, StringComparer.Ordinal);
                foreach (KeyValuePair<string, object> kvp in src)
                {
                    copy[kvp.Key] = kvp.Value;
                }
                repositories[key] = copy;
                return copy;
            }
            return null;
        }

        public static Dictionary<string, object> MaterializeMutableEntry(
            IDictionary<string, object> section,
            string entryKey)
        {
            if (section == null || !section.TryGetValue(entryKey, out object raw) || raw == null)
            {
                return null;
            }
            if (CloneValue(raw) is Dictionary<string, object> copy)
            {
                section[entryKey] = copy;
                return copy;
            }
            return null;
        }

        public static Dictionary<string, object> MaterializeSection(
            IDictionary<string, object> repositories,
            string key)
        {
            if (!repositories.TryGetValue(key, out object raw) || raw == null)
            {
                return null;
            }
            if (raw is ILazyRepositoryNode lazyNode)
            {
                raw = lazyNode.Materialize();
            }
            if (raw is Func<IDictionary<string, object>> loader)
            {
                raw = loader();
            }
            if (raw is IDictionary<string, object> src)
            {
                Dictionary<string, object> copy = CloneDict(src);
                repositories[key] = copy;
                return copy;
            }
            return null;
        }

        public static Dictionary<string, object> CloneDict(IDictionary<string, object> src)
        {
            Dictionary<string, object> dst =
                new Dictionary<string, object>(src.Count, StringComparer.Ordinal);
            foreach (KeyValuePair<string, object> kvp in src)
            {
                dst[kvp.Key] = CloneValue(kvp.Value);
            }
            return dst;
        }

        public static object CloneValue(object val)
        {
            if (val == null)
            {
                return null;
            }
            if (val is ILazyRepositoryNode lazy)
            {
                val = lazy.Materialize();
            }
            if (val is Func<IDictionary<string, object>> loader)
            {
                val = loader();
            }
            if (val is IDictionary<string, object> dict)
            {
                return CloneDict(dict);
            }
            if (val is IList<object> list)
            {
                List<object> copy = new List<object>(list.Count);
                for (int i = 0; i < list.Count; i++)
                {
                    copy.Add(CloneValue(list[i]));
                }
                return copy;
            }
            return val;
        }

        public static Dictionary<string, object> MakeDict(params object[] pairs)
        {
            Dictionary<string, object> d =
                new Dictionary<string, object>(pairs.Length / 2, StringComparer.Ordinal);
            for (int i = 0; i + 1 < pairs.Length; i += 2)
            {
                d[(string)pairs[i]] = pairs[i + 1];
            }
            return d;
        }
    }
}
