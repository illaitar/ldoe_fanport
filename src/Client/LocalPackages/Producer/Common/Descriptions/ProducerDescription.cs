// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerDescription
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.TaskDescriptions;
using UnityEngine;

namespace LocalPackages.Producer.Common.Descriptions
{
    [ProducerType(typeof(IProducerDescription), null)]
    public class ProducerDescription : Description, IProducerDescription, IDescription, IIdentified, IProducerPersistenceDescription, IProducerBlackboardDescription, IProducerGraphKindDescription, IProducerBehaviorDescription, IProducerOutcomeWindowDescription
    {
        private readonly List<ProducerBlackboardDeclaration> _blackboardDeclarations = new List<ProducerBlackboardDeclaration>();

        // PORTED_RVA: 0x5f24200
        public ProducerPersistenceDescription Persistence { get; }

        // PORTED_RVA: 0x5f24208
        public ProducerGraphKind Kind { get; }

        // PORTED_RVA: 0x5f24210
        public int SchemaVersion { get; }

        // PORTED_RVA: 0x5f24218
        public IList<IProducerTaskDescription> Tasks { get; }

        // PORTED_RVA: 0x5f24220
        public IDictionary<string, object> Blackboard { get; }

        // PORTED_RVA: 0x5f24228
        public IReadOnlyList<ProducerBlackboardDeclaration> BlackboardDeclarations => _blackboardDeclarations;

        // PORTED_RVA: 0x5f24230
        public bool Autostart { get; }

        // PORTED_RVA: 0x5f24238
        public bool GlobalScope { get; }

        // PORTED_RVA: 0x5f24240
        public IDictionary<string, IDictionary<string, string>> Connections { get; }

        // PORTED_RVA: 0x5f24248
        public string Entry { get; }

        // PORTED_RVA: 0x5f24250
        public IList<string> Watchers { get; }

        // PORTED_RVA: 0x5f24258
        public IDictionary<string, object> WatcherModes { get; }

        // PORTED_RVA: 0x5f24260
        public string OnCompleted { get; }

        // PORTED_RVA: 0x5f24268
        public string OnStopped { get; }

        // PORTED_RVA: 0x5f24270
        public string OnAnyOutcome { get; }

        // PORTED_RVA: 0x5f24278
        public string OnPulse { get; }

        // PORTED_RVA: 0x5f24280
        public float PulseInterval { get; }

        // PORTED_RVA: 0x5f24288
        public float OutcomeWindow { get; }

        // PORTED_RVA: 0x5f24290
        public bool HasQuestBlock { get; }

        // PORTED_RVA: 0x5f24298
        public IDictionary<string, object> QuestBlock { get; }

        // PORTED_RVA: 0x5f242a0
        public ProducerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SchemaVersion = descrNode.GetInt("schema_version", 0);
            Kind = ParseKind(id, descrNode.GetString("kind", string.Empty));
            if (descrNode.TryGetValue("persistence", out object rawPersistence))
            {
                IDictionary<string, object> persistenceMap = RawNode.ToObjectMap(rawPersistence);
                if (persistenceMap == null)
                {
                    throw new InvalidOperationException("Producer persistence must be an object");
                }

                Persistence = new ProducerPersistenceDescription(persistenceMap);
            }

            if (SchemaVersion != ProducerSchema.CurrentVersion)
            {
                Debug.LogError(string.Format("[Producer] '{0}': schema_version {1} не та, что читает рантайм ({2}), разбор отменён.", id, SchemaVersion, ProducerSchema.CurrentVersion));
                throw new InvalidOperationException(string.Format("У продюсера '{0}' неподдерживаемый schema_version {1} (нужен {2}).", id, SchemaVersion, ProducerSchema.CurrentVersion));
            }

            Tasks = new List<IProducerTaskDescription>();
            Blackboard = new Dictionary<string, object>();
            Connections = new Dictionary<string, IDictionary<string, string>>();
            Autostart = descrNode.GetBool("autostart", false);
            GlobalScope = descrNode.GetBool("global_scope", false);

            IList<object> nodesArray = GetObjectList(descrNode, "nodes");
            foreach (object rawNode in nodesArray)
            {
                IDictionary<string, object> nodeMap = RawNode.ToObjectMap(rawNode);
                if (nodeMap == null)
                {
                    continue;
                }

                string type = nodeMap.GetString("type", string.Empty);
                IProducerTaskDescription task = FactoryManager.Factory.Build<IProducerTaskDescription>(type, new object[] { nodeMap });
                Tasks.Add(task);
            }

            ParseConnections(nodesArray);
            ResolveGoTos();
            ParseBlackboard(descrNode);
            ResolveInputBindingGuids(descrNode);

            Entry = descrNode.GetString("entry", string.Empty);
            Watchers = descrNode.GetStringList("watchers");
            WatcherModes = ProducerBranchPorts.ReadModes(descrNode);
            OnCompleted = descrNode.GetString("on_completed", string.Empty);
            OnStopped = descrNode.GetString("on_stopped", string.Empty);
            OnAnyOutcome = descrNode.GetString("on_any_outcome", string.Empty);
            OnPulse = descrNode.GetString("on_pulse", string.Empty);
            PulseInterval = descrNode.GetFloat("pulse_interval", 0f);
            OutcomeWindow = descrNode.GetFloat("outcome_window", 0f);
            HasQuestBlock = descrNode.ContainsKey("quest");
            if (Kind == ProducerGraphKind.Quest)
            {
                QuestBlock = ParseQuestBlock(descrNode);
            }
        }

        // PORTED_RVA: 0x5f24e84
        private static ProducerGraphKind ParseKind(string id, string kind)
        {
            if (ProducerGraphKinds.TryParseKey(kind, out ProducerGraphKind parsed))
            {
                return parsed;
            }

            throw new InvalidOperationException("У продюсера '" + id + "' неизвестный kind '" + kind + "'");
        }

        // PORTED_RVA: 0x5f26a6c
        private IDictionary<string, object> ParseQuestBlock(IDictionary<string, object> descrNode)
        {
            if (descrNode.TryGetValue("quest", out object raw))
            {
                IDictionary<string, object> map = RawNode.ToObjectMap(raw);
                if (map != null)
                {
                    return map;
                }
            }

            throw new InvalidOperationException("У графа квеста '" + Id + "' нет блока quest");
        }

        // PORTED_RVA: 0x5f250b0
        private void ParseConnections(IList<object> nodesArray)
        {
            foreach (object rawNode in nodesArray)
            {
                IDictionary<string, object> nodeMap = RawNode.ToObjectMap(rawNode);
                if (nodeMap == null)
                {
                    continue;
                }

                string id = nodeMap.GetString("id", string.Empty);
                if (string.IsNullOrEmpty(id) || !nodeMap.ContainsKey("connections"))
                {
                    continue;
                }

                IDictionary<string, object> rawConnections = RawNode.ToObjectMap(nodeMap["connections"]);
                if (rawConnections == null)
                {
                    continue;
                }

                Dictionary<string, string> nodeConnections = new Dictionary<string, string>();
                foreach (KeyValuePair<string, object> kv in rawConnections)
                {
                    string target = kv.Value != null ? kv.Value.ToString() : string.Empty;
                    if (target == null)
                    {
                        target = string.Empty;
                    }

                    if (ProducerInlineOutcome.TryParseTarget(target, out string outcome))
                    {
                        target = AddInlineOutcomeTask(id, kv.Key, outcome);
                    }

                    nodeConnections[kv.Key] = target;
                }

                Connections[id] = nodeConnections;
            }
        }

        // PORTED_RVA: 0x5f258a8
        private void ResolveGoTos()
        {
            Dictionary<string, string> objectiveNodes = null;
            foreach (IProducerTaskDescription task in Tasks)
            {
                if (!(task is GoToTaskDescription goTo) || string.IsNullOrEmpty(goTo.Task))
                {
                    continue;
                }

                if (objectiveNodes == null)
                {
                    objectiveNodes = MapObjectiveNodes();
                }

                if (objectiveNodes.TryGetValue(goTo.Task, out string targetNodeId))
                {
                    goTo.TargetNodeId = targetNodeId;
                    if (!Connections.TryGetValue(goTo.Id, out IDictionary<string, string> nodeConnections))
                    {
                        nodeConnections = new Dictionary<string, string>();
                        Connections[goTo.Id] = nodeConnections;
                    }

                    nodeConnections["out"] = targetNodeId;
                }
            }
        }

        // PORTED_RVA: 0x5f26e58
        private Dictionary<string, string> MapObjectiveNodes()
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (IProducerTaskDescription task in Tasks)
            {
                if (task is ObjectiveTaskDescription objective && !string.IsNullOrEmpty(objective.Objective))
                {
                    result.TryAdd(objective.Objective, objective.Id);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5f26bc4
        private string AddInlineOutcomeTask(string nodeId, string port, string outcome)
        {
            string inlineNodeId = ProducerInlineOutcome.FormatNodeId(nodeId, port);
            Dictionary<string, object> nodeData = new Dictionary<string, object>
            {
                ["type"] = "finish",
                ["id"] = inlineNodeId,
                ["outcome"] = outcome
            };

            IProducerTaskDescription task = FactoryManager.Factory.Build<IProducerTaskDescription>("finish", new object[] { nodeData });
            Tasks.Add(task);
            return inlineNodeId;
        }

        // PORTED_RVA: 0x5f263d8
        private void ResolveInputBindingGuids(IDictionary<string, object> descrNode)
        {
            Dictionary<string, string> guidToKey = new Dictionary<string, string>();
            foreach (object rawEntry in GetObjectList(descrNode, "blackboard"))
            {
                IDictionary<string, object> map = RawNode.ToObjectMap(rawEntry);
                if (map == null)
                {
                    continue;
                }

                string guid = map.GetString("guid", string.Empty);
                string key = map.GetString("key", string.Empty);
                if (!string.IsNullOrEmpty(guid) && !string.IsNullOrEmpty(key))
                {
                    guidToKey[guid] = key;
                }
            }

            if (guidToKey.Count == 0)
            {
                return;
            }

            foreach (IProducerTaskDescription task in Tasks)
            {
                if (task is ProducerTaskDescription taskDesc)
                {
                    taskDesc.ResolveInputBindingGuids(guidToKey);
                }
            }
        }

        // PORTED_RVA: 0x5f25df8
        private void ParseBlackboard(IDictionary<string, object> descrNode)
        {
            foreach (object rawEntry in GetObjectList(descrNode, "blackboard"))
            {
                IDictionary<string, object> map = RawNode.ToObjectMap(rawEntry);
                if (map == null)
                {
                    continue;
                }

                string key = map.GetString("key", string.Empty);
                string type = map.GetString("type", string.Empty);
                string guid = map.GetString("guid", string.Empty);
                _blackboardDeclarations.Add(new ProducerBlackboardDeclaration(guid, key, type));

                if (!string.IsNullOrEmpty(key))
                {
                    object rawValue = map.ContainsKey("value") ? map["value"] : null;
                    Blackboard[key] = ConvertBlackboardValue(rawValue, type);
                }
            }
        }

        // PORTED_RVA: 0x5f271c8
        private static object ConvertBlackboardValue(object rawValue, string valueType)
        {
            if (rawValue == null)
            {
                return GetDefaultForType(valueType);
            }

            string normalized = valueType != null ? valueType.ToLowerInvariant() : null;
            if (normalized == "int")
            {
                if (rawValue is int i)
                {
                    return i;
                }

                if (rawValue is long l)
                {
                    return (int)l;
                }

                return int.TryParse(rawValue.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0;
            }

            if (normalized == "float")
            {
                if (rawValue is float f)
                {
                    return f;
                }

                if (rawValue is double d)
                {
                    return (float)d;
                }

                return float.TryParse(rawValue.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed) ? parsed : 0f;
            }

            if (normalized == "bool")
            {
                if (rawValue is bool b)
                {
                    return b;
                }

                return bool.TryParse(rawValue.ToString(), out bool parsed) && parsed;
            }

            if (normalized == "vector3")
            {
                return ConvertVector3(rawValue);
            }

            if (normalized == "bounds_list" || normalized == "boundslist")
            {
                return ConvertBoundsList(rawValue);
            }

            return rawValue.ToString() ?? string.Empty;
        }

        // PORTED_RVA: 0x5f277b4
        private static Vector3 ConvertVector3(object rawValue)
        {
            if (rawValue is Vector3 vec)
            {
                return vec;
            }

            IList<object> list = RawNode.ToObjectList(rawValue);
            if (list.Count < 3)
            {
                return Vector3.zero;
            }

            return new Vector3(ConvertToFloat(list[0]), ConvertToFloat(list[1]), ConvertToFloat(list[2]));
        }

        // PORTED_RVA: 0x5f27a2c
        private static List<Bounds> ConvertBoundsList(object rawValue)
        {
            List<Bounds> result = new List<Bounds>();
            foreach (object item in RawNode.ToObjectList(rawValue))
            {
                IList<object> arr = RawNode.ToObjectList(item);
                if (arr.Count < 4)
                {
                    continue;
                }

                float x = ConvertToFloat(arr[0]);
                float z = ConvertToFloat(arr[1]);
                float w = ConvertToFloat(arr[2]);
                float d = ConvertToFloat(arr[3]);
                float halfW = w * 0.5f;
                float halfD = d * 0.5f;
                result.Add(new Bounds(new Vector3(x + halfW, 0f, z + halfD), new Vector3(w, 0f, d)));
            }

            return result;
        }

        // PORTED_RVA: 0x5f28034
        private static float ConvertToFloat(object rawValue)
        {
            if (rawValue == null)
            {
                return 0f;
            }

            try
            {
                return Convert.ToSingle(rawValue, CultureInfo.InvariantCulture);
            }
            catch
            {
                return float.TryParse(rawValue.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed) ? parsed : 0f;
            }
        }

        // PORTED_RVA: 0x5f2758c
        private static object GetDefaultForType(string valueType)
        {
            string normalized = valueType != null ? valueType.ToLowerInvariant() : null;
            if (normalized == "int")
            {
                return 0;
            }

            if (normalized == "float")
            {
                return 0f;
            }

            if (normalized == "bool")
            {
                return false;
            }

            if (normalized == "vector3")
            {
                return Vector3.zero;
            }

            if (normalized == "bounds_list" || normalized == "boundslist")
            {
                return new List<Bounds>();
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x5f24f9c
        private static IList<object> GetObjectList(IDictionary<string, object> descrNode, string key)
        {
            if (!descrNode.TryGetValue(key, out object raw))
            {
                return new List<object>();
            }

            return RawNode.ToObjectList(raw);
        }
    }
}
