// PORTED_CLASS: fastJSON.JSON
using System;
using System.Collections.Generic;

namespace fastJSON
{
    public static class JSON
    {
        // PORTED_RVA: 0x9584e08
        public static JSONParameters Parameters = new JSONParameters();

        // PORTED_RVA: 0x9582228
        public static string ToNiceJSON(object obj)
        {
            string s = ToJSON(obj, Parameters);
            return Beautify(s);
        }

        // PORTED_RVA: 0x95824fc
        public static string ToNiceJSON(object obj, JSONParameters param)
        {
            string s = ToJSON(obj, param);
            return Beautify(s);
        }

        // PORTED_RVA: 0x9582564
        public static string ToJSON(object obj)
        {
            return ToJSON(obj, Parameters);
        }

        // PORTED_RVA: 0x958228c
        public static string ToJSON(object obj, JSONParameters param)
        {
            param.FixValues();
            Type t = null;
            if (obj == null)
            {
                return "null";
            }

            if (obj.GetType().IsGenericType)
            {
                t = Reflection.Instance.GetGenericTypeDefinition(obj.GetType());
            }

            if (t == typeof(Dictionary<,>) || t == typeof(List<>))
            {
                param.UsingGlobalTypes = false;
            }

            if (param.EnableAnonymousTypes)
            {
                param.UseExtensions = false;
                param.UsingGlobalTypes = false;
            }

            return new JSONSerializer(param).ConvertToJSON(obj);
        }

        // PORTED_RVA: 0x9582ac8
        public static object Parse(string json, bool cacheStrings = false)
        {
            return new JsonParser(json, cacheStrings).Decode();
        }

        // PORTED_RVA: 0x6703648
        public static T ToObject<T>(string json)
        {
            return new deserializer(Parameters).ToObject<T>(json);
        }

        // PORTED_RVA: 0x670378c
        public static T ToObject<T>(string json, JSONParameters param)
        {
            return new deserializer(param).ToObject<T>(json);
        }

        // PORTED_RVA: 0x9582be0
        public static object ToObject(string json)
        {
            return new deserializer(Parameters).ToObject(json, null);
        }

        // PORTED_RVA: 0x9583398
        public static object ToObject(string json, JSONParameters param)
        {
            return new deserializer(param).ToObject(json, null);
        }

        // PORTED_RVA: 0x958340c
        public static object ToObject(string json, Type type)
        {
            return new deserializer(Parameters).ToObject(json, type);
        }

        // PORTED_RVA: 0x95834b0
        public static object FillObject(object input, string json)
        {
            Dictionary<string, object> ht = new JsonParser(json, false).Decode() as Dictionary<string, object>;
            if (ht == null)
            {
                return null;
            }

            return new deserializer(Parameters).ParseDictionary(ht, null, input.GetType(), input);
        }

        // PORTED_RVA: 0x95844b4
        public static object DeepCopy(object obj)
        {
            return new deserializer(Parameters).ToObject(ToJSON(obj));
        }

        // PORTED_RVA: 0x67034b0
        public static T DeepCopy<T>(T obj)
        {
            return new deserializer(Parameters).ToObject<T>(ToJSON(obj));
        }

        // PORTED_RVA: 0x95824a8
        public static string Beautify(string input)
        {
            return Formatter.PrettyPrint(input);
        }

        // PORTED_RVA: 0x9584564
        public static void RegisterCustomType(Type type, Serialize serializer, Deserialize deserializer)
        {
            Reflection.Instance.RegisterCustomType(type, serializer, deserializer);
        }

        // PORTED_RVA: 0x9584758
        public static void ClearReflectionCache()
        {
            Reflection.Instance.ClearReflectionCache();
        }

        // PORTED_RVA: 0x9584a44
        internal static long CreateLong(string s, int index, int count, bool neg)
        {
            long num = 0L;
            for (int i = 0; i < count; i++)
            {
                num = num * 10L + (s[index + i] - '0');
            }

            return neg ? -num : num;
        }

        // PORTED_RVA: 0x9584ac8
        internal static sbyte CreateSbyte(string s, int index, int count, bool neg)
        {
            sbyte num = 0;
            for (int i = 0; i < count; i++)
            {
                num = (sbyte)((sbyte)(num * 10) + (s[index + i] - '0'));
            }

            return neg ? (sbyte)-num : num;
        }

        // PORTED_RVA: 0x9584b44
        public static double CreateDouble(string s, int index, int count, bool neg)
        {
            long num = 0L;
            int dotIndex = -1;
            int expIndex = count - 1;
            bool hasExp = false;
            bool negExp = false;
            int expVal = 0;

            for (int i = 0; i < count; i++)
            {
                char c = s[index + i];
                if (c == '.')
                {
                    dotIndex = i;
                }
                else if (c == 'e' || c == 'E')
                {
                    expIndex = i - 1;
                    hasExp = true;
                }
                else if (c == '-')
                {
                    negExp = true;
                }
                else if (hasExp)
                {
                    expVal = expVal * 10 + (c - '0');
                }
                else
                {
                    num = num * 10L + (c - '0');
                }
            }

            double result = num;
            if (count > 0)
            {
                int exp = negExp ? -expVal : expVal;
                if (dotIndex < 0)
                {
                    if (hasExp)
                    {
                        result *= Math.Pow(10.0, exp);
                    }
                }
                else
                {
                    result /= Math.Pow(10.0, expIndex - dotIndex - exp);
                }
            }

            return neg ? -result : result;
        }

        // PORTED_RVA: 0x9584d00
        internal static short CreateShort(string s, int index, int count, bool neg)
        {
            short num = 0;
            for (int i = 0; i < count; i++)
            {
                num = (short)((short)(num * 10) + (sbyte)(s[index + i] - '0'));
            }

            return neg ? (sbyte)-num : num;
        }

        // PORTED_RVA: 0x9584d84
        internal static int CreateInt(string s, int index, int count, bool neg)
        {
            int num = 0;
            for (int i = 0; i < count; i++)
            {
                num = num * 10 + (s[index + i] - '0');
            }

            return neg ? -num : num;
        }
    }
}
