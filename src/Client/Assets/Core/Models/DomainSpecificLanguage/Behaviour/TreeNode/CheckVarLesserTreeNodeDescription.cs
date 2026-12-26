// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CheckVarLesserTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CheckVarLesserTreeNodeDescription : WrappedBehaviourTreeNodeDescription<CheckVarLesserTreeNode>
    {
        // PORTED_RVA: 0x46815ec
        public string Key { get; }

        // PORTED_RVA: 0x46815f4
        public IAmount Amount { get; }

        // PORTED_RVA: 0x46815fc
        public CheckVarLesserTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            IDictionary<string, object> amountNode = descrNode.GetNode("amount");
            Amount = FactoryManager.Factory.Build<IAmount>(amountNode.GetString("type", ""), amountNode);
        }
    }
}
