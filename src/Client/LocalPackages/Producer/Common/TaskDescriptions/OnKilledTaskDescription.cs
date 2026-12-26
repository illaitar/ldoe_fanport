// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnKilledTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("События")]
    [NodeDisplay("On Killed", "Срабатывает, когда умирает аватар, которого заспавнил этот запуск и который подходит под фильтр", 0.6f, 0.38f, 0.75f, true, true, 2)]
    [NodeHint("Убит из {group|любой группы}")]
    [NodeSearchAliases("killed", "kill", "died", "death", "dead", "event", "событие", "убит", "смерть", "умер")]
    [ProducerType(typeof(IProducerTaskDescription), "on_killed")]
    public sealed class OnKilledTaskDescription : ProducerEntityEventTaskDescription
    {
        public const string NodeType = "on_killed";

        // PORTED_RVA: 0x44ee510
        public OnKilledTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
