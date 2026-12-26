// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ClearEquipmentTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ClearEquipmentTreeNodeDescription : BehaviourTreeNodeDescription<ClearEquipmentTreeNode>
    {
        // PORTED_RVA: 0x4681db8
        public HashSet<int> Cells { get; }

        // PORTED_RVA: 0x4681dc0
        public ClearEquipmentTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Cells = new HashSet<int>(descrNode.GetIntList("cells"));
        }
    }
}
