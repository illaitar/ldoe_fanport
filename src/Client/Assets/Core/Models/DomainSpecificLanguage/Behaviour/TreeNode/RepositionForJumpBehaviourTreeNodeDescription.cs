// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RepositionForJumpBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RepositionForJumpBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<RepositionForJumpBehaviourTreeNode>
    {
        // PORTED_RVA: 0x469dc5c
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x469dc64
        public bool AdjustSpeed { get; }

        // PORTED_RVA: 0x469dc6c
        public RepositionForJumpBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            AdjustSpeed = descrNode.GetBool("adjust_speed", false);
        }
    }
}
