// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SelfRadiusAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SelfRadiusAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly SelfRadiusWeaponAttackLocationAction _radiusAttackAction;
        private IAreaTelegraph _telegraph;
        private CharacterModel _characterModel;
        private IResource _healthResource;
        private bool _animateMeshBlend;
        private float _blendCounter;
        private AnimationCurve _curve;
        private SfxInstanceController _startSfx;

        // PORTED_RVA: 0x4648230
        public SelfRadiusAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _radiusAttackAction = Action as SelfRadiusWeaponAttackLocationAction;
            Action.OnUpdate += OnUpdate;
            Action.OnComplete += OnComplete;
        }

        // PORTED_RVA: 0x4648478
        protected override void OnStart()
        {
            _characterModel = Character.Model;
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }

            _blendCounter = _radiusAttackAction.AttackDamageTime;
            BlastCharacterContainer blastContainer = (BlastCharacterContainer)Character.CharacterContainer;
            _curve = blastContainer.BlendShapeAnimationCurve;
            _startSfx = blastContainer.BurnSfx;
            if (_startSfx != null)
            {
                _startSfx.Play();
            }

            _animateMeshBlend = true;
            _healthResource = _characterModel.Stats["health"];
            _healthResource.AmountChanged += OnHealthAmountChanged;
            BaseAttack();
            PlayEffectSfx(ViewDescription.StartSfx, ViewDescription.EffectStartSfxOffset, ViewDescription.EffectStartSfxRotation, ViewDescription.UseStartEffectRotation);
        }

        // PORTED_RVA: 0x46489d4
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

        // PORTED_RVA: 0x4648ac4
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x4648de4
        protected override void OnUpdate(double deltaTime)
        {
            if (_animateMeshBlend)
            {
                if (_blendCounter > 0f)
                {
                    float weight = _curve.Evaluate(1f - _blendCounter / _radiusAttackAction.AttackDamageTime);
                    SkinnedMeshRenderer meshRenderer = Character.CharacterContainer.MeshRenderer;
                    if (meshRenderer.sharedMesh.blendShapeCount > 0)
                    {
                        meshRenderer.SetBlendShapeWeight(0, weight * 100f);
                    }
                    _blendCounter -= Time.deltaTime;
                    return;
                }
                _animateMeshBlend = false;
            }
        }

        // PORTED_RVA: 0x4648ee8
        protected void OnComplete(ILocationAction locationAction)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x4648b84
        private void DetachAll()
        {
            TryReleaseTelegraph();
            Action.OnUpdate -= OnUpdate;
            Action.OnComplete -= OnComplete;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4648eec
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x4648fa8
        protected override void OnDispose()
        {
            base.OnDispose();
            DetachAll();
        }

        // PORTED_RVA: 0x4648754
        public void InitTelegraph()
        {
            LocationViewDescription viewDescription = Manager.References.LocationsView[BattleController.BattleContext.LocationModel.Description.Id];
            string customConfigId = viewDescription.GroundType == LocationGroundType.LegacySwamp ? "circle_area_effect_swamp_config" : null;
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(BattleController.BattleContext, _radiusAttackAction.AttackStartPosition, Vector3.zero, _radiusAttackAction.AttackDamageTime, _radiusAttackAction.Description.Radius, 360f, null, customConfigId);
        }
    }
}
