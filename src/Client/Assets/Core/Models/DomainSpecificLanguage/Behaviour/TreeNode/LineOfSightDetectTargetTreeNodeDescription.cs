// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LineOfSightDetectTargetTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class LineOfSightDetectTargetTreeNodeDescription : DetectTargetTreeNodeDescriptionBase<LineOfSightDetectTargetTreeNode>
    {
        private const float _defaultLineOfSightHeight = 1.6f;

        // PORTED_RVA: 0x4695ab0
        public float LineOfSightHeight { get; }

        // PORTED_RVA: 0x4695ab8
        public LineOfSightDetectTargetTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LineOfSightHeight = descrNode.GetFloat("line_of_sight_height", _defaultLineOfSightHeight);
        }
    }
}
