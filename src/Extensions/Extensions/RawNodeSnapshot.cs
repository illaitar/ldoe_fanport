// PORTED_CLASS: Extensions.RawNodeSnapshot
using System;
using System.Collections.Generic;

namespace Extensions
{
    public static class RawNodeSnapshot
    {
        // PORTED_RVA: 0x60adbb8
        public static KeyValuePair<string, object>[] Snapshot(IDictionary<string, object> node)
        {
            if (node == null || node.Count == 0)
            {
                return Array.Empty<KeyValuePair<string, object>>();
            }

            KeyValuePair<string, object>[] result = new KeyValuePair<string, object>[node.Count];
            int index = 0;
            if (RawNodeMaterializationSettings.EnableDetachAndSnapshot)
            {
                foreach (KeyValuePair<string, object> kvp in node)
                {
                    result[index++] = new KeyValuePair<string, object>(kvp.Key, RawNodeDetacher.DetachRawValue(kvp.Value));
                }
            }
            else
            {
                foreach (KeyValuePair<string, object> kvp in node)
                {
                    result[index++] = new KeyValuePair<string, object>(kvp.Key, kvp.Value);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x60ae2a4
        public static IDictionary<string, object> BuildReadOnlyDictionary(KeyValuePair<string, object>[] entries)
        {
            if (entries == null || entries.Length == 0)
            {
                return EmptyRaw.Default;
            }

            Dictionary<string, object> result = new Dictionary<string, object>(entries.Length, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < entries.Length; i++)
            {
                result[entries[i].Key] = entries[i].Value;
            }
            return result;
        }

        // PORTED_RVA: 0x60ae46c
        public static Dictionary<string, object> BuildMutableDictionary(KeyValuePair<string, object>[] entries, int extraCapacity = 0)
        {
            int capacity = (entries != null ? entries.Length : 0) + extraCapacity;
            Dictionary<string, object> result = capacity > 0
                ? new Dictionary<string, object>(capacity, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            if (entries != null)
            {
                for (int i = 0; i < entries.Length; i++)
                {
                    result[entries[i].Key] = entries[i].Value;
                }
            }

            return result;
        }
    }
}
