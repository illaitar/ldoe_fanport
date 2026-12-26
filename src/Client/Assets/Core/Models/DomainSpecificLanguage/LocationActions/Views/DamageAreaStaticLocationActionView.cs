// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DamageAreaStaticLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DamageAreaStaticLocationActionView : LocationActionView<DamageAreaStaticLocationAction, PlayerDamageAreaStaticLocationActionViewDescription>
    {
        private readonly (Transform, ToxicPuddleController) _effect;
        private readonly List<ISoundUnit> _sounds;

        // PORTED_RVA: 0x45fbe04
        public DamageAreaStaticLocationActionView(GameManager manager, BattleController battleController, DamageAreaStaticLocationAction action)
            : base(manager, battleController, action)
        {
            _effect = CreateDamageAreaEffect();
            _sounds = new List<ISoundUnit>();
            if (!string.IsNullOrEmpty(ViewDescription.Sound))
            {
                _sounds.Add(Manager.SoundManager.PlaySound(ViewDescription.Sound, _effect.Item1));
            }

            Action.OnDamage += ActionOnDamage;
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x45fc084
        private (Transform, ToxicPuddleController) CreateDamageAreaEffect()
        {
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.EffectPath);
            GameObject instance = Object.Instantiate(prefab, BattleController.LocationController.transform);
            (Transform, ToxicPuddleController) effect = (instance.transform, instance.GetComponent<ToxicPuddleController>());
            effect.Item1.position = Action.Position;
            if (effect.Item2 != null)
            {
                effect.Item2.StartSpread();
            }

            if (instance.TryGetComponent(out ParticlesDelaySetter setter))
            {
                setter.SetDelay((float)Action.FallingDuration.TotalSeconds);
            }

            return effect;
        }

        // PORTED_RVA: 0x45fc2b4
        private void OnUpdate(double _)
        {
            _effect.Item1.position = Action.Position;
        }

        // PORTED_RVA: 0x45fc2e0
        private void ActionOnDamage()
        {
            if (!string.IsNullOrEmpty(ViewDescription.DamageSound))
            {
                _sounds.Add(Manager.SoundManager.PlaySound(ViewDescription.DamageSound, _effect.Item1));
            }
        }

        // PORTED_RVA: 0x45fc3e4
        protected override void OnActionComplete(ILocationAction _)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x45fc69c
        protected override void OnDispose()
        {
            DetachAll();
            base.OnDispose();
        }

        // PORTED_RVA: 0x45fc3e8
        private void DetachAll()
        {
            Action.OnDamage -= ActionOnDamage;
            Action.OnUpdate -= OnUpdate;
            foreach (ISoundUnit sound in _sounds)
            {
                if (sound != null)
                {
                    sound.Stop();
                }
            }

            if (_effect.Item2 != null)
            {
                _effect.Item2.End();
            }
        }
    }
}
