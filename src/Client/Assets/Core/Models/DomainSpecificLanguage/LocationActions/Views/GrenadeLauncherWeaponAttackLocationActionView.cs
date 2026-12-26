// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.GrenadeLauncherWeaponAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class GrenadeLauncherWeaponAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        protected readonly GrenadeLauncherWeaponAttackLocationAction _radiusAttackAction;
        protected string _sfxPrefabId;
        protected string _drownSfxPrefabId;
        protected string _sfxSound;
        protected string _drownSfxSound;
        private IAreaTelegraph _telegraph;
        private CharacterModel _characterModel;
        private Transform _follow;
        private IResource _healthResource;

        // PORTED_RVA: 0x460f114
        public GrenadeLauncherWeaponAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnComplete += OnComplete;
            _radiusAttackAction = (GrenadeLauncherWeaponAttackLocationAction)Action;
        }

        // PORTED_RVA: 0x460f2bc
        protected override void OnStart()
        {
            IDictionary<string, object> sfxSettings = ViewDescription.SfxMap.TryGetNode("sfx_settings");
            _sfxPrefabId = sfxSettings.GetString("sfx", "prefab_DestructionSFX");
            _sfxSound = sfxSettings.GetString("sound", "sounds_weapons_grenade_m32_hit");

            IDictionary<string, object> drownSfxSettings = ViewDescription.SfxMap.TryGetNode("drown_sfx_settings");
            _drownSfxPrefabId = drownSfxSettings.GetString("sfx", "prefab_sfx_WaterImpactLarge");
            _drownSfxSound = drownSfxSettings.GetString("sound", "sounds_fishing_grenade_water_impact");

            _characterModel = Character.Model;
            _follow = null;
            if (_radiusAttackAction.Target != null && BattleController.Characters.ContainsKey(_radiusAttackAction.Target))
            {
                _follow = BattleController.Characters[_radiusAttackAction.Target].CharacterContainer.Transfrom;
            }

            if (!ViewDescription.HideTelegraphs && !_radiusAttackAction.BlankShot)
            {
                InitTelegraph();
            }

            _healthResource = _characterModel.Stats["health"];
            _healthResource.AmountChanged += OnHealthAmountChanged;

            BaseAttack();
            PlayEffectSfx(ViewDescription.StartSfx, ViewDescription.EffectStartSfxOffset, ViewDescription.EffectStartSfxRotation, ViewDescription.UseStartEffectRotation);
        }

        // PORTED_RVA: 0x460fa20
        protected void ShakeCamera(float shakePower)
        {
            Vector3 targetPos = _radiusAttackAction.GetTargetPosition();
            Vector3 cameraPos = BattleController.CameraSystemController.CameraTransform.position;
            float factor = (15f - Vector3.Distance(targetPos, cameraPos)) / 15f;
            float clamped = Mathf.Clamp01(factor);
            Manager.Player.Context.ModelView.CameraModelView.Shake(new CameraModelView.ShakeParams(clamped * shakePower));
        }

        // PORTED_RVA: 0x460fb88
        protected override void OnHit(bool critical, bool blankShot)
        {
            base.OnHit(critical, blankShot);
            if (blankShot)
            {
                return;
            }

            GameObject instance;
            string soundId;
            if (!_radiusAttackAction.ShellDrown)
            {
                GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(_sfxPrefabId);
                instance = UnityEngine.Object.Instantiate(prefab);
                instance.transform.position = _radiusAttackAction.GetTargetPosition() + new Vector3(0f, 0.2f, 0f);
                SfxInstanceController sfx = instance.GetComponent<SfxInstanceController>();
                sfx.SetSelfDestruction(true);
                sfx.Play();

                if (ViewDescription.UseAttackSplashSfx && Character.CharacterContainer.AttackSplashSfx != null)
                {
                    Character.CharacterContainer.AttackSplashSfx.Play();
                }

                ShakeCamera(1.5f);
                soundId = _sfxSound;
            }
            else
            {
                GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(_drownSfxPrefabId);
                instance = UnityEngine.Object.Instantiate(prefab);
                SfxInstanceController sfx = instance.GetComponent<SfxInstanceController>();
                sfx.SetSelfDestruction(true);
                sfx.Play(_radiusAttackAction.GetTargetPosition() + new Vector3(0f, 0.2f, 0f), Quaternion.identity, null);
                soundId = _drownSfxSound;
            }

            Manager.SoundManager.PlaySound(soundId, instance.transform);
        }

        // PORTED_RVA: 0x460ff20
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x461016c
        private void OnComplete(ILocationAction action)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x4610170
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.OnComplete -= OnComplete;
            DetachAll();
        }

        // PORTED_RVA: 0x460ffe0
        private void DetachAll()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }

            if (_healthResource != null)
            {
                _healthResource.AmountChanged -= OnHealthAmountChanged;
            }
        }

        // PORTED_RVA: 0x460f78c
        public void InitTelegraph()
        {
            LocationViewDescription locationView = Manager.References.LocationsView[BattleController.BattleContext.LocationModel.Description.Id];
            string customConfigId = locationView.GroundType == LocationGroundType.LegacySwamp ? "circle_area_effect_swamp_config" : null;
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(
                BattleController.BattleContext,
                _radiusAttackAction.GetTargetPosition(),
                Vector3.zero,
                _radiusAttackAction.AttackDamageTime,
                _radiusAttackAction.Description.Radius,
                360f,
                _follow,
                customConfigId);
        }
    }
}
