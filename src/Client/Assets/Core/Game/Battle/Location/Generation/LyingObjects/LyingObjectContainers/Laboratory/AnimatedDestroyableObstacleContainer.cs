// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.AnimatedDestroyableObstacleContainer
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory
{
    public class AnimatedDestroyableObstacleContainer : LyingObjectContainer, ILocationIntDataItemObjectContainer, ILyingObjectTriggerContainer
    {
        [Space]
        public Animator AnimatorController;
        [Space]
        public List<CurrentStateTriggerPair> CurrentStateTriggerPair;
        [Space]
        public int MaximumValue;
        private int _currentState;
        private Coroutine _coroutine;

        // PORTED_RVA: 0x4aff504
        public void InitLocationIntDataItem(int value)
        {
            CurrentStateTriggerPair pair = GetTriggerForCurrentState(value);
            AnimatorController.SetTrigger(pair.TriggerName);
            AnimatorController.SetFloat("PlaySpeed", 1000f);
            _currentState = pair.StateIndex;
        }

        // PORTED_RVA: 0x4aff770
        public void UpdateLocationIntDataItem(int oldValue, int newValue, float delay)
        {
            if (oldValue == newValue)
            {
                return;
            }
            ResetCoroutine();
            if (delay > 0f)
            {
                _coroutine = StartCoroutine(RunAnimationOfChangesWithDelay(newValue, delay));
                return;
            }
            RunAnimationOfChanges(newValue);
        }

        // PORTED_RVA: 0x4aff844
        private IEnumerator RunAnimationOfChangesWithDelay(int newValue, float delay)
        {
            yield return new WaitForSeconds(delay);
            RunAnimationOfChanges(newValue);
        }

        // PORTED_RVA: 0x4aff8d0
        private void RunAnimationOfChanges(int newValue)
        {
            AnimatorController.SetFloat("PlaySpeed", 1f);
            CurrentStateTriggerPair pair = GetTriggerForCurrentState(newValue);
            if (pair.StateIndex != _currentState)
            {
                AnimatorController.SetTrigger(pair.TriggerName);
                _currentState = pair.StateIndex;
            }
        }

        // PORTED_RVA: 0x4aff598
        private CurrentStateTriggerPair GetTriggerForCurrentState(int currentStateIndex)
        {
            int state = (int)Math.Round((double)currentStateIndex / MaximumValue * (CurrentStateTriggerPair.Count - 1));
            state = Mathf.Clamp(state, 0, CurrentStateTriggerPair.Count - 1);
            return CurrentStateTriggerPair.Find(x => x.StateIndex == state);
        }

        // PORTED_RVA: 0x4aff800
        private void ResetCoroutine()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }
        }

        // PORTED_RVA: 0x4aff9a0
        public void InitTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4aff9a4
        public void UpdateTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4aff9a8
        private void OnDestroy()
        {
            ResetCoroutine();
        }

        // PORTED_RVA: 0x4aff9ac
        public AnimatedDestroyableObstacleContainer()
        {
        }
    }
}
