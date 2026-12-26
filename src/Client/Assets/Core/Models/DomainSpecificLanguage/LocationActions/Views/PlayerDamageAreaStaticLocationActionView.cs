// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlayerDamageAreaStaticLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlayerDamageAreaStaticLocationActionView : LocationActionView<PlayerDamageAreaStaticLocationAction, PlayerDamageAreaStaticLocationActionViewDescription>
    {
        private GameObject _effect;
        private ISoundUnit _sound;
        private readonly SimpleCancellationToken _cancellationToken = new SimpleCancellationToken();
        private bool _damageSoundPending;

        // PORTED_RVA: 0x46408bc
        public PlayerDamageAreaStaticLocationActionView(GameManager manager, BattleController battleController, PlayerDamageAreaStaticLocationAction action)
            : base(manager, battleController, action)
        {
            _ = CreateEffectAsync();
            Action.OnDamage += ActionOnDamage;
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4640a44
        private async IAwaiter<Unit> CreateEffectAsync()
        {
            GameObject prefab = await Manager.LoadManager.GetLoader(LoaderType.Sfx).GetAsync<GameObject>(ViewDescription.EffectPath);
            if (_cancellationToken.IsCancelled || prefab == null)
            {
                return Unit.unit;
            }

            _effect = global::UnityEngine.Object.Instantiate(prefab, BattleController.LocationController.transform);
            _effect.transform.position = Action.Position;
            _effect.GetComponent<ToxicPuddleController>().StartSpread();
            if (!string.IsNullOrEmpty(ViewDescription.Sound))
            {
                _sound = Manager.SoundManager.PlaySound(ViewDescription.Sound, _effect.transform);
            }
            if (_damageSoundPending)
            {
                _damageSoundPending = false;
                PlayDamageSound();
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4640b0c
        private void ActionOnDamage()
        {
            if (_effect == null)
            {
                _damageSoundPending = true;
                return;
            }

            PlayDamageSound();
        }

        // PORTED_RVA: 0x4640b8c
        private void PlayDamageSound()
        {
            if (!string.IsNullOrEmpty(ViewDescription.DamageSound))
            {
                Manager.SoundManager.PlaySound(ViewDescription.DamageSound, _effect.transform);
            }
        }

        // PORTED_RVA: 0x4640c30
        private void OnUpdate(double _)
        {
            if (!(_effect == null))
            {
                _effect.transform.position = Action.Position;
            }
        }

        // PORTED_RVA: 0x4640cd0
        protected override void OnActionComplete(ILocationAction action)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x4640e2c
        protected override void OnDispose()
        {
            if (Action != null)
            {
                Action.OnDamage -= ActionOnDamage;
                Action.OnUpdate -= OnUpdate;
            }
            DetachAll();
            base.OnDispose();
        }

        // PORTED_RVA: 0x4640cd4
        private void DetachAll()
        {
            _cancellationToken.Cancel();
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
            if (_effect != null)
            {
                _effect.GetComponent<ToxicPuddleController>().End();
                _effect = null;
            }
        }
    }
}
