// PORTED_CLASS: LocalPackages.Producer.Runtime.EventFilterMatcher
using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Core.Manager.GameEvents;
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    public static class EventFilterMatcher
    {
        private readonly struct MemberAccessor
        {
            private readonly FieldInfo _field;
            private readonly PropertyInfo _property;

            // PORTED_RVA: 0x5c2f188
            private MemberAccessor(FieldInfo field, PropertyInfo property)
            {
                _field = field;
                _property = property;
            }

            // PORTED_RVA: 0x5c2f06c
            public static MemberAccessor ForField(FieldInfo field) => new MemberAccessor(field, null);

            // PORTED_RVA: 0x5c2f0a8
            public static MemberAccessor ForProperty(PropertyInfo property) => new MemberAccessor(null, property);

            // PORTED_RVA: 0x5c2ed50
            public object GetValue(object source)
            {
                if (_field != null)
                    return _field.GetValue(source);

                return _property.GetValue(source);
            }
        }

        // PORTED_RVA: 0x5c2f0f0
        private static readonly Dictionary<Type, Dictionary<string, MemberAccessor>> MemberCaches = new Dictionary<Type, Dictionary<string, MemberAccessor>>();

        // PORTED_RVA: 0x5c2e084
        public static bool Matches(IDictionary<string, object> filter, IDictionary<string, object> data)
        {
            if (filter == null || filter.Count == 0)
                return true;

            if (data == null)
                return false;

            foreach (KeyValuePair<string, object> kvp in filter)
            {
                if (!data.TryGetValue(kvp.Key, out object actual))
                    return false;

                if (!MatchesValue(kvp.Value, actual))
                    return false;
            }

            return true;
        }

        // PORTED_RVA: 0x5c2e59c
        public static bool Matches(IDictionary<string, object> filter, IGameEventData data)
        {
            if (filter == null || filter.Count == 0)
                return true;

            if (data == null)
                return false;

            if (data is IDictionary<string, object> dict)
                return Matches(filter, dict);

            return MatchesTyped(filter, data);
        }

        // PORTED_RVA: 0x5c2e6cc
        private static bool MatchesTyped(IDictionary<string, object> filter, IGameEventData data)
        {
            Dictionary<string, MemberAccessor> cache = GetMemberCache(data.GetType());
            foreach (KeyValuePair<string, object> kvp in filter)
            {
                if (!cache.TryGetValue(kvp.Key, out MemberAccessor accessor))
                    return false;

                object actual = accessor.GetValue(data);
                if (!MatchesValue(kvp.Value, actual))
                    return false;
            }

            return true;
        }

        // PORTED_RVA: 0x5c2e494
        private static bool MatchesValue(object expected, object actual)
        {
            if (TryGetMap(expected, out IDictionary<string, object> expectedMap))
            {
                if (!TryGetMap(actual, out IDictionary<string, object> actualMap))
                    return false;

                return Matches(expectedMap, actualMap);
            }

            return MatchValue(actual, expected);
        }

        // PORTED_RVA: 0x5c2edec
        private static bool MatchValue(object actual, object expected)
        {
            if (ReferenceEquals(actual, expected))
                return true;

            if (actual == null || expected == null)
                return false;

            if (actual is string actualStr)
            {
                string expectedStr = expected as string ?? expected.ToString();
                return string.Equals(actualStr, expectedStr, StringComparison.OrdinalIgnoreCase);
            }

            if (actual.Equals(expected))
                return true;

            return string.Equals(actual.ToString(), expected.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        // PORTED_RVA: 0x5c2edb8
        private static bool TryGetMap(object value, out IDictionary<string, object> map)
        {
            map = RawNode.ToObjectMap(value);
            return map != null;
        }

        // PORTED_RVA: 0x5c2ea64
        private static Dictionary<string, MemberAccessor> GetMemberCache(Type type)
        {
            if (MemberCaches.TryGetValue(type, out Dictionary<string, MemberAccessor> cache))
                return cache;

            cache = new Dictionary<string, MemberAccessor>();
            foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                cache[ToSnakeCase(field.Name)] = MemberAccessor.ForField(field);
            }

            foreach (PropertyInfo prop in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                if (prop.CanRead && prop.GetIndexParameters().Length == 0)
                {
                    cache[ToSnakeCase(prop.Name)] = MemberAccessor.ForProperty(prop);
                }
            }

            MemberCaches[type] = cache;
            return cache;
        }

        // PORTED_RVA: 0x5c2eea4
        private static string ToSnakeCase(string name)
        {
            char[] buffer = new char[name.Length * 2];
            int length = 0;

            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (i > 0 && char.IsUpper(c))
                {
                    char prev = name[i - 1];
                    if (char.IsLower(prev) || char.IsDigit(prev))
                        buffer[length++] = '_';
                }

                buffer[length++] = char.ToLowerInvariant(c);
            }

            return new string(buffer, 0, length);
        }
    }
}
