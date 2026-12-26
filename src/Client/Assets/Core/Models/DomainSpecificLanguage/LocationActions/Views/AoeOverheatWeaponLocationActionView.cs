// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AoeOverheatWeaponLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class AoeOverheatWeaponLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private AoeOverheatWeaponAttackLocationAction _attackAction;
        private CharacterModel _characterModel;
        private IAreaTelegraph _telegraph;
        private IResource _healthResource;

        // PORTED_RVA: 0x45e87c8
        public AoeOverheatWeaponLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45e87d0
        protected override void OnStart()
        {
            _attackAction = (AoeOverheatWeaponAttackLocationAction)Action;
            _characterModel = Character.Model;
            if (Action.Target != null && BattleController.Characters.TryGetValue(Action.Target, out CharacterController targetController))
            {
                Character.SetTarget(targetController);
            }
            Character.UpdateCurrentWeapon(false, true);
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }
            _healthResource = _characterModel.Stats["health"];
            Attach();
            base.OnStart();
        }

        // PORTED_RVA: 0x45e9054
        private void PlayHitSound()
        {
            var weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            if (Action.Target != null && BattleController.Characters.ContainsKey(Action.Target))
            {
                Character.SetTarget(BattleController.Characters[Action.Target]);
            }
            string sound = weaponView.GetHitSounds(_attackAction.OverheatStack, Action.HitState);
            Manager.SoundManager.PlaySound(sound, Character.CharacterContainer.HitTransfrom);
        }

        // PORTED_RVA: 0x45e9458
        private void OnCustomHit(bool critical, bool blankShot)
        {
            float attackSpeed = Manager.References.WeaponStatAmounts["attack_speed"].Generate(Manager.Player, Action.Weapon, Character.Model.WeaponStack);
            double modifier = _characterModel.Stats["attack_speed_modifier"].GetAmount();
            Character.UpdateCurrentWeapon(false, true);
            Character.CharacterContainer.AnimatorController.SetAttackSpeed((float)(modifier * attackSpeed));
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
            PlayHitSound();
        }

        // PORTED_RVA: 0x45e97f4
        private void OnOverheat()
        {
            var weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            string sound = weaponView.GetHitEmptySounds(_attackAction.OverheatStack, 0);
            Manager.SoundManager.PlaySound(sound, Character.CharacterContainer.HitTransfrom);
        }

        // PORTED_RVA: 0x45e9920
        protected override void OnHit(bool critical, bool blankShot)
        {
            base.OnHit(critical, blankShot);
            if (ViewDescription.UseAttackSplashSfx && Character.CharacterContainer.AttackSplashSfx != null)
            {
                Character.CharacterContainer.AttackSplashSfx.Play();
            }
        }

        // PORTED_RVA: 0x45e9a10
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                Detach();
            }
        }

        // PORTED_RVA: 0x45e9d30
        protected override void PlayStartSound()
        {
        }

        // PORTED_RVA: 0x45e8e84
        private void Attach()
        {
            _attackAction.OnHit += OnCustomHit;
            _attackAction.Overheated += OnOverheat;
            _healthResource.AmountChanged += OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x45e9ad0
        private void Detach()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
            _healthResource.AmountChanged -= OnHealthAmountChanged;
            _attackAction.OnHit -= OnCustomHit;
            _attackAction.Overheated -= OnOverheat;
        }

        // PORTED_RVA: 0x45e9d34
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }

        // PORTED_RVA: 0x45e8b9c
        public void InitTelegraph()
        {
            LocationViewDescription locationView = Manager.References.LocationsView[BattleController.BattleContext.LocationModel.Description.Id];
            string customConfigId = locationView.GroundType == LocationGroundType.LegacySwamp ? "circle_area_effect_swamp_config" : null;
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(BattleController.BattleContext, _characterModel.Position, _characterModel.Rotation, _attackAction.OverheatStack.OverheatDescription.OverheatTime, _attackAction.Description.Radius, _attackAction.Description.Angle, null, customConfigId);
            _telegraph.SetFollowRotation(_characterModel);
        }
    }
}
