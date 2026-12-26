// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RadiusDetectTargetTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class RadiusDetectTargetTreeNodeDescription : DetectTargetTreeNodeDescriptionBase<RadiusDetectTargetTreeNode>
    {
        // PORTED_RVA: 0x469be90
        public float DetectRadius { get; }

        // PORTED_RVA: 0x469be98
        public RadiusDetectTargetTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            DetectRadius = descrNode.GetFloat("detect_radius", 0f);
        }
    }
}
