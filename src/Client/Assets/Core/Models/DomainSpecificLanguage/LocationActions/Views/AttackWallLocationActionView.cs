// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AttackWallLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.WeaponStatAmount;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class AttackWallLocationActionView : LocationActionView<AttackWallLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private readonly IWeaponStatAmount _weaponSpeedAmount;

        // PORTED_RVA: 0x45eb7b8
        public AttackWallLocationActionView(GameManager manager, BattleController battleController, AttackWallLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = BattleController.Characters[Action.Character];
            _weaponSpeedAmount = Manager.References.WeaponStatAmounts["attack_speed"];
            Action.AttackWall += OnAttackWall;
        }

        // PORTED_RVA: 0x45eb994
        private void OnAttackWall()
        {
            List<int> list = Action.WeaponDescription.HitStates.HitStates;
            int state = list[Random.Range(0, list.Count)];
            float attackSpeed = _weaponSpeedAmount.Generate(Manager.Player, Action.WeaponDescription, Action.Character.WeaponStack);
            double modifier = Action.Character.Stats["attack_speed_modifier"].GetAmount();
            _characterController.UpdateCurrentWeapon(false, true);
            _characterController.CharacterContainer.AnimatorController.SetAttackSpeed((float)(modifier * attackSpeed));
            _characterController.CharacterContainer.AnimatorController.Attack(state);
        }

        // PORTED_RVA: 0x45ebc88
        protected override void OnActionComplete(ILocationAction action)
        {
            if (_characterController.IsDead)
            {
                return;
            }
            _characterController.CharacterContainer.AnimatorController.SetTool(null);
            _characterController.UpdateCurrentWeapon();
        }

        // PORTED_RVA: 0x45ebcf4
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.AttackWall -= OnAttackWall;
        }
    }
}
