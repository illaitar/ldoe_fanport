// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Halloween.SoundedLyingObjectContainer
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Halloween
{
    public class SoundedLyingObjectContainer : LyingObjectContainer, ILyingObjectTriggerContainer
    {
        [SerializeField]
        private Transform SoundTransform;
        [SerializeField]
        private string Sound;
        public Animator Animator;
        public string AnimationTrigger;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4b01d20
        public virtual void InitTrigger(bool state)
        {
            PlaySound();
        }

        // PORTED_RVA: 0x4b01d24
        public virtual void UpdateTrigger(bool state)
        {
            StopSound();
            if (state)
            {
                PlaySound();
                PlayAnimation();
            }
        }

        // PORTED_RVA: 0x4b00524
        protected void PlaySound()
        {
            if (SoundTransform == null)
            {
                _sound = ViewContext.SoundManager.PlaySound(Sound);
            }
            else
            {
                _sound = ViewContext.SoundManager.PlaySound(Sound, SoundTransform);
            }
        }

        // PORTED_RVA: 0x4b00360
        protected void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4b002d8
        protected void PlayAnimation()
        {
            if (Animator != null)
            {
                Animator.SetTrigger(AnimationTrigger);
            }
        }

        // PORTED_RVA: 0x4b01d64
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4b0089c
        public SoundedLyingObjectContainer()
        {
            Sound = "sounds_halloween_match";
        }
    }
}
