// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13.GiftGiverContainer
using System.Collections;
using Assets.Core.Any.Tween;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13
{
    public class GiftGiverContainer : LyingObjectContainer, IGiftGiverLocationObjectContainer, ILocationObjectContainer
    {
        [Space]
        public Mesh[] GiftMeshes;
        public MeshFilter GiftMeshFilter;

        [Space]
        public Animator AnimationController;

        [Space]
        public TweenVector3Animation TweenAnimationController;

        [Space]
        public GameObject[] HidenObjects;

        [Space]
        public string OpenSound;
        public string CloseSound;

        private int _showAnimationTrigger;
        private int _showedAnimationTrigger;
        private int _hideAnimationTrigger;
        private int _hidedAnimationTrigger;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4afd59c
        public void Show(bool isAnimated)
        {
            SwitchObjectState(isAnimated, isAnimated ? _showAnimationTrigger : _showedAnimationTrigger, false, OpenSound);
            SetMesh();
        }

        // PORTED_RVA: 0x4afd6e0
        public void Hide(bool isAnimated)
        {
            SwitchObjectState(isAnimated, isAnimated ? _hideAnimationTrigger : _hidedAnimationTrigger, true, CloseSound);
        }

        // PORTED_RVA: 0x4afd628
        private void SetMesh()
        {
            if (GiftMeshFilter != null && GiftMeshes != null)
            {
                GiftMeshFilter.mesh = GiftMeshes[Random.Range(0, GiftMeshes.Length)];
            }
        }

        // PORTED_RVA: 0x4afd5d0
        private void SwitchObjectState(bool isAnimated, int trigger, bool isInvert, string soundName)
        {
            PlayTweenAnimation(isAnimated, isInvert);
            PlayAnimation(trigger);
            PlaySound(soundName);
            SwitchVisibilityObjects(!isInvert);
        }

        // PORTED_RVA: 0x4afd9dc
        private void SwitchVisibilityObjects(bool visibility)
        {
            if (HidenObjects == null)
            {
                return;
            }

            for (int i = 0; i < HidenObjects.Length; i++)
            {
                HidenObjects[i].SetActive(visibility);
            }
        }

        // PORTED_RVA: 0x4afd7d0
        private void PlayAnimation(int trigger)
        {
            if (AnimationController != null)
            {
                AnimationController.SetTrigger(trigger);
            }
        }

        // PORTED_RVA: 0x4afd700
        private void PlayTweenAnimation(bool isAnimated, bool isInvert)
        {
            if (TweenAnimationController == null)
            {
                return;
            }

            if (isInvert)
            {
                TweenAnimationController.PlayInvert(!isAnimated);
            }
            else
            {
                TweenAnimationController.Play(!isAnimated);
            }
        }

        // PORTED_RVA: 0x4afd868
        private void PlaySound(string soundName)
        {
            StopSound();
            if (!string.IsNullOrEmpty(soundName))
            {
                _sound = ViewContext.SoundManager.PlaySound(soundName, RootTransform);
            }
        }

        // PORTED_RVA: 0x4afda4c
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
            }

            _sound = null;
        }

        // PORTED_RVA: 0x4afdaf8
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4afdafc
        public GiftGiverContainer()
        {
            OpenSound = "sounds_builder_door_open";
            CloseSound = "sounds_builder_door_close";
            _showAnimationTrigger = Animator.StringToHash("Show");
            _showedAnimationTrigger = Animator.StringToHash("Showed");
            _hideAnimationTrigger = Animator.StringToHash("Hide");
            _hidedAnimationTrigger = Animator.StringToHash("Hided");
        }

        // PORTED_RVA: 0x4afdc30
        Coroutine ILocationObjectContainer.StartCoroutine(IEnumerator routine)
        {
            return StartCoroutine(routine);
        }

        // PORTED_RVA: 0x4afdc38
        void ILocationObjectContainer.StopCoroutine(Coroutine routine)
        {
            StopCoroutine(routine);
        }

        // PORTED_RVA: 0x4afdc40
        void ILocationObjectContainer.StopCoroutine(IEnumerator routine)
        {
            StopCoroutine(routine);
        }
    }
}
