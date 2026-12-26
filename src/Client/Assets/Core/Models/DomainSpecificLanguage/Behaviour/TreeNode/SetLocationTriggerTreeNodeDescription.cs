// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetLocationTriggerTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetLocationTriggerTreeNodeDescription : BehaviourTreeNodeDescription<SetLocationTriggerTreeNode>
    {
        // PORTED_RVA: 0x469e818
        public string Trigger { get; }

        // PORTED_RVA: 0x469e820
        public bool Value { get; }

        // PORTED_RVA: 0x469e828
        public bool IsTemp { get; }

        // PORTED_RVA: 0x469e830
        public SetLocationTriggerTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Trigger = descrNode.GetString("trigger", string.Empty);
            Value = descrNode.GetBool("value", false);
            IsTemp = descrNode.GetBool("is_temp", false);
        }
    }
}
