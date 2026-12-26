// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14.LightningContainer
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14
{
    public class LightningContainer : LyingObjectContainer, ILyingObjectTriggerContainer, ILocationFloatDataItemObjectContainer
    {
        public enum Axis
        {
            X = 0,
            Y = 1,
            Z = 2,
        }

        [Space]
        public Transform StaticLeftTransform;
        public Transform StaticRightTranform;
        public Transform StrechedTransform;
        [Space]
        public Animator Animator;
        public Axis StratchDirection;
        [Space]
        public string SoundName;
        private readonly Vector3[] _stretchAxis = new Vector3[] { Vector3.right, Vector3.up, Vector3.forward };
        private int animationPlay = Animator.StringToHash("play");
        private int animationStop = Animator.StringToHash("stop");
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4afae5c
        private void RecalculateModels(float length)
        {
            StrechedTransform.localScale = Vector3.one + _stretchAxis[(int)StratchDirection] * (length - 1f);
            StaticLeftTransform.localPosition = _stretchAxis[(int)StratchDirection] * (length * 0.5f);
            StaticRightTranform.localPosition = _stretchAxis[(int)StratchDirection] * (length * -0.5f);
            Animator.SetTrigger(animationStop);
        }

        // PORTED_RVA: 0x4afafc0
        private void StartAnimation(bool state)
        {
            Animator.SetTrigger(state ? animationPlay : animationStop);
        }

        // PORTED_RVA: 0x4afaff0
        public void InitLocationFloatDataItem(float value)
        {
            RecalculateModels(value);
        }

        // PORTED_RVA: 0x4afaff4
        public void UpdateLocationFloatDataItem(float oldValue, float newValue)
        {
            RecalculateModels(newValue);
        }

        // PORTED_RVA: 0x4afaffc
        public void InitTrigger(bool state)
        {
            StrechedTransform.gameObject.SetActive(state);
        }

        // PORTED_RVA: 0x4afb02c
        public void UpdateTrigger(bool state)
        {
            StrechedTransform.gameObject.SetActive(state);
            Animator.ResetTrigger(state ? animationStop : animationPlay);
            StartAnimation(state);
            PlaySound(state);
        }

        // PORTED_RVA: 0x4afb0a4
        private void PlaySound(bool state)
        {
            StopSound();
            if (!state || string.IsNullOrEmpty(SoundName))
            {
                return;
            }

            _sound = ViewContext.SoundManager.PlaySound(SoundName, RootTransform);
        }

        // PORTED_RVA: 0x4afb220
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
            }

            _sound = null;
        }

        // PORTED_RVA: 0x4afb2cc
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4afb2d0
        public LightningContainer()
        {
        }
    }
}
