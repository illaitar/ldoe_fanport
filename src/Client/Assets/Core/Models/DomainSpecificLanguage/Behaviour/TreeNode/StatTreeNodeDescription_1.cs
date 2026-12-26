// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.StatTreeNodeDescription`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class StatTreeNodeDescription<T> : BehaviourTreeNodeDescription<T> where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x7b6e850
        public string Stat { get; }

        // PORTED_RVA: 0x7b6e858
        public double Amount { get; }

        // PORTED_RVA: 0x7b6e860
        public StatTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Stat = descrNode.GetString("stat", string.Empty);
            Amount = descrNode.GetDouble("amount", 0.0);
        }
    }
}
