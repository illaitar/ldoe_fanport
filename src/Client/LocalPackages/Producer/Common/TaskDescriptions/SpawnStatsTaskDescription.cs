// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SpawnStatsTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Спавн")]
    [NodeDisplay("Spawn Stats", "Отдаёт в value-порты, сколько спавнов запуск сделал, скольких из них убили и сколько ещё живо", 0.13f, 0.58f, 0.52f, true, true, 2)]
    [NodeSearchAliases("spawn stats", "spawned", "killed", "kills", "alive", "count", "counter", "спавн", "живые", "убитые", "счётчик", "статистика")]
    [ProducerType(typeof(IProducerTaskDescription), "spawn_stats")]
    [ValueNode]
    public class SpawnStatsTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x4622330
        public static readonly FlowPort SpawnedValuePort = new FlowPort("spawned");
        public static readonly FlowPort KilledValuePort = new FlowPort("killed");
        public static readonly FlowPort AliveValuePort = new FlowPort("alive");

        // PORTED_RVA: 0x462225c
        [FieldLabel("Spawn Group")]
        [GraphValueSuggestions]
        public string Group { get; }

        // PORTED_RVA: 0x4622264
        [FieldExclude]
        [ValueOutput("Spawned")]
        public int Spawned => 0;

        // PORTED_RVA: 0x462226c
        [FieldExclude]
        [ValueOutput("Killed")]
        public int Killed => 0;

        // PORTED_RVA: 0x4622274
        [FieldExclude]
        [ValueOutput("Alive")]
        public int Alive => 0;

        // PORTED_RVA: 0x462227c
        public SpawnStatsTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Group = descrNode.GetString("group", string.Empty);
        }
    }
}
