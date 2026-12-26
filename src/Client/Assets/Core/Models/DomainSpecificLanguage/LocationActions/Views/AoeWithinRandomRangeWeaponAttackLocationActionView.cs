// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AoeWithinRandomRangeWeaponAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class AoeWithinRandomRangeWeaponAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly AoeWithinRandomRangeWeaponAttackLocationAction _attackAction;
        private readonly SpawnAttackViewObjectLocationActionViewDescription _spawnAttackViewObjectDescription;
        private IAreaTelegraph _telegraph;
        private GameObject _spawnedGameObject;
        private IResource _health;
        private double _elapsedTime;
        private bool _spawned;

        // PORTED_RVA: 0x45e9d50
        public AoeWithinRandomRangeWeaponAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _attackAction = (AoeWithinRandomRangeWeaponAttackLocationAction)Action;
            _spawnAttackViewObjectDescription = ViewDescription as SpawnAttackViewObjectLocationActionViewDescription;
        }

        // PORTED_RVA: 0x45e9ed0
        protected override void OnStart()
        {
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }
            _health = Character.Model.Stats["health"];
            Attach();
        }

        // PORTED_RVA: 0x45ea1c8
        private void Attach()
        {
            _health.AmountChanged += OnHealthAmountChanged;
            _attackAction.OnComplete += OnComplete;
        }

        // PORTED_RVA: 0x45ea328
        private void Detach()
        {
            _health.AmountChanged -= OnHealthAmountChanged;
            _attackAction.OnComplete -= OnComplete;
        }

        // PORTED_RVA: 0x45ea48c
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x45ea56c
        protected override void OnUpdate(double deltaTime)
        {
            if (_spawnAttackViewObjectDescription == null || _spawned)
            {
                return;
            }
            _elapsedTime += deltaTime;
            if (_elapsedTime < _attackAction.AttackDamageTime - _spawnAttackViewObjectDescription.ImpactTime)
            {
                return;
            }
            TryPlaySound();
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(_spawnAttackViewObjectDescription.AttackViewObjectKey);
            _spawnedGameObject = Object.Instantiate(prefab, _attackAction.Point + _spawnAttackViewObjectDescription.AttackViewObjectOffset, Quaternion.identity);
            Object.Destroy(_spawnedGameObject, _spawnAttackViewObjectDescription.Lifetime);
            _spawned = true;
        }

        // PORTED_RVA: 0x45ea754
        private void TryPlaySound()
        {
            if (_spawnAttackViewObjectDescription.SfxMap == null)
            {
                return;
            }
            IDictionary<string, object> sfxSettings = _spawnAttackViewObjectDescription.SfxMap.TryGetNode("sfx_settings");
            string sound = sfxSettings != null ? sfxSettings.GetString("sound", string.Empty) : null;
            if (!string.IsNullOrEmpty(sound))
            {
                Manager.SoundManager.PlaySound(sound, _attackAction.Point, false, 0f);
            }
        }

        // PORTED_RVA: 0x45ea850
        protected void OnComplete(ILocationAction locationAction)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x45ea554
        private void DetachAll()
        {
            TryReleaseTelegraph();
            Detach();
        }

        // PORTED_RVA: 0x45ea868
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x45ea924
        protected override void OnDispose()
        {
            base.OnDispose();
            DetachAll();
        }

        // PORTED_RVA: 0x45e9fd8
        public void InitTelegraph()
        {
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(BattleController.BattleContext, _attackAction.Point, Vector3.zero, _attackAction.AttackDamageTime, _attackAction.Description.ShellRadius, 360f);
        }
    }
}
