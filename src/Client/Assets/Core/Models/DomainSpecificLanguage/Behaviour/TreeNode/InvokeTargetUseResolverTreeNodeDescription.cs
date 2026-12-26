// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeTargetUseResolverTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeTargetUseResolverTreeNodeDescription : BehaviourTreeNodeDescription<InvokeTargetUseResolverTreeNode>
    {
        // PORTED_RVA: 0x4695508
        public HashSet<string> Resolvers { get; }

        // PORTED_RVA: 0x4695510
        public InvokeTargetUseResolverTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resolvers = new HashSet<string>(descrNode.GetStringList("resolvers"));
        }
    }
}
