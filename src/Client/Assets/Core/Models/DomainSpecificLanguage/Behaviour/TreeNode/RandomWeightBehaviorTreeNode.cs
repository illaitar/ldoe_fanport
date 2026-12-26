// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomWeightBehaviorTreeNode
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomWeightBehaviorTreeNode : BehaviourTreeNode<RandomWeightBehaviorDescription>
    {
        private readonly List<IBehaviourTreeNode> _nodes;
        private IBehaviourTreeNode _chosenNode;
        private float _totalSum;

        // PORTED_RVA: 0x469ce74
        protected override void OnInit()
        {
            _chosenNode = null;
            _totalSum = 0f;
            for (int i = 0; i < _description.Nodes.Count; i++)
            {
                WeightBehaviorDescription item = _description.Nodes[i];
                _nodes.Add(item.Behavior.GetNode());
                _totalSum += item.Weight;
            }

            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].Init(_behaviourContext);
            }
        }

        // PORTED_RVA: 0x469d100
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            _chosenNode = ChooseNode();
            if (_chosenNode == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            return _chosenNode.Run(player, location, behaviourOwner, context);
        }

        // PORTED_RVA: 0x469d200
        private IBehaviourTreeNode ChooseNode()
        {
            if (_description.ChooseOnce && _chosenNode != null)
            {
                return _chosenNode;
            }

            float roll = Random.Range(0f, 1f);
            int count = _description.Nodes.Count;
            if (count < 1)
            {
                return null;
            }

            float sum = 0f;
            for (int i = 0; i < count; i++)
            {
                if (i == count - 1)
                {
                    return _nodes[i];
                }

                sum += _description.Nodes[i].Weight;
                if (roll <= sum / _totalSum)
                {
                    return _nodes[i];
                }
            }

            return null;
        }

        // PORTED_RVA: 0x469d340
        protected override void OnDispose()
        {
            for (int i = 0; i < _description.Nodes.Count; i++)
            {
                _nodes[i].Dispose();
                _description.Nodes[i].Behavior.ReleaseNode(_nodes[i]);
            }

            _nodes.Clear();
        }

        // PORTED_RVA: 0x469d574
        public RandomWeightBehaviorTreeNode()
        {
            _nodes = new List<IBehaviourTreeNode>();
        }
    }
}
