// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.BranchBoolDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "branch_bool")]
    public sealed class BranchBoolDescription : BranchTaskDescription<bool>
    {
        // PORTED_RVA: 0x44e18d0
        // PORTED_RVA: 0x44e1a6c
        public BranchBoolDescription(IDictionary<string, object> descrNode) : base(descrNode, (n, k) => n.GetBool(k))
        {
        }
    }
}
