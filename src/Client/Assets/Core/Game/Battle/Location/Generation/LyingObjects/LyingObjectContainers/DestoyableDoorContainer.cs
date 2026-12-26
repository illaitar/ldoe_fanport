// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.DestoyableDoorContainer
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.HpHud;
using Assets.Core.Any.Tween;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class DestoyableDoorContainer : LyingObjectContainer, ILyingObjectTriggerContainer, ILocationIntDataItemObjectContainer, IHpBarObjectContainer
    {
        [Space]
        public Animator Animator;
        [Space]
        public TweenAnimation TweenAnimation;
        [Space]
        public List<GameObject> OpennedObjects;
        [Space]
        public List<GameObject> ClosedObjects;
        [Space]
        public string SfxDestroyId;
        [Space]
        public Transform SfxDestroyTransform;
        [Space]
        public string DestroySound = "sounds_destroy_wood_stone_metal";
        [Space]
        public float DelayTime;
        [Space]
        [SerializeField]
        private bool _syncStateWithComponentValue;
        private readonly int _hitAnimationKey = Animator.StringToHash("hit");
        private readonly int _openAnimationKey = Animator.StringToHash("open");
        private readonly int _opennedAnimationKey = Animator.StringToHash("opened");
        private readonly int _closeAnimationKey = Animator.StringToHash("close");
        private bool _currentState;
        private MainUiHudLocationObjectController _hpHudController;

        // PORTED_RVA: 0x4aed8d4
        public void SetHpHudController(MainUiHudLocationObjectController controller)
        {
            _hpHudController = controller;
        }

        // PORTED_RVA: 0x4aed8dc
        public virtual void InitTrigger(bool state)
        {
            SetOpenned(state);
            if (Animator != null && state)
            {
                Animator.SetTrigger(_opennedAnimationKey);
            }

            if (TweenAnimation != null && state)
            {
                TweenAnimation.Play(true);
            }
        }

        // PORTED_RVA: 0x4aed9cc
        public void SetOpenned(bool openned)
        {
            _currentState = openned;
            foreach (GameObject closedObject in ClosedObjects)
            {
                closedObject.SetSafeActive(!openned);
            }

            foreach (GameObject opennedObject in OpennedObjects)
            {
                opennedObject.SetSafeActive(openned);
            }
        }

        // PORTED_RVA: 0x4aedbcc
        private IEnumerator DoorObjectChangeState(bool state)
        {
            yield return new WaitForSeconds(DelayTime);
            SetOpenned(state);
        }

        // PORTED_RVA: 0x4aedc74
        public virtual void UpdateTrigger(bool state)
        {
            if (_currentState == state)
            {
                return;
            }

            StartCoroutine(DoorObjectChangeState(state));
            if (!state)
            {
                return;
            }

            if (Animator != null)
            {
                Animator.SetTrigger(_openAnimationKey);
            }

            if (TweenAnimation != null)
            {
                TweenAnimation.Play(false);
            }

            SfxDissolveController.Create(ViewContext.EntityContext.LoadManager, SfxDestroyId, SfxDestroyTransform, true);
            ViewContext.SoundManager.PlaySound(DestroySound);
        }

        // PORTED_RVA: 0x4aedf54
        public virtual void InitLocationIntDataItem(int value)
        {
            if (!_syncStateWithComponentValue)
            {
                return;
            }

            bool state = value <= 0;
            SetOpenned(state);
            if (state && Animator != null)
            {
                Animator.SetTrigger(_opennedAnimationKey);
            }

            if (state && TweenAnimation != null)
            {
                TweenAnimation.Play(true);
            }
        }

        // PORTED_RVA: 0x4aee058
        public virtual void UpdateLocationIntDataItem(int oldValue, int newValue, float delay)
        {
            if (!_syncStateWithComponentValue)
            {
                if (newValue > 0 && Animator != null)
                {
                    Animator.SetTrigger(_hitAnimationKey);
                }

                return;
            }

            bool state = newValue <= 0;
            if (_currentState == state)
            {
                if (Animator != null && newValue > 0)
                {
                    Animator.SetTrigger(_hitAnimationKey);
                }

                return;
            }

            StartCoroutine(DoorObjectChangeState(state));
            if (!state)
            {
                if (Animator != null)
                {
                    Animator.SetTrigger(_closeAnimationKey);
                }

                return;
            }

            if (Animator != null)
            {
                Animator.SetTrigger(_openAnimationKey);
            }

            if (TweenAnimation != null)
            {
                TweenAnimation.Play(false);
            }

            SfxDissolveController.Create(ViewContext.EntityContext.LoadManager, SfxDestroyId, SfxDestroyTransform, true);
            ViewContext.SoundManager.PlaySound(DestroySound);
        }

        // PORTED_RVA: 0x4aee41c
        public DestoyableDoorContainer()
        {
        }
    }
}
