// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardStringTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardStringTreeNodeDescription : BehaviourTreeNodeDescription<SetBlackboardStringTreeNode>
    {
        // PORTED_RVA: 0x46807cc
        public string Key { get; }

        // PORTED_RVA: 0x46807d4
        public ILabel Value { get; }

        // PORTED_RVA: 0x46807dc
        public SetBlackboardStringTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue<object>("value") });
        }
    }
}
