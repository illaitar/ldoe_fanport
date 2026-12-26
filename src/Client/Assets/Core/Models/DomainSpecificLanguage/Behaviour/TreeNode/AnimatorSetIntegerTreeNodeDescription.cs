// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AnimatorSetIntegerTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AnimatorSetIntegerTreeNodeDescription : BehaviourTreeNodeDescription<AnimatorSetIntegerTreeNode>
    {
        // PORTED_RVA: 0x467f294
        public string Animation { get; }

        // PORTED_RVA: 0x467f29c
        public int Value { get; }

        // PORTED_RVA: 0x467f2a4
        public AnimatorSetIntegerTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Animation = descrNode.GetString("animation", "");
            Value = descrNode.GetInt("value", 0);
        }
    }
}
