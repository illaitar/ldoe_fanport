// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnSpawnedTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("События")]
    [NodeDisplay("On Spawned", "Срабатывает, когда спавнер этого запуска кладёт в мир аватара или объект, подходящий под фильтр", 0.6f, 0.38f, 0.75f, true, true, 2)]
    [NodeHint("Спавн {group|любой группы}")]
    [NodeSearchAliases("spawned", "spawn", "appeared", "event", "событие", "спавн", "появился")]
    [ProducerType(typeof(IProducerTaskDescription), "on_spawned")]
    public sealed class OnSpawnedTaskDescription : ProducerEntityEventTaskDescription
    {
        public const string NodeType = "on_spawned";

        // PORTED_RVA: 0x44ee934
        public OnSpawnedTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
