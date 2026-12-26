// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DamageAreaStaticTelegraphLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DamageAreaStaticTelegraphLocationActionView : LocationActionView<DamageAreaStaticTelegraphLocationAction, DamageAreaStaticTelegraphLocationActionViewDescription>
    {
        private readonly List<ISoundUnit> _sounds = new List<ISoundUnit>();
        private IAreaTelegraph _telegraph;
        private Transform _effectTransform;
        private ToxicPuddleController _puddleController;

        // PORTED_RVA: 0x45fc6ec
        public DamageAreaStaticTelegraphLocationActionView(GameManager manager, BattleController battleController, DamageAreaStaticTelegraphLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnDamage += ActionOnDamage;
            Action.OnDamageAreaStarted += OnDamageAreaStarted;
            if (!Action.IsDamageAreaStarted && Action.Description.TelegraphDuration > 0f)
            {
                CreateTelegraph();
            }
            else
            {
                OnDamageAreaStarted();
            }
        }

        // PORTED_RVA: 0x45fc8d8
        private void CreateTelegraph()
        {
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, ViewDescription.TelegraphAreaPrefabId);
            _telegraph.Init(
                BattleController.BattleContext,
                Action.Position,
                Vector3.zero,
                Action.Description.TelegraphDuration,
                GetTelegraphRadius(),
                360f);
        }

        // PORTED_RVA: 0x45fcac0
        private float GetTelegraphRadius()
        {
            float radius = ViewDescription.TelegraphRadius;
            if (radius <= 0f)
            {
                radius = Mathf.Sqrt(Action.Description.Distance);
            }

            return radius;
        }

        // PORTED_RVA: 0x45fc8c0
        private void OnDamageAreaStarted()
        {
            TryReleaseTelegraph();
            CreateDamageAreaEffect();
        }

        // PORTED_RVA: 0x45fcbf0
        private void CreateDamageAreaEffect()
        {
            if (_effectTransform != null)
            {
                return;
            }

            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.EffectPath);
            GameObject instance = Object.Instantiate(prefab, BattleController.LocationController.transform);
            _effectTransform = instance.transform;
            _effectTransform.position = Action.Position;
            _puddleController = instance.GetComponent<ToxicPuddleController>();
            if (_puddleController != null)
            {
                _puddleController.StartSpread();
            }

            if (!string.IsNullOrEmpty(ViewDescription.Sound))
            {
                _sounds.Add(Manager.SoundManager.PlaySound(ViewDescription.Sound, _effectTransform));
            }
        }

        // PORTED_RVA: 0x45fce7c
        private void ActionOnDamage()
        {
            if (_effectTransform != null && !string.IsNullOrEmpty(ViewDescription.DamageSound))
            {
                _sounds.Add(Manager.SoundManager.PlaySound(ViewDescription.DamageSound, _effectTransform));
            }
        }

        // PORTED_RVA: 0x45fcfbc
        protected override void OnActionComplete(ILocationAction _)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x45fd2c0
        protected override void OnDispose()
        {
            DetachAll();
            base.OnDispose();
        }

        // PORTED_RVA: 0x45fcfc0
        private void DetachAll()
        {
            Action.OnDamage -= ActionOnDamage;
            Action.OnDamageAreaStarted -= OnDamageAreaStarted;
            TryReleaseTelegraph();
            foreach (ISoundUnit sound in _sounds)
            {
                if (sound != null)
                {
                    sound.Stop();
                }
            }

            _sounds.Clear();
            if (_puddleController != null)
            {
                _puddleController.End();
            }

            _puddleController = null;
            _effectTransform = null;
        }

        // PORTED_RVA: 0x45fcb34
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }
    }
}
