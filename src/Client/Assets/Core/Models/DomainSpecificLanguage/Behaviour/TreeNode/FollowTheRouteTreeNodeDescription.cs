// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FollowTheRouteTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FollowTheRouteTreeNodeDescription : BehaviourTreeNodeDescription<FollowTheRouteTreeNode>
    {
        // PORTED_RVA: 0x468bf40
        public List<IPointOfInterest> PathPoints { get; }

        // PORTED_RVA: 0x468bf48
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x468bf50
        public FollowTheRouteTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            PathPoints = new List<IPointOfInterest>();
            foreach (IDictionary<string, object> pointNode in descrNode.GetNodeList("path_points"))
            {
                PathPoints.Add(BuildTypedDescription<IPointOfInterest>(pointNode));
            }
        }
    }
}
