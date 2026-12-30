// PORTED_CLASS: fastJSON.Reflection
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace fastJSON
{
    internal sealed class Reflection
    {
        // PORTED_RVA: 0x9590664
        // PORTED_RVA: 0x9590770
        // PORTED_RVA: 0x9590784
        // PORTED_RVA: 0x95907ac
        internal delegate object GenericSetter(object target, object value);

        // PORTED_RVA: 0x95907b8
        // PORTED_RVA: 0x95908c0
        // PORTED_RVA: 0x95908d4
        // PORTED_RVA: 0x95908f4
        internal delegate object GenericGetter(object obj);

        // PORTED_RVA: 0x9590900
        // PORTED_RVA: 0x959099c
        // PORTED_RVA: 0x95909b0
        // PORTED_RVA: 0x95909cc
        private delegate object CreateObject();

        // PORTED_RVA: 0x958e53c
        private static readonly Reflection instance = new Reflection();

        private SafeDictionary<Type, string> _tyname = new SafeDictionary<Type, string>();
        private SafeDictionary<string, Type> _typecache = new SafeDictionary<string, Type>();
        private SafeDictionary<Type, CreateObject> _constrcache = new SafeDictionary<Type, CreateObject>();
        private SafeDictionary<Type, Getters[]> _getterscache = new SafeDictionary<Type, Getters[]>();
        private SafeDictionary<string, Dictionary<string, myPropInfo>> _propertycache = new SafeDictionary<string, Dictionary<string, myPropInfo>>();
        private SafeDictionary<Type, Type[]> _genericTypes = new SafeDictionary<Type, Type[]>();
        private SafeDictionary<Type, Type> _genericTypeDef = new SafeDictionary<Type, Type>();
        internal UnicodeEncoding unicode = new UnicodeEncoding();
        internal UTF8Encoding utf8 = new UTF8Encoding();
        internal SafeDictionary<Type, Serialize> _customSerializer = new SafeDictionary<Type, Serialize>();
        internal SafeDictionary<Type, Deserialize> _customDeserializer = new SafeDictionary<Type, Deserialize>();

        // PORTED_RVA: 0x958e910
        public static Reflection Instance
        {
            get { return instance; }
        }

        // PORTED_RVA: 0x958e5a0
        private Reflection()
        {
        }

        // PORTED_RVA: 0x9586978
        internal object CreateCustom(string v, Type type)
        {
            Deserialize d;
            _customDeserializer.TryGetValue(type, out d);
            return d(v);
        }

        // PORTED_RVA: 0x9584614
        internal void RegisterCustomType(Type type, Serialize serializer, Deserialize deserializer)
        {
            if (type != null && serializer != null && deserializer != null)
            {
                _customSerializer.Add(type, serializer);
                _customDeserializer.Add(type, deserializer);
                Instance.ResetPropertyCache();
            }
        }

        // PORTED_RVA: 0x95868e0
        internal bool IsTypeRegistered(Type t)
        {
            if (_customSerializer.Count == 0)
            {
                return false;
            }

            Serialize s;
            return _customSerializer.TryGetValue(t, out s);
        }

        // PORTED_RVA: 0x95825c4
        public Type GetGenericTypeDefinition(Type t)
        {
            Type tt = null;
            if (_genericTypeDef.TryGetValue(t, out tt))
            {
                return tt;
            }

            tt = t.GetGenericTypeDefinition();
            _genericTypeDef.Add(t, tt);
            return tt;
        }

        // PORTED_RVA: 0x9586cf8
        public Type[] GetGenericArguments(Type t)
        {
            Type[] tt = null;
            if (_genericTypes.TryGetValue(t, out tt))
            {
                return tt;
            }

            tt = t.GetGenericArguments();
            _genericTypes.Add(t, tt);
            return tt;
        }

        // PORTED_RVA: 0x958892c
        public Dictionary<string, myPropInfo> Getproperties(Type type, string typename)
        {
            Dictionary<string, myPropInfo> sd = null;
            if (_propertycache.TryGetValue(typename, out sd))
            {
                return sd;
            }

            sd = new Dictionary<string, myPropInfo>();
            PropertyInfo[] pr = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            foreach (PropertyInfo p in pr)
            {
                if (p.GetIndexParameters().Length > 0)
                {
                    continue;
                }

                myPropInfo d = CreateMyProp(p.PropertyType, p.Name);
                d.setter = CreateSetMethod(type, p);
                if (d.setter != null)
                {
                    d.CanWrite = true;
                }

                d.getter = CreateGetMethod(type, p);
                sd.Add(p.Name.ToLower(), d);
            }

            FieldInfo[] fi = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            foreach (FieldInfo f in fi)
            {
                myPropInfo d = CreateMyProp(f.FieldType, f.Name);
                if (f.IsLiteral == false)
                {
                    d.setter = CreateSetField(type, f);
                    if (d.setter != null)
                    {
                        d.CanWrite = true;
                    }

                    d.getter = CreateGetField(type, f);
                    sd.Add(f.Name.ToLower(), d);
                }
            }

            _propertycache.Add(typename, sd);
            return sd;
        }

        // PORTED_RVA: 0x958e9e4
        private myPropInfo CreateMyProp(Type t, string name)
        {
            myPropInfo d = new myPropInfo();
            myPropInfoType d_type = myPropInfoType.Unknown;

            if (t == typeof(int) || t == typeof(int?)) d_type = myPropInfoType.Int;
            else if (t == typeof(long) || t == typeof(long?)) d_type = myPropInfoType.Long;
            else if (t == typeof(string)) d_type = myPropInfoType.String;
            else if (t == typeof(bool) || t == typeof(bool?)) d_type = myPropInfoType.Bool;
            else if (t == typeof(DateTime) || t == typeof(DateTime?)) d_type = myPropInfoType.DateTime;
            else if (t.IsEnum) d_type = myPropInfoType.Enum;
            else if (t == typeof(Guid) || t == typeof(Guid?)) d_type = myPropInfoType.Guid;
            else if (t == typeof(StringDictionary)) d_type = myPropInfoType.StringDictionary;
            else if (t == typeof(NameValueCollection)) d_type = myPropInfoType.NameValue;
            else if (t.IsArray)
            {
                d.bt = t.GetElementType();
                if (t == typeof(byte[]))
                {
                    d_type = myPropInfoType.ByteArray;
                }
                else
                {
                    d_type = myPropInfoType.Array;
                }
            }
            else if (t.Name.Contains("Dictionary"))
            {
                d.GenericTypes = Instance.GetGenericArguments(t);
                if (d.GenericTypes.Length > 0 && d.GenericTypes[0] == typeof(string))
                {
                    d_type = myPropInfoType.StringKeyDictionary;
                }
                else
                {
                    d_type = myPropInfoType.Dictionary;
                }
            }
            else if (IsTypeRegistered(t))
            {
                d_type = myPropInfoType.Custom;
            }

            if (t.IsValueType && !t.IsPrimitive && !t.IsEnum && t != typeof(decimal))
            {
                d.IsStruct = true;
            }

            d.IsInterface = t.IsInterface;
            d.IsClass = t.IsClass;
            d.IsValueType = t.IsValueType;
            if (t.IsGenericType)
            {
                d.IsGenericType = true;
                d.bt = t.GetGenericArguments()[0];
            }

            d.pt = t;
            d.Name = name;
            d.changeType = GetChangeType(t);
            d.Type = d_type;
            return d;
        }

        // PORTED_RVA: 0x959051c
        private Type GetChangeType(Type conversionType)
        {
            if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
            {
                return Instance.GetGenericArguments(conversionType)[0];
            }

            return conversionType;
        }

        // PORTED_RVA: 0x958d8e0
        internal string GetTypeAssemblyName(Type t)
        {
            string val = "";
            if (_tyname.TryGetValue(t, out val))
            {
                return val;
            }

            string s = t.AssemblyQualifiedName;
            _tyname.Add(t, s);
            return s;
        }

        // PORTED_RVA: 0x958882c
        internal Type GetTypeFromCache(string typename)
        {
            Type val = null;
            if (_typecache.TryGetValue(typename, out val))
            {
                return val;
            }

            Type t = Type.GetType(typename);
            _typecache.Add(typename, t);
            return t;
        }

        // PORTED_RVA: 0x9586db8
        internal object FastCreateInstance(Type objtype)
        {
            CreateObject c = null;
            if (_constrcache.TryGetValue(objtype, out c))
            {
                return c();
            }

            try
            {
                if (objtype.IsClass)
                {
                    DynamicMethod dynMethod = new DynamicMethod("_", objtype, null);
                    ILGenerator ilGen = dynMethod.GetILGenerator();
                    ilGen.Emit(OpCodes.Newobj, objtype.GetConstructor(Type.EmptyTypes));
                    ilGen.Emit(OpCodes.Ret);
                    c = (CreateObject)dynMethod.CreateDelegate(typeof(CreateObject));
                }
                else
                {
                    DynamicMethod dynMethod = new DynamicMethod("_", typeof(object), null);
                    ILGenerator ilGen = dynMethod.GetILGenerator();
                    var lv = ilGen.DeclareLocal(objtype);
                    ilGen.Emit(OpCodes.Ldloca_S, lv);
                    ilGen.Emit(OpCodes.Initobj, objtype);
                    ilGen.Emit(OpCodes.Ldloc_0);
                    ilGen.Emit(OpCodes.Box, objtype);
                    ilGen.Emit(OpCodes.Ret);
                    c = (CreateObject)dynMethod.CreateDelegate(typeof(CreateObject));
                }
            }
            catch
            {
                c = () => Activator.CreateInstance(objtype);
            }

            _constrcache.Add(objtype, c);
            return c();
        }

        // PORTED_RVA: 0x958fc70
        internal static GenericSetter CreateSetField(Type type, FieldInfo fieldInfo)
        {
            try
            {
                Type[] arguments = new Type[2];
                arguments[0] = arguments[1] = typeof(object);
                DynamicMethod dynamicSet = new DynamicMethod("_", typeof(object), arguments, type);
                ILGenerator il = dynamicSet.GetILGenerator();
                if (!type.IsClass)
                {
                    var lv = il.DeclareLocal(type);
                    il.Emit(OpCodes.Ldarg_0);
                    il.Emit(OpCodes.Unbox_Any, type);
                    il.Emit(OpCodes.Stloc_0);
                    il.Emit(OpCodes.Ldloca_S, lv);
                    il.Emit(OpCodes.Ldarg_1);
                    if (fieldInfo.FieldType.IsClass)
                    {
                        il.Emit(OpCodes.Castclass, fieldInfo.FieldType);
                    }
                    else
                    {
                        il.Emit(OpCodes.Unbox_Any, fieldInfo.FieldType);
                    }

                    il.Emit(OpCodes.Stfld, fieldInfo);
                    il.Emit(OpCodes.Ldloc_0);
                    il.Emit(OpCodes.Box, type);
                    il.Emit(OpCodes.Ret);
                }
                else
                {
                    il.Emit(OpCodes.Ldarg_0);
                    il.Emit(OpCodes.Ldarg_1);
                    if (fieldInfo.FieldType.IsValueType)
                    {
                        il.Emit(OpCodes.Unbox_Any, fieldInfo.FieldType);
                    }

                    il.Emit(OpCodes.Stfld, fieldInfo);
                    il.Emit(OpCodes.Ldarg_0);
                    il.Emit(OpCodes.Ret);
                }

                return (GenericSetter)dynamicSet.CreateDelegate(typeof(GenericSetter));
            }
            catch
            {
                return (target, value) =>
                {
                    fieldInfo.SetValue(target, value);
                    return target;
                };
            }
        }

        // PORTED_RVA: 0x958f0fc
        internal static GenericSetter CreateSetMethod(Type type, PropertyInfo propertyInfo)
        {
            MethodInfo setMethod = propertyInfo.GetSetMethod();
            if (setMethod == null)
            {
                return null;
            }

            try
            {
                Type[] arguments = new Type[2];
                arguments[0] = arguments[1] = typeof(object);
                DynamicMethod setter = new DynamicMethod("_", typeof(object), arguments);
                ILGenerator il = setter.GetILGenerator();
                if (!type.IsClass)
                {
                    var lv = il.DeclareLocal(type);
                    il.Emit(OpCodes.Ldarg_0);
                    il.Emit(OpCodes.Unbox_Any, type);
                    il.Emit(OpCodes.Stloc_0);
                    il.Emit(OpCodes.Ldloca_S, lv);
                    il.Emit(OpCodes.Ldarg_1);
                    if (propertyInfo.PropertyType.IsClass)
                    {
                        il.Emit(OpCodes.Castclass, propertyInfo.PropertyType);
                    }
                    else
                    {
                        il.Emit(OpCodes.Unbox_Any, propertyInfo.PropertyType);
                    }

                    il.EmitCall(OpCodes.Call, setMethod, null);
                    il.Emit(OpCodes.Ldloc_0);
                    il.Emit(OpCodes.Box, type);
                }
                else
                {
                    if (!setMethod.IsStatic)
                    {
                        il.Emit(OpCodes.Ldarg_0);
                        il.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
                        il.Emit(OpCodes.Ldarg_1);
                        if (propertyInfo.PropertyType.IsClass)
                        {
                            il.Emit(OpCodes.Castclass, propertyInfo.PropertyType);
                        }
                        else
                        {
                            il.Emit(OpCodes.Unbox_Any, propertyInfo.PropertyType);
                        }

                        il.EmitCall(OpCodes.Callvirt, setMethod, null);
                        il.Emit(OpCodes.Ldarg_0);
                    }
                    else
                    {
                        il.Emit(OpCodes.Ldarg_0);
                        il.Emit(OpCodes.Ldarg_1);
                        if (propertyInfo.PropertyType.IsClass)
                        {
                            il.Emit(OpCodes.Castclass, propertyInfo.PropertyType);
                        }
                        else
                        {
                            il.Emit(OpCodes.Unbox_Any, propertyInfo.PropertyType);
                        }

                        il.Emit(OpCodes.Call, setMethod);
                    }
                }

                il.Emit(OpCodes.Ret);
                return (GenericSetter)setter.CreateDelegate(typeof(GenericSetter));
            }
            catch
            {
                return (target, value) =>
                {
                    setMethod.Invoke(setMethod.IsStatic ? null : target, new[] { value });
                    return target;
                };
            }
        }

        // PORTED_RVA: 0x959018c
        internal static GenericGetter CreateGetField(Type type, FieldInfo fieldInfo)
        {
            try
            {
                DynamicMethod dynamicGet = new DynamicMethod("_", typeof(object), new Type[] { typeof(object) }, type);
                ILGenerator il = dynamicGet.GetILGenerator();
                if (!type.IsClass)
                {
                    var lv = il.DeclareLocal(type);
                    il.Emit(OpCodes.Ldarg_0);
                    il.Emit(OpCodes.Unbox_Any, type);
                    il.Emit(OpCodes.Stloc_0);
                    il.Emit(OpCodes.Ldloca_S, lv);
                    il.Emit(OpCodes.Ldfld, fieldInfo);
                    if (fieldInfo.FieldType.IsValueType)
                    {
                        il.Emit(OpCodes.Box, fieldInfo.FieldType);
                    }
                }
                else
                {
                    il.Emit(OpCodes.Ldarg_0);
                    il.Emit(OpCodes.Ldfld, fieldInfo);
                    if (fieldInfo.FieldType.IsValueType)
                    {
                        il.Emit(OpCodes.Box, fieldInfo.FieldType);
                    }
                }

                il.Emit(OpCodes.Ret);
                return (GenericGetter)dynamicGet.CreateDelegate(typeof(GenericGetter));
            }
            catch
            {
                return target => fieldInfo.GetValue(target);
            }
        }

        // PORTED_RVA: 0x958f7cc
        internal static GenericGetter CreateGetMethod(Type type, PropertyInfo propertyInfo)
        {
            MethodInfo getMethod = propertyInfo.GetGetMethod();
            if (getMethod == null)
            {
                return null;
            }

            try
            {
                DynamicMethod getter = new DynamicMethod("_", typeof(object), new Type[] { typeof(object) }, type);
                ILGenerator il = getter.GetILGenerator();
                if (!type.IsClass)
                {
                    var lv = il.DeclareLocal(type);
                    il.Emit(OpCodes.Ldarg_0);
                    il.Emit(OpCodes.Unbox_Any, type);
                    il.Emit(OpCodes.Stloc_0);
                    il.Emit(OpCodes.Ldloca_S, lv);
                    il.EmitCall(OpCodes.Call, getMethod, null);
                    if (propertyInfo.PropertyType.IsValueType)
                    {
                        il.Emit(OpCodes.Box, propertyInfo.PropertyType);
                    }
                }
                else
                {
                    if (!getMethod.IsStatic)
                    {
                        il.Emit(OpCodes.Ldarg_0);
                        il.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
                        il.EmitCall(OpCodes.Callvirt, getMethod, null);
                    }
                    else
                    {
                        il.Emit(OpCodes.Call, getMethod);
                    }

                    if (propertyInfo.PropertyType.IsValueType)
                    {
                        il.Emit(OpCodes.Box, propertyInfo.PropertyType);
                    }
                }

                il.Emit(OpCodes.Ret);
                return (GenericGetter)getter.CreateDelegate(typeof(GenericGetter));
            }
            catch
            {
                return target => getMethod.Invoke(getMethod.IsStatic ? null : target, null);
            }
        }

        // PORTED_RVA: 0x958da00
        internal Getters[] GetGetters(Type type, bool ShowReadOnlyProperties, List<Type> IgnoreAttributes)
        {
            Getters[] val = null;
            if (_getterscache.TryGetValue(type, out val))
            {
                return val;
            }

            PropertyInfo[] bf = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            List<Getters> getters = new List<Getters>();
            foreach (PropertyInfo p in bf)
            {
                if (p.GetIndexParameters().Length > 0)
                {
                    continue;
                }

                if (!p.CanWrite && ShowReadOnlyProperties == false)
                {
                    continue;
                }

                if (IgnoreAttributes != null)
                {
                    bool found = false;
                    foreach (var ignoreAttr in IgnoreAttributes)
                    {
                        if (p.IsDefined(ignoreAttr, false))
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found)
                    {
                        continue;
                    }
                }

                GenericGetter g = CreateGetMethod(type, p);
                if (g != null)
                {
                    Getters gg = new Getters();
                    gg.Getter = g;
                    gg.Name = p.Name;
                    gg.lcName = p.Name.ToLower();
                    getters.Add(gg);
                }
            }

            FieldInfo[] fi = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            foreach (var f in fi)
            {
                if (IgnoreAttributes != null)
                {
                    bool found = false;
                    foreach (var ignoreAttr in IgnoreAttributes)
                    {
                        if (f.IsDefined(ignoreAttr, false))
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found)
                    {
                        continue;
                    }
                }

                if (f.IsLiteral == false)
                {
                    GenericGetter g = CreateGetField(type, f);
                    if (g != null)
                    {
                        Getters gg = new Getters();
                        gg.Getter = g;
                        gg.Name = f.Name;
                        gg.lcName = f.Name.ToLower();
                        getters.Add(gg);
                    }
                }
            }

            val = getters.ToArray();
            _getterscache.Add(type, val);
            return val;
        }

        // PORTED_RVA: 0x958e968
        internal void ResetPropertyCache()
        {
            _propertycache = new SafeDictionary<string, Dictionary<string, myPropInfo>>();
        }

        // PORTED_RVA: 0x95847e8
        internal void ClearReflectionCache()
        {
            _tyname = new SafeDictionary<Type, string>();
            _typecache = new SafeDictionary<string, Type>();
            _constrcache = new SafeDictionary<Type, CreateObject>();
            _getterscache = new SafeDictionary<Type, Getters[]>();
            _propertycache = new SafeDictionary<string, Dictionary<string, myPropInfo>>();
            _genericTypes = new SafeDictionary<Type, Type[]>();
            _genericTypeDef = new SafeDictionary<Type, Type>();
        }
    }
}
