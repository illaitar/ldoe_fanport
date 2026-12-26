// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.WaveTaskDescription
using System;
using System.Collections;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "wave")]
    public class WaveTaskDescription : ProducerTaskDescription, IProducerReferencingNode, IProducerSpawnPlanner
    {
        private const string SpawnsKey = "spawns";
        private const string GroupKey = "group";

        [FlowOutput("Spawned", true)]
        public const string SpawnedPort = "spawned";

        [FlowOutput("Cleared", true)]
        public const string ClearedPort = "cleared";

        // PORTED_RVA: 0x4625a14
        public static readonly FlowPort SpawnedFlowPort = new FlowPort(SpawnedPort);
        public static readonly FlowPort ClearedFlowPort = new FlowPort(ClearedPort);

        // PORTED_RVA: 0x4624240
        [FieldLabel("Spawn Group")]
        public string Group { get; }

        // PORTED_RVA: 0x4624248
        [FieldLabel("Cleanup On End")]
        public bool CleanupOnEnd { get; }

        // PORTED_RVA: 0x4624250
        [FieldLabel("Cleanup On Leave")]
        public bool CleanupOnLeave { get; }

        // PORTED_RVA: 0x4624258
        [FieldLabel("Deterministic Seed")]
        [FieldNoInput]
        public bool DeterministicSeed { get; }

        // PORTED_RVA: 0x4624260
        [FieldExclude]
        public IList<object> SpawnsRaw { get; }

        // PORTED_RVA: 0x4624268
        [FieldExclude]
        public List<WaveSpawnEntry> Spawns { get; }

        // PORTED_RVA: 0x4624270
        // PORTED_RVA: 0x4625fb4
        [FieldExclude]
        public IEnumerable<string> ReferencedProducerIds
        {
            get
            {
                foreach (WaveSpawnEntry spawn in Spawns)
                {
                    yield return spawn.ProducerId;
                }
            }
        }

        // PORTED_RVA: 0x4624324
        public WaveTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Group = descrNode.GetString(GroupKey, string.Empty);
            CleanupOnEnd = ParseBoolField(descrNode, "cleanup_on_end", false);
            CleanupOnLeave = ParseBoolField(descrNode, "cleanup_on_leave", false);
            DeterministicSeed = ParseBoolField(descrNode, "deterministic_seed", false);
            SpawnsRaw = descrNode.GetObjectList(SpawnsKey);
            Spawns = BuildSpawns(SpawnsRaw, AddParseDiagnostic);
        }

        // PORTED_RVA: 0x462454c
        public static List<WaveSpawnEntry> BuildSpawns(object spawnsRaw, Action<string, string> reportDiagnostic = null)
        {
            List<WaveSpawnEntry> list = new List<WaveSpawnEntry>();
            if (!(spawnsRaw is IEnumerable enumerable) || spawnsRaw is string)
            {
                return list;
            }

            int index = 0;
            foreach (object item in enumerable)
            {
                if (!(item is IDictionary<string, object> dict))
                {
                    reportDiagnostic?.Invoke(string.Format("spawns[{0}]", index), "Запись спавна должна быть объектом");
                }
                else
                {
                    try
                    {
                        list.Add(new WaveSpawnEntry(dict));
                    }
                    catch (Exception ex)
                    {
                        reportDiagnostic?.Invoke(string.Format("spawns[{0}]", index), "Некорректная запись спавна: " + ex.Message);
                    }
                }

                index++;
            }

            return list;
        }

        // PORTED_RVA: 0x4624ae0
        // PORTED_RVA: 0x4625af4
        public IEnumerable<ProducerPlannedSpawn> GetPlannedSpawns()
        {
            bool isGroupBound = HasRootInputBinding(GroupKey);
            if (HasRootInputBinding(SpawnsKey) || (Spawns.Count == 0 && HasAnyInputBindingUnder(SpawnsKey)))
            {
                yield return new ProducerPlannedSpawn(Id, Group, isGroupBound, null, 0, true, SpawnsKey);
                yield break;
            }

            for (int i = 0; i < Spawns.Count; i++)
            {
                string entryPath = string.Format("{0}[{1}]", SpawnsKey, i);
                string countPath = entryPath + ".count";
                string entityPath = entryPath + ".entity_id";
                string entityId = HasInputBinding(entityPath) ? null : Spawns[i].EntityId;
                bool isCountBound = HasInputBinding(entryPath) || HasInputBinding(countPath);
                yield return new ProducerPlannedSpawn(Id, Group, isGroupBound, entityId, Spawns[i].Count, isCountBound, countPath);
            }
        }

        // PORTED_RVA: 0x4624b94
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (Spawns == null || Spawns.Count == 0)
            {
                if (!context.HasAnyInputBindingUnder(SpawnsKey))
                {
                    context.ErrorAt("wave-spawns", SpawnsKey, "Wave нужна хотя бы одна запись спавна");
                }

                return;
            }

            bool hasPositiveCount = false;
            for (int i = 0; i < Spawns.Count; i++)
            {
                WaveSpawnEntry spawn = Spawns[i];
                if (spawn.Count > 0 || context.HasInputBinding(string.Format("spawns[{0}].count", i)))
                {
                    ValidateEntry(context, spawn, i);
                    hasPositiveCount = true;
                }
            }

            if (!hasPositiveCount)
            {
                context.ErrorAt("wave-spawns", SpawnsKey, "Wave нужна хотя бы одна запись спавна с Count больше нуля");
            }
        }

        // PORTED_RVA: 0x4624f30
        private static void ValidateEntry(IProducerNodeValidationContext context, WaveSpawnEntry spawn, int index)
        {
            if (string.IsNullOrWhiteSpace(spawn.EntityId) && !context.HasInputBinding(string.Format("spawns[{0}].entity_id", index)))
            {
                context.ErrorAt("wave-entity-id", string.Format("spawns[{0}].entity_id", index), string.Format("В записи спавна {0} нужен Entity Id", index + 1));
            }

            if (!spawn.IsSpawnTypeValid)
            {
                context.ErrorAt("wave-spawn-type", string.Format("spawns[{0}].spawn_type", index), "Неизвестный тип спавна");
            }

            if (spawn.SpawnType == SpawnType.PointOfInterest)
            {
                context.ErrorAt("wave-spawn-type", string.Format("spawns[{0}].spawn_type", index), "Рантайм Wave не поддерживает point_of_interest, используй poi");
            }

            if (spawn.LinkProducerBlackboard && !context.HasInputBinding(string.Format("spawns[{0}].link_producer_blackboard", index)))
            {
                if (context.Producer?.Blackboard == null || context.Producer.Blackboard.Count == 0)
                {
                    context.WarningAt("wave-blackboard-link", string.Format("spawns[{0}].link_producer_blackboard", index), string.Format("Запись спавна {0} связывает blackboard продюсера, но в этом продюсере не объявлено ни одного ключа", index + 1));
                }
            }

            if (string.IsNullOrWhiteSpace(spawn.ProducerId) || context.HasInputBinding(string.Format("spawns[{0}].producer_id", index)))
            {
                return;
            }

            if (!context.TryGetProducer(spawn.ProducerId, out IProducerDescription owner))
            {
                context.ErrorAt("owner-producer", string.Format("spawns[{0}].producer_id", index), string.Format("Продюсера-владельца '{0}' из записи спавна {1} не существует", spawn.ProducerId, index + 1));
            }
            else if (ProducerGraphKinds.IsQuest(owner))
            {
                context.ErrorAt("owner-producer", string.Format("spawns[{0}].producer_id", index), "'" + spawn.ProducerId + "' - граф квеста: продюсером-владельцем он быть не может");
            }
            else
            {
                ProducerReferenceCycle.Report(context, spawn.ProducerId, string.Format("spawns[{0}].producer_id", index), string.Format("Владелец записи спавна {0} в Wave", index + 1));
            }
        }
    }
}
