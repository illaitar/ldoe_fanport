// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CharacterRequirementTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CharacterRequirementTreeNodeDescription : RequirementTreeNodeDescription<CharacterRequirementTreeNode>
    {
        // PORTED_RVA: 0x4681208
        public CharacterRequirementTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
