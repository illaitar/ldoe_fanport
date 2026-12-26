// PORTED_CLASS: Assets.Core.Models.Users.SerializationUtils
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users
{
    public static class SerializationUtils
    {
        // PORTED_RVA: 0x5fa60b4
        public static void WriteCustomValue(ISerializeWriter writer, object value)
        {
            switch (value)
            {
                case int intVal:
                    writer.WriteValue(intVal);
                    break;
                case long longVal:
                    writer.WriteValue(longVal);
                    break;
                case string strVal:
                    writer.WriteValue(strVal);
                    break;
                case double doubleVal:
                    writer.WriteValue(doubleVal);
                    break;
                case float floatVal:
                    writer.WriteValue(floatVal);
                    break;
                case bool boolVal:
                    writer.WriteValue(boolVal);
                    break;
                case Vector3 vecVal:
                    writer.WriteValue(vecVal);
                    break;
                case IntValueCustom intCustom:
                    writer.WriteValue(intCustom._value);
                    break;
                case LongValueCustom longCustom:
                    writer.WriteValue(longCustom._value);
                    break;
                case StringValueCustom strCustom:
                    writer.WriteValue(strCustom._value);
                    break;
                case DoubleValueCustom doubleCustom:
                    writer.WriteValue(doubleCustom._value);
                    break;
                case FloatValueCustom floatCustom:
                    writer.WriteValue(floatCustom._value);
                    break;
                case BoolValueCustom boolCustom:
                    writer.WriteValue(boolCustom._value);
                    break;
                case IList list:
                    WriteList(writer, list);
                    break;
                case IDictionary dict:
                    WriteDictionary(writer, dict);
                    break;
                case IDictionary<string, object> genericDict:
                    WriteDictionary(writer, genericDict);
                    break;
                case IEnumerable enumerable:
                    WriteEnumerable(writer, enumerable);
                    break;
                case ISerializableObject serializable:
                    writer.WriteValue(serializable);
                    break;
            }
        }

        // PORTED_RVA: 0x5fa7550
        private static void WriteEnumerable(ISerializeWriter writer, IEnumerable items)
        {
            writer.WriteArrayStart();
            bool needComma = false;
            foreach (object item in items)
            {
                if (needComma)
                {
                    writer.NextValue();
                }
                needComma = true;
                WriteCustomValue(writer, item);
            }
            writer.WriteArrayEnd();
        }

        // PORTED_RVA: 0x5fa6760
        private static void WriteList(ISerializeWriter writer, IList items)
        {
            writer.WriteArrayStart();
            bool needComma = false;
            foreach (object item in items)
            {
                if (needComma)
                {
                    writer.NextValue();
                }
                needComma = true;
                WriteCustomValue(writer, item);
            }
            writer.WriteArrayEnd();
        }

        // PORTED_RVA: 0x5fa6b68
        private static void WriteDictionary(ISerializeWriter writer, IDictionary items)
        {
            writer.WriteDictionaryStart();
            bool needComma = false;
            foreach (object key in items.Keys)
            {
                if (needComma)
                {
                    writer.NextValue();
                }
                needComma = true;
                WriteCustomKeyValue(writer, key.ToString(), items[key]);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5fa7074
        private static void WriteDictionary(ISerializeWriter writer, IDictionary<string, object> items)
        {
            writer.WriteDictionaryStart();
            bool needComma = false;
            foreach (string key in items.Keys)
            {
                if (needComma)
                {
                    writer.NextValue();
                }
                needComma = true;
                WriteCustomKeyValue(writer, key, items[key]);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5fa1638
        public static void WriteCustomKeyValue(ISerializeWriter writer, string key, object value)
        {
            writer.WriteKey(key);
            WriteCustomValue(writer, value);
        }
    }
}
