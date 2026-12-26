// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ComboTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ComboTreeNodeDescription : BehaviourTreeNodeDescription<ComboTreeNode>
    {
        // PORTED_RVA: 0x46823dc
        public List<string> WeaponIds { get; }

        // PORTED_RVA: 0x46823e4
        public ComboTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            WeaponIds = descrNode.GetStringList("weapon_ids");
        }
    }
}
