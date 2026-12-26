// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FirstBehaviourTreeNode`1
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class FirstBehaviourTreeNode<T> : BehaviourTreeNode<T> where T : class, IBehaviourTreeNodeDescription, INodesDescription
    {
        protected readonly IList<IBehaviourTreeNode> _nodes;

        // PORTED_RVA: 0x6b8b5e8
        protected override void OnInit()
        {
            foreach (IBehaviourTreeNodeDescription nodeDescr in _description.Nodes)
            {
                _nodes.Add(nodeDescr.GetNode());
            }

            foreach (IBehaviourTreeNode node in _nodes)
            {
                node.Init(_behaviourContext);
            }
        }

        // PORTED_RVA: 0x6b8bca8
        public override void Skip()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].Skip();
            }
        }

        // PORTED_RVA: 0x6b8be64
        public override void UnSkip()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].UnSkip();
            }
        }

        // PORTED_RVA: 0x6b8c020
        protected override void OnDispose()
        {
            foreach (IBehaviourTreeNode node in _nodes)
            {
                node.Dispose();
                node.Description.ReleaseNode(node);
            }

            _nodes.Clear();
        }

        // PORTED_RVA: 0x6b8c4a0
        protected FirstBehaviourTreeNode()
        {
            _nodes = new List<IBehaviourTreeNode>();
        }
    }
}
