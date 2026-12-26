// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PlayerRequirementTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PlayerRequirementTreeNodeDescription : RequirementTreeNodeDescription<PlayerRequirementTreeNode>
    {
        // PORTED_RVA: 0x469adb8
        public PlayerRequirementTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
