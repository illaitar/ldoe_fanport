// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.HealthChargerContainer
using Assets.Core.Any.Tween;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory
{
    public class HealthChargerContainer : LyingObjectContainer, ILyingObjectTriggerContainer
    {
        [Space]
        public RendererFloatParamAnimation TweenAnimation;
        public string Sound;
        protected ISoundUnit _sound;

        // PORTED_RVA: 0x4b00c68
        public void InitTrigger(bool state)
        {
            UpdateView(state, true);
        }

        // PORTED_RVA: 0x4b00e74
        public void UpdateTrigger(bool state)
        {
            UpdateView(state, false);
        }

        // PORTED_RVA: 0x4b00c70
        private void UpdateView(bool state, bool immediately)
        {
            if (TweenAnimation != null)
            {
                if (state)
                {
                    TweenAnimation.Play(immediately);
                }
                else
                {
                    TweenAnimation.PlayInvert(immediately);
                }
            }
            StopSound();
            if (state && !immediately)
            {
                _sound = ViewContext.SoundManager.PlaySound(Sound, transform);
            }
        }

        // PORTED_RVA: 0x4b00e7c
        private void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4b00f28
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4b00f2c
        public HealthChargerContainer()
        {
            Sound = "sounds_halloween_match";
        }
    }
}
