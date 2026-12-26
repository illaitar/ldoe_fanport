// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FollowTargetBehaviourTreeNodeDescriptionBase`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FollowTargetBehaviourTreeNodeDescriptionBase<T> : BehaviourTreeNodeDescription<T>, IFollowTargetBehaviourTreeNodeDescription, IBehaviourTreeNodeDescription, Description.ITypedDescription, Description.IDescription, Identified.IIdentified, global::Core.Models.Typed.ITyped where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x6ba3bec
        public string FollowActionId { get; }

        // PORTED_RVA: 0x6ba3bf4
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x6ba3bfc
        public bool HiDefinition { get; }

        // PORTED_RVA: 0x6ba3c04
        public bool AdjustSpeed { get; }

        // PORTED_RVA: 0x6ba3c0c
        public FollowTargetBehaviourTreeNodeDescriptionBase(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            FollowActionId = descrNode.GetString("follow_action_id", "follow_bounced_target");
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            HiDefinition = descrNode.GetBool("hi_definition", false);
            AdjustSpeed = descrNode.GetBool("adjust_speed", false);
        }
    }
}
