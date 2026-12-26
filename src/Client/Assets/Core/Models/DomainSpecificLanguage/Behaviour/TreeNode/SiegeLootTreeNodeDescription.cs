// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SiegeLootTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SiegeLootTreeNodeDescription : SiegeTreeNodeDescriptionBase<SiegeLootTargetTreeNode>
    {
        // PORTED_RVA: 0x46a0d08
        public SiegeLootTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
