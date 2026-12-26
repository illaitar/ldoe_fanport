// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardDoubleTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardDoubleTreeNodeDescription : BehaviourTreeNodeDescription<SetBlackboardDoubleTreeNode>
    {
        // PORTED_RVA: 0x4680188
        public string Key { get; }

        // PORTED_RVA: 0x4680190
        public IAmount Value { get; }

        // PORTED_RVA: 0x4680198
        public SetBlackboardDoubleTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("value", (object)0f) });
        }
    }
}
