// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CheckVarEqualTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CheckVarEqualTreeNodeDescription : WrappedBehaviourTreeNodeDescription<CheckVarEqualTreeNode>
    {
        // PORTED_RVA: 0x468136c
        public string Key { get; }

        // PORTED_RVA: 0x4681374
        public double Value { get; }

        // PORTED_RVA: 0x468137c
        public CheckVarEqualTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            Value = descrNode.GetDouble("value", 0.0);
        }
    }
}
