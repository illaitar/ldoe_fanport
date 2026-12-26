// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GrabDragBoxNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GrabDragBoxNodeDescription : BehaviourTreeNodeDescription<GrabDragBoxTreeNode>
    {
        // PORTED_RVA: 0x468d150
        public string DragBox { get; }

        // PORTED_RVA: 0x468d158
        public List<string> IgnoreIds { get; }

        // PORTED_RVA: 0x468d070
        public GrabDragBoxNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            DragBox = descrNode.GetString("drag_box", string.Empty);
            IgnoreIds = descrNode.GetStringList("ignore_ids");
        }
    }
}
