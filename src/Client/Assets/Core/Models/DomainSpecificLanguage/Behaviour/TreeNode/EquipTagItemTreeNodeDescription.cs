// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.EquipTagItemTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class EquipTagItemTreeNodeDescription : BehaviourTreeNodeDescription<EquipTagItemTreeNode>
    {
        // PORTED_RVA: 0x46896f4
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x46896fc
        public EquipTagItemTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Tags = descrNode.GetHashSetString("tags");
        }
    }
}
