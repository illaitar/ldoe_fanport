// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.IndentMoveToPointOfInterestTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class IndentMoveToPointOfInterestTreeNodeDescription : MoveToPointOfInterestTreeNodeDescriptionBase<IndentMoveToPointOfInterestTreeNode>
    {
        // PORTED_RVA: 0x4694bc4
        public bool AllowStraightFollowing { get; }

        // PORTED_RVA: 0x4694bcc
        public float NavmeshPathDistanceThreshold { get; }

        // PORTED_RVA: 0x4694bd4
        public IndentMoveToPointOfInterestTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            AllowStraightFollowing = descrNode.GetBool("allow_straight_following", false);
            NavmeshPathDistanceThreshold = descrNode.GetFloat("navmesh_path_distance_threshold", 10f);
        }
    }
}
