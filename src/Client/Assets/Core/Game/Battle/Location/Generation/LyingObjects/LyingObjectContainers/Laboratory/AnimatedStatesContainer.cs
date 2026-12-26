// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.AnimatedStatesContainer
using System.Collections.Generic;
using Assets.Core.Manager.Audio;
using Client.Any;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory
{
    public class AnimatedStatesContainer : LyingObjectContainer, ILocationResourceComponentContainer, ILyingObjectTriggerContainer
    {
        [Space]
        public Animator AnimatorController;
        [Space]
        public List<CurrentStateTriggerPair> CurrentStateTriggerPair;
        [SerializeField]
        private Transform SoundTransform;
        [SerializeField]
        private string Sound = "sounds_halloween_match";
        private ISoundUnit _sound;
        private int _currentState;
        private AnimatorParametersChecker _animatorParametersChecker;

        // PORTED_RVA: 0x4affae4
        private AnimatorParametersChecker AnimatorParametersChecker =>
            _animatorParametersChecker ?? (_animatorParametersChecker = new AnimatorParametersChecker(AnimatorController));

        // PORTED_RVA: 0x4affb68
        private CurrentStateTriggerPair GetTriggerForCurrentState(int currentStateIndex)
        {
            return CurrentStateTriggerPair.Find(x => x.StateIndex == currentStateIndex);
        }

        // PORTED_RVA: 0x4affc48
        private bool IsAnimationSounded(int currentStateIndex)
        {
            return CurrentStateTriggerPair.Find(x => x.StateIndex == currentStateIndex).Sounded;
        }

        // PORTED_RVA: 0x4affd34
        public void InitTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4affd38
        public void UpdateTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4affd3c
        public void InitLocationResource(double value)
        {
            int currentStateIndex = double.IsInfinity(value) ? int.MinValue : (int)value;
            AnimatorController.SetTrigger(GetTriggerForCurrentState(currentStateIndex).TriggerName);
            if (AnimatorParametersChecker.ParameterExists("PlaySpeed"))
            {
                AnimatorController.SetFloat("PlaySpeed", 1000f);
            }
        }

        // PORTED_RVA: 0x4affe0c
        public void UpdateLocationResource(double oldValue, double newValue)
        {
            if (AnimatorParametersChecker.ParameterExists("PlaySpeed"))
            {
                AnimatorController.SetFloat("PlaySpeed", 1f);
            }

            int currentStateIndex = double.IsInfinity(newValue) ? int.MinValue : (int)newValue;
            CurrentStateTriggerPair triggerForCurrentState = GetTriggerForCurrentState(currentStateIndex);
            if (triggerForCurrentState.StateIndex != _currentState)
            {
                AnimatorController.SetTrigger(triggerForCurrentState.TriggerName);
                _currentState = triggerForCurrentState.StateIndex;
                if (IsAnimationSounded(currentStateIndex))
                {
                    PlaySound();
                }
            }
        }

        // PORTED_RVA: 0x4afff0c
        protected void PlaySound()
        {
            StopSound();
            _sound = SoundTransform != null ? ViewContext.SoundManager.PlaySound(Sound, SoundTransform) : ViewContext.SoundManager.PlaySound(Sound);
        }

        // PORTED_RVA: 0x4b00178
        protected void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
            }

            _sound = null;
        }

        // PORTED_RVA: 0x4b00224
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4b00228
        public AnimatedStatesContainer()
        {
        }
    }
}
