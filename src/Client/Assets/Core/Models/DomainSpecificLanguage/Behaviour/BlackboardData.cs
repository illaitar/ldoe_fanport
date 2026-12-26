// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.BlackboardData
using System.Collections.Generic;
using Extensions;
using Kefir.Blackboard;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public sealed class BlackboardData
    {
        public enum EEntryKind
        {
            Double = 0,
            Int = 1,
            Bool = 2,
            Vector3 = 3,
            String = 4,
            BoundsList = 5,
            Vector3List = 6,
        }

        private readonly struct Entry
        {
            public readonly EEntryKind Kind;
            public readonly string Key;
            public readonly object Value;
            public readonly bool Serialization;
            public readonly BlackboardScope Scope;

            // PORTED_RVA: 0x4674a7c
            public Entry(EEntryKind kind, string key, object value, bool serialization, BlackboardScope scope)
            {
                Kind = kind;
                Key = key;
                Value = value;
                Serialization = serialization;
                Scope = scope;
            }
        }

        private const string _blackboardKey = "blackboard";
        private const string _typeDouble = "double";
        private const string _typeInt = "int";
        private const string _typeBool = "bool";
        private const string _typeVector3 = "vector3";
        private const string _typeString = "string";
        private const string _typeBoundsList = "bounds_list";
        public const string Vector3ListTypeKey = "vector3_list";
        private const string _serializationKey = "serialization";
        private const string _lifetimeKey = "lifetime";
        private const string _lifetimePersistent = "persistent";

        private readonly List<Entry> _entries = new List<Entry>();

        // PORTED_RVA: 0x4674180
        public BlackboardData(IDictionary<string, object> descrNode)
        {
            if (descrNode.ContainsKey(_blackboardKey))
            {
                ParseEntries(descrNode.GetArray(_blackboardKey));
            }
        }

        // PORTED_RVA: 0x4674950
        public BlackboardData(IList<object> entries)
        {
            ParseEntries(entries);
        }

        // PORTED_RVA: 0x46742d0
        private void ParseEntries(IList<object> array)
        {
            for (int i = 0; i < array.Count; i++)
            {
                IDictionary<string, object> node = (IDictionary<string, object>)array[i];
                string type = node.GetString("type", string.Empty);
                string key = node.GetString("key", string.Empty);
                bool serialization = node.GetBool(_serializationKey, false);
                BlackboardScope scope = ParseScope(node);

                switch (type)
                {
                    case _typeDouble:
                        _entries.Add(new Entry(EEntryKind.Double, key, node.GetDouble("value", 0.0), serialization, scope));
                        break;
                    case _typeInt:
                        _entries.Add(new Entry(EEntryKind.Int, key, node.GetInt("value", 0), serialization, scope));
                        break;
                    case _typeBool:
                        _entries.Add(new Entry(EEntryKind.Bool, key, node.GetBool("value", false), serialization, scope));
                        break;
                    case _typeVector3:
                        _entries.Add(new Entry(EEntryKind.Vector3, key, node.GetVector3("value"), serialization, scope));
                        break;
                    case _typeString:
                        _entries.Add(new Entry(EEntryKind.String, key, node.GetString("value", string.Empty), serialization, scope));
                        break;
                    case _typeBoundsList:
                        _entries.Add(new Entry(EEntryKind.BoundsList, key, ParseBoundsList(node), serialization, scope));
                        break;
                    case Vector3ListTypeKey:
                        _entries.Add(new Entry(EEntryKind.Vector3List, key, ParseVector3List(node), serialization, scope));
                        break;
                }
            }
        }

        // PORTED_RVA: 0x46749e8
        private static BlackboardScope ParseScope(IDictionary<string, object> node)
        {
            return node.GetString(_lifetimeKey, string.Empty).Equals(_lifetimePersistent)
                ? BlackboardScope.Persistent
                : BlackboardScope.Transient;
        }

        // PORTED_RVA: 0x4675050
        public void ApplyDefaults(Blackboard target)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                Entry entry = _entries[i];
                if (target.HasLocal(entry.Key))
                {
                    continue;
                }

                switch (entry.Kind)
                {
                    case EEntryKind.Double:
                        target.SetValue(entry.Key, (double)entry.Value, entry.Scope);
                        break;
                    case EEntryKind.Int:
                        target.SetValue(entry.Key, (int)entry.Value, entry.Scope);
                        break;
                    case EEntryKind.Bool:
                        target.SetValue(entry.Key, (bool)entry.Value, entry.Scope);
                        break;
                    case EEntryKind.Vector3:
                        target.SetValue(entry.Key, (Vector3)entry.Value, entry.Scope);
                        break;
                    case EEntryKind.String:
                        target.SetValue(entry.Key, (string)entry.Value, entry.Scope);
                        break;
                    case EEntryKind.BoundsList:
                        target.SetValue<IReadOnlyList<Bounds>>(entry.Key, (List<Bounds>)entry.Value, entry.Scope);
                        break;
                    case EEntryKind.Vector3List:
                        target.SetValue<IReadOnlyList<Vector3>>(entry.Key, (List<Vector3>)entry.Value, entry.Scope);
                        break;
                }
            }
        }

        // PORTED_RVA: 0x46753e0
        public bool TryGetEntryKind(string key, out EEntryKind kind)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].Key == key)
                {
                    kind = _entries[i].Kind;
                    return true;
                }
            }

            kind = default;
            return false;
        }

        // PORTED_RVA: 0x46754c8
        public bool IsSerializable(string key)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].Key == key)
                {
                    return _entries[i].Serialization;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x467559c
        public bool MatchesDefault(string key, Blackboard current)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                Entry entry = _entries[i];
                if (entry.Key != key)
                {
                    continue;
                }

                switch (entry.Kind)
                {
                    case EEntryKind.Double:
                        return current.GetValue<double>(key) == (double)entry.Value;
                    case EEntryKind.Int:
                        return current.GetValue<int>(key) == (int)entry.Value;
                    case EEntryKind.Bool:
                        return current.GetValue<bool>(key) == (bool)entry.Value;
                    case EEntryKind.Vector3:
                        return current.GetValue<Vector3>(key) == (Vector3)entry.Value;
                    case EEntryKind.String:
                        return Equals(current.GetValue<string>(key), (string)entry.Value);
                    case EEntryKind.BoundsList:
                        return current.GetValue<IReadOnlyList<Bounds>>(key) == entry.Value;
                    case EEntryKind.Vector3List:
                        return current.GetValue<IReadOnlyList<Vector3>>(key) == entry.Value;
                    default:
                        return false;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4674db8
        public static List<Vector3> ParseVector3List(IDictionary<string, object> node)
        {
            IList<object> array = node.GetArray("value");
            List<Vector3> result = new List<Vector3>(array.Count);
            for (int i = 0; i < array.Count; i++)
            {
                List<float> list = array.GetFloatList(i);
                if (list.Count >= 3)
                {
                    result.Add(new Vector3(list[0], list[1], list[2]));
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4674ad0
        private static List<Bounds> ParseBoundsList(IDictionary<string, object> node)
        {
            IList<object> array = node.GetArray("value");
            List<Bounds> result = new List<Bounds>(array.Count);
            for (int i = 0; i < array.Count; i++)
            {
                List<float> list = array.GetFloatList(i);
                if (list.Count >= 4)
                {
                    float x = list[0];
                    float z = list[1];
                    float width = list[2];
                    float height = list[3];
                    float halfWidth = width * 0.5f;
                    float halfHeight = height * 0.5f;
                    result.Add(new Bounds(new Vector3(x + halfWidth, 0f, z + halfHeight), new Vector3(width, 0f, height)));
                }
            }

            return result;
        }
    }
}
