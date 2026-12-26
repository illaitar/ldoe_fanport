// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverByselfTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeResolverByselfTreeNodeDescription : BehaviourTreeNodeDescription<InvokeResolverByselfTreeNode>
    {
        // PORTED_RVA: 0x4694cfc
        public string Resolver { get; }

        // PORTED_RVA: 0x4694d04
        public InvokeResolverByselfTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resolver = descrNode.GetString("resolver", string.Empty);
        }
    }
}
