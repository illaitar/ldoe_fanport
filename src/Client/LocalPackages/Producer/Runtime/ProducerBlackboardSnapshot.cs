// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerBlackboardSnapshot
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using LocalPackages.Producer.Common.Descriptions;
using UnityEngine;

namespace LocalPackages.Producer.Runtime
{
    public static class ProducerBlackboardSnapshot
    {
        // PORTED_RVA: 0x5d81944
        public static IDictionary<string, object> Capture(IProducerDescription description, IProducerContext context)
        {
            Dictionary<string, object> snapshot = new Dictionary<string, object>();
            foreach (ProducerBlackboardDeclaration declaration in Declarations(description))
            {
                bool present = context.TryGetRawValue(declaration.Key, out object raw);
                Dictionary<string, object> field = new Dictionary<string, object>
                {
                    ["key"] = declaration.Key,
                    ["type"] = declaration.Type,
                    ["present"] = present
                };
                if (present)
                {
                    try
                    {
                        field["value"] = Encode(declaration.Type, raw);
                    }
                    catch (InvalidOperationException ex)
                    {
                        throw new InvalidOperationException("Cannot capture blackboard '" + declaration.Key + "' (" + declaration.Guid + "): " + ex.Message, ex);
                    }
                }

                snapshot.Add(declaration.Guid, field);
            }

            return snapshot;
        }

        // PORTED_RVA: 0x5d82f88
        public static string FindIncompatibility(IProducerDescription description, IDictionary<string, object> snapshot)
        {
            foreach (ProducerBlackboardDeclaration declaration in Declarations(description))
            {
                if (!snapshot.TryGetValue(declaration.Guid, out object rawField))
                {
                    continue;
                }

                IDictionary<string, object> field = (IDictionary<string, object>)rawField;
                string savedType = (string)field["type"];
                if (savedType != declaration.Type)
                {
                    return "blackboard '" + declaration.Key + "' (" + declaration.Guid + ") changed type from " + savedType + " to " + declaration.Type;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5d835b4
        public static void Restore(IProducerDescription description, IProducerContext context, IDictionary<string, object> snapshot)
        {
            Validate(snapshot);
            string incompatibility = FindIncompatibility(description, snapshot);
            if (incompatibility != null)
            {
                throw new InvalidOperationException(incompatibility);
            }

            Dictionary<string, object> toSet = new Dictionary<string, object>();
            List<string> toRemove = new List<string>();
            foreach (ProducerBlackboardDeclaration declaration in Declarations(description))
            {
                if (!snapshot.TryGetValue(declaration.Guid, out object rawField))
                {
                    continue;
                }

                IDictionary<string, object> field = (IDictionary<string, object>)rawField;
                if ((bool)field["present"])
                {
                    toSet.Add(declaration.Key, Decode(declaration.Type, field["value"]));
                }
                else
                {
                    toRemove.Add(declaration.Key);
                }
            }

            foreach (KeyValuePair<string, object> pair in toSet)
            {
                context.Set(pair.Key, pair.Value);
            }

            foreach (string key in toRemove)
            {
                context.Remove(key);
            }
        }

        // PORTED_RVA: 0x5d83ee8
        public static void Validate(IDictionary<string, object> snapshot)
        {
            if (snapshot == null)
            {
                throw new InvalidOperationException("Checkpoint blackboard payload is required");
            }

            foreach (KeyValuePair<string, object> pair in snapshot)
            {
                if (string.IsNullOrWhiteSpace(pair.Key)
                    || !(pair.Value is IDictionary<string, object> field)
                    || !field.TryGetValue("key", out object keyObj) || !(keyObj is string key)
                    || !field.TryGetValue("type", out object typeObj) || !(typeObj is string type)
                    || !field.TryGetValue("present", out object presentObj) || !(presentObj is bool present))
                {
                    throw new InvalidOperationException("Invalid checkpoint blackboard field '" + pair.Key + "'");
                }

                EnsureType(type);
                if (present)
                {
                    if (!field.TryGetValue("value", out object raw))
                    {
                        throw new InvalidOperationException("Missing checkpoint value '" + pair.Key + "'");
                    }

                    try
                    {
                        Decode(type, raw);
                    }
                    catch (InvalidOperationException ex)
                    {
                        throw new InvalidOperationException(string.Format("Invalid checkpoint field '{0}' ({1}): {2}", key, pair.Key, ex.Message), ex);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d81ff0
        public static IReadOnlyList<ProducerBlackboardDeclaration> Declarations(IProducerDescription description)
        {
            IReadOnlyList<ProducerBlackboardDeclaration> declarations = (description as IProducerBlackboardDescription)?.BlackboardDeclarations;
            if (declarations == null)
            {
                if (description.Blackboard == null || description.Blackboard.Count == 0)
                {
                    return Array.Empty<ProducerBlackboardDeclaration>();
                }

                throw new InvalidOperationException("Persistent blackboard requires declaration GUID metadata");
            }

            HashSet<string> guids = new HashSet<string>();
            HashSet<string> keys = new HashSet<string>();
            foreach (ProducerBlackboardDeclaration declaration in declarations)
            {
                if (string.IsNullOrWhiteSpace(declaration.Guid)
                    || !guids.Add(declaration.Guid)
                    || string.IsNullOrWhiteSpace(declaration.Key)
                    || !keys.Add(declaration.Key))
                {
                    throw new InvalidOperationException("Blackboard declaration '" + declaration.Key + "' requires unique, nonempty GUID and key");
                }

                EnsureType(declaration.Type);
            }

            return declarations;
        }

        // PORTED_RVA: 0x5d85688
        public static IDictionary<string, object> CaptureValue(object value)
        {
            if (value is IReadOnlyList<Bounds> boundsList && !(value is List<Bounds>))
            {
                value = new List<Bounds>(boundsList);
            }

            string type = TypeOf(value);
            return new Dictionary<string, object>
            {
                ["type"] = type,
                ["value"] = Encode(type, value)
            };
        }

        // PORTED_RVA: 0x5d85a5c
        public static object RestoreValue(IDictionary<string, object> field)
        {
            if (field == null || !field.TryGetValue("type", out object typeObj) || !(typeObj is string type))
            {
                throw new InvalidOperationException("Saved value has no type");
            }

            EnsureValueType(type);
            field.TryGetValue("value", out object raw);
            return Decode(type, raw);
        }

        // PORTED_RVA: 0x5d85818
        private static string TypeOf(object value)
        {
            if (value is int)
            {
                return "int";
            }

            if (value is long)
            {
                return "long";
            }

            if (value is float)
            {
                return "float";
            }

            if (value is double)
            {
                return "double";
            }

            if (value is bool)
            {
                return "bool";
            }

            if (value is string)
            {
                return "string";
            }

            if (value is Vector3)
            {
                return "vector3";
            }

            if (value is List<Bounds>)
            {
                return "bounds_list";
            }

            throw new InvalidOperationException("Cannot save value of type " + (value?.GetType().Name ?? "null"));
        }

        // PORTED_RVA: 0x5d85cc4
        public static object CopyDefault(object value)
        {
            if (value is List<Bounds> boundsList)
            {
                return new List<Bounds>(boundsList);
            }

            return value;
        }

        // PORTED_RVA: 0x5d8261c
        public static object Encode(string type, object value)
        {
            switch (type)
            {
                case "int":
                    if (value is int)
                    {
                        return value;
                    }
                    break;
                case "long":
                    if (value is long)
                    {
                        return value;
                    }
                    break;
                case "float":
                    if (value is float floatValue)
                    {
                        return Finite(floatValue);
                    }
                    break;
                case "double":
                    if (value is double doubleValue)
                    {
                        return BitConverter.DoubleToInt64Bits(Finite(doubleValue)).ToString("X16", CultureInfo.InvariantCulture);
                    }
                    break;
                case "bool":
                    if (value is bool)
                    {
                        return value;
                    }
                    break;
                case "string":
                    if (value is string)
                    {
                        return value;
                    }
                    break;
                case "vector3":
                    if (value is Vector3 vector)
                    {
                        return new List<object>
                        {
                            Finite(vector.x),
                            Finite(vector.y),
                            Finite(vector.z)
                        };
                    }
                    break;
                case "bounds_list":
                    if (value is List<Bounds> boundsList)
                    {
                        List<object> encoded = new List<object>();
                        foreach (Bounds bounds in boundsList)
                        {
                            encoded.Add(new List<object>
                            {
                                Encode("vector3", bounds.center),
                                Encode("vector3", bounds.size)
                            });
                        }

                        return encoded;
                    }
                    break;
            }

            throw new InvalidOperationException("Checkpoint expects " + type + ", got " + (value?.GetType().Name ?? "null"));
        }

        // PORTED_RVA: 0x5d846f8
        public static object Decode(string type, object value)
        {
            switch (type)
            {
                case "int":
                    if (value is int intValue)
                    {
                        return intValue;
                    }
                    if (value is long longForInt && longForInt == (int)longForInt)
                    {
                        return (int)longForInt;
                    }
                    if (value is double doubleForInt && doubleForInt >= int.MinValue && doubleForInt <= int.MaxValue && doubleForInt == Math.Truncate(doubleForInt))
                    {
                        return (int)doubleForInt;
                    }
                    break;
                case "long":
                    if (value is long longValue)
                    {
                        return longValue;
                    }
                    if (value is int intForLong)
                    {
                        return (long)intForLong;
                    }
                    if (value is double doubleForLong && doubleForLong >= -9.223372036854776e+18 && doubleForLong < 9.223372036854776e+18 && doubleForLong == Math.Truncate(doubleForLong))
                    {
                        return (long)doubleForLong;
                    }
                    break;
                case "float":
                    if (value is float || value is double || value is int || value is long)
                    {
                        return Finite(Convert.ToSingle(value));
                    }
                    break;
                case "double":
                    if (value is string hex && hex.Length == 16 && ulong.TryParse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong bits))
                    {
                        return Finite(BitConverter.Int64BitsToDouble((long)bits));
                    }
                    break;
                case "bool":
                    if (value is bool)
                    {
                        return value;
                    }
                    break;
                case "string":
                    if (value is string)
                    {
                        return value;
                    }
                    break;
                case "vector3":
                    if (value is IList coords && coords.Count == 3)
                    {
                        float x = (float)Decode("float", coords[0]);
                        float y = (float)Decode("float", coords[1]);
                        float z = (float)Decode("float", coords[2]);
                        return new Vector3(x, y, z);
                    }
                    break;
                case "bounds_list":
                    if (value is IList items)
                    {
                        List<Bounds> result = new List<Bounds>();
                        foreach (object item in items)
                        {
                            if (!(item is IList pair) || pair.Count != 2)
                            {
                                throw new InvalidOperationException("Invalid checkpoint bounds");
                            }

                            Vector3 center = (Vector3)Decode("vector3", pair[0]);
                            Vector3 size = (Vector3)Decode("vector3", pair[1]);
                            result.Add(new Bounds(center, size));
                        }

                        return result;
                    }
                    break;
            }

            throw new InvalidOperationException("Invalid checkpoint value for " + type);
        }

        // PORTED_RVA: 0x5d85d64
        private static float Finite(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new InvalidOperationException("Checkpoint numbers must be finite");
            }

            return value;
        }

        // PORTED_RVA: 0x5d85500
        private static void EnsureType(string type)
        {
            if (type != "int" && type != "float" && type != "bool" && type != "string" && type != "vector3" && type != "bounds_list")
            {
                throw new InvalidOperationException("Unsupported checkpoint blackboard type '" + type + "'");
            }
        }

        // PORTED_RVA: 0x5d85dc4
        private static double Finite(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                throw new InvalidOperationException("Checkpoint numbers must be finite");
            }

            return value;
        }

        // PORTED_RVA: 0x5d85c38
        private static void EnsureValueType(string type)
        {
            if (type == "long" || type == "double")
            {
                return;
            }

            EnsureType(type);
        }
    }
}
