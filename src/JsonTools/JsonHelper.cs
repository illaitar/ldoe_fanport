// PORTED_CLASS: JsonTools.Helper.JsonHelper
using System;
using System.Collections.Generic;
using System.IO;
using Extensions;
using fastJSON;
using Newtonsoft.Json;

namespace JsonTools.Helper
{
    public static class JsonHelper
    {
        private const string Amount = "amount";

        // PORTED_RVA: 0x8885aa0
        public static IDictionary<string, object> LoadByPath(string path)
        {
            return (IDictionary<string, object>)JSON.Parse(File.ReadAllText(path), true);
        }

        // PORTED_RVA: 0x8885b4c
        public static void WriteJson(IDictionary<string, object> data, string filePath)
        {
            File.WriteAllText(filePath, ToJson(data) + Environment.NewLine);
        }

        // PORTED_RVA: 0x8885b90
        public static string ToJson(IDictionary<string, object> data)
        {
            StringWriter stringWriter = new StringWriter();
            using (JsonTextWriter writer = new JsonTextWriter(stringWriter))
            {
                writer.Formatting = Formatting.Indented;
                writer.IndentChar = '\t';
                writer.Indentation = 1;
                new JsonSerializer().Serialize(writer, data);
            }

            return stringWriter.ToString();
        }

        // PORTED_RVA: 0x8885dac
        public static void TryIncrementAmount(string key, IDictionary<string, object> locationObjectsDictionary)
        {
            if (!locationObjectsDictionary.TryGetValue(key, out object value))
            {
                locationObjectsDictionary[key] = 1;
                return;
            }

            if (value is IDictionary<string, object> dict)
            {
                dict[Amount] = dict.GetInt(Amount, 0) + 1;
            }
            else if (value is int intValue)
            {
                locationObjectsDictionary[key] = intValue + 1;
            }
            else if (value is long longValue)
            {
                locationObjectsDictionary[key] = longValue + 1L;
            }
        }

        // PORTED_RVA: 0x8886094
        public static int TryDecrementAmount(string key, IDictionary<string, object> locationObjectsDictionary)
        {
            if (locationObjectsDictionary.TryGetValue(key, out object value))
            {
                if (value is IDictionary<string, object> dict)
                {
                    int next = dict.GetInt(Amount, 0) - 1;
                    dict[Amount] = next;
                    return next;
                }

                if (value is int intValue)
                {
                    int next = intValue - 1;
                    locationObjectsDictionary[key] = next;
                    return next;
                }

                if (value is long longValue)
                {
                    long next = longValue - 1L;
                    locationObjectsDictionary[key] = next;
                    return (int)next;
                }
            }

            return 0;
        }
    }
}
