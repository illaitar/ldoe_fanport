// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FirstFailBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FirstFailBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<FirstFailBehaviourTreeNode>, INodesDescription
    {
        private readonly IList<IBehaviourTreeNodeDescription> _nodes = new List<IBehaviourTreeNodeDescription>();

        // PORTED_RVA: 0x468a580
        public IEnumerable<IBehaviourTreeNodeDescription> Nodes => _nodes;

        // PORTED_RVA: 0x468a19c
        public FirstFailBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("nodes"))
            {
                _nodes.Add(BuildTypedDescription<IBehaviourTreeNodeDescription>(node));
            }
        }
    }
}
