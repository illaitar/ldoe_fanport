// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.BranchIntDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "branch_int")]
    public sealed class BranchIntDescription : BranchTaskDescription<int>
    {
        // PORTED_RVA: 0x44e1378
        // PORTED_RVA: 0x44e1514
        public BranchIntDescription(IDictionary<string, object> descrNode) : base(descrNode, (n, k) => n.GetInt(k))
        {
        }
    }
}
