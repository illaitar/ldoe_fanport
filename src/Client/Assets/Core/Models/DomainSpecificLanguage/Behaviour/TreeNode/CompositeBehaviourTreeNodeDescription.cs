// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CompositeBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CompositeBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<CompositeBehaviourTreeNode>
    {
        private readonly IList<IBehaviourTreeNodeDescription> _nodes = new List<IBehaviourTreeNodeDescription>();

        // PORTED_RVA: 0x4683950
        public IEnumerable<IBehaviourTreeNodeDescription> Nodes
        {
            get { return _nodes; }
        }

        // PORTED_RVA: 0x468356c
        public CompositeBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("nodes"))
            {
                _nodes.Add(BuildTypedDescription<IBehaviourTreeNodeDescription>(node));
            }
        }
    }
}
