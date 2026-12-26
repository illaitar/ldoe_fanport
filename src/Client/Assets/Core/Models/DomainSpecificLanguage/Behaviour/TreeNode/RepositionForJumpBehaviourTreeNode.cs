// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RepositionForJumpBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RepositionForJumpBehaviourTreeNode : BehaviourTreeNode<RepositionForJumpBehaviourTreeNodeDescription>
    {
        private AIMovePathLocationAction _action;

        // PORTED_RVA: 0x469d734
        protected override void OnInit()
        {
            _action = null;
        }

        // PORTED_RVA: 0x469d740
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (GetTarget(player, location, behaviourOwner) == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (behaviourOwner.Context.References.LocationActions[behaviourOwner.Weapon.Id] is JumpWeaponAttackLocationActionDescription jumpDescription)
            {
                if (JumpAttackFeasibilityHelper.CanStart(jumpDescription, player, location, behaviourOwner))
                {
                    return EBehaviourTreeNodeResult.SUCCESS;
                }

                if (!behaviourOwner.States["default"].Activated)
                {
                    return _action == null ? EBehaviourTreeNodeResult.FAIL : EBehaviourTreeNodeResult.RUNNING;
                }

                if (_action != null && _action.CurrentStatus != LocationActionStatus.Complete)
                {
                    return EBehaviourTreeNodeResult.RUNNING;
                }

                if (!JumpAttackFeasibilityHelper.TryFindLaunchPoint(jumpDescription, player, location, behaviourOwner, out Vector3 launchPoint))
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }

                Vector3[] path = location.FindPath(behaviourOwner.Position, launchPoint, 0.5f, behaviourOwner.AvatarDescription.AreaMask);
                if (path == null)
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }

                behaviourOwner.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = path;
                MovePathLocationActionDescription moveDescription = player.References.LocationActions.Get<MovePathLocationActionDescription>("move_path");
                _action = new AIMovePathLocationAction(moveDescription, context, behaviourOwner, null, _description.SpeedModifier, _description.AdjustSpeed, false, null);
                location.Actions.AddAction(_action);
                return EBehaviourTreeNodeResult.RUNNING;
            }

            return EBehaviourTreeNodeResult.FAIL;
        }

        // PORTED_RVA: 0x469db68
        private static LocationObjectModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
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

        // PORTED_RVA: 0x469dc14
        public RepositionForJumpBehaviourTreeNode()
        {
        }
    }
}
