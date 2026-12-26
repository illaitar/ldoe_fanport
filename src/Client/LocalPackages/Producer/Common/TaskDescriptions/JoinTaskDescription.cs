// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.JoinTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Behavior)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Join", "Сводит несколько путей пульса в один: разные развилки ведут в одну общую ветку, и её не нужно копировать", 0.45f, 0.55f, 0.75f, true, true, 2)]
    [NodeSearchAliases("join", "merge", "сведение", "свести", "слить", "общая ветка", "сход")]
    [ProducerType(typeof(IProducerTaskDescription), "join")]
    public class JoinTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e598c
        public override bool IsPulseDecision => true;

        // PORTED_RVA: 0x44e5994
        public JoinTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
