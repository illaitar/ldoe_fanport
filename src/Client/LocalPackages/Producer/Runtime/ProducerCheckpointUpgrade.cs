// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerCheckpointUpgrade
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Extensions;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerCheckpointUpgrade
    {
        private sealed class Step
        {
            private readonly string _action;
            private readonly string _from;
            private readonly string _to;
            private readonly string _guid;
            private readonly string _type;

            // PORTED_RVA: 0x5d8cc64
            public Step(IDictionary<string, object> node)
            {
                _action = node.GetString("action", string.Empty);
                if (_action == "remap_checkpoint")
                {
                    _from = Required(node, "from");
                    _to = Required(node, "to");
                    if (_from == _to)
                    {
                        throw new InvalidOperationException("Checkpoint remap requires distinct from and to");
                    }

                    return;
                }

                if (_action == "reset_field")
                {
                    _guid = Required(node, "guid");
                    return;
                }

                if (_action == "convert_field")
                {
                    _guid = Required(node, "guid");
                    _from = Required(node, "from_type");
                    _to = Required(node, "to_type");
                    if (!IsScalar(_from) || !IsScalar(_to) || _from == _to)
                    {
                        throw new InvalidOperationException("Field conversion requires distinct scalar types int, float, bool or string");
                    }

                    if ((_from == "bool" && _to != "string") || (_to == "bool" && _from != "string"))
                    {
                        throw new InvalidOperationException("Boolean field conversions require string as the other type; numeric conversions are unsupported");
                    }

                    return;
                }

                if (_action == "remap_field")
                {
                    _from = Required(node, "from_guid");
                    _to = Required(node, "to_guid");
                    _type = Required(node, "type");
                    if (_from == _to)
                    {
                        throw new InvalidOperationException("Field remap requires distinct from_guid and to_guid");
                    }

                    if (!IsScalar(_type) && _type != "vector3" && _type != "bounds_list")
                    {
                        throw new InvalidOperationException("Field remap requires a supported blackboard type");
                    }

                    return;
                }

                throw new InvalidOperationException("Unknown producer checkpoint migration action '" + _action + "'");
            }

            // PORTED_RVA: 0x5d8d1d0
            public string Apply(ref string checkpoint, IDictionary<string, object> blackboard)
            {
                if (_action == "remap_checkpoint")
                {
                    if (checkpoint == _from)
                    {
                        checkpoint = _to;
                    }

                    return null;
                }

                if (_action == "reset_field")
                {
                    blackboard.Remove(_guid);
                    return null;
                }

                if (_action == "remap_field")
                {
                    if (!blackboard.TryGetValue(_from, out object rawField))
                    {
                        return null;
                    }

                    if (blackboard.ContainsKey(_to))
                    {
                        return "blackboard field " + _to + " already exists";
                    }

                    IDictionary<string, object> field = (IDictionary<string, object>)rawField;
                    if (!object.Equals(field["type"], _type))
                    {
                        return "blackboard field " + _from + " is not " + _type;
                    }

                    blackboard.Add(_to, rawField);
                    blackboard.Remove(_from);
                    return null;
                }

                if (!blackboard.TryGetValue(_guid, out object convertRawField))
                {
                    return null;
                }

                IDictionary<string, object> convertField = (IDictionary<string, object>)convertRawField;
                if (!object.Equals(convertField["type"], _from))
                {
                    return null;
                }

                if (object.Equals(convertField["present"], true))
                {
                    if (!TryConvertScalar(convertField["value"], _to, out object converted))
                    {
                        return string.Format("cannot convert blackboard field {0} value '{1}' to {2}", _guid, convertField["value"], _to);
                    }

                    convertField["value"] = converted;
                }

                convertField["type"] = _to;
                return null;
            }

            // PORTED_RVA: 0x5d8d878
            private static string Required(IDictionary<string, object> node, string key)
            {
                string value = node.GetString(key, string.Empty);
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidOperationException("Producer checkpoint migration step requires " + key);
                }

                return value;
            }

            // PORTED_RVA: 0x5d8d940
            private static bool IsScalar(string type)
            {
                return type == "int" || type == "float" || type == "bool" || type == "string";
            }

            // PORTED_RVA: 0x5d8da14
            private static bool TryConvertScalar(object value, string type, out object converted)
            {
                converted = null;
                string text = Convert.ToString(value, CultureInfo.InvariantCulture);
                if (type == "string")
                {
                    converted = text;
                }
                else if (type == "bool" && bool.TryParse(text, out bool boolValue))
                {
                    converted = boolValue;
                }
                else if (type == "int"
                    && decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal decimalValue)
                    && decimalValue == decimal.Truncate(decimalValue)
                    && decimalValue >= int.MinValue
                    && decimalValue <= int.MaxValue)
                {
                    converted = (int)decimalValue;
                }
                else if (type == "float"
                    && float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue)
                    && !float.IsNaN(floatValue)
                    && !float.IsInfinity(floatValue))
                {
                    converted = floatValue;
                }

                return converted != null;
            }
        }

        private readonly List<Step> _steps = new List<Step>();

        // PORTED_RVA: 0x5d8cc54
        public string Scope { get; }

        // PORTED_RVA: 0x5d8cc5c
        public string ProducerId { get; }

        // PORTED_RVA: 0x5d87ef0
        public ProducerCheckpointUpgrade(IDictionary<string, object> node)
        {
            Scope = node.GetString("scope", string.Empty);
            ProducerId = node.GetString("producer_id", string.Empty);
            if (Scope != "player" && Scope != "location")
            {
                throw new InvalidOperationException("Producer checkpoint migration scope must be player or location");
            }

            if (string.IsNullOrWhiteSpace(ProducerId))
            {
                throw new InvalidOperationException("Producer checkpoint migration requires producer_id");
            }

            if (!node.TryGetValue("steps", out object stepsObj) || !(stepsObj is IList steps) || steps.Count == 0)
            {
                throw new InvalidOperationException("Producer checkpoint migration requires a nonempty steps array");
            }

            foreach (object item in steps)
            {
                if (!(item is IDictionary<string, object> stepNode))
                {
                    throw new InvalidOperationException("Producer checkpoint migration step must be an object");
                }

                _steps.Add(new Step(stepNode));
            }
        }

        // PORTED_RVA: 0x5d89454
        public string ApplyTo(ProducerCheckpointStore store)
        {
            if (!store.IsSupported || !store.TryGet(ProducerId, out ProducerCheckpointRecord record))
            {
                return null;
            }

            string checkpoint = record.Checkpoint;
            IDictionary<string, object> blackboard = record.Blackboard;
            foreach (Step step in _steps)
            {
                string error = step.Apply(ref checkpoint, blackboard);
                if (error != null)
                {
                    return error;
                }
            }

            store.Set(ProducerId, checkpoint, blackboard);
            return null;
        }
    }
}
