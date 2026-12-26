// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ComboTreeNodeBase`1
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class ComboTreeNodeBase<TDescription> : BehaviourTreeNode<TDescription>
        where TDescription : class, IBehaviourTreeNodeDescription
    {
        private int _currentActionIndex;
        private ILocationAction _lastAttackLocationAction;

        // PORTED_RVA: 0x8170e9c
        protected ComboTreeNodeBase()
        {
        }

        // PORTED_RVA: 0x81708a4
        protected override void OnInit()
        {
            _currentActionIndex = 0;
        }

        // PORTED_RVA: 0x81708ac
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!ThereIsWeaponByIndex(_currentActionIndex))
            {
                if (_lastAttackLocationAction.CurrentStatus != LocationActionStatus.Complete)
                {
                    return EBehaviourTreeNodeResult.RUNNING;
                }

                behaviourOwner.SwitchDefaultWeapon(behaviourOwner.AvatarDescription.DefaultWeapon.Id, true);
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            RotateToTarget(behaviourOwner, target);
            behaviourOwner.SwitchDefaultWeapon(GetWeaponIdByIndex(_currentActionIndex), true);

            LocationActionDescriptionBase descr = player.References.LocationActions[behaviourOwner.Weapon.AttackAction];
            _lastAttackLocationAction = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, behaviourOwner, target);
            location.Actions.AddAction(_lastAttackLocationAction);
            _currentActionIndex++;
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x8170d28
        private void RotateToTarget(CharacterModel behaviourOwner, CharacterModel target)
        {
            Vector3 delta = target.Position - behaviourOwner.Position;
            if (delta.sqrMagnitude > 0f)
            {
                float angle = new Vector2(delta.x, delta.z).Angle();
                behaviourOwner.SetRotation(new Vector3(0f, angle, 0f), true);
            }
        }

        // PORTED_RVA: 0x8170df0
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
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

        protected abstract bool ThereIsWeaponByIndex(int currentActionIndex);

        protected abstract string GetWeaponIdByIndex(int currentActionIndex);
    }
}
