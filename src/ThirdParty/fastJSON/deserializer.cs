// PORTED_CLASS: fastJSON.deserializer
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.Serialization;

namespace fastJSON
{
    internal class deserializer
    {
        private JSONParameters _params;
        private bool _usingglobals;
        private Dictionary<object, int> _circobj = new Dictionary<object, int>();
        private Dictionary<int, object> _cirrev = new Dictionary<int, object>();

        // PORTED_RVA: 0x9582c80
        public deserializer(JSONParameters param)
        {
            _params = param;
        }

        // PORTED_RVA: 0x692003c
        public T ToObject<T>(string json)
        {
            Type t = typeof(T);
            var o = ToObject(json, t);
            if (t.IsArray)
            {
                if ((o as ICollection).Count == 0)
                {
                    Type tt = t.GetElementType();
                    object oo = Array.CreateInstance(tt, 0);
                    return (T)oo;
                }
                else
                {
                    return (T)o;
                }
            }
            else
            {
                return (T)o;
            }
        }

        // PORTED_RVA: 0x958455c
        public object ToObject(string json)
        {
            return ToObject(json, null);
        }

        // PORTED_RVA: 0x9582d70
        public object ToObject(string json, Type type)
        {
            _params.FixValues();
            Type t = null;
            if (type != null && type.IsGenericType)
            {
                t = Reflection.Instance.GetGenericTypeDefinition(type);
            }

            if (t == typeof(Dictionary<,>) || t == typeof(List<>))
            {
                _params.UsingGlobalTypes = false;
            }

            _usingglobals = _params.UsingGlobalTypes;
            object o = new JsonParser(json, false).Decode();
            if (o == null)
            {
                return null;
            }

            if (o is IDictionary)
            {
                if (type != null && t == typeof(Dictionary<,>))
                {
                    return RootDictionary(o, type);
                }
                else
                {
                    return ParseDictionary(o as Dictionary<string, object>, null, type, null);
                }
            }

            if (o is List<object>)
            {
                if (type != null && t == typeof(Dictionary<,>))
                {
                    return RootDictionary(o, type);
                }

                if (type != null && t == typeof(List<>))
                {
                    return RootList(o, type);
                }

                if (type != null && type.IsArray)
                {
                    return RootArray(o, type);
                }

                if (type == typeof(Hashtable))
                {
                    return RootHashTable((List<object>)o);
                }
                else
                {
                    return ((List<object>)o).ToArray();
                }
            }

            if (type != null && o.GetType() != type)
            {
                return ChangeType(o, type);
            }

            return o;
        }

        // PORTED_RVA: 0x95858cc
        private object RootHashTable(List<object> o)
        {
            Hashtable h = new Hashtable();
            foreach (Dictionary<string, object> values in o)
            {
                object key = values["k"];
                object val = values["v"];
                if (key is Dictionary<string, object>)
                {
                    key = ParseDictionary((Dictionary<string, object>)key, null, typeof(object), null);
                }

                if (val is Dictionary<string, object>)
                {
                    val = ParseDictionary((Dictionary<string, object>)val, null, typeof(object), null);
                }

                h.Add(key, val);
            }

            return h;
        }

        // PORTED_RVA: 0x9585ca8
        private object ChangeType(object value, Type conversionType)
        {
            if (conversionType == typeof(int))
            {
                string s = value as string;
                if (s == null)
                {
                    return (int)((long)value);
                }
                else
                {
                    return CreateInteger(s, 0, s.Length);
                }
            }
            else if (conversionType == typeof(long))
            {
                string s = value as string;
                if (s == null)
                {
                    return (long)value;
                }
                else
                {
                    return CreateLong(s, 0, s.Length);
                }
            }
            else if (conversionType == typeof(string))
            {
                return (string)value;
            }
            else if (conversionType.IsEnum)
            {
                return CreateEnum(conversionType, value);
            }
            else if (conversionType == typeof(DateTime))
            {
                return CreateDateTime((string)value);
            }
            else if (conversionType == typeof(DateTimeOffset))
            {
                return CreateDateTimeOffset((string)value);
            }
            else if (Reflection.Instance.IsTypeRegistered(conversionType))
            {
                return Reflection.Instance.CreateCustom((string)value, conversionType);
            }

            if (IsNullable(conversionType))
            {
                if (value == null)
                {
                    return value;
                }

                conversionType = UnderlyingTypeOf(conversionType);
            }

            if (conversionType == typeof(Guid))
            {
                return CreateGuid((string)value);
            }

            if (conversionType == typeof(byte[]))
            {
                return Convert.FromBase64String((string)value);
            }

            if (conversionType == typeof(TimeSpan))
            {
                return new TimeSpan((long)value);
            }

            return Convert.ChangeType(value, conversionType, CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x95865f4
        private object CreateDateTimeOffset(string value)
        {
            int year = CreateInteger(value, 0, 4);
            int month = CreateInteger(value, 5, 2);
            int day = CreateInteger(value, 8, 2);
            int hour = CreateInteger(value, 11, 2);
            int min = CreateInteger(value, 14, 2);
            int sec = CreateInteger(value, 17, 2);

            int ms = 0;
            int extraTicks = 0;
            int p = 20;
            if (value.Length > 21 && value[19] == '.')
            {
                ms = CreateInteger(value, 20, 3);
                if (value.Length > 25 && char.IsDigit(value[23]))
                {
                    extraTicks = CreateInteger(value, 23, 4);
                    p = 27;
                }
                else
                {
                    p = 23;
                }
            }

            TimeSpan offset;
            if (value[p] == 'Z')
            {
                offset = TimeSpan.Zero;
            }
            else
            {
                if (value[p] == ' ')
                {
                    p++;
                }

                int offH = CreateInteger(value, p + 1, 2);
                int offM = CreateInteger(value, p + 4, 2);
                if (value[p] == '-')
                {
                    offH = -offH;
                }

                offset = new TimeSpan(offH, offM, 0);
            }

            return CreateDateTimeOffset(year, month, day, hour, min, sec, ms, extraTicks, offset);
        }

        // PORTED_RVA: 0x9586bb8
        private static DateTimeOffset CreateDateTimeOffset(int year, int month, int day, int hour, int min, int sec, int milli, int extraTicks, TimeSpan offset)
        {
            var dt = new DateTimeOffset(year, month, day, hour, min, sec, milli, offset);
            if (extraTicks > 0)
            {
                dt += TimeSpan.FromTicks(extraTicks);
            }

            return dt;
        }

        // PORTED_RVA: 0x9586a04
        private bool IsNullable(Type t)
        {
            if (!t.IsGenericType)
            {
                return false;
            }

            Type g = t.GetGenericTypeDefinition();
            return g.Equals(typeof(Nullable<>));
        }

        // PORTED_RVA: 0x9586ad0
        private Type UnderlyingTypeOf(Type t)
        {
            return t.GetGenericArguments()[0];
        }

        // PORTED_RVA: 0x9585470
        private object RootList(object parse, Type type)
        {
            Type[] gtypes = Reflection.Instance.GetGenericArguments(type);
            IList o = (IList)Reflection.Instance.FastCreateInstance(type);
            DoParseList(parse, gtypes[0], o);
            return o;
        }

        // PORTED_RVA: 0x9587394
        private void DoParseList(object parse, Type it, IList o)
        {
            foreach (var k in (IList)parse)
            {
                _usingglobals = false;
                object v = k;
                if (k is Dictionary<string, object>)
                {
                    v = ParseDictionary(k as Dictionary<string, object>, null, it, null);
                }
                else
                {
                    v = ChangeType(k, it);
                }

                o.Add(v);
            }
        }

        // PORTED_RVA: 0x95855d8
        private object RootArray(object parse, Type type)
        {
            Type it = type.GetElementType();
            IList o = (IList)Reflection.Instance.FastCreateInstance(typeof(List<>).MakeGenericType(it));
            DoParseList(parse, it, o);
            var array = Array.CreateInstance(it, o.Count);
            o.CopyTo(array, 0);
            return array;
        }

        // PORTED_RVA: 0x9584e80
        private object RootDictionary(object parse, Type type)
        {
            Type[] gtypes = Reflection.Instance.GetGenericArguments(type);
            Type t1 = null;
            Type t2 = null;
            if (gtypes != null)
            {
                t1 = gtypes[0];
                t2 = gtypes[1];
            }

            var arraytype = t2.GetElementType();
            if (parse is Dictionary<string, object>)
            {
                IDictionary o = (IDictionary)Reflection.Instance.FastCreateInstance(type);
                foreach (var kv in (Dictionary<string, object>)parse)
                {
                    object v;
                    object k = ChangeType(kv.Key, t1);
                    if (kv.Value is Dictionary<string, object>)
                    {
                        v = ParseDictionary(kv.Value as Dictionary<string, object>, null, t2, null);
                    }
                    else if (t2.IsArray && t2 != typeof(byte[]))
                    {
                        v = CreateArray((List<object>)kv.Value, t2, arraytype, null);
                    }
                    else if (kv.Value is IList)
                    {
                        v = CreateGenericList((List<object>)kv.Value, t2, t1, null);
                    }
                    else
                    {
                        v = ChangeType(kv.Value, t2);
                    }

                    o.Add(k, v);
                }

                return o;
            }

            if (parse is List<object>)
            {
                return CreateDictionary(parse as List<object>, type, gtypes, null);
            }

            return null;
        }

        // PORTED_RVA: 0x9583600
        internal object ParseDictionary(Dictionary<string, object> d, Dictionary<string, object> globaltypes, Type type, object input)
        {
            object tn = "";
            if (type == typeof(NameValueCollection))
            {
                return CreateNV(d);
            }

            if (type == typeof(StringDictionary))
            {
                return CreateSD(d);
            }

            if (d.TryGetValue("$i", out tn))
            {
                object v = null;
                _cirrev.TryGetValue((int)(long)tn, out v);
                return v;
            }

            if (d.TryGetValue("$types", out tn))
            {
                _usingglobals = true;
                globaltypes = new Dictionary<string, object>();
                foreach (var kv in (Dictionary<string, object>)tn)
                {
                    globaltypes.Add((string)kv.Value, kv.Key);
                }
            }

            bool found = d.TryGetValue("$type", out tn);
            if (found == false && type == typeof(object))
            {
                return d;
            }

            if (found)
            {
                if (_usingglobals)
                {
                    object tname = "";
                    if (globaltypes != null && globaltypes.TryGetValue((string)tn, out tname))
                    {
                        tn = tname;
                    }
                }

                type = Reflection.Instance.GetTypeFromCache((string)tn);
            }

            if (type == null)
            {
                throw new Exception("Cannot determine type");
            }

            string typename = type.FullName;
            object o = input;
            if (o == null)
            {
                if (_params.ParametricConstructorOverride)
                {
                    o = FormatterServices.GetUninitializedObject(type);
                }
                else
                {
                    o = Reflection.Instance.FastCreateInstance(type);
                }
            }

            int circount = 0;
            if (_circobj.TryGetValue(o, out circount) == false)
            {
                circount = _circobj.Count + 1;
                _circobj.Add(o, circount);
                _cirrev.Add(circount, o);
            }

            Dictionary<string, myPropInfo> props = Reflection.Instance.Getproperties(type, typename);
            foreach (var kv in d)
            {
                var n = kv.Key;
                var v = kv.Value;
                string name = n.ToLower();
                if (name == "$map")
                {
                    ProcessMap(o, props, (Dictionary<string, object>)d[name]);
                    continue;
                }

                myPropInfo pi;
                if (props.TryGetValue(name, out pi) == false)
                {
                    continue;
                }

                if (pi.CanWrite)
                {
                    if (v != null)
                    {
                        object oset = null;
                        switch (pi.Type)
                        {
                            case myPropInfoType.Int: oset = (int)AutoConv(v); break;
                            case myPropInfoType.Long: oset = AutoConv(v); break;
                            case myPropInfoType.String: oset = (string)v; break;
                            case myPropInfoType.Bool: oset = (bool)v; break;
                            case myPropInfoType.DateTime: oset = CreateDateTime((string)v); break;
                            case myPropInfoType.Enum: oset = CreateEnum(pi.pt, v); break;
                            case myPropInfoType.Guid: oset = CreateGuid((string)v); break;
                            case myPropInfoType.Array:
                                if (!pi.IsValueType)
                                {
                                    oset = CreateArray((List<object>)v, pi.pt, pi.bt, globaltypes);
                                }
                                break;
                            case myPropInfoType.ByteArray: oset = Convert.FromBase64String((string)v); break;
                            case myPropInfoType.Dictionary: oset = CreateDictionary((List<object>)v, pi.pt, pi.GenericTypes, globaltypes); break;
                            case myPropInfoType.StringKeyDictionary: oset = CreateStringKeyDictionary((Dictionary<string, object>)v, pi.pt, pi.GenericTypes, globaltypes); break;
                            case myPropInfoType.NameValue: oset = CreateNV((Dictionary<string, object>)v); break;
                            case myPropInfoType.StringDictionary: oset = CreateSD((Dictionary<string, object>)v); break;
                            case myPropInfoType.Custom: oset = Reflection.Instance.CreateCustom((string)v, pi.pt); break;
                            default:
                            {
                                if (pi.IsGenericType && pi.IsValueType == false && v is List<object>)
                                {
                                    oset = CreateGenericList((List<object>)v, pi.pt, pi.bt, globaltypes);
                                }
                                else if ((pi.IsClass || pi.IsStruct || pi.IsInterface) && v is Dictionary<string, object>)
                                {
                                    oset = ParseDictionary((Dictionary<string, object>)v, globaltypes, pi.pt, pi.getter(o));
                                }
                                else if (v is List<object>)
                                {
                                    oset = CreateArray((List<object>)v, pi.pt, typeof(object), globaltypes);
                                }
                                else if (pi.IsValueType)
                                {
                                    oset = ChangeType(v, pi.changeType);
                                }
                                else
                                {
                                    oset = v;
                                }
                                break;
                            }
                        }

                        o = pi.setter(o, oset);
                    }
                }
            }

            return o;
        }

        // PORTED_RVA: 0x9589080
        private long AutoConv(object value)
        {
            if (value is string)
            {
                string s = (string)value;
                return CreateLong(s, 0, s.Length);
            }
            else
            {
                return (long)value;
            }
        }

        // PORTED_RVA: 0x958867c
        private StringDictionary CreateSD(Dictionary<string, object> d)
        {
            StringDictionary nv = new StringDictionary();
            foreach (var o in d)
            {
                nv.Add(o.Key, (string)o.Value);
            }

            return nv;
        }

        // PORTED_RVA: 0x95884c8
        private NameValueCollection CreateNV(Dictionary<string, object> d)
        {
            NameValueCollection nv = new NameValueCollection();
            foreach (var o in d)
            {
                nv.Add(o.Key, (string)o.Value);
            }

            return nv;
        }

        // PORTED_RVA: 0x9588d6c
        private void ProcessMap(object obj, Dictionary<string, myPropInfo> props, Dictionary<string, object> dic)
        {
            foreach (KeyValuePair<string, object> kv in dic)
            {
                myPropInfo p = props[kv.Key];
                object o = p.getter(obj);
                Type t = Type.GetType((string)kv.Value);
                if (t == typeof(Guid))
                {
                    p.setter(obj, CreateGuid((string)o));
                }
            }
        }

        // PORTED_RVA: 0x95895a8
        private long CreateLong(string s, int index, int count)
        {
            long num = 0L;
            bool neg = false;
            for (int x = 0; x < count; x++, index++)
            {
                char cc = s[index];
                if (cc == '-')
                {
                    neg = true;
                }
                else if (cc == '+')
                {
                    neg = false;
                }
                else
                {
                    num *= 10L;
                    num += cc - '0';
                }
            }

            if (neg)
            {
                num = -num;
            }

            return num;
        }

        // PORTED_RVA: 0x95862cc
        private int CreateInteger(string s, int index, int count)
        {
            int num = 0;
            bool neg = false;
            for (int x = 0; x < count; x++, index++)
            {
                char cc = s[index];
                if (cc == '-')
                {
                    neg = true;
                }
                else if (cc == '+')
                {
                    neg = false;
                }
                else
                {
                    num *= 10;
                    num += cc - '0';
                }
            }

            if (neg)
            {
                num = -num;
            }

            return num;
        }

        // PORTED_RVA: 0x9586374
        private object CreateEnum(Type pt, object v)
        {
            return Enum.Parse(pt, v.ToString());
        }

        // PORTED_RVA: 0x9586b10
        private Guid CreateGuid(string s)
        {
            if (s.Length > 30)
            {
                return new Guid(s);
            }
            else
            {
                return new Guid(Convert.FromBase64String(s));
            }
        }

        // PORTED_RVA: 0x95863d0
        private DateTime CreateDateTime(string value)
        {
            bool utc = false;
            if (value.Length < 19)
            {
                return DateTime.MinValue;
            }

            int year = CreateInteger(value, 0, 4);
            int month = CreateInteger(value, 5, 2);
            int day = CreateInteger(value, 8, 2);
            int hour = CreateInteger(value, 11, 2);
            int min = CreateInteger(value, 14, 2);
            int sec = CreateInteger(value, 17, 2);
            int ms = 0;
            if (value.Length > 21 && value[19] == '.')
            {
                ms = CreateInteger(value, 20, 3);
            }

            if (value[value.Length - 1] == 'Z')
            {
                utc = true;
            }

            if (_params.UseUTCDateTime == false && utc == false)
            {
                return new DateTime(year, month, day, hour, min, sec, ms);
            }
            else
            {
                return new DateTime(year, month, day, hour, min, sec, ms, DateTimeKind.Utc).ToLocalTime();
            }
        }

        // PORTED_RVA: 0x9587790
        private object CreateArray(List<object> data, Type pt, Type bt, Dictionary<string, object> globalTypes)
        {
            if (bt == null)
            {
                bt = typeof(object);
            }

            Array col = Array.CreateInstance(bt, data.Count);
            var arraytype = bt.GetElementType();
            for (int i = 0; i < data.Count; i++)
            {
                object ob = data[i];
                if (ob == null)
                {
                    continue;
                }

                if (ob is IDictionary)
                {
                    col.SetValue(ParseDictionary((Dictionary<string, object>)ob, globalTypes, bt, null), i);
                }
                else if (ob is ICollection)
                {
                    col.SetValue(CreateArray((List<object>)ob, bt, arraytype, globalTypes), i);
                }
                else
                {
                    col.SetValue(ChangeType(ob, bt), i);
                }
            }

            return col;
        }

        // PORTED_RVA: 0x95879fc
        private object CreateGenericList(List<object> data, Type pt, Type bt, Dictionary<string, object> globalTypes)
        {
            if (pt != typeof(object))
            {
                IList col = (IList)Reflection.Instance.FastCreateInstance(pt);
                var it = pt.GetGenericArguments()[0];
                foreach (object ob in data)
                {
                    if (ob is IDictionary)
                    {
                        col.Add(ParseDictionary((Dictionary<string, object>)ob, globalTypes, it, null));
                    }
                    else if (ob is List<object>)
                    {
                        if (bt.IsGenericType)
                        {
                            col.Add((List<object>)ob);
                        }
                        else
                        {
                            col.Add(((List<object>)ob).ToArray());
                        }
                    }
                    else
                    {
                        col.Add(ChangeType(ob, it));
                    }
                }

                return col;
            }

            return data;
        }

        // PORTED_RVA: 0x95890e4
        private object CreateStringKeyDictionary(Dictionary<string, object> reader, Type pt, Type[] types, Dictionary<string, object> globalTypes)
        {
            var col = (IDictionary)Reflection.Instance.FastCreateInstance(pt);
            Type arraytype = null;
            Type t2 = null;
            if (types != null)
            {
                t2 = types[1];
            }

            Type generictype = null;
            var ga = t2.GetGenericArguments();
            if (ga.Length > 0)
            {
                generictype = ga[0];
            }

            arraytype = t2.GetElementType();
            foreach (KeyValuePair<string, object> values in reader)
            {
                var key = values.Key;
                object val = null;
                if (values.Value is Dictionary<string, object>)
                {
                    val = ParseDictionary((Dictionary<string, object>)values.Value, globalTypes, t2, null);
                }
                else if (types != null && t2.IsArray)
                {
                    if (values.Value is Array)
                    {
                        val = values.Value;
                    }
                    else
                    {
                        val = CreateArray((List<object>)values.Value, t2, arraytype, globalTypes);
                    }
                }
                else if (values.Value is IList)
                {
                    val = CreateGenericList((List<object>)values.Value, t2, generictype, globalTypes);
                }
                else
                {
                    val = ChangeType(values.Value, t2);
                }

                col.Add(key, val);
            }

            return col;
        }

        // PORTED_RVA: 0x9588000
        private object CreateDictionary(List<object> reader, Type pt, Type[] types, Dictionary<string, object> globalTypes)
        {
            IDictionary col = (IDictionary)Reflection.Instance.FastCreateInstance(pt);
            Type t1 = null;
            Type t2 = null;
            if (types != null)
            {
                t1 = types[0];
                t2 = types[1];
            }

            foreach (Dictionary<string, object> values in reader)
            {
                object key = values["k"];
                object val = values["v"];
                if (key is Dictionary<string, object>)
                {
                    key = ParseDictionary((Dictionary<string, object>)key, globalTypes, t1, null);
                }
                else
                {
                    key = ChangeType(key, t1);
                }

                if (typeof(IDictionary).IsAssignableFrom(t2))
                {
                    val = RootDictionary(val, t2);
                }
                else if (val is Dictionary<string, object>)
                {
                    val = ParseDictionary((Dictionary<string, object>)val, globalTypes, t2, null);
                }
                else
                {
                    val = ChangeType(val, t2);
                }

                col.Add(key, val);
            }

            return col;
        }
    }
}
