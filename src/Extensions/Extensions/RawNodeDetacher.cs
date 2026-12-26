// PORTED_CLASS: Extensions.RawNodeDetacher
using System;
using System.Collections;
using System.Collections.Generic;

namespace Extensions
{
    public static class RawNodeDetacher
    {
        // PORTED_RVA: 0x609bc1c
        public static IDictionary<string, object> DetachRawNode(IDictionary<string, object> node)
        {
            if (node == null || node == EmptyRaw.Default)
            {
                return EmptyRaw.Default;
            }

            if (!RawNodeMaterializationSettings.EnableDetachAndSnapshot)
            {
                return node;
            }

            if (node.Count == 0)
            {
                return new Dictionary<string, object>(0, StringComparer.OrdinalIgnoreCase);
            }

            Dictionary<string, object> result = new Dictionary<string, object>(node.Count, StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, object> kvp in node)
            {
                result[kvp.Key] = DetachRawValue(kvp.Value);
            }
            return result;
        }

        // PORTED_RVA: 0x609c1d8
        public static object DetachRawValue(object value)
        {
            if (value == null || !RawNodeMaterializationSettings.EnableDetachAndSnapshot)
            {
                return value;
            }

            if (value is ICustomValue customValue)
            {
                return customValue.GetInsideData();
            }

            if (value is IDictionary<string, object> dict)
            {
                return DetachRawNode(dict);
            }

            if (value is IList<object> list)
            {
                if (list.Count == 0)
                {
                    return new List<object>(0);
                }

                List<object> copy = new List<object>(list.Count);
                foreach (object item in list)
                {
                    copy.Add(DetachRawValue(item));
                }
                return copy;
            }

            if (value is IList nonGenericList)
            {
                if (nonGenericList.Count == 0)
                {
                    return new List<object>(0);
                }

                List<object> copy = new List<object>(nonGenericList.Count);
                foreach (object item in nonGenericList)
                {
                    copy.Add(DetachRawValue(item));
                }
                return copy;
            }

            return value;
        }
    }
}
