// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DespawnAvatarTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class DespawnAvatarTreeNodeDescription : BehaviourTreeNodeDescription<DespawnAvatarTreeNode>
    {
        // PORTED_RVA: 0x4683ed8
        public DespawnAvatarTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
