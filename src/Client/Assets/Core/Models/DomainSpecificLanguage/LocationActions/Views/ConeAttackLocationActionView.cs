// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ConeAttackLocationActionView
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
    public class ConeAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly ConeWeaponAttackLocationAction _coneAttackAction;
        private IAreaTelegraph _telegraph;
        private CharacterModel _characterModel;
        private IResource _healthResource;

        // PORTED_RVA: 0x45f9b10
        public ConeAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _coneAttackAction = (ConeWeaponAttackLocationAction)Action;
            _coneAttackAction.OnComplete += OnComplete;
        }

        // PORTED_RVA: 0x45f9c64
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

        // PORTED_RVA: 0x45fa084
        protected override void OnHit(bool critical, bool blankShot)
        {
            base.OnHit(critical, blankShot);
            if (ViewDescription.UseAttackSplashSfx && Character.CharacterContainer.AttackSplashSfx != null)
            {
                Character.CharacterContainer.AttackSplashSfx.Play();
            }
        }

        // PORTED_RVA: 0x45fa174
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x45fa3a0
        private void OnComplete(ILocationAction action)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x45fa234
        private void DetachAll()
        {
            TryReleaseTelegraph();
            _healthResource.AmountChanged -= OnHealthAmountChanged;
            _coneAttackAction.OnComplete -= OnComplete;
        }

        // PORTED_RVA: 0x45fa3a4
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x45fa460
        protected override void OnDispose()
        {
            DetachAll();
            base.OnDispose();
        }

        // PORTED_RVA: 0x45f9e4c
        public void InitTelegraph()
        {
            LocationViewDescription locationView = Manager.References.LocationsView[BattleController.LocationModelView.ViewDescription.Id];
            string customConfigId = locationView.GroundType == LocationGroundType.LegacySwamp ? "circle_area_effect_swamp_config" : null;
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(
                BattleController.BattleContext,
                _coneAttackAction.AttackStartPosition,
                _coneAttackAction.AttackRotation,
                _coneAttackAction.AttackDamageTime,
                _coneAttackAction.Radius,
                _coneAttackAction.Angle,
                null,
                customConfigId);
        }
    }
}
