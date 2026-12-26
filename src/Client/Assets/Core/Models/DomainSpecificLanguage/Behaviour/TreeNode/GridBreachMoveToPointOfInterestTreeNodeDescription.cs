// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GridBreachMoveToPointOfInterestTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GridBreachMoveToPointOfInterestTreeNodeDescription : MoveToPointOfInterestTreeNodeDescriptionBase<GridBreachMoveToPointOfInterestTreeNode>
    {
        // PORTED_RVA: 0x4692930
        public float MaxDetourLength { get; }

        // PORTED_RVA: 0x4692938
        public float MaxCrossingDistance { get; }

        // PORTED_RVA: 0x4692940
        public float AttackApproachDistance { get; }

        // PORTED_RVA: 0x4692948
        public GridBreachMoveToPointOfInterestTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            MaxDetourLength = descrNode.GetFloat("max_detour_length", 30f);
            MaxCrossingDistance = descrNode.GetFloat("max_crossing_distance", 15f);
            AttackApproachDistance = descrNode.GetFloat("attack_approach_distance", 1f);
        }
    }
}
