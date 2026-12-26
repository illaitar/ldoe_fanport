// PORTED_CLASS: Assets.Core.Any.JsonWriter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Any
{
    public class JsonWriter : ISerializeWriter
    {
        private const string HexChars = "0123456789ABCDEF";
        private readonly CustomStringBuilder _output;
        private bool _useEscapedUnicode;

        // PORTED_RVA: 0x531e16c
        public JsonWriter(CustomStringBuilder stringBuilder)
        {
            _output = stringBuilder;
            _useEscapedUnicode = true;
        }

        // PORTED_RVA: 0x531e1a8
        public bool Clear()
        {
            _output.Clear();
            return true;
        }

        // PORTED_RVA: 0x531e1c4
        public void WriteArrayStart()
        {
            _output.Append('[');
        }

        // PORTED_RVA: 0x531e1dc
        public void WriteArrayEnd()
        {
            _output.Append(']');
        }

        // PORTED_RVA: 0x531e1f4
        public void NextValue()
        {
            _output.Append(',');
        }

        // PORTED_RVA: 0x531e20c
        public void WriteDictionaryStart()
        {
            _output.Append('{');
        }

        // PORTED_RVA: 0x531e224
        public void WriteDictionaryEnd()
        {
            _output.Append('}');
        }

        // PORTED_RVA: 0x531e23c
        public void WriteKeyValue(string key, ISerializableObject value)
        {
            if (value == null)
            {
                return;
            }

            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e338
        public bool PagedWriteValue(IPagedSerializableObject value, int pageSize)
        {
            return value.SerializeNextPage(this, pageSize);
        }

        // PORTED_RVA: 0x531e290
        public void WriteValue(ISerializableObject value)
        {
            value.Serialize(this);
        }

        // PORTED_RVA: 0x531e3f0
        public void WriteKeyValue(string key, int value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e43c
        public void WriteKeyValue(string key, char[] value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e46c
        public void WriteValue(char[] value)
        {
            _output.Append(value);
        }

        // PORTED_RVA: 0x531e480
        public void WriteValue(char value)
        {
            _output.Append(value);
        }

        // PORTED_RVA: 0x531e424
        public void WriteValue(int value)
        {
            _output.Append(value);
        }

        // PORTED_RVA: 0x531e494
        public void WriteKeyValue(string key, bool value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e4bc
        public void WriteValue(bool value)
        {
            _output.Append(value ? "true" : "false");
        }

        // PORTED_RVA: 0x531e52c
        public void WriteKeyValue(string key, Vector3 value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e56c
        public void WriteValue(Vector3 value)
        {
            WriteArrayStart();
            _output.Append(value.x);
            NextValue();
            _output.Append(value.y);
            NextValue();
            _output.Append(value.z);
            WriteArrayEnd();
        }

        // PORTED_RVA: 0x531e608
        public void WriteKeyValue(string key, IntPrivate value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e630
        public void WriteValue(IntPrivate value)
        {
            _output.Append(value.GetValue());
        }

        // PORTED_RVA: 0x531e664
        public void WriteKeyValue(string key, DoublePrivate value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e68c
        public void WriteValue(DoublePrivate value)
        {
            _output.Append(value.GetValue());
        }

        // PORTED_RVA: 0x531e6bc
        public void WriteKeyValue(string key, IEnumerable<int> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e6e4
        public void WriteValue(IEnumerable<int> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (int item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x531e9dc
        public void WriteKeyValue(string key, IEnumerable<char[]> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531ea04
        public void WriteValue(IEnumerable<char[]> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (char[] item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x531ecf8
        public void WriteKeyValue(string key, IEnumerable<IntPrivate> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531ed20
        public void WriteValue(IEnumerable<IntPrivate> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (IntPrivate item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x531f020
        public void WriteKeyValue(string key, IEnumerable<DoublePrivate> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531f048
        public void WriteValue(IEnumerable<DoublePrivate> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (DoublePrivate item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x531f344
        public void WriteKeyValue(string key, IEnumerable<string> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531f36c
        public void WriteValue(IEnumerable<string> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (string item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x531f99c
        public void WriteKeyValue(string key, IEnumerable<float> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531f9c4
        public void WriteValue(IEnumerable<float> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (float item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x531fcc4
        public void WriteKeyValue(string key, IEnumerable<double> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531fcec
        public void WriteValue(IEnumerable<double> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (double item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x531ffec
        public void WriteKeyValue(string key, IDictionary<string, string> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x5320014
        public void WriteValue(IDictionary<string, string> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, string> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x532033c
        public void WriteKeyValue(string key, IDictionary<string, int> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x5320364
        public void WriteValue(IDictionary<string, int> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, int> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x532066c
        public void WriteKeyValue(string key, IDictionary<string, long> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x5320694
        public void WriteValue(IDictionary<string, long> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, long> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x53209d0
        public void WriteKeyValue(string key, IDictionary<string, Vector3> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x53209f8
        public void WriteValue(IDictionary<string, Vector3> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, Vector3> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5320d28
        public void WriteKeyValue(string key, IDictionary<string, bool> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x5320d50
        public void WriteValue(IDictionary<string, bool> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, bool> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5321064
        public void WriteKeyValue(string key, IDictionary<string, DoublePrivate> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x532139c
        public void WriteKeyValue(string key, IDictionary<string, IList<string>> values)
        {
            WriteKey(key);
            WriteValue(values);
        }

        // PORTED_RVA: 0x53213c4
        public void WriteValue(IDictionary<string, IList<string>> values)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, IList<string>> pair in values)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x6717ac0
        public void WriteKeyValue<T>(string key, T value) where T : IEnumerable<ISerializableObject>, ICollection
        {
            WriteKey(key);
            WriteValue((IEnumerable<ISerializableObject>)value);
        }

        // PORTED_RVA: 0x53216d4
        public void WriteValue(IEnumerable<ISerializableObject> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (ISerializableObject item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x532108c
        public void WriteValue(IDictionary<string, DoublePrivate> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, DoublePrivate> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x53219bc
        public void WriteKeyValue(string key, IDictionary<string, IntPrivate> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x53219e4
        public void WriteValue(IDictionary<string, IntPrivate> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, IntPrivate> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5321cf4
        public string GetString()
        {
            return _output.GetString();
        }

        // PORTED_RVA: 0x5321d1c
        public void WriteKeyValue(string key, IDictionary<string, double> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x5321d44
        public void WriteValue(IDictionary<string, double> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, double> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x531e26c
        public void WriteKey(string key)
        {
            WriteValue(key);
            _output.Append(':');
        }

        // PORTED_RVA: 0x532099c
        public void WriteKeyValue(string key, long value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x5322080
        public void WriteValue(long value)
        {
            _output.Append(value);
        }

        // PORTED_RVA: 0x5322098
        public void WriteKeyValue(string key, float value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531e5f0
        public void WriteValue(float value)
        {
            _output.Append(value);
        }

        // PORTED_RVA: 0x532204c
        public void WriteKeyValue(string key, double value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x53220cc
        public void WriteKeyValue(string key, object value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x53220f4
        public void WriteValue(object value)
        {
            Type type = value.GetType();
            if (type == typeof(string))
            {
                WriteValue(value.ToString());
                return;
            }

            if (type == typeof(long))
            {
                WriteValue(Convert.ToInt64(value));
                return;
            }

            if (type == typeof(int))
            {
                WriteValue(Convert.ToInt32(value));
                return;
            }

            if (type == typeof(double))
            {
                WriteValue(Convert.ToDouble(value));
                return;
            }

            if (type == typeof(float))
            {
                WriteValue(Convert.ToSingle(value));
                return;
            }

            if (type == typeof(bool))
            {
                WriteValue(Convert.ToBoolean(value));
                return;
            }

            if (value is IList<object> list)
            {
                WriteValue(list);
                return;
            }

            if (value is IDictionary<string, object> dict)
            {
                WriteValue(dict);
                return;
            }

            if (value is ICustomValue customValue)
            {
                SerializationUtils.WriteCustomValue(this, customValue);
                return;
            }

            if (value is ISerializableObject serializable)
            {
                WriteValue(serializable);
                return;
            }

            throw new Exception("Object serialization is not primitive");
        }

        // PORTED_RVA: 0x5322b30
        public void WriteKeyListValue(string key, IList<object> value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x5322538
        public void WriteValue(IList<object> value)
        {
            WriteArrayStart();
            bool needComma = false;
            foreach (object item in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                needComma = true;
                WriteValue(item);
            }

            WriteArrayEnd();
        }

        // PORTED_RVA: 0x5322820
        public void WriteValue(IDictionary<string, object> value)
        {
            WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, object> pair in value)
            {
                if (needComma)
                {
                    NextValue();
                }

                WriteKey(pair.Key);
                needComma = true;
                WriteValue(pair.Value);
            }

            WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5322068
        public void WriteValue(double value)
        {
            _output.Append(value);
        }

        // PORTED_RVA: 0x531f974
        public void WriteKeyValue(string key, string value)
        {
            WriteKey(key);
            WriteValue(value);
        }

        // PORTED_RVA: 0x531f628
        public void WriteValue(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                _output.Append("\"\"");
                return;
            }

            _output.Append('"');
            int runIndex = -1;
            int length = s.Length;
            for (int i = 0; i < length; i++)
            {
                char c = s[i];
                if (_useEscapedUnicode)
                {
                    if (c >= ' ' && c < 128 && c != '"' && c != '\\')
                    {
                        if (runIndex == -1)
                        {
                            runIndex = i;
                        }

                        continue;
                    }
                }
                else
                {
                    if (c != '\t' && c != '\n' && c != '\r' && c != '"' && c != '\\')
                    {
                        if (runIndex == -1)
                        {
                            runIndex = i;
                        }

                        continue;
                    }
                }

                if (runIndex != -1)
                {
                    _output.Append(s, runIndex, i - runIndex);
                    runIndex = -1;
                }

                switch (c)
                {
                    case '\t':
                        _output.Append("\\t");
                        break;
                    case '\n':
                        _output.Append("\\n");
                        break;
                    case '\r':
                        _output.Append("\\r");
                        break;
                    case '"':
                    case '\\':
                        _output.Append('\\');
                        _output.Append(c);
                        break;
                    default:
                        if (_useEscapedUnicode)
                        {
                            _output.Append("\\u");
                            _output.Append(HexChars[(c >> 12) & 0xF]);
                            _output.Append(HexChars[(c >> 8) & 0xF]);
                            _output.Append(HexChars[(c >> 4) & 0xF]);
                            _output.Append(HexChars[c & 0xF]);
                        }
                        else
                        {
                            _output.Append(c);
                        }

                        break;
                }
            }

            if (runIndex != -1)
            {
                _output.Append(s, runIndex, s.Length - runIndex);
            }

            _output.Append('"');
        }
    }
}
