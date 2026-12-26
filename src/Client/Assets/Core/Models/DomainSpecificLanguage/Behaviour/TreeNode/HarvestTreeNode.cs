// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.HarvestTreeNode
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class HarvestTreeNode : BehaviourTreeNode<HarvestTreeNodeDescription>
    {
        private bool _started;

        // PORTED_RVA: 0x46936dc
        protected override void OnInit()
        {
            _started = false;
        }

        // PORTED_RVA: 0x46936e4
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_started)
            {
                return behaviourOwner.States["default"].Activated ? EBehaviourTreeNodeResult.SUCCESS : EBehaviourTreeNodeResult.RUNNING;
            }

            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            ResourceObjectModel target = GetClosestResource(location, behaviourOwner);
            if (target == null || target.ToolFinder.GetTool(behaviourOwner) == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            LocationActionDescriptionBase descr = player.References.LocationActions["gather"];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, context, behaviourOwner, target });
            location.Actions.AddAction(action);
            _started = true;
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x4693ba8
        private ResourceObjectModel GetClosestResource(LocationModel location, CharacterModel behaviourOwner)
        {
            float minDist = float.MaxValue;
            ResourceObjectModel closest = null;
            foreach (ResourceObjectModel resource in location.ResourceObjects)
            {
                if (resource.Amount <= 0 || !_description.Resources.Contains(resource.Id))
                {
                    continue;
                }

                float dist = Vector3.Distance(behaviourOwner.Position, resource.Position);
                if (dist < minDist && dist <= _description.Distance)
                {
                    minDist = dist;
                    closest = resource;
                }
            }

            return closest;
        }

        // PORTED_RVA: 0x4693fa4
        public HarvestTreeNode()
        {
        }
    }
}
