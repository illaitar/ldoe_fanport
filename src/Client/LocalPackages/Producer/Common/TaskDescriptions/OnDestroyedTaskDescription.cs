// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnDestroyedTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("События")]
    [NodeDisplay("On Destroyed", "Срабатывает, когда у объекта локации, которого заспавнил этот запуск, кончается здоровье", 0.6f, 0.38f, 0.75f, true, true, 2)]
    [NodeHint("Разрушен {entity_id|любой объект}")]
    [NodeSearchAliases("destroyed", "destroy", "broken", "health", "event", "событие", "разрушен", "сломан", "уничтожен")]
    [ProducerType(typeof(IProducerTaskDescription), "on_destroyed")]
    public sealed class OnDestroyedTaskDescription : ProducerEntityEventTaskDescription
    {
        public const string NodeType = "on_destroyed";

        // PORTED_RVA: 0x44edf38
        public OnDestroyedTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
