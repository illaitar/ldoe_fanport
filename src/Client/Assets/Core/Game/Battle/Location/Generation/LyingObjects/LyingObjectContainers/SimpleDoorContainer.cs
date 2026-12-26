// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SimpleDoorContainer
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Manager.Audio;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class SimpleDoorContainer : LyingObjectContainer, ILyingObjectTriggerContainer
    {
        [Space]
        public Animator Animator;
        [Space]
        public TweenVector3Animation TweenAnimation;
        [Space]
        public List<GameObject> OpennedObjects;
        [Space]
        public List<GameObject> ClosedObjects;
        [Space]
        public string OpenSound;
        public string CloseSound;
        [Space]
        public string AnimatorTriggerOpen;
        public string AnimatorTriggerOpened;
        private readonly int _openAnimationKey;
        private readonly int _openedAnimationKey;
        protected bool _currentState;
        protected ISoundUnit _sound;

        // PORTED_RVA: 0x4aee824
        protected int OpenKey => string.IsNullOrEmpty(AnimatorTriggerOpen) ? _openAnimationKey : Animator.StringToHash(AnimatorTriggerOpen);

        // PORTED_RVA: 0x4aee858
        protected int OpenedKey => string.IsNullOrEmpty(AnimatorTriggerOpened) ? _openedAnimationKey : Animator.StringToHash(AnimatorTriggerOpened);

        // PORTED_RVA: 0x4aef864
        public virtual void InitTrigger(bool state)
        {
            SetOpened(state);
            if (state)
            {
                OpenAnimation(true);
            }
            else
            {
                CloseAnimation(true);
            }
        }

        // PORTED_RVA: 0x4aef8ec
        public virtual void UpdateTrigger(bool state)
        {
            if (_currentState == state)
            {
                return;
            }
            SetOpened(state);
            if (state)
            {
                OpenAnimation(false);
            }
            else
            {
                CloseAnimation(false);
            }
            StopSound();
            string sound = state ? OpenSound : CloseSound;
            if (!string.IsNullOrEmpty(sound))
            {
                _sound = ViewContext.SoundManager.PlaySound(sound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4af0430
        protected virtual void CloseAnimation(bool immediately)
        {
        }

        // PORTED_RVA: 0x4af0434
        protected virtual void OpenAnimation(bool immediately)
        {
            if (Animator != null)
            {
                Animator.SetTrigger(immediately ? OpenedKey : OpenKey);
            }
            else if (TweenAnimation != null)
            {
                TweenAnimation.Play(immediately);
            }
        }

        // PORTED_RVA: 0x4af0168
        protected void SetOpened(bool opened)
        {
            _currentState = opened;
            if (ClosedObjects.Count != 0)
            {
                foreach (GameObject obj in ClosedObjects)
                {
                    obj.SetSafeActive(!opened);
                }
            }
            if (OpennedObjects.Count != 0)
            {
                foreach (GameObject obj in OpennedObjects)
                {
                    obj.SetSafeActive(opened);
                }
            }
        }

        // PORTED_RVA: 0x4af0384
        protected void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4af0534
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4aeed90
        public SimpleDoorContainer()
        {
            OpenSound = "sounds_builder_door_open";
            CloseSound = "sounds_builder_door_close";
            _openAnimationKey = Animator.StringToHash("open");
            _openedAnimationKey = Animator.StringToHash("opened");
        }
    }
}
