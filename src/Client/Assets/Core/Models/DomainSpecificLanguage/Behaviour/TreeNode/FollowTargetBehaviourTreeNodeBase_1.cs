// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FollowTargetBehaviourTreeNodeBase`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class FollowTargetBehaviourTreeNodeBase<T> : BehaviourTreeNode<T> where T : class, IFollowTargetBehaviourTreeNodeDescription
    {
        private bool _started;

        // PORTED_RVA: 0x6ba3594
        protected override void OnInit()
        {
            _started = false;
        }

        // PORTED_RVA: 0x6ba359c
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

            Vector3 targetPosition = GetTargetPosition(behaviourOwner, target, behaviourOwner.Position);
            if ((behaviourOwner.Position - targetPosition).sqrMagnitude <= 0f)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (_started)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            location.Actions.AddAction(GetFollowAction(player, behaviourOwner, context, target));
            _started = true;
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x6ba3808
        private ILocationAction GetFollowAction(Player player, CharacterModel behaviourOwner, BattleContext context, LocationObjectModel target)
        {
            FollowLocationActionDescription descr = player.References.LocationActions.Get<FollowLocationActionDescription>(_description.FollowActionId);
            if (_description.HiDefinition)
            {
                return new HDAIFollowTargetLocationAction(descr, context, behaviourOwner, target, _description.SpeedModifier);
            }

            return new AIFollowTargetLocationAction(descr, context, behaviourOwner, target, _description.SpeedModifier, _description.AdjustSpeed);
        }

        // PORTED_RVA: 0x6ba3b34
        protected virtual Vector3 GetTargetPosition(CharacterModel behaviourOwner, LocationObjectModel target, Vector3 sourcePosition)
        {
            if (target is CharacterModel character)
            {
                return character.GetPointToFollow(sourcePosition);
            }

            return target.Position;
        }

        protected abstract LocationObjectModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner);

        // PORTED_RVA: 0x6ba3bdc
        protected FollowTargetBehaviourTreeNodeBase()
        {
        }
    }
}
