// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetAnimationTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetAnimationTreeNodeDescription : BehaviourTreeNodeDescription<SetAnimationTreeNode>
    {
        // PORTED_RVA: 0x469e4a8
        public string Animation { get; }

        // PORTED_RVA: 0x469e4b0
        public int Index { get; }

        // PORTED_RVA: 0x469e4b8
        public string Sound { get; }

        // PORTED_RVA: 0x469e4c0
        public int Fx { get; }

        // PORTED_RVA: 0x469e4c8
        public SetAnimationTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Animation = descrNode.GetString("animation", string.Empty);
            Index = descrNode.GetInt("index", 0);
            Sound = descrNode.GetString("sound", string.Empty);
            Fx = descrNode.GetInt("fx", -1);
        }
    }
}
