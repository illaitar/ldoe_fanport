// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardIntTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardIntTreeNodeDescription : BehaviourTreeNodeDescription<SetBlackboardIntTreeNode>
    {
        // PORTED_RVA: 0x46804b4
        public string Key { get; }

        // PORTED_RVA: 0x46804bc
        public IAmount Value { get; }

        // PORTED_RVA: 0x46804c4
        public SetBlackboardIntTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("value", (object)0) });
        }
    }
}
