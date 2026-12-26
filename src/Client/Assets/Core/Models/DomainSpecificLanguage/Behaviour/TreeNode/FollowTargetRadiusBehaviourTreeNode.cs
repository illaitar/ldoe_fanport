// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FollowTargetRadiusBehaviourTreeNode
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FollowTargetRadiusBehaviourTreeNode : FollowTargetBehaviourTreeNodeBase<FollowTargetRadiusBehaviourTreeNodeDescription>
    {
        private bool _started;

        // PORTED_RVA: 0x468b078
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            LocationObjectModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (!behaviourOwner.States["default"].Activated && !_started)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            Vector3 dir = (target.Position - behaviourOwner.Position).normalized;
            Vector3 dest = behaviourOwner.Position + dir * (Vector3.Distance(target.Position, behaviourOwner.Position) - _description.Radius);
            if ((behaviourOwner.Position - dest).sqrMagnitude <= 0f)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (_started)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            LocationActionDescriptionBase descr = player.References.LocationActions["follow_bounced_target"];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, context, behaviourOwner, target });
            location.Actions.AddAction(action);
            _started = true;
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x468b650
        protected override LocationObjectModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }

            if (string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return null;
            }

            return location.Characters.GetItem(behaviourOwner.TargetIndex);
        }

        // PORTED_RVA: 0x468b6fc
        public FollowTargetRadiusBehaviourTreeNode()
        {
        }
    }
}
