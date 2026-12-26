// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomComboTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomComboTreeNodeDescription : BehaviourTreeNodeDescription<RandomComboTreeNode>
    {
        // PORTED_RVA: 0x469c004
        public List<string> WeaponIds { get; }

        // PORTED_RVA: 0x469c00c
        public int Count { get; }

        // PORTED_RVA: 0x469c014
        public RandomComboTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            WeaponIds = descrNode.GetStringList("weapon_ids");
            Count = descrNode.GetInt("count", 0);
        }
    }
}
