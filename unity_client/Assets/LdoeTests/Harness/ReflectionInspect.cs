using System;
using System.Reflection;

namespace Ldoe.Tests.Harness
{
    public static class ReflectionInspect
    {
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

        public static object TryGet(object obj, string name)
        {
            if (obj == null) return null;
            for (Type t = obj.GetType(); t != null; t = t.BaseType)
            {
                PropertyInfo p = t.GetProperty(name, Flags);
                if (p != null) return p.GetValue(obj);
                FieldInfo f = t.GetField(name, Flags);
                if (f != null) return f.GetValue(obj);
            }
            return null;
        }

        public static object Get(object obj, string name)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj), $"ReflectionInspect.Get('{name}') called on null target");
            }
            for (Type t = obj.GetType(); t != null; t = t.BaseType)
            {
                PropertyInfo p = t.GetProperty(name, Flags);
                if (p != null) return p.GetValue(obj);
                FieldInfo f = t.GetField(name, Flags);
                if (f != null) return f.GetValue(obj);
            }
            throw new MissingMemberException(obj.GetType().FullName, name);
        }

        public static void SetField(object obj, string name, object value)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj), $"ReflectionInspect.SetField('{name}') called on null target");
            }
            for (Type t = obj.GetType(); t != null; t = t.BaseType)
            {
                FieldInfo f = t.GetField(name, Flags);
                if (f != null)
                {
                    f.SetValue(obj, value);
                    return;
                }
            }
            throw new MissingFieldException(obj.GetType().FullName, name);
        }

        public static object Call(object obj, string methodName, params object[] args)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj), $"ReflectionInspect.Call('{methodName}') called on null target");
            }
            int argCount = args?.Length ?? 0;
            for (Type t = obj.GetType(); t != null; t = t.BaseType)
            {
                foreach (MethodInfo m in t.GetMethods(Flags))
                {
                    if (m.Name != methodName) continue;
                    ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length != argCount) continue;
                    return m.Invoke(obj, args);
                }
            }
            throw new MissingMethodException(obj.GetType().FullName, $"{methodName}({argCount} args)");
        }
    }
}
