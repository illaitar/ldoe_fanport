// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.GridBreachSiegeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.WeaponStatAmount;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class GridBreachSiegeLocationActionView : LocationActionView<GridBreachSiegeLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private readonly IWeaponStatAmount _weaponSpeedAmount;

        // PORTED_RVA: 0x4610278
        public GridBreachSiegeLocationActionView(GameManager manager, BattleController battleController, GridBreachSiegeLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.Character];
            _weaponSpeedAmount = manager.References.WeaponStatAmounts["attack_speed"];
            Action.Attack += OnAttack;
        }

        // PORTED_RVA: 0x4610454
        private void OnAttack()
        {
            WeaponDescription weapon = Action.Character.Weapon;
            if (weapon == null)
            {
                return;
            }

            int count = weapon.HitStates.HitStates.Count;
            if (count == 0)
            {
                return;
            }

            int randomIndex = Random.Range(0, count);
            float attackSpeed = _weaponSpeedAmount.Generate(Manager.Player, weapon, Action.Character.WeaponStack);
            double modifier = Action.Character.Stats["attack_speed_modifier"].GetAmount();
            _characterController.UpdateCurrentWeapon(false, true, false);
            CharacterAnimatorController animatorController = _characterController.CharacterContainer.AnimatorController;
            animatorController.SetAttackSpeed((float)(modifier * attackSpeed));
            animatorController.Attack(weapon.HitStates.HitStates[randomIndex]);
        }

        // PORTED_RVA: 0x4610760
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x4610764
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.Attack -= OnAttack;
        }
    }
}
