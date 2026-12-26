// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnDamagedTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("События")]
    [NodeDisplay("On Damaged", "Срабатывает, когда аватар или объект этого запуска теряет здоровье, и отдаёт, сколько он потерял", 0.6f, 0.38f, 0.75f, true, true, 2)]
    [NodeHint("Урон по {group|любой группе}")]
    [NodeSearchAliases("damaged", "damage", "hit", "hurt", "event", "событие", "урон", "попадание", "ранен")]
    [ProducerType(typeof(IProducerTaskDescription), "on_damaged")]
    public sealed class OnDamagedTaskDescription : ProducerEntityEventTaskDescription
    {
        public const string NodeType = "on_damaged";

        // PORTED_RVA: 0x44ede44
        public static readonly FlowPort DamageOutputPort = new FlowPort("damage");

        // PORTED_RVA: 0x44eddd4
        [FieldExclude]
        [ValueOutput("Damage")]
        public int Damage => 0;

        // PORTED_RVA: 0x44edddc
        public OnDamagedTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
