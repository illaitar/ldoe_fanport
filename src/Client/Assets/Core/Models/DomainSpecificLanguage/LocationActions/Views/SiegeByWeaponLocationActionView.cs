// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SiegeByWeaponLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon.Views;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SiegeByWeaponLocationActionView : LocationActionView<SiegeByWeaponLocationAction, SimpleLocationActionViewDescription>
    {
        private ISoundUnit _sound;
        private const string ToolWasBroken = "notify_tool_broken";
        private CharacterController Character;
        private ISiegeByWeaponLyingObjectContainer _container;

        // PORTED_RVA: 0x464a044
        public SiegeByWeaponLocationActionView(GameManager manager, BattleController battleController, SiegeByWeaponLocationAction action) : base(manager, battleController, action)
        {
            Character = battleController.Characters[action.Character];
            action.OnDamaged += OnDamaged;
            action.OnUpdate += OnUpdate;
            action.OnBreakWeapon += OnBreakWeapon;
            action.OnCancelled += OnCancelled;
        }

        // PORTED_RVA: 0x464a2e4
        protected override void OnInit()
        {
            base.OnInit();
            Character.CharacterContainer.AnimatorController.EnableTrail();
            OnStart();
            PlayStartSound();
        }

        // PORTED_RVA: 0x464a510
        private void PlayStartSound()
        {
            WeaponView weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            if (Action.CurrentIndexState < weaponView.HitSoundsCount)
            {
                string hitSound = weaponView.GetHitEmptySounds(Action.WeaponStack, Action.CurrentIndexState);
                if (!string.IsNullOrEmpty(hitSound))
                {
                    PlaySound(hitSound);
                }
            }
        }

        // PORTED_RVA: 0x464a5e4
        private void PlaySound(string sound)
        {
            _sound = Character.PlaySound(sound);
        }

        // PORTED_RVA: 0x464a618
        private void StopSound()
        {
            _sound?.Stop(0.2f);
        }

        // PORTED_RVA: 0x464a6cc
        private void AttackAnimation()
        {
            float modifier = Action.GetAttackSpeedModifier() * (float)Character.Model.Stats["attack_speed_modifier"].GetAmount();
            Character.CharacterContainer.AnimatorController.SetAttackSpeed(modifier);
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
        }

        // PORTED_RVA: 0x464a360
        private void OnStart()
        {
            _container = (ISiegeByWeaponLyingObjectContainer)((LyingObjectController)BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair((LocationObjectModel)Action.Target).Value).Container;
            Character.UpdateCurrentWeapon(false, true, false);
            AttackAnimation();
        }

        // PORTED_RVA: 0x464a864
        private void OnUpdate(double deltaTime)
        {
            Character.UpdateSpeed();
        }

        // PORTED_RVA: 0x464a87c
        private void OnDamaged(bool result)
        {
            IUseTargetController target = Character.UseTargetChecker.CurrentTarget;
            if (target == null)
            {
                return;
            }
            if (result)
            {
                Character.UseTargetChecker.DestroyObject(target);
                return;
            }
            _container.HitMethod(Character.Model.Position);
        }

        // PORTED_RVA: 0x464a9c8
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x464a9cc
        private void OnBreakWeapon(object sender, EventArgs e)
        {
            BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(ToolWasBroken), NotifyHudType.Bad, true);
            Manager.SoundManager.PlaySound("sounds_tools_break", Character.CharacterContainer.Transfrom);
        }

        // PORTED_RVA: 0x464aad8
        private void OnCancelled()
        {
            if (!Action.Damaged)
            {
                StopSound();
            }
            Character.CharacterContainer.AnimatorController.DisableTrail();
            Character.CharacterContainer.AnimatorController.StopAnyAttackAnimation();
        }

        // PORTED_RVA: 0x464ab40
        protected override void OnDispose()
        {
            Action.OnCancelled -= OnCancelled;
            Action.OnBreakWeapon -= OnBreakWeapon;
            Action.OnUpdate -= OnUpdate;
            Action.OnDamaged -= OnDamaged;
            base.OnDispose();
        }
    }
}
