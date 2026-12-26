// PORTED_CLASS: Extensions.RawNodeDeepCopy
using System;
using System.Collections;
using System.Collections.Generic;

namespace Extensions
{
    public static class RawNodeDeepCopy
    {
        // PORTED_RVA: 0x609af9c
        public static IDictionary<string, object> Copy(IDictionary<string, object> node)
        {
            if (node == null || node.Count == 0)
            {
                return new Dictionary<string, object>(0, StringComparer.OrdinalIgnoreCase);
            }

            Dictionary<string, object> result = new Dictionary<string, object>(node.Count, StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, object> kvp in node)
            {
                result[kvp.Key] = CopyValue(kvp.Value);
            }
            return result;
        }

        // PORTED_RVA: 0x609b46c
        private static object CopyValue(object value)
        {
            while (true)
            {
                if (value == null)
                {
                    return null;
                }

                if (value is IDictionary<string, object> dict)
                {
                    return Copy(dict);
                }

                if (value is IList<object> list)
                {
                    List<object> copy = new List<object>(list.Count);
                    foreach (object item in list)
                    {
                        copy.Add(CopyValue(item));
                    }
                    return copy;
                }

                if (value is IList nonGenericList)
                {
                    List<object> copy = new List<object>(nonGenericList.Count);
                    foreach (object item in nonGenericList)
                    {
                        copy.Add(CopyValue(item));
                    }
                    return copy;
                }

                if (value is ICustomValue customValue)
                {
                    value = customValue.GetInsideData();
                    continue;
                }

                return value;
            }
        }
    }
}
