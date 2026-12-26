// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.BranchFloatDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "branch_float")]
    public sealed class BranchFloatDescription : BranchTaskDescription<float>
    {
        // PORTED_RVA: 0x44e1528
        // PORTED_RVA: 0x44e16c4
        public BranchFloatDescription(IDictionary<string, object> descrNode) : base(descrNode, (n, k) => n.GetFloat(k))
        {
        }
    }
}
