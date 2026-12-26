// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardBoolTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardBoolTreeNodeDescription : BehaviourTreeNodeDescription<SetBlackboardBoolTreeNode>
    {
        // PORTED_RVA: 0x467ff68
        public string Key { get; }

        // PORTED_RVA: 0x467ff70
        public bool Value { get; }

        // PORTED_RVA: 0x467ff78
        public SetBlackboardBoolTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = descrNode.GetBool("value", false);
        }
    }
}
