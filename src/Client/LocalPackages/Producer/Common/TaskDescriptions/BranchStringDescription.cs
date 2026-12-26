// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.BranchStringDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "branch_string")]
    public sealed class BranchStringDescription : BranchTaskDescription<string>
    {
        // PORTED_RVA: 0x44e16d8
        // PORTED_RVA: 0x44e1874
        public BranchStringDescription(IDictionary<string, object> descrNode) : base(descrNode, (n, k) => n.GetString(k))
        {
        }
    }
}
