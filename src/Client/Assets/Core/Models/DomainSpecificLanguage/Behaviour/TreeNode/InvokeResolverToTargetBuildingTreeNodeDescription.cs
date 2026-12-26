// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverToTargetBuildingTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeResolverToTargetBuildingTreeNodeDescription : BehaviourTreeNodeDescription<InvokeResolverToTargetBuildingTreeNode>
    {
        // PORTED_RVA: 0x4694e24
        public string Resolver { get; }

        // PORTED_RVA: 0x4694e2c
        public InvokeResolverToTargetBuildingTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resolver = descrNode.GetString("resolver", string.Empty);
        }
    }
}
