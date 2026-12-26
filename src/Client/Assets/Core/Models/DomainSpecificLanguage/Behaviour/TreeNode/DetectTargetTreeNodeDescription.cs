// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DetectTargetTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class DetectTargetTreeNodeDescription : DetectTargetTreeNodeDescriptionBase<DetectTargetTreeNode>
    {
        // PORTED_RVA: 0x46850a8
        public DetectTargetTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
