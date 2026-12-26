// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.MinigunAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Weapon.Views;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class MinigunAttackLocationActionView : WeaponAttackLocationActionView
    {
        private MinigunAttackLocationAction _attackAction;

        // PORTED_RVA: 0x46331bc
        public MinigunAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46331c4
        protected override void OnStart()
        {
            _attackAction = (MinigunAttackLocationAction)Action;
            Character.UpdateCurrentWeapon(false, true, false);
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
            if (Action.Target != null && BattleController.Characters.ContainsKey(Action.Target))
            {
                Character.SetTarget(BattleController.Characters[Action.Target]);
            }

            _attackAction.OnHit += OnCustomHit;
            _attackAction.Overheated += OnOverheat;
            BaseAttack();
            PlayEffectSfx(ViewDescription.StartSfx, ViewDescription.EffectStartSfxOffset, ViewDescription.EffectStartSfxRotation, ViewDescription.UseStartEffectRotation);
        }

        // PORTED_RVA: 0x4633688
        private void OnOverheat()
        {
            WeaponView weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            string sound = weaponView.GetHitEmptySounds(_attackAction.OverheatStack, 0);
            Character.PlaySound(sound);
        }

        // PORTED_RVA: 0x46337b4
        protected override void PlayStartSound()
        {
        }

        // PORTED_RVA: 0x46337b8
        private void PlayHitSound()
        {
            WeaponView weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            if (Action.Target != null && BattleController.Characters.ContainsKey(Action.Target))
            {
                Character.SetTarget(BattleController.Characters[Action.Target]);
            }
            string sound = weaponView.GetHitSounds(_attackAction.OverheatStack, Action.HitState);
            Character.PlaySound(sound);
        }

        // PORTED_RVA: 0x4633bbc
        private void OnCustomHit(bool critical, bool blankShot)
        {
            float attackSpeed = Manager.References.WeaponStatAmounts["attack_speed"].Generate(Manager.Player, Action.Weapon, Character.Model.WeaponStack);
            double modifier = Character.Model.Stats["attack_speed_modifier"].GetAmount();
            Character.UpdateCurrentWeapon(false, true, false);
            Character.CharacterContainer.AnimatorController.SetAttackSpeed((float)(modifier * attackSpeed));
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
            PlayHitSound();
        }

        // PORTED_RVA: 0x4633f58
        protected override void OnDispose()
        {
            _attackAction.OnHit -= OnCustomHit;
            _attackAction.Overheated -= OnOverheat;
        }
    }
}
