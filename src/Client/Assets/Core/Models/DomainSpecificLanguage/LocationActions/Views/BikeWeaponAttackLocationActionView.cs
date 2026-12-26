// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BikeWeaponAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon.Views;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BikeWeaponAttackLocationActionView : WeaponAttackLocationActionView
    {
        private BikeWeaponAttackLocationAction _action;

        // PORTED_RVA: 0x45ed5fc
        public BikeWeaponAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _action = (BikeWeaponAttackLocationAction)action;
        }

        // PORTED_RVA: 0x45ed6d4
        protected override void OnStart()
        {
            base.OnStart();
            Character.UpdateCurrentWeapon(false, true);
            if (Action.Target != null && BattleController.Characters.TryGetValue(Action.Target, out CharacterController targetController))
            {
                Character.SetTarget(targetController);
            }
            Character.CharacterContainer.AnimatorController.SetBikeAimingMode();
            Action.OnUpdate += OnUpdateAimAnimation;
            _action.OnShooting += OnShot;
        }

        // PORTED_RVA: 0x45edadc
        private void OnShot()
        {
            float attackSpeed = Manager.References.WeaponStatAmounts["attack_speed"].Generate(Manager.Player, Action.Weapon, Character.Model.WeaponStack);
            double modifier = Character.Model.Stats["attack_speed_modifier"].GetAmount();
            Character.UpdateCurrentWeapon(false, true);
            Character.CharacterContainer.AnimatorController.SetAttackSpeed((float)(modifier * attackSpeed));
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
            PlayHitSound();
        }

        // PORTED_RVA: 0x45ede78
        private void PlayHitSound()
        {
            WeaponView weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            if (Action.Target != null && BattleController.Characters.TryGetValue(Action.Target, out CharacterController targetController))
            {
                Character.SetTarget(targetController);
            }
            string sound = weaponView.GetHitSounds(_action.Character.WeaponStack as WeaponInventoryStack, Action.CurrentIndexState);
            Manager.SoundManager.PlaySound(sound, Character.CharacterContainer.HitTransfrom);
        }

        // PORTED_RVA: 0x45ee2d8
        private void OnUpdateAimAnimation(double delta)
        {
            if (!_action.HasAnyTarget)
            {
                return;
            }
            Vector3 direction = (_action.GetTargetPosition() - _action.Character.Position).normalized;
            float angle = Vector3.SignedAngle(Character.CharacterContainer.Transfrom.forward, direction, Vector3.up);
            Character.CharacterContainer.AnimatorController.SetAimAngle(angle);
        }

        // PORTED_RVA: 0x45ee52c
        private void SetAfterAttackAnimation()
        {
        }

        // PORTED_RVA: 0x45ee530
        protected override void OnDispose()
        {
            base.OnDispose();
        }
    }
}
