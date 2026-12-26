// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerTaskDescription
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Core.Models.Typed;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.Descriptions
{
    public abstract class ProducerTaskDescription : IProducerTaskDescription, ITyped, IProducerNodeValidator
    {
        private readonly Dictionary<string, string> _blackboardKeys = new Dictionary<string, string>();
        private readonly Dictionary<string, ProducerInputBinding> _inputBindings = new Dictionary<string, ProducerInputBinding>();
        private readonly List<ProducerNodeParseDiagnostic> _parseDiagnostics = new List<ProducerNodeParseDiagnostic>();

        // PORTED_RVA: 0x44d7c04
        private static readonly Dictionary<Type, List<string>> _bbKeyCache = new Dictionary<Type, List<string>>();

        // PORTED_RVA: 0x44d4484
        [FieldExclude]
        public string Type { get; }

        // PORTED_RVA: 0x44d448c
        [FieldExclude]
        public string Id { get; }

        // PORTED_RVA: 0x44d4494
        [FieldExclude]
        public IReadOnlyList<ProducerNodeParseDiagnostic> ParseDiagnostics => _parseDiagnostics;

        // PORTED_RVA: 0x44d5440
        [FieldExclude]
        public virtual bool IsPulseDecision => ProducerNodeSchema.IsDefaultPulseDecision(Type);

        // PORTED_RVA: 0x44d549c
        internal bool HasInputBindings => _inputBindings.Count > 0;

        // PORTED_RVA: 0x44d449c
        protected ProducerTaskDescription(IDictionary<string, object> descrNode)
        {
            if (descrNode == null)
            {
                descrNode = new Dictionary<string, object>();
            }

            Type = descrNode.GetString("type", string.Empty);
            Id = descrNode.GetString("id", string.Empty);
            ParseBlackboardKeys(descrNode);
            ParseInputBindings(descrNode);
        }

        // PORTED_RVA: 0x44d51ec
        public string GetKey(string propertyName)
        {
            string key = ToSnakeCase(propertyName);
            return _blackboardKeys.TryGetValue(key, out string value) ? value : string.Empty;
        }

        // PORTED_RVA: 0x44d5364
        public virtual void Validate(IProducerNodeValidationContext context)
        {
        }

        // PORTED_RVA: 0x44d5368
        public virtual IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return ProducerNodeSchema.GetStaticFlowOutputSpecs(GetType());
        }

        // PORTED_RVA: 0x44d53d4
        public virtual bool TryGetIsInstantForValidation(out bool isInstant)
        {
            return ProducerNodeSchema.TryGetDefaultIsInstant(Type, out isInstant);
        }

        // PORTED_RVA: 0x44d46b4
        private void ParseBlackboardKeys(IDictionary<string, object> descrNode)
        {
            Type type = GetType();
            if (!_bbKeyCache.TryGetValue(type, out List<string> keys))
            {
                keys = new List<string>();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].GetCustomAttribute<BlackboardKeyAttribute>() != null)
                    {
                        keys.Add(ToSnakeCase(properties[i].Name));
                    }
                }

                FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
                for (int i = 0; i < fields.Length; i++)
                {
                    if (fields[i].GetCustomAttribute<BlackboardKeyAttribute>() != null)
                    {
                        keys.Add(ToSnakeCase(fields[i].Name));
                    }
                }

                _bbKeyCache[type] = keys;
            }

            foreach (string key in keys)
            {
                _blackboardKeys[key] = descrNode.GetString(key, string.Empty) ?? string.Empty;
            }
        }

        // PORTED_RVA: 0x44d54f8
        public ProducerInputBinding GetInputBinding(string jsonKey)
        {
            return _inputBindings.GetValueOrDefault(jsonKey);
        }

        // PORTED_RVA: 0x44d5550
        public IEnumerable<ProducerInputBinding> GetInputBindings()
        {
            return _inputBindings.Values;
        }

        // PORTED_RVA: 0x44d55a0
        public virtual IEnumerable<ProducerInputBinding> GetActiveInputBindings()
        {
            return GetInputBindings();
        }

        // PORTED_RVA: 0x44d55a4
        public virtual bool TryGetDeclaredInputValueType(string rootJsonKey, out Type valueType)
        {
            valueType = null;
            return false;
        }

        // PORTED_RVA: 0x44d55c4
        public bool HasRootInputBinding(string rootJsonKey)
        {
            foreach (ProducerInputBinding binding in _inputBindings.Values)
            {
                if (binding.Target.IsRoot && binding.Target.MatchesRoot(rootJsonKey))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x44d5758
        public bool HasInputBinding(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            return _inputBindings.ContainsKey(path);
        }

        // PORTED_RVA: 0x44d57d0
        public bool HasAnyInputBindingUnder(string rootJsonKey)
        {
            foreach (ProducerInputBinding binding in _inputBindings.Values)
            {
                if (binding.Target.MatchesRoot(rootJsonKey))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x44d594c
        public bool TryGetRawValue(string jsonKey, out object value)
        {
            value = null;
            return false;
        }

        // PORTED_RVA: 0x44d596c
        protected void AddParseDiagnostic(string fieldPath, string message)
        {
            _parseDiagnostics.Add(new ProducerNodeParseDiagnostic(fieldPath, message));
        }

        // PORTED_RVA: 0x44d5a44
        public void ResolveInputBindingGuids(IDictionary<string, string> guidToKey)
        {
            foreach (ProducerInputBinding binding in _inputBindings.Values)
            {
                if (binding.Source != ProducerInputSource.Blackboard)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(binding.BlackboardGuid) && guidToKey.TryGetValue(binding.BlackboardGuid, out string resolved))
                {
                    binding.ResolveBlackboardKey(resolved);
                    continue;
                }

                if (!string.IsNullOrEmpty(binding.BlackboardKey) && guidToKey.TryGetValue(binding.BlackboardKey, out string resolvedByKey))
                {
                    binding.ResolveBlackboardKey(resolvedByKey);
                }
            }
        }

        // PORTED_RVA: 0x44d4b84
        private void ParseInputBindings(IDictionary<string, object> descrNode)
        {
            if (!descrNode.TryGetValue("inputs", out object rawInputs))
            {
                return;
            }

            int index = 0;
            foreach (object rawBinding in RawNode.EnumerateList(rawInputs))
            {
                ProducerInputBinding binding = ParseInputBinding(rawBinding);
                if (binding == null || !binding.Target.IsValid)
                {
                    _parseDiagnostics.Add(new ProducerNodeParseDiagnostic(
                        string.Format("inputs[{0}]", index),
                        "Привязка входа сломана или использует неподдерживаемый источник"));
                }
                else
                {
                    if (_inputBindings.ContainsKey(binding.JsonKey))
                    {
                        _parseDiagnostics.Add(new ProducerNodeParseDiagnostic(
                            string.Format("inputs[{0}].target", index),
                            "Привязка входа '" + binding.JsonKey + "' задана дважды"));
                    }

                    _inputBindings[binding.JsonKey] = binding;
                }

                index++;
            }
        }

        // PORTED_RVA: 0x44d5dac
        private static ProducerInputBinding ParseInputBinding(object rawBinding)
        {
            IDictionary<string, object> data = RawNode.ToObjectMap(rawBinding);
            if (data == null)
            {
                return null;
            }

            ProducerInputTarget target = ParseInputTarget(data);
            if (target == null || !target.IsValid)
            {
                return null;
            }

            string source = data.GetString("source", string.Empty);
            string valueType = data.GetString("type", string.Empty);
            if (string.Equals(source, "node_output", StringComparison.OrdinalIgnoreCase))
            {
                string node = data.GetString("node", string.Empty);
                string port = data.GetString("port", "result");
                return ProducerInputBinding.NodeOutput(target, node, port, valueType);
            }

            if (string.Equals(source, "blackboard", StringComparison.OrdinalIgnoreCase))
            {
                string guid = data.GetString("guid", string.Empty);
                string key = data.GetString("key", string.Empty);
                return ProducerInputBinding.Blackboard(target, guid, key, valueType);
            }

            return null;
        }

        // PORTED_RVA: 0x44d63d8
        private static ProducerInputTarget ParseInputTarget(IDictionary<string, object> inputData)
        {
            if (!inputData.TryGetValue("target", out object rawTarget))
            {
                return null;
            }

            IDictionary<string, object> targetMap = RawNode.ToObjectMap(rawTarget);
            if (targetMap == null)
            {
                return null;
            }

            string root = targetMap.GetString("root", string.Empty);
            if (string.IsNullOrEmpty(root))
            {
                return null;
            }

            List<ProducerInputTargetSegment> segments = null;
            if (targetMap.TryGetValue("segments", out object rawSegments))
            {
                foreach (object rawSegment in RawNode.EnumerateList(rawSegments))
                {
                    IDictionary<string, object> segmentData = RawNode.ToObjectMap(rawSegment);
                    if (segmentData == null || !TryParseInputTargetSegment(segmentData, out ProducerInputTargetSegment segment))
                    {
                        return null;
                    }

                    if (segments == null)
                    {
                        segments = new List<ProducerInputTargetSegment>();
                    }

                    segments.Add(segment);
                }
            }

            return ProducerInputTarget.Create(root, segments);
        }

        // PORTED_RVA: 0x44d6980
        private static bool TryParseInputTargetSegment(IDictionary<string, object> segmentData, out ProducerInputTargetSegment segment)
        {
            segment = default;
            if (TryGetInt(segmentData, "index", out int index))
            {
                if (index < 0)
                {
                    return false;
                }

                segment = ProducerInputTargetSegment.ForIndex(index);
                return true;
            }

            string key = segmentData.GetString("key", string.Empty);
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            segment = ProducerInputTargetSegment.ForKey(key);
            return true;
        }

        // PORTED_RVA: 0x44d6ac4
        private static bool TryGetInt(IDictionary<string, object> data, string key, out int value)
        {
            value = 0;
            if (!data.TryGetValue(key, out object raw) || raw == null)
            {
                return false;
            }

            if (raw is int i)
            {
                value = i;
                return true;
            }

            if (raw is long l && l == (int)l)
            {
                value = (int)l;
                return true;
            }

            return int.TryParse(raw.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        // PORTED_RVA: 0x44d05ac
        internal static object ParseDynamicValue(IDictionary<string, object> descrNode, string key, object defaultValue = default)
        {
            if (!descrNode.TryGetValue(key, out object raw) || raw == null)
            {
                return defaultValue;
            }

            if (raw is int i)
            {
                return i;
            }

            if (raw is long l)
            {
                if (l == (int)l)
                {
                    return (int)l;
                }

                return l;
            }

            if (raw is float f)
            {
                return f;
            }

            if (raw is double d)
            {
                return (float)d;
            }

            if (raw is bool b)
            {
                return b;
            }

            if (raw is Vector3 vec)
            {
                return vec;
            }

            if (raw is string s)
            {
                return s;
            }

            IList<object> list = RawNode.ToObjectList(raw);
            if (list.Count >= 3
                && TryConvertToFloat(list[0], out float x)
                && TryConvertToFloat(list[1], out float y)
                && TryConvertToFloat(list[2], out float z))
            {
                return new Vector3(x, y, z);
            }

            return raw.ToString();
        }

        // PORTED_RVA: 0x44d6fd8
        private static bool TryConvertToFloat(object raw, out float value)
        {
            value = 0f;
            if (raw == null)
            {
                return false;
            }

            try
            {
                value = Convert.ToSingle(raw, CultureInfo.InvariantCulture);
                return true;
            }
            catch
            {
                return float.TryParse(raw.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
            }
        }

        // PORTED_RVA: 0x67a226c
        protected static T ParseEnum<T>(string snakeCaseValue, T defaultValue) where T : struct
        {
            return TryParseEnum(snakeCaseValue, out T result) ? result : defaultValue;
        }

        // PORTED_RVA: 0x67a2380
        protected T ParseEnumField<T>(IDictionary<string, object> descrNode, string jsonKey, string defaultToken, T defaultValue) where T : struct
        {
            string raw = descrNode.GetString(jsonKey, defaultToken);
            if (TryParseEnum(raw, out T result))
            {
                return result;
            }

            _parseDiagnostics.Add(new ProducerNodeParseDiagnostic(jsonKey, "Неизвестное значение " + typeof(T).Name + ": '" + raw + "'"));
            return defaultValue;
        }

        // PORTED_RVA: 0x67a330c
        internal static bool TryParseEnum<T>(string snakeCaseValue, out T result) where T : struct
        {
            result = default;
            if (string.IsNullOrEmpty(snakeCaseValue))
            {
                return false;
            }

            return Enum.TryParse(snakeCaseValue.Replace("_", string.Empty), true, out result);
        }

        // PORTED_RVA: 0x67a1f5c
        protected static ProducerInput<T> Input<T>(string jsonKey, T fallbackValue)
        {
            return new ProducerInput<T>(jsonKey, fallbackValue);
        }

        // PORTED_RVA: 0x44d714c
        protected ProducerInput<int> IntInput(IDictionary<string, object> descrNode, string jsonKey, int defaultValue = 0)
        {
            return Input(jsonKey, ParseIntField(descrNode, jsonKey, defaultValue));
        }

        // PORTED_RVA: 0x44d72f0
        protected ProducerInput<float> FloatInput(IDictionary<string, object> descrNode, string jsonKey, float defaultValue = 0f)
        {
            return Input(jsonKey, ParseFloatField(descrNode, jsonKey, defaultValue));
        }

        // PORTED_RVA: 0x44d748c
        protected ProducerInput<bool> BoolInput(IDictionary<string, object> descrNode, string jsonKey, bool defaultValue = false)
        {
            return Input(jsonKey, ParseBoolField(descrNode, jsonKey, defaultValue));
        }

        // PORTED_RVA: 0x44d71f4
        protected int ParseIntField(IDictionary<string, object> descrNode, string jsonKey, int defaultValue = 0)
        {
            try
            {
                return descrNode.GetInt(jsonKey, defaultValue);
            }
            catch (Exception ex)
            {
                AddParseDiagnostic(jsonKey, "Значение должно быть целым числом: " + ex.Message);
                return defaultValue;
            }
        }

        // PORTED_RVA: 0x44d7394
        protected float ParseFloatField(IDictionary<string, object> descrNode, string jsonKey, float defaultValue = 0f)
        {
            try
            {
                return descrNode.GetFloat(jsonKey, defaultValue);
            }
            catch (Exception ex)
            {
                AddParseDiagnostic(jsonKey, "Значение должно быть числом: " + ex.Message);
                return defaultValue;
            }
        }

        // PORTED_RVA: 0x44d7630
        protected long ParseLongField(IDictionary<string, object> descrNode, string jsonKey, long defaultValue = 0L)
        {
            try
            {
                return descrNode.GetLong(jsonKey, defaultValue);
            }
            catch (Exception ex)
            {
                AddParseDiagnostic(jsonKey, "Значение должно быть целым числом: " + ex.Message);
                return defaultValue;
            }
        }

        // PORTED_RVA: 0x44d772c
        protected double ParseDoubleField(IDictionary<string, object> descrNode, string jsonKey, double defaultValue = 0d)
        {
            try
            {
                return descrNode.GetDouble(jsonKey, defaultValue);
            }
            catch (Exception ex)
            {
                AddParseDiagnostic(jsonKey, "Значение должно быть числом: " + ex.Message);
                return defaultValue;
            }
        }

        // PORTED_RVA: 0x44d7534
        protected bool ParseBoolField(IDictionary<string, object> descrNode, string jsonKey, bool defaultValue = false)
        {
            try
            {
                return descrNode.GetBool(jsonKey, defaultValue);
            }
            catch (Exception ex)
            {
                AddParseDiagnostic(jsonKey, "Значение должно быть true или false: " + ex.Message);
                return defaultValue;
            }
        }

        // PORTED_RVA: 0x44d7824
        protected Vector3 ParseVector3Field(IDictionary<string, object> descrNode, string jsonKey, Vector3 defaultValue = default)
        {
            try
            {
                return descrNode.TryGetValue(jsonKey, out _) ? descrNode.GetVector3(jsonKey) : defaultValue;
            }
            catch (Exception ex)
            {
                AddParseDiagnostic(jsonKey, "Значение должно быть Vector3: " + ex.Message);
                return defaultValue;
            }
        }

        // PORTED_RVA: 0x44d7a1c
        protected static ProducerInput<string> StringInput(IDictionary<string, object> descrNode, string jsonKey, string defaultValue = "")
        {
            return Input(jsonKey, descrNode.GetString(jsonKey, defaultValue));
        }

        // PORTED_RVA: 0x44d7ab8
        protected static ProducerInput<object> DynamicInput(IDictionary<string, object> descrNode, string jsonKey, object defaultValue = default, bool preserveNull = false)
        {
            if (preserveNull && descrNode.TryGetValue(jsonKey, out object raw) && raw == null)
            {
                return Input<object>(jsonKey, null);
            }

            return Input(jsonKey, ParseDynamicValue(descrNode, jsonKey, defaultValue));
        }

        // PORTED_RVA: 0x67a2958
        protected ProducerInput<T> ParsedInput<T>(IDictionary<string, object> descrNode, string jsonKey, Func<IDictionary<string, object>, string, T> parseValue)
        {
            try
            {
                return Input(jsonKey, parseValue(descrNode, jsonKey));
            }
            catch (Exception ex)
            {
                AddParseDiagnostic(jsonKey, "Значение записано в неверном формате: " + ex.Message);
                return Input<T>(jsonKey, default);
            }
        }

        // PORTED_RVA: 0x44d52ac
        private static string ToSnakeCase(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return name;
            }

            return Regex.Replace(name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
        }
    }
}
