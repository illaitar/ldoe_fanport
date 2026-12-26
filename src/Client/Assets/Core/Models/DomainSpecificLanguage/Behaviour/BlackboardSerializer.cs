// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.BlackboardSerializer
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Any;
using Extensions;
using Kefir.Blackboard;
using Kefir.Blackboard.Serialization;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public sealed class BlackboardSerializer
    {
        private const string _behaviourIdKey = "behaviour_id";
        private const string _valuesKey = "values";

        private readonly BlackboardTypeRegistry _registry;
        private readonly Dictionary<string, IBlackboardValueCodec> _codecsByKey;
        private static BlackboardSerializer _default;

        // PORTED_RVA: 0x4675c50
        public static BlackboardSerializer Default => _default ??= CreateDefault();

        // PORTED_RVA: 0x4676898
        public BlackboardTypeRegistry Registry => _registry;

        // PORTED_RVA: 0x46768a0
        public BlackboardSerializer(BlackboardTypeRegistry registry, Dictionary<string, IBlackboardValueCodec> codecsByKey)
        {
            _registry = registry;
            _codecsByKey = codecsByKey;
        }

        // PORTED_RVA: 0x46768e4
        public bool HasValues(Blackboard blackboard, IBlackboardSerializationPolicy policy)
        {
            foreach (BlackboardVariable variable in blackboard.Variables)
            {
                if (TryResolveCodec(variable, policy, out _, out _))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4676ba4
        public void Write(ISerializeWriter writer, Blackboard blackboard, IBlackboardSerializationPolicy policy, string behaviourId)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(_behaviourIdKey, behaviourId ?? string.Empty);
            writer.NextValue();
            writer.WriteKey(_valuesKey);
            writer.WriteDictionaryStart();

            bool first = true;
            foreach (BlackboardVariable variable in blackboard.Variables)
            {
                if (!TryResolveCodec(variable, policy, out BlackboardTypeRegistry.Registration registration, out IBlackboardValueCodec codec))
                {
                    continue;
                }

                if (!first)
                {
                    writer.NextValue();
                }

                writer.WriteKey(variable.Key);
                writer.WriteDictionaryStart();
                writer.WriteKeyValue("type", registration.TypeKey);
                writer.NextValue();
                writer.WriteKey("value");
                codec.Write(writer, variable);
                writer.WriteDictionaryEnd();
                first = false;
            }

            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x4676a4c
        private bool TryResolveCodec(BlackboardVariable variable, IBlackboardSerializationPolicy policy, out BlackboardTypeRegistry.Registration registration, out IBlackboardValueCodec codec)
        {
            codec = null;
            if (!policy.ShouldSerialize(variable.Key))
            {
                registration = default;
                return false;
            }

            if (!_registry.TryGetByType(variable.ValueType, out registration))
            {
                return false;
            }

            return _codecsByKey.TryGetValue(registration.TypeKey, out codec);
        }

        // PORTED_RVA: 0x46773a8
        public string Read(IDictionary<string, object> node, Blackboard blackboard)
        {
            string behaviourId = node.GetString(_behaviourIdKey, string.Empty);
            IDictionary<string, object> valuesNode = node.TryGetNode(_valuesKey);
            foreach (KeyValuePair<string, object> kvp in valuesNode)
            {
                if (kvp.Value is IDictionary<string, object> entryNode)
                {
                    string typeKey = entryNode.GetString("type", string.Empty);
                    TryApplyEntry(typeKey, entryNode, kvp.Key, blackboard, BlackboardScope.Persistent);
                }
            }

            return behaviourId;
        }

        // PORTED_RVA: 0x467775c
        public bool TryApplyEntry(string typeKey, IDictionary<string, object> valueNode, string key, Blackboard target, BlackboardScope scope)
        {
            if (_codecsByKey.TryGetValue(typeKey, out IBlackboardValueCodec codec))
            {
                codec.ReadInto(valueNode, target, key, scope);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x4675cc4
        private static BlackboardSerializer CreateDefault()
        {
            BlackboardTypeRegistry registry = new BlackboardTypeRegistry();
            Dictionary<string, IBlackboardValueCodec> codecsByKey = new Dictionary<string, IBlackboardValueCodec>();

            void Add<T>(string typeKey, Action<ISerializeWriter, T> write, Func<IDictionary<string, object>, T> read)
            {
                registry.Register<T>(typeKey);
                codecsByKey[typeKey] = new BlackboardValueCodec<T>(write, read);
            }

            // PORTED_RVA: 0x467787c
            static void WriteVector3List(ISerializeWriter writer, IReadOnlyList<Vector3> value)
            {
                writer.WriteArrayStart();
                for (int i = 0; i < value.Count; i++)
                {
                    if (i != 0)
                    {
                        writer.NextValue();
                    }

                    writer.WriteValue(value[i]);
                }

                writer.WriteArrayEnd();
            }

            Add<int>("int", (w, v) => w.WriteValue(v), node => node.TryGetValue("value", out object v) ? Convert.ToInt32(v, CultureInfo.InvariantCulture) : 0);
            Add<long>("long", (w, v) => w.WriteValue(v), node => node.TryGetValue("value", out object v) ? Convert.ToInt64(v, CultureInfo.InvariantCulture) : 0L);
            Add<float>("float", (w, v) => w.WriteValue(v), node => node.TryGetValue("value", out object v) ? Convert.ToSingle(v, CultureInfo.InvariantCulture) : 0f);
            Add<double>("double", (w, v) => w.WriteValue(v), node => node.TryGetValue("value", out object v) ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0.0);
            Add<bool>("bool", (w, v) => w.WriteValue(v), node => node.TryGetValue("value", out object v) ? Convert.ToBoolean(v, CultureInfo.InvariantCulture) : false);
            Add<string>("string", (w, v) => w.WriteValue(v), node => node.TryGetValue("value", out object v) ? (v?.ToString() ?? string.Empty) : string.Empty);
            Add<Vector3>("vector3", (w, v) => w.WriteValue(v), node => node.GetFloatList("value").Count > 0 ? node.GetVector3("value") : default);
            Add<IReadOnlyList<Vector3>>(BlackboardData.Vector3ListTypeKey, WriteVector3List, BlackboardData.ParseVector3List);

            return new BlackboardSerializer(registry, codecsByKey);
        }
    }
}
