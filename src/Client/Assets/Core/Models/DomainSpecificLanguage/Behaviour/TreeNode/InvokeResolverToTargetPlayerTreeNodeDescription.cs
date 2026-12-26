// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverToTargetPlayerTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeResolverToTargetPlayerTreeNodeDescription : BehaviourTreeNodeDescription<InvokeResolverToTargetPlayerTreeNode>
    {
        // PORTED_RVA: 0x4694f64
        public string Resolver { get; }

        // PORTED_RVA: 0x4694f6c
        public InvokeResolverToTargetPlayerTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resolver = descrNode.GetString("resolver", string.Empty);
        }
    }
}
