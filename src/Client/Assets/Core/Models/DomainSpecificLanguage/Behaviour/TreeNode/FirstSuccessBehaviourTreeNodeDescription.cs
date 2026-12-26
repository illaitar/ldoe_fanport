// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FirstSuccessBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FirstSuccessBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<FirstSuccessBehaviourTreeNode>, INodesDescription
    {
        private readonly IList<IBehaviourTreeNodeDescription> _nodes = new List<IBehaviourTreeNodeDescription>();

        // PORTED_RVA: 0x468abac
        public IEnumerable<IBehaviourTreeNodeDescription> Nodes => _nodes;

        // PORTED_RVA: 0x468a7c8
        public FirstSuccessBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("nodes"))
            {
                _nodes.Add(BuildTypedDescription<IBehaviourTreeNodeDescription>(node));
            }
        }
    }
}
