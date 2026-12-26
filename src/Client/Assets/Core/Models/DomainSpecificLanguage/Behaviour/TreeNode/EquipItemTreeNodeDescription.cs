// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.EquipItemTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class EquipItemTreeNodeDescription : BehaviourTreeNodeDescription<EquipItemTreeNode>
    {
        // PORTED_RVA: 0x4688f88
        public string Stack { get; }

        // PORTED_RVA: 0x4688f90
        public EquipItemTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Stack = descrNode.GetString("stack", string.Empty);
        }
    }
}
