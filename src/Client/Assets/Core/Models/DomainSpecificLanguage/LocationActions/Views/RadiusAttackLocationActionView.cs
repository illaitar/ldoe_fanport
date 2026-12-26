// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RadiusAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class RadiusAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly RadiusWeaponAttackLocationAction _radiusAttackAction;
        private IAreaTelegraph _telegraph;
        private CharacterModel _characterModel;
        private IResource _healthResource;

        // PORTED_RVA: 0x4643b2c
        public RadiusAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnComplete += OnComplete;
            _radiusAttackAction = (RadiusWeaponAttackLocationAction)Action;
        }

        // PORTED_RVA: 0x4643cd4
        protected override void OnStart()
        {
            _characterModel = Character.Model;
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }

            _healthResource = _characterModel.Stats["health"];
            _healthResource.AmountChanged += OnHealthAmountChanged;
            BaseAttack();
            PlayEffectSfx(ViewDescription.StartSfx, ViewDescription.EffectStartSfxOffset, ViewDescription.EffectStartSfxRotation, ViewDescription.UseStartEffectRotation);
        }

        // PORTED_RVA: 0x464413c
        protected override void OnHit(bool critical, bool blankShot)
        {
            base.OnHit(critical, blankShot);
            if (ViewDescription.UseAttackSplashSfx)
            {
                SfxInstanceController splashSfx = Character.CharacterContainer.AttackSplashSfx;
                if (splashSfx != null)
                {
                    splashSfx.Play();
                }
            }
        }

        // PORTED_RVA: 0x464422c
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x46444a8
        protected void OnComplete(ILocationAction locationAction)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x46442ec
        private void DetachAll()
        {
            TryReleaseTelegraph();
            _healthResource.AmountChanged -= OnHealthAmountChanged;
            Action.OnComplete -= OnComplete;
        }

        // PORTED_RVA: 0x46444ac
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x4644568
        protected override void OnDispose()
        {
            base.OnDispose();
            DetachAll();
        }

        // PORTED_RVA: 0x4643ebc
        public void InitTelegraph()
        {
            LocationViewDescription viewDescription = Manager.References.LocationsView[BattleController.BattleContext.LocationModel.Description.Id];
            string customConfigId = viewDescription.GroundType == LocationGroundType.LegacySwamp ? "circle_area_effect_swamp_config" : null;
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(BattleController.BattleContext, _radiusAttackAction.AttackStartPosition, Vector3.zero, _radiusAttackAction.AttackDamageTime, _radiusAttackAction.Description.Radius, 360f, null, customConfigId);
        }
    }
}
