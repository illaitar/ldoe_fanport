// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.VarTreeNodeDescription`1
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class VarTreeNodeDescription<T> : BehaviourTreeNodeDescription<T> where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x7ee7410
        public string Key { get; }

        // PORTED_RVA: 0x7ee7418
        public IAmount Value { get; }

        // PORTED_RVA: 0x7ee7420
        public VarTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("value", (object)0f) });
        }
    }
}
