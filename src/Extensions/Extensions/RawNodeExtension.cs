// PORTED_CLASS: Extensions.RawNodeExtension
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Extensions
{
    public static class RawNodeExtension
    {
        // PORTED_RVA: 0x609c894
        public static Vector4 GetVector4(this IDictionary<string, object> node, string key, Vector4 defaultValue = default)
        {
            List<float> list = node.GetFloatList(key);
            if (list.Count > 0)
            {
                return list.GetVector4();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x609cdfc
        public static Vector4 GetVector4(this List<float> node)
        {
            return new Vector4(node[0], node[1], node[2], node[3]);
        }

        // PORTED_RVA: 0x609ceb0
        public static List<Vector2> GetVector2List(this IDictionary<string, object> node, string key)
        {
            IList<object> objects = node.GetObjectList(key);
            List<Vector2> result = new List<Vector2>(objects.Count);
            for (int i = 0; i < objects.Count; i++)
            {
                result.Add(objects.GetFloatList(i).GetVector2());
            }
            return result;
        }

        // PORTED_RVA: 0x609d778
        public static List<Vector2Int> GetVector2IntList(this IDictionary<string, object> node, string key)
        {
            IList<object> objects = node.GetObjectList(key);
            List<Vector2Int> result = new List<Vector2Int>(objects.Count);
            for (int i = 0; i < objects.Count; i++)
            {
                result.Add(objects.GetIntList(i).GetVector2Int());
            }
            return result;
        }

        // PORTED_RVA: 0x609df18
        public static List<Vector3> GetVector3List(this IDictionary<string, object> node, string key)
        {
            IList<object> objects = node.GetObjectList(key);
            List<Vector3> result = new List<Vector3>(objects.Count);
            for (int i = 0; i < objects.Count; i++)
            {
                result.Add(objects.GetFloatList(i).GetVector3());
            }
            return result;
        }

        // PORTED_RVA: 0x609e1a8
        public static HashSet<Vector3> GetVector3HashSet(this IDictionary<string, object> node, string key)
        {
            IList<object> objects = node.GetObjectList(key);
            HashSet<Vector3> result = new HashSet<Vector3>();
            for (int i = 0; i < objects.Count; i++)
            {
                result.Add(objects.GetFloatList(i).GetVector3());
            }
            return result;
        }

        // PORTED_RVA: 0x609e2f0
        public static List<Vector3> GetVector3List(this IList<object> objects)
        {
            List<Vector3> result = new List<Vector3>(objects.Count);
            for (int i = 0; i < objects.Count; i++)
            {
                result.Add(objects.GetFloatList(i).GetVector3());
            }
            return result;
        }

        // PORTED_RVA: 0x609e4d8
        public static List<Vector4> GetVector4List(this IDictionary<string, object> node, string key)
        {
            IList<object> objects = node.GetObjectList(key);
            List<Vector4> result = new List<Vector4>(objects.Count);
            for (int i = 0; i < objects.Count; i++)
            {
                result.Add(objects.GetFloatList(i).GetVector4());
            }
            return result;
        }

        // PORTED_RVA: 0x609e6c8
        public static Vector3 GetVector3(this IDictionary<string, object> node, string key, Vector3 defaultValue = default)
        {
            List<float> list = node.GetFloatList(key);
            if (list.Count > 0)
            {
                return list.GetVector3();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x609e114
        public static Vector3 GetVector3(this List<float> node)
        {
            return new Vector3(node[0], node[1], node[2]);
        }

        // PORTED_RVA: 0x609e75c
        public static Vector2 GetVector2(this IDictionary<string, object> node, string key, Vector2 defaultValue = default)
        {
            List<float> list = node.GetFloatList(key);
            if (list.Count > 0)
            {
                return list.GetVector2();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x609d6fc
        public static Vector2 GetVector2(this List<float> node)
        {
            return new Vector2(node[0], node[1]);
        }

        // PORTED_RVA: 0x609e7dc
        public static Vector2Int GetVector2Int(this IDictionary<string, object> node, string key, Vector2Int defaultValue = default)
        {
            List<int> list = node.GetIntList(key);
            if (list.Count > 0)
            {
                return list.GetVector2Int();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x609dea4
        public static Vector2Int GetVector2Int(this List<int> node)
        {
            return new Vector2Int(node[0], node[1]);
        }

        // PORTED_RVA: 0x609ed24
        public static Color32 GetColor32(this IDictionary<string, object> node, string key, Color32 defaultValue = default)
        {
            List<byte> list = node.GetByteList(key);
            if (list.Count > 0)
            {
                return list.GetColor32();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x609f270
        public static Color32 GetColor32(this List<byte> node)
        {
            return new Color32(node[0], node[1], node[2], node.Count == 4 ? node[3] : byte.MaxValue);
        }

        // PORTED_RVA: 0x609f348
        public static List<Color32> GetColor32List(this IList<object> node)
        {
            List<Color32> result = new List<Color32>();
            foreach (object item in node)
            {
                List<byte> bytes = new List<byte>();
                foreach (object elem in (IEnumerable)item)
                {
                    bytes.Add(Convert.ToByte(elem, CultureInfo.InvariantCulture));
                }
                result.Add(bytes.GetColor32());
            }
            return result;
        }

        // PORTED_RVA: 0x609fa8c
        public static Color GetColor(this IDictionary<string, object> node, string key, Color defaultValue = default)
        {
            List<float> list = node.GetFloatList(key);
            if (list.Count > 0)
            {
                return list.GetColor();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x609fb2c
        public static Color GetColor(this List<float> node)
        {
            return new Color(node[0], node[1], node[2], node.Count == 4 ? node[3] : 1f);
        }

        // PORTED_RVA: 0x609fbfc
        public static List<Color> GetColorList(this IList<object> node)
        {
            List<Color> result = new List<Color>();
            foreach (object item in node)
            {
                List<float> floats = new List<float>();
                foreach (object elem in (IEnumerable)item)
                {
                    floats.Add(Convert.ToSingle(elem, CultureInfo.InvariantCulture));
                }
                result.Add(floats.GetColor());
            }
            return result;
        }

        // PORTED_RVA: 0x60a033c
        public static Color GetColorHex(this IDictionary<string, object> node, string key, Color defaultValue = default)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return defaultValue;
            }

            string hex = raw.ToString();
            if (hex.StartsWith("#"))
            {
                hex = hex.Substring(1);
            }

            Color32 color = default;
            if (hex.Length == 6)
            {
                if (byte.TryParse(hex.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out color.r) &&
                    byte.TryParse(hex.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out color.g) &&
                    byte.TryParse(hex.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out color.b))
                {
                    color.a = byte.MaxValue;
                    return color;
                }
            }

            if (hex.Length == 8)
            {
                if (byte.TryParse(hex.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out color.r) &&
                    byte.TryParse(hex.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out color.g) &&
                    byte.TryParse(hex.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out color.b) &&
                    byte.TryParse(hex.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out color.a))
                {
                    return color;
                }
            }

            return defaultValue;
        }

        // PORTED_RVA: 0x60a0750
        public static IDictionary<string, Vector3> ToVector3Dictionary(this IDictionary<string, object> node)
        {
            Dictionary<string, Vector3> result = new Dictionary<string, Vector3>();
            foreach (KeyValuePair<string, object> kvp in node)
            {
                List<float> list = node.GetFloatList(kvp.Key);
                result[kvp.Key] = new Vector3(list[0], list[1], list[2]);
            }
            return result;
        }

        // PORTED_RVA: 0x60a0afc
        public static Dictionary<string, Vector3> GetDictionaryStringVector3(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, Vector3>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, Vector3> result = new Dictionary<string, Vector3>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                result[kvp.Key] = dict.GetFloatList(kvp.Key).GetVector3();
            }
            return result;
        }

        // PORTED_RVA: 0x60a0f80
        public static Dictionary<string, List<Vector3>> GetDictionaryListVector3(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, List<Vector3>>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, List<Vector3>> result = new Dictionary<string, List<Vector3>>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                result[kvp.Key] = dict.GetVector3List(kvp.Key);
            }
            return result;
        }

        // PORTED_RVA: 0x60a13fc
        public static IDictionary<string, object> GetOrCreateNode(this IDictionary<string, object> node, string key, bool createChildNodeByKey = false)
        {
            if (node.TryGetValue(key, out object raw))
            {
                return (IDictionary<string, object>)raw;
            }

            Dictionary<string, object> created = new Dictionary<string, object>();
            if (createChildNodeByKey)
            {
                node[key] = created;
            }
            return created;
        }

        // PORTED_RVA: 0x60a15a4
        public static bool IsNode(this IDictionary<string, object> node, string key)
        {
            return node.TryGetValue(key, out object raw) && raw is IDictionary<string, object>;
        }

        // PORTED_RVA: 0x60a1680
        public static IDictionary<string, object> TryGetNode(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return EmptyRaw.Default;
            }

            if (raw is IDictionary<string, object> dict)
            {
                return dict;
            }

            if (TryMaterializeLazyNode(raw, out IDictionary<string, object> materialized))
            {
                TryPromoteMaterializedNode(node, key, materialized);
                return materialized;
            }

            return (IDictionary<string, object>)raw;
        }

        // PORTED_RVA: 0x60a1adc
        public static IDictionary<string, object> TryGetNode(this IDictionary<string, object> node, string key, IDictionary<string, object> defaultNode)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return defaultNode;
            }

            if (raw is IDictionary<string, object> dict)
            {
                return dict;
            }

            if (TryMaterializeLazyNode(raw, out IDictionary<string, object> materialized))
            {
                TryPromoteMaterializedNode(node, key, materialized);
                return materialized;
            }

            return (IDictionary<string, object>)raw;
        }

        // PORTED_RVA: 0x60a1808
        private static bool TryMaterializeLazyNode(object value, out IDictionary<string, object> materialized)
        {
            if (value is Func<IDictionary<string, object>> func)
            {
                materialized = func() ?? EmptyRaw.Default;
                return true;
            }

            if (value is ILazyRawNode lazy)
            {
                materialized = lazy.Materialize() ?? EmptyRaw.Default;
                return true;
            }

            materialized = null;
            return false;
        }

        // PORTED_RVA: 0x60a198c
        private static void TryPromoteMaterializedNode(IDictionary<string, object> node, string key, IDictionary<string, object> materialized)
        {
            try
            {
                node[key] = materialized;
            }
            catch (NotSupportedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        // PORTED_RVA: 0x60a1c1c
        public static Dictionary<string, string> TryGetDictionary(this IDictionary<string, object> node, string key)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            if (!node.TryGetValue(key, out object raw))
            {
                return result;
            }

            foreach (KeyValuePair<string, object> kvp in (IDictionary<string, object>)raw)
            {
                result.Add(kvp.Key, kvp.Value.ToString());
            }
            return result;
        }

        // PORTED_RVA: 0x60a202c
        public static IDictionary<string, string> TryGetDictionary(this IDictionary<string, object> node, string key, IDictionary<string, string> defaultValue)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return defaultValue;
            }

            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> kvp in (IDictionary<string, object>)raw)
            {
                result.Add(kvp.Key, kvp.Value.ToString());
            }
            return result;
        }

        // PORTED_RVA: 0x60a2440
        public static int GetAllEntriesHash(this IDictionary<string, object> dict)
        {
            int hash = 1;
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                hash ^= kvp.Key.GetHashCode() ^ GetEntireHashCode(kvp.Value);
            }
            return hash;
        }

        // PORTED_RVA: 0x60a272c
        private static int GetEntireHashCode(object value)
        {
            if (value is StringValueCustom ||
                value is LongValueCustom ||
                value is IntValueCustom ||
                value is DoubleValueCustom ||
                value is FloatValueCustom ||
                value is BoolValueCustom)
            {
                return ((ICustomValue)value).GetHash();
            }

            if (value is ArrayResultValue arrayResult)
            {
                int hash = 1;
                foreach (object item in arrayResult)
                {
                    hash ^= GetEntireHashCode(item);
                }
                return hash;
            }

            if (value is DictResultValue dictResult)
            {
                int hash = 1;
                foreach (KeyValuePair<string, object> kvp in dictResult)
                {
                    hash ^= kvp.Key.GetHashCode() ^ GetEntireHashCode(kvp.Value);
                }
                return hash;
            }

            if (value is string ||
                value is long ||
                value is int ||
                value is double ||
                value is float ||
                value is bool)
            {
                return value.GetHashCode();
            }

            if (value is IList<object> list)
            {
                int hash = 1;
                foreach (object item in list)
                {
                    hash ^= GetEntireHashCode(item);
                }
                return hash;
            }

            if (value is IDictionary<string, object> dict)
            {
                int hash = 1;
                foreach (KeyValuePair<string, object> kvp in dict)
                {
                    hash ^= kvp.Key.GetHashCode() ^ GetEntireHashCode(kvp.Value);
                }
                return hash;
            }

            return 1;
        }

        // PORTED_RVA: 0x60a308c
        public static IDictionary<string, object> TryGetNode(this IList<object> node, int id)
        {
            if (!node.Contains(id))
            {
                return new Dictionary<string, object>();
            }

            object raw = node[id];
            if (raw is IDictionary<string, object> dict)
            {
                return dict;
            }

            if (TryMaterializeLazyNode(raw, out IDictionary<string, object> materialized))
            {
                node[id] = materialized;
                return materialized;
            }

            return (IDictionary<string, object>)raw;
        }

        // PORTED_RVA: 0x60a33a8
        public static IDictionary<string, object> GetNode(this IDictionary<string, object> node, string key)
        {
            object raw = node[key];
            if (raw is IDictionary<string, object> dict)
            {
                return dict;
            }

            if (TryMaterializeLazyNode(raw, out IDictionary<string, object> materialized))
            {
                TryPromoteMaterializedNode(node, key, materialized);
                return materialized;
            }

            return (IDictionary<string, object>)raw;
        }

        // PORTED_RVA: 0x60a34bc
        public static IDictionary<string, object> GetNode(this IList<object> node, int id)
        {
            object raw = node[id];
            if (raw is IDictionary<string, object> dict)
            {
                return dict;
            }

            if (TryMaterializeLazyNode(raw, out IDictionary<string, object> materialized))
            {
                node[id] = materialized;
                return materialized;
            }

            return (IDictionary<string, object>)raw;
        }

        // PORTED_RVA: 0x60a36f0
        public static IList<object> GetArray(this IDictionary<string, object> node, string key)
        {
            return (IList<object>)node[key];
        }

        // PORTED_RVA: 0x60a37d0
        public static IList<object> GetArray(this IList<object> node, int id)
        {
            return (IList<object>)node[id];
        }

        // PORTED_RVA: 0x60a389c
        public static int GetInt(this IDictionary<string, object> node, string key, int defaultValue = 0)
        {
            if (node.TryGetValue(key, out object raw))
            {
                return Convert.ToInt32(raw, CultureInfo.InvariantCulture);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x60a39d4
        public static int GetInt(this IList<object> node, int id, int defaultValue = 0)
        {
            if (id >= 0 && id < node.Count)
            {
                return Convert.ToInt32(node[id], CultureInfo.InvariantCulture);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x60a3b80
        public static long GetLong(this IDictionary<string, object> node, string key, long defaultValue = 0L)
        {
            if (node.TryGetValue(key, out object raw))
            {
                return Convert.ToInt64(raw, CultureInfo.InvariantCulture);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x60a3cb8
        public static float GetFloat(this IDictionary<string, object> node, string key, float defaultValue = 0f)
        {
            if (node.TryGetValue(key, out object raw))
            {
                return Convert.ToSingle(raw, CultureInfo.InvariantCulture);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x60a3df0
        public static double GetDouble(this IDictionary<string, object> node, string key, double defaultValue = 0d)
        {
            if (node.TryGetValue(key, out object raw))
            {
                return Convert.ToDouble(raw, CultureInfo.InvariantCulture);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x60a3f28
        public static string GetString(this IDictionary<string, object> node, string key, string defaultValue = "")
        {
            if (node.TryGetValue(key, out object raw))
            {
                return raw != null ? raw.ToString() : string.Empty;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x68042f0
        // PORTED_RVA: 0x6803d20
        // PORTED_RVA: 0x69b0920
        public static T? AsEnum<T>(this string stringValue, T? defaultValue = default) where T : struct
        {
            if (string.IsNullOrEmpty(stringValue))
            {
                return defaultValue;
            }

            string pascal = SnakeToPascalCase(stringValue);
            if (Enum.TryParse<T>(pascal, true, out T parsed))
            {
                return parsed;
            }
            return null;

            static string SnakeToPascalCase(string snakeCase)
            {
                return Regex.Replace(
                    snakeCase.ToLowerInvariant(),
                    "(^|_)([a-z])",
                    match => match.Groups[2].Value.ToUpperInvariant()).Replace("_", "");
            }
        }

        // PORTED_RVA: 0x680629c
        public static T? GetEnum<T>(this IDictionary<string, object> node, string key, T? defaultValue = default) where T : struct
        {
            return node.GetString(key, "").AsEnum<T>(defaultValue);
        }

        // PORTED_RVA: 0x60a4020
        public static string GetString(this IDictionary<string, string> node, string key, string defaultValue = "")
        {
            if (node.TryGetValue(key, out string value))
            {
                return value ?? string.Empty;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x60a4104
        public static string AddToString(this IDictionary<string, object> node, string key, string addToString)
        {
            string result = node.GetString(key, "") + addToString;
            node[key] = result;
            return result;
        }

        // PORTED_RVA: 0x60a41f8
        public static string GetString(this IList<object> node, int id, string defaultValue = "")
        {
            if (id >= 0 && id < node.Count)
            {
                return node[id].ToString();
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x60a43fc
        public static bool GetBool(this IDictionary<string, object> node, string key, bool defaultValue = false)
        {
            if (node.TryGetValue(key, out object raw))
            {
                return Convert.ToBoolean(raw, CultureInfo.InvariantCulture);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x609e858
        public static List<int> GetIntList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<int>(0);
            }

            List<int> result = new List<int>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToInt32(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        // PORTED_RVA: 0x60a4534
        public static void GetIntHashSetInplace(this IDictionary<string, object> node, string key, HashSet<int> fillInplaceSet)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return;
            }

            foreach (object item in (IEnumerable)raw)
            {
                fillInplaceSet.Add(Convert.ToInt32(item, CultureInfo.InvariantCulture));
            }
        }

        // PORTED_RVA: 0x60a4950
        public static List<long> GetLongList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<long>(0);
            }

            List<long> result = new List<long>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToInt64(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        // PORTED_RVA: 0x609d968
        public static List<int> GetIntList(this IList<object> node, int id)
        {
            if (node.Count <= id)
            {
                return new List<int>(0);
            }

            object raw = node[id];
            List<int> result = new List<int>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToInt32(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        // PORTED_RVA: 0x609c934
        public static List<float> GetFloatList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<float>(0);
            }

            List<float> result = new List<float>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToSingle(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        // PORTED_RVA: 0x60a4e1c
        public static IDictionary<string, float> GetFloatDictionary(this IDictionary<string, object> node, string key)
        {
            IDictionary<string, object> subNode = node.TryGetNode(key);
            if (subNode.Count == 0)
            {
                return EmptyRaw<float>.Default;
            }

            Dictionary<string, float> result = new Dictionary<string, float>(subNode.Count);
            foreach (string subKey in subNode.Keys)
            {
                result.Add(subKey, subNode.GetFloat(subKey, 0f));
            }
            return result;
        }

        // PORTED_RVA: 0x609d1c4
        public static List<float> GetFloatList(this IList<object> node, int id)
        {
            if (node.Count <= id)
            {
                return new List<float>(0);
            }

            object raw = node[id];
            List<float> result = new List<float>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToSingle(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        // PORTED_RVA: 0x60a5344
        public static List<double> GetDoubleList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<double>(0);
            }

            List<double> result = new List<double>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToDouble(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        // PORTED_RVA: 0x60a5810
        public static bool IsStringList(this IDictionary<string, object> node, string key)
        {
            if (node == null || !node.TryGetValue(key, out object raw) || !(raw is IEnumerable enumerable))
            {
                return false;
            }

            foreach (object item in enumerable)
            {
                if (item != null && !(item is string))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x60a5b74
        public static List<string> GetStringList(this IDictionary<string, object> node, string key, List<string> defaultValue)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return defaultValue;
            }

            List<string> result = new List<string>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToString(item));
            }
            return result;
        }

        // PORTED_RVA: 0x60a5fd8
        public static List<string> GetStringList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<string>(0);
            }

            List<string> result = new List<string>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToString(item));
            }
            return result;
        }

        // PORTED_RVA: 0x60a646c
        public static List<string> GetUrls(this IDictionary<string, object> node, string listKey = "urls", string singleKey = "url")
        {
            List<string> list = node.GetStringList(listKey);
            if (list.Count == 0)
            {
                string single = node.GetString(singleKey, "");
                if (!string.IsNullOrEmpty(single))
                {
                    list.Add(single);
                }
            }
            return list;
        }

        // PORTED_RVA: 0x60a6580
        public static List<string> GetStringList(this IList<object> node, int id)
        {
            if (node.Count <= id)
            {
                return new List<string>(0);
            }

            object raw = node[id];
            List<string> result = new List<string>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToString(item));
            }
            return result;
        }

        // PORTED_RVA: 0x60a6a80
        public static HashSet<string> GetHashSetString(this IDictionary<string, object> node, string key)
        {
            HashSet<string> result = new HashSet<string>();
            if (!node.TryGetValue(key, out object raw))
            {
                return result;
            }

            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToString(item));
            }
            return result;
        }

        // PORTED_RVA: 0x60a6e98
        public static HashSet<string> GetHashSetString(this IDictionary<string, object> node, string key, HashSet<string> defaultValue)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return defaultValue ?? new HashSet<string>();
            }

            HashSet<string> result = new HashSet<string>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToString(item));
            }
            return result;
        }

        // PORTED_RVA: 0x6806ebc
        public static HashSet<T> GetHashSet<T>(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new HashSet<T>();
            }

            HashSet<T> result = new HashSet<T>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(item.CastTo<T>());
            }
            return result;
        }

        // PORTED_RVA: 0x680466c
        public static List<T> BuildList<T>(this IDictionary<string, object> node, string key, Func<IDictionary<string, object>, T> factory) where T : class
        {
            List<T> result = new List<T>();
            foreach (IDictionary<string, object> item in node.GetNodeEnumerable(key))
            {
                result.Add(factory(item));
            }
            return result;
        }

        // PORTED_RVA: 0x60a72e0
        public static IDictionary<string, object> AsNode(this object value)
        {
            return (IDictionary<string, object>)value;
        }

        // PORTED_RVA: 0x68049e4
        public static T CastTo<T>(this object value)
        {
            Type targetType = typeof(T);
            if (targetType == typeof(string))
            {
                return (T)(object)value.ToString();
            }
            if (targetType == typeof(long))
            {
                return (T)(object)Convert.ToInt64(value, CultureInfo.InvariantCulture);
            }
            if (targetType == typeof(int))
            {
                return (T)(object)Convert.ToInt32(value, CultureInfo.InvariantCulture);
            }
            if (targetType == typeof(double))
            {
                return (T)(object)Convert.ToDouble(value, CultureInfo.InvariantCulture);
            }
            if (targetType == typeof(float))
            {
                return (T)(object)Convert.ToSingle(value, CultureInfo.InvariantCulture);
            }
            if (targetType == typeof(bool))
            {
                return (T)(object)Convert.ToBoolean(value, CultureInfo.InvariantCulture);
            }
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x60a7348
        public static IDictionary<string, int> ToIntDictionary(this IDictionary<string, object> node)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            foreach (string key in node.Keys)
            {
                result.Add(key, node.GetInt(key, 0));
            }
            return result;
        }

        // PORTED_RVA: 0x60a76e0
        public static IDictionary<string, long> ToLongDictionary(this IDictionary<string, object> node)
        {
            Dictionary<string, long> result = new Dictionary<string, long>();
            foreach (string key in node.Keys)
            {
                result.Add(key, node.GetLong(key, 0L));
            }
            return result;
        }

        // PORTED_RVA: 0x60a7a78
        public static IDictionary<string, double> ToDoubleDictionary(this IDictionary<string, object> node)
        {
            Dictionary<string, double> result = new Dictionary<string, double>();
            foreach (string key in node.Keys)
            {
                result.Add(key, node.GetDouble(key, 0d));
            }
            return result;
        }

        // PORTED_RVA: 0x60a7e0c
        public static IDictionary<string, float> ToFloatDictionary(this IDictionary<string, object> node)
        {
            Dictionary<string, float> result = new Dictionary<string, float>();
            foreach (string key in node.Keys)
            {
                result.Add(key, node.GetFloat(key, 0f));
            }
            return result;
        }

        // PORTED_RVA: 0x60a81a0
        public static Dictionary<string, string> ToStringDictionary(this IDictionary<string, object> node)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (string key in node.Keys)
            {
                result.Add(key, node.GetString(key, ""));
            }
            return result;
        }

        // PORTED_RVA: 0x60a8554
        public static List<HashSet<string>> GetListHashSetString(this IDictionary<string, object> node, string key)
        {
            IList<object> objects = node.GetObjectList(key);
            List<HashSet<string>> result = new List<HashSet<string>>(objects.Count);
            foreach (object obj in objects)
            {
                HashSet<string> set = new HashSet<string>();
                foreach (object item in (IEnumerable)obj)
                {
                    set.Add(Convert.ToString(item, CultureInfo.InvariantCulture));
                }
                result.Add(set);
            }
            return result;
        }

        // PORTED_RVA: 0x609eda0
        public static List<byte> GetByteList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<byte>(0);
            }

            List<byte> result = new List<byte>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToByte(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        // PORTED_RVA: 0x60a8cdc
        public static List<bool> GetBoolList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<bool>(0);
            }

            List<bool> result = new List<bool>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add(Convert.ToBoolean(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        // PORTED_RVA: 0x60a91b0
        public static void AddListRange(this IList<object> array, IEnumerable<object> items)
        {
            foreach (object item in items)
            {
                array.Add(item);
            }
        }

        // PORTED_RVA: 0x609d09c
        public static IList<object> GetObjectList(this IDictionary<string, object> node, string key)
        {
            if (node.TryGetValue(key, out object raw))
            {
                return raw as IList<object>;
            }
            return new List<object>();
        }

        // PORTED_RVA: 0x60a94d0
        public static IList<object> GetObjectList(this IDictionary<string, object> node, string key, IList<object> defaultValue)
        {
            if (node.TryGetValue(key, out object raw))
            {
                return raw as IList<object>;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x60a95bc
        public static IList<IDictionary<string, object>> GetNodeList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<IDictionary<string, object>>(0);
            }

            List<IDictionary<string, object>> result = new List<IDictionary<string, object>>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add((IDictionary<string, object>)item);
            }
            return result;
        }

        // PORTED_RVA: 0x60a9a50
        public static IEnumerable<IDictionary<string, object>> GetNodeEnumerable(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                yield break;
            }

            foreach (object item in (IEnumerable)raw)
            {
                yield return (IDictionary<string, object>)item;
            }
        }

        // PORTED_RVA: 0x60a9b20
        public static IDictionary<string, int> GetDictionaryStringInt(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, int>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, int> result = new Dictionary<string, int>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                result[kvp.Key] = Convert.ToInt32(kvp.Value, CultureInfo.InvariantCulture);
            }
            return result;
        }

        // PORTED_RVA: 0x60aa010
        public static IDictionary<string, float> GetDictionaryStringFloat(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, float>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, float> result = new Dictionary<string, float>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                result[kvp.Key] = Convert.ToSingle(kvp.Value, CultureInfo.InvariantCulture);
            }
            return result;
        }

        // PORTED_RVA: 0x60aa4fc
        public static IDictionary<string, double> GetDictionaryStringDouble(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, double>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, double> result = new Dictionary<string, double>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                result[kvp.Key] = Convert.ToDouble(kvp.Value, CultureInfo.InvariantCulture);
            }
            return result;
        }

        // PORTED_RVA: 0x60aa9e8
        public static IDictionary<string, bool> GetDictionaryStringBool(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, bool>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, bool> result = new Dictionary<string, bool>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                result[kvp.Key] = Convert.ToBoolean(kvp.Value, CultureInfo.InvariantCulture);
            }
            return result;
        }

        // PORTED_RVA: 0x60aaed8
        public static IDictionary<int, string> GetDictionaryIntString(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<int, string>(0);
            }

            Dictionary<int, string> result = new Dictionary<int, string>(node.Count);
            if (raw is IDictionary<int, string> typedDict)
            {
                foreach (KeyValuePair<int, string> kvp in typedDict)
                {
                    result.Add(kvp.Key, kvp.Value);
                }
                return result;
            }

            if (raw is IDictionary<string, object> stringDict)
            {
                foreach (KeyValuePair<string, object> kvp in stringDict)
                {
                    if (int.TryParse(kvp.Key, out int parsedKey))
                    {
                        result.Add(parsedKey, kvp.Value.ToString());
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x60ab614
        public static IDictionary<int, int> GetDictionaryIntInt(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<int, int>(0);
            }

            Dictionary<int, int> result = new Dictionary<int, int>(node.Count);
            if (raw is IDictionary<int, int> typedDict)
            {
                foreach (KeyValuePair<int, int> kvp in typedDict)
                {
                    result.Add(kvp.Key, kvp.Value);
                }
                return result;
            }

            if (raw is IDictionary<string, object> stringDict)
            {
                foreach (KeyValuePair<string, object> kvp in stringDict)
                {
                    if (int.TryParse(kvp.Key, out int parsedKey))
                    {
                        result.Add(parsedKey, Convert.ToInt32(kvp.Value, CultureInfo.InvariantCulture));
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x60abda0
        public static IDictionary<byte, string> GetDictionaryByteString(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<byte, string>(0);
            }

            Dictionary<byte, string> result = new Dictionary<byte, string>(node.Count);
            if (raw is IDictionary<byte, string> typedDict)
            {
                foreach (KeyValuePair<byte, string> kvp in typedDict)
                {
                    result.Add(kvp.Key, kvp.Value);
                }
                return result;
            }

            if (raw is IDictionary<string, object> stringDict)
            {
                foreach (KeyValuePair<string, object> kvp in stringDict)
                {
                    if (byte.TryParse(kvp.Key, out byte parsedKey))
                    {
                        result.Add(parsedKey, kvp.Value.ToString());
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x60ac4dc
        public static Dictionary<string, long> GetDictionaryStringLong(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, long>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, long> result = new Dictionary<string, long>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                result[kvp.Key] = Convert.ToInt64(kvp.Value, CultureInfo.InvariantCulture);
            }
            return result;
        }

        // PORTED_RVA: 0x60ac9cc
        public static Dictionary<string, string> GetDictionaryStringString(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, string>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, string> result = new Dictionary<string, string>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                result[kvp.Key] = kvp.Value.ToString();
            }
            return result;
        }

        // PORTED_RVA: 0x60ace5c
        public static Dictionary<string, IList<string>> GetDictionaryStringList(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<string, IList<string>>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<string, IList<string>> result = new Dictionary<string, IList<string>>(dict.Count);
            foreach (string subKey in dict.Keys)
            {
                result[subKey] = dict.GetStringList(subKey);
            }
            return result;
        }

        // PORTED_RVA: 0x6805c50
        public static Dictionary<T, int> GetDictionaryEnumInt<T>(this IDictionary<string, object> node, string key) where T : struct
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new Dictionary<T, int>(0);
            }

            IDictionary<string, object> dict = (IDictionary<string, object>)raw;
            Dictionary<T, int> result = new Dictionary<T, int>(dict.Count);
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                if (Enum.TryParse<T>(kvp.Key, true, out T parsedKey))
                {
                    result[parsedKey] = Convert.ToInt32(kvp.Value, CultureInfo.InvariantCulture);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x6807bc4
        public static List<T> GetTypedList<T>(this IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out object raw))
            {
                return new List<T>(0);
            }

            List<T> result = new List<T>();
            foreach (object item in (IEnumerable)raw)
            {
                result.Add((T)item);
            }
            return result;
        }

        // PORTED_RVA: 0x68064b8
        public static List<T> GetEnumList<T>(this IDictionary<string, object> node, string key) where T : struct
        {
            if (!node.TryGetValue(key, out object raw) || raw == null)
            {
                return new List<T>(0);
            }

            List<T> result = new List<T>();
            foreach (object item in (IEnumerable)raw)
            {
                if (item is string str && Enum.TryParse<T>(str, true, out T parsed))
                {
                    result.Add(parsed);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x60ad330
        public static object GetValue(this IDictionary<string, object> node, string key, object defaultValue)
        {
            if (node.TryGetValue(key, out object value))
            {
                return value;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x68087a4
        public static T GetValue<T>(this IDictionary<string, T> node, string key, T defaultValue)
        {
            if (node.TryGetValue(key, out T value))
            {
                return value;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x6808564
        public static T GetValue<T>(this IDictionary<string, T> node, string key)
        {
            if (node.TryGetValue(key, out T value))
            {
                return value;
            }
            return default;
        }

        // PORTED_RVA: 0x6808ae0
        public static string PrintToString<T>(this ICollection<KeyValuePair<string, T>> node)
        {
            if (node.Count == 0)
            {
                return string.Empty;
            }
            return EnumerablePrintToString(node);
        }

        // PORTED_RVA: 0x6808bbc
        public static string PrintToString<T>(this IReadOnlyCollection<KeyValuePair<string, T>> node)
        {
            if (node.Count == 0)
            {
                return string.Empty;
            }
            return EnumerablePrintToString(node);
        }

        // PORTED_RVA: 0x68056ac
        public static string EnumerablePrintToString<T>(this IEnumerable<KeyValuePair<string, T>> node)
        {
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, T> kvp in node)
            {
                string val = kvp.Value?.ToString();
                sb.Append(kvp.Key + "=" + (string.IsNullOrEmpty(val) ? "''" : val) + " ");
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x60ad3fc
        public static byte[] GetBytesUUID(this Guid guid)
        {
            byte[] src = guid.ToByteArray();
            byte[] dst = new byte[16];
            dst[0] = src[3];
            dst[1] = src[2];
            dst[2] = src[1];
            dst[3] = src[0];
            dst[4] = src[5];
            dst[5] = src[4];
            dst[6] = src[7];
            dst[7] = src[6];
            dst[8] = src[8];
            dst[9] = src[9];
            dst[10] = src[10];
            dst[11] = src[11];
            dst[12] = src[12];
            dst[13] = src[13];
            dst[14] = src[14];
            dst[15] = src[15];
            return dst;
        }
    }
}
