// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CompositeBehaviourTreeNode
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CompositeBehaviourTreeNode : BehaviourTreeNode<CompositeBehaviourTreeNodeDescription>
    {
        private readonly IList<IBehaviourTreeNode> _nodes = new List<IBehaviourTreeNode>();

        // PORTED_RVA: 0x46834d0
        public CompositeBehaviourTreeNode()
        {
        }

        // PORTED_RVA: 0x4682470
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

        // PORTED_RVA: 0x4682ac4
        public override void Skip()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].Skip();
            }
        }

        // PORTED_RVA: 0x4682c80
        public override void UnSkip()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].UnSkip();
            }
        }

        // PORTED_RVA: 0x4682e3c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            EBehaviourTreeNodeResult result = EBehaviourTreeNodeResult.SUCCESS;
            for (int i = 0; i < _nodes.Count; i++)
            {
                EBehaviourTreeNodeResult childResult = _nodes[i].Run(player, location, behaviourOwner, context);
                if (childResult == EBehaviourTreeNodeResult.FAIL)
                {
                    result = EBehaviourTreeNodeResult.FAIL;
                }
                else if (childResult == EBehaviourTreeNodeResult.RUNNING && result != EBehaviourTreeNodeResult.FAIL)
                {
                    result = EBehaviourTreeNodeResult.RUNNING;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4683050
        protected override void OnDispose()
        {
            foreach (IBehaviourTreeNode node in _nodes)
            {
                node.Dispose();
                node.Description.ReleaseNode(node);
            }

            _nodes.Clear();
        }
    }
}
