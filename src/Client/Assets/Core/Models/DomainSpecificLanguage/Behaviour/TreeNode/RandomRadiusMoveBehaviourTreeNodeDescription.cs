// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomRadiusMoveBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomRadiusMoveBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<RandomRadiusMoveBehaviourTreeNode>
    {
        // PORTED_RVA: 0x469cd70
        public float Radius { get; }

        // PORTED_RVA: 0x469cd78
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x469cd80
        public bool AdjustSpeed { get; }

        // PORTED_RVA: 0x469cd88
        public RandomRadiusMoveBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Radius = descrNode.GetFloat("radius", 0f);
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            AdjustSpeed = descrNode.GetBool("adjust_speed", false);
        }
    }
}
