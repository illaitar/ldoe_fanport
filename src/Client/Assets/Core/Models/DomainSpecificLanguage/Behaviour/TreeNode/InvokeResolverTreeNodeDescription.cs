// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeResolverTreeNodeDescription : BehaviourTreeNodeDescription<InvokeResolverTreeNode>
    {
        // PORTED_RVA: 0x46950c4
        public string Resolver { get; }

        // PORTED_RVA: 0x46950cc
        public InvokeResolverTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resolver = descrNode.GetString("resolver", string.Empty);
        }
    }
}
