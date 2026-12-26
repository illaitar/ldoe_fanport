// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.RawNode
using System.Collections;
using System.Collections.Generic;

namespace LocalPackages.Producer.Common.Descriptions
{
    internal static class RawNode
    {
        // PORTED_RVA: 0x44d5d2c
        public static IEnumerable<object> EnumerateList(object rawList)
        {
            if (!(rawList is IEnumerable enumerable) || rawList is string)
            {
                yield break;
            }

            foreach (object item in enumerable)
            {
                yield return item;
            }
        }

        // PORTED_RVA: 0x44d5ff8
        public static IDictionary<string, object> ToObjectMap(object rawMap)
        {
            if (rawMap is IDictionary<string, object> typed)
            {
                return typed;
            }

            if (!(rawMap is IDictionary dictionary))
            {
                return null;
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            foreach (DictionaryEntry entry in dictionary)
            {
                string key = entry.Key?.ToString();
                if (!string.IsNullOrEmpty(key))
                {
                    result[key] = entry.Value;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x44d6c58
        public static IList<object> ToObjectList(object rawList)
        {
            if (rawList is IList<object> list)
            {
                return list;
            }

            List<object> result = new List<object>();
            foreach (object item in EnumerateList(rawList))
            {
                result.Add(item);
            }

            return result;
        }
    }
}
