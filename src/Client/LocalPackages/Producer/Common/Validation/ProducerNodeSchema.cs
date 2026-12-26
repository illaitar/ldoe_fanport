// PORTED_CLASS: LocalPackages.Producer.Common.Validation.ProducerNodeSchema
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.Validation
{
    public static class ProducerNodeSchema
    {
        public const int MaxValueDependencyDepth = 64;

        // PORTED_RVA: 0x5f1de6c
        private static readonly IReadOnlyList<ProducerFlowPortSpec> EmptyPorts = Array.Empty<ProducerFlowPortSpec>();
        private static readonly Dictionary<Type, IReadOnlyList<ProducerFlowPortSpec>> StaticPortsByType = new Dictionary<Type, IReadOnlyList<ProducerFlowPortSpec>>();
        private static readonly Dictionary<Type, IReadOnlyList<ProducerValueOutputSpec>> ValueOutputsByType = new Dictionary<Type, IReadOnlyList<ProducerValueOutputSpec>>();
        private static readonly Dictionary<Type, IReadOnlyDictionary<string, Type>> InputTypesByType = new Dictionary<Type, IReadOnlyDictionary<string, Type>>();
        private static readonly Dictionary<Type, string> WatcherNodeReasonByType = new Dictionary<Type, string>();
        private static readonly Dictionary<Type, bool> HoldsProducerByType = new Dictionary<Type, bool>();
        private static readonly Dictionary<Type, DrivesAvatarAttribute> DrivesAvatarByType = new Dictionary<Type, DrivesAvatarAttribute>();
        private static readonly Dictionary<Type, bool> ValueNodesByType = new Dictionary<Type, bool>();
        private static readonly Dictionary<Type, IReadOnlyList<string>> BlackboardKeyJsonKeysByType = new Dictionary<Type, IReadOnlyList<string>>();
        private static readonly Dictionary<Type, IReadOnlyList<ProducerGraphKind>> GraphKindsByType = new Dictionary<Type, IReadOnlyList<ProducerGraphKind>>();
        private static Dictionary<string, Type> _descriptionTypesById;
        private static readonly Dictionary<string, bool> DefaultIsInstantByType = new Dictionary<string, bool>(StringComparer.Ordinal)
        {
            ["checkpoint"] = true,
            ["wave"] = false,
            ["delay"] = false,
            ["parallel"] = true,
            ["await"] = false,
            ["log"] = true,
            ["gate"] = false,
            ["loop"] = false,
            ["selector"] = true,
            ["inline_run"] = false,
            ["reroute"] = true,
            ["claim_flow"] = false,
            ["join"] = true,
            ["dialog"] = false,
            ["reward"] = true,
            ["run_location_action"] = true,
            ["requirement"] = true,
            ["amount"] = true,
            ["calculator"] = true,
            ["convert"] = true,
            ["random"] = true,
            ["set_blackboard"] = true,
            ["point_of_interest"] = true,
            ["run_producer"] = false,
            ["run_location_scenario"] = true,
            ["generate_location"] = true,
            ["spawn_avatar"] = false,
            ["avatar_attack"] = false,
            ["avatar_flee"] = false,
            ["avatar_despawn"] = true,
            ["avatar_act"] = false,
            ["avatar_tune"] = true,
            ["avatar_switch_weapon"] = true,
            ["avatar_alert_group"] = true,
            ["on_avatar_damaged"] = false,
            ["on_avatar_killed_nearby"] = false,
            ["avatar_move_to"] = false,
            ["avatar_idle"] = false,
            ["avatar_follow"] = false,
            ["avatar_detect"] = true,
            ["spawn_global_map_event"] = true,
            ["wait_for_location_trigger"] = false,
            ["spawn_location_objects"] = true,
            ["spawn_decor_objects"] = true,
            ["spawn_transport"] = true,
            ["objective"] = false,
            ["location_setup"] = false,
            ["goto"] = true,
            ["find"] = false,
            ["object"] = false,
            ["object_set_state"] = true,
            ["object_wait"] = false,
            ["game_event_listener"] = false,
            ["group_cleared_watcher"] = false,
            ["game_event_trigger"] = true,
            ["on_spawned"] = false,
            ["on_killed"] = false,
            ["on_damaged"] = false,
            ["on_destroyed"] = false,
            ["on_despawned"] = false,
            ["on_interacted"] = false,
            ["on_resource_changed"] = false,
            ["branch_int"] = true,
            ["branch_float"] = true,
            ["branch_string"] = true,
            ["branch_bool"] = true,
            ["switch_int"] = true,
            ["switch_float"] = true,
            ["switch_string"] = true,
            ["switch_bool"] = true,
            ["finish"] = true,
            ["get_outcome"] = true,
            ["spawn_stats"] = true,
            ["end"] = true,
            ["run_spawner"] = true
        };
        private static readonly HashSet<string> DefaultPulseDecisionTypes = new HashSet<string>(StringComparer.Ordinal)
        {
            "selector",
            "branch_int",
            "branch_float",
            "branch_string",
            "branch_bool",
            "switch_int",
            "switch_float",
            "switch_string",
            "switch_bool",
            "parallel",
            "reroute"
        };

        // PORTED_RVA: 0x5f1b4ac
        public static IReadOnlyList<ProducerFlowPortSpec> GetStaticFlowOutputSpecs(Type descriptionType)
        {
            if (descriptionType == null || IsValueNode(descriptionType))
            {
                return EmptyPorts;
            }

            if (StaticPortsByType.TryGetValue(descriptionType, out IReadOnlyList<ProducerFlowPortSpec> cached))
            {
                return cached;
            }

            NodeDisplayAttribute displayAttr = descriptionType.GetCustomAttribute<NodeDisplayAttribute>();
            if (displayAttr != null && !displayAttr.HasOutputPort)
            {
                StaticPortsByType[descriptionType] = EmptyPorts;
                return EmptyPorts;
            }

            List<ProducerFlowPortSpec> list = new List<ProducerFlowPortSpec>();
            FieldInfo[] fields = descriptionType.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];
                if (!field.IsLiteral || field.FieldType != typeof(string))
                {
                    continue;
                }

                FlowOutputAttribute outputAttr = field.GetCustomAttribute<FlowOutputAttribute>();
                if (outputAttr == null)
                {
                    continue;
                }

                string portKey = (string)field.GetRawConstantValue();
                if (!string.IsNullOrWhiteSpace(portKey))
                {
                    list.Add(new ProducerFlowPortSpec(portKey, outputAttr.DisplayName, !outputAttr.IsOptional));
                }
            }

            if (list.Count == 0)
            {
                list.Add(new ProducerFlowPortSpec("out", "Out", true));
            }

            ReadOnlyCollection<ProducerFlowPortSpec> result = new ReadOnlyCollection<ProducerFlowPortSpec>(list);
            StaticPortsByType[descriptionType] = result;
            return result;
        }

        // PORTED_RVA: 0x5f1b9d0
        public static bool HoldsProducer(Type descriptionType)
        {
            if (descriptionType == null)
            {
                return false;
            }

            if (!HoldsProducerByType.TryGetValue(descriptionType, out bool result))
            {
                result = descriptionType.GetCustomAttribute<HoldsProducerAttribute>() != null;
                HoldsProducerByType[descriptionType] = result;
            }

            return result;
        }

        // PORTED_RVA: 0x5f1bb14
        public static bool DrivesAvatar(Type descriptionType)
        {
            return GetDrivesAvatar(descriptionType) != null;
        }

        // PORTED_RVA: 0x5f1bcac
        public static bool DrivesAvatarUntilStopped(Type descriptionType)
        {
            DrivesAvatarAttribute attr = GetDrivesAvatar(descriptionType);
            return attr != null && attr.UntilStopped;
        }

        // PORTED_RVA: 0x5f1bb74
        private static DrivesAvatarAttribute GetDrivesAvatar(Type descriptionType)
        {
            if (descriptionType == null)
            {
                return null;
            }

            if (!DrivesAvatarByType.TryGetValue(descriptionType, out DrivesAvatarAttribute attr))
            {
                attr = descriptionType.GetCustomAttribute<DrivesAvatarAttribute>(true);
                DrivesAvatarByType[descriptionType] = attr;
            }

            return attr;
        }

        // PORTED_RVA: 0x5f1bd14
        public static IReadOnlyList<ProducerGraphKind> GetGraphKinds(Type descriptionType)
        {
            if (descriptionType == null)
            {
                return Array.Empty<ProducerGraphKind>();
            }

            if (!GraphKindsByType.TryGetValue(descriptionType, out IReadOnlyList<ProducerGraphKind> kinds))
            {
                GraphKindsAttribute attr = descriptionType.GetCustomAttribute<GraphKindsAttribute>(true);
                kinds = attr?.Kinds ?? Array.Empty<ProducerGraphKind>();
                GraphKindsByType[descriptionType] = kinds;
            }

            return kinds;
        }

        // PORTED_RVA: 0x5f1bf20
        public static bool BelongsTo(Type descriptionType, ProducerGraphKind kind)
        {
            IReadOnlyList<ProducerGraphKind> kinds = GetGraphKinds(descriptionType);
            return kinds.Count == 0 || kinds.Contains(kind);
        }

        // PORTED_RVA: 0x5f1c034
        public static bool IsQuestOnly(Type descriptionType)
        {
            IReadOnlyList<ProducerGraphKind> kinds = GetGraphKinds(descriptionType);
            return kinds.Count == 1 && kinds[0] == ProducerGraphKind.Quest;
        }

        // PORTED_RVA: 0x5f1c18c
        public static bool TryGetWatcherNodeReason(Type descriptionType, out string reason)
        {
            reason = null;
            if (descriptionType == null)
            {
                return false;
            }

            if (!WatcherNodeReasonByType.TryGetValue(descriptionType, out string cached))
            {
                WatcherNodeAttribute attr = descriptionType.GetCustomAttribute<WatcherNodeAttribute>();
                cached = attr != null ? (attr.Reason ?? string.Empty) : null;
                WatcherNodeReasonByType[descriptionType] = cached;
            }

            reason = cached;
            return cached != null;
        }

        // PORTED_RVA: 0x5f1c310
        public static bool TryGetWatcherNodeReason(IProducerTaskDescription description, out string reason)
        {
            return TryGetWatcherNodeReason(description?.GetType(), out reason);
        }

        // PORTED_RVA: 0x5f1c380
        public static bool TryGetDefaultIsInstant(string type, out bool isInstant)
        {
            isInstant = false;
            if (string.IsNullOrEmpty(type))
            {
                return false;
            }

            return DefaultIsInstantByType.TryGetValue(type, out isInstant);
        }

        // PORTED_RVA: 0x5f1c42c
        public static bool IsDefaultPulseDecision(string type)
        {
            return !string.IsNullOrEmpty(type) && DefaultPulseDecisionTypes.Contains(type);
        }

        // PORTED_RVA: 0x5f1c4cc
        public static IReadOnlyList<ProducerValueOutputSpec> GetValueOutputSpecs(Type descriptionType)
        {
            if (descriptionType == null)
            {
                return Array.Empty<ProducerValueOutputSpec>();
            }

            if (ValueOutputsByType.TryGetValue(descriptionType, out IReadOnlyList<ProducerValueOutputSpec> cached))
            {
                return cached;
            }

            List<ProducerValueOutputSpec> list = new List<ProducerValueOutputSpec>();
            MemberInfo[] members = descriptionType.GetMembers(BindingFlags.Instance | BindingFlags.Public);
            for (int i = 0; i < members.Length; i++)
            {
                MemberInfo member = members[i];
                ValueOutputAttribute attr = member.GetCustomAttribute<ValueOutputAttribute>();
                if (attr == null)
                {
                    continue;
                }

                Type memberType = member is PropertyInfo prop ? prop.PropertyType : member is FieldInfo field ? field.FieldType : null;
                if (memberType == null)
                {
                    continue;
                }

                string key = Regex.Replace(member.Name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
                string displayName = string.IsNullOrWhiteSpace(attr.DisplayName)
                    ? Regex.Replace(member.Name, "([a-z0-9])([A-Z])", "$1 $2")
                    : attr.DisplayName;
                list.Add(new ProducerValueOutputSpec(key, displayName, memberType, attr.TypeField));
            }

            ReadOnlyCollection<ProducerValueOutputSpec> result = new ReadOnlyCollection<ProducerValueOutputSpec>(list);
            ValueOutputsByType[descriptionType] = result;
            return result;
        }

        // PORTED_RVA: 0x5f1c9fc
        public static IReadOnlyList<string> GetBlackboardKeyJsonKeys(Type descriptionType)
        {
            if (descriptionType == null)
            {
                return Array.Empty<string>();
            }

            if (BlackboardKeyJsonKeysByType.TryGetValue(descriptionType, out IReadOnlyList<string> cached))
            {
                return cached;
            }

            List<string> list = new List<string>();
            MemberInfo[] members = descriptionType.GetMembers(BindingFlags.Instance | BindingFlags.Public);
            for (int i = 0; i < members.Length; i++)
            {
                MemberInfo member = members[i];
                if ((member is PropertyInfo || member is FieldInfo) && member.GetCustomAttribute<BlackboardKeyAttribute>() != null)
                {
                    list.Add(ToJsonKey(member.Name));
                }
            }

            ReadOnlyCollection<string> result = new ReadOnlyCollection<string>(list);
            BlackboardKeyJsonKeysByType[descriptionType] = result;
            return result;
        }

        // PORTED_RVA: 0x5f1ce50
        public static bool TryGetDescriptionType(string type, out Type descriptionType)
        {
            descriptionType = null;
            if (string.IsNullOrEmpty(type))
            {
                return false;
            }

            if (_descriptionTypesById == null)
            {
                _descriptionTypesById = BuildDescriptionTypes();
            }

            return _descriptionTypesById.TryGetValue(type, out descriptionType);
        }

        // PORTED_RVA: 0x5f1cf50
        private static Dictionary<string, Type> BuildDescriptionTypes()
        {
            Dictionary<string, Type> map = new Dictionary<string, Type>(StringComparer.Ordinal);
            Type[] types = typeof(ProducerTaskDescription).Assembly.GetTypes();
            for (int i = 0; i < types.Length; i++)
            {
                Type type = types[i];
                if (type.IsAbstract || !typeof(IProducerTaskDescription).IsAssignableFrom(type))
                {
                    continue;
                }

                ProducerTypeAttribute attr = type.GetCustomAttribute<ProducerTypeAttribute>();
                if (attr != null && !string.IsNullOrEmpty(attr.TypeId))
                {
                    map[attr.TypeId] = type;
                }
            }

            return map;
        }

        // PORTED_RVA: 0x5f1cdb8
        private static string ToJsonKey(string memberName)
        {
            return Regex.Replace(memberName, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
        }

        // PORTED_RVA: 0x5f06b34
        public static bool IsValueNode(Type descriptionType)
        {
            if (descriptionType == null)
            {
                return false;
            }

            if (!ValueNodesByType.TryGetValue(descriptionType, out bool isValueNode))
            {
                isValueNode = descriptionType.IsDefined(typeof(ValueNodeAttribute), true);
                ValueNodesByType[descriptionType] = isValueNode;
            }

            return isValueNode;
        }

        // PORTED_RVA: 0x5f1d1a0
        public static Type ResolveValueOutputType(IProducerTaskDescription description, ProducerValueOutputSpec output)
        {
            if (description == null || string.IsNullOrEmpty(output.TypeField))
            {
                return output.ValueType;
            }

            Type type = description.GetType();
            object rawValue = type.GetField(output.TypeField)?.GetValue(description)
                ?? type.GetProperty(output.TypeField)?.GetValue(description);
            return output.ResolveValueType(rawValue?.ToString());
        }

        // PORTED_RVA: 0x5f1d260
        public static bool TryGetIsInstant(IProducerTaskDescription description, out bool isInstant)
        {
            if (description is ProducerTaskDescription taskDesc)
            {
                return taskDesc.TryGetIsInstantForValidation(out isInstant);
            }

            return TryGetDefaultIsInstant(description?.Type, out isInstant);
        }

        // PORTED_RVA: 0x5f1d384
        public static bool IsPulseDecision(IProducerTaskDescription description)
        {
            if (description is ProducerTaskDescription taskDesc)
            {
                return taskDesc.IsPulseDecision;
            }

            return IsDefaultPulseDecision(description?.Type);
        }

        // PORTED_RVA: 0x5f1d49c
        public static bool TryGetRootInputValueType(IProducerTaskDescription description, string rootJsonKey, out Type valueType)
        {
            valueType = null;
            if (description == null)
            {
                return false;
            }

            if (description is ProducerTaskDescription taskDesc && taskDesc.TryGetDeclaredInputValueType(rootJsonKey, out valueType))
            {
                return true;
            }

            return TryGetRootInputValueType(description.GetType(), rootJsonKey, out valueType);
        }

        // PORTED_RVA: 0x5f1d5a4
        public static bool TryGetRootInputValueType(Type descriptionType, string rootJsonKey, out Type valueType)
        {
            valueType = null;
            if (descriptionType == null || string.IsNullOrWhiteSpace(rootJsonKey))
            {
                return false;
            }

            if (!InputTypesByType.TryGetValue(descriptionType, out IReadOnlyDictionary<string, Type> map))
            {
                Dictionary<string, Type> dict = new Dictionary<string, Type>(StringComparer.Ordinal);
                MemberInfo[] members = descriptionType.GetMembers(BindingFlags.Instance | BindingFlags.Public);
                for (int i = 0; i < members.Length; i++)
                {
                    MemberInfo member = members[i];
                    Type memberType = member is PropertyInfo prop ? prop.PropertyType : member is FieldInfo field ? field.FieldType : null;
                    if (memberType == null || !memberType.IsGenericType || memberType.GetGenericTypeDefinition() != typeof(ProducerInput<>))
                    {
                        continue;
                    }

                    string key = Regex.Replace(member.Name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
                    dict[key] = memberType.GetGenericArguments()[0];
                }

                map = new ReadOnlyDictionary<string, Type>(dict);
                InputTypesByType[descriptionType] = map;
            }

            return map.TryGetValue(rootJsonKey, out valueType);
        }

        // PORTED_RVA: 0x5f1b134
        public static bool TryGetSerializedValueType(string token, out Type valueType)
        {
            string normalized = token?.Replace("_", string.Empty).ToLowerInvariant();
            switch (normalized)
            {
                case "int":
                    valueType = typeof(int);
                    break;
                case "long":
                    valueType = typeof(long);
                    break;
                case "float":
                    valueType = typeof(float);
                    break;
                case "double":
                    valueType = typeof(double);
                    break;
                case "bool":
                    valueType = typeof(bool);
                    break;
                case "string":
                    valueType = typeof(string);
                    break;
                case "vector3":
                    valueType = typeof(Vector3);
                    break;
                case "boundslist":
                    valueType = typeof(List<Bounds>);
                    break;
                default:
                    valueType = null;
                    break;
            }

            return valueType != null;
        }

        // PORTED_RVA: 0x5f1db00
        public static bool AreTypesPotentiallyConvertible(Type sourceType, Type targetType)
        {
            if (targetType == typeof(NumericInputValue))
            {
                return sourceType == typeof(int)
                    || sourceType == typeof(long)
                    || sourceType == typeof(float)
                    || sourceType == typeof(double);
            }

            if (sourceType == null || targetType == null || targetType == typeof(object))
            {
                return true;
            }

            if (targetType.IsAssignableFrom(sourceType))
            {
                return true;
            }

            if (targetType == typeof(float) && sourceType == typeof(int))
            {
                return true;
            }

            if (targetType == typeof(string) && typeof(IConvertible).IsAssignableFrom(sourceType))
            {
                return true;
            }

            if (sourceType == typeof(string)
                && (targetType == typeof(int)
                    || targetType == typeof(float)
                    || targetType == typeof(long)
                    || targetType == typeof(double)
                    || targetType == typeof(bool)))
            {
                return true;
            }

            return false;
        }
    }
}
