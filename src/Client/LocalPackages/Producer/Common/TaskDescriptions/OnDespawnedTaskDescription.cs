// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnDespawnedTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("События")]
    [NodeDisplay("On Despawned", "Срабатывает, когда аватар или объект этого запуска пропадает из локации без смерти; разрушенный объект, который потом убрали, тоже", 0.6f, 0.38f, 0.75f, true, true, 2)]
    [NodeHint("Убран из {group|любой группы}")]
    [NodeSearchAliases("despawned", "despawn", "removed", "gone", "event", "событие", "убран", "пропал", "исчез")]
    [ProducerType(typeof(IProducerTaskDescription), "on_despawned")]
    public sealed class OnDespawnedTaskDescription : ProducerEntityEventTaskDescription
    {
        public const string NodeType = "on_despawned";

        // PORTED_RVA: 0x44eded0
        public OnDespawnedTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
