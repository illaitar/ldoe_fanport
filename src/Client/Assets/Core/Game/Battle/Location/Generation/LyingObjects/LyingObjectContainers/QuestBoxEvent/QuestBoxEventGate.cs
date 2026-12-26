// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.QuestBoxEvent.QuestBoxEventGate
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.QuestBoxEvent
{
    public class QuestBoxEventGate : LyingObjectContainer, ILyingObjectTriggerContainer
    {
        [Space]
        public List<TweenVector3Animation> CloseAnimations;
        public List<TweenVector3Animation> OpenAnimations;
        [Space]
        public List<GameObject> OpenedObjects;
        public List<GameObject> ClosedObjects;
        [Space]
        public float CloseDelay;
        public float OpenDelay;
        [Space]
        public string OpenSound;
        public string CloseSound;

        // PORTED_RVA: 0x4afe6b0
        public void InitTrigger(bool state)
        {
            if (state)
            {
                Animation(true, OpenAnimations, true);
            }
        }

        // PORTED_RVA: 0x4afe9d8
        public void UpdateTrigger(bool state)
        {
            if (state)
            {
                Animation(false, OpenAnimations, true);
                StartCoroutine(PSound(CloseSound, CloseDelay));
                return;
            }
            Animation(false, CloseAnimations, false);
            StartCoroutine(PSound(CloseSound, OpenDelay));
        }

        // PORTED_RVA: 0x4afe6c8
        private void Animation(bool immediately, List<TweenVector3Animation> tweenAnims, bool openColliders)
        {
            foreach (TweenVector3Animation anim in tweenAnims)
            {
                anim.Play(immediately);
            }
            foreach (GameObject obj in OpenedObjects)
            {
                obj.SetSafeActive(openColliders);
            }
            foreach (GameObject obj in ClosedObjects)
            {
                obj.SetSafeActive(!openColliders);
            }
        }

        // PORTED_RVA: 0x4afea3c
        private IEnumerator PSound(string sound, float delay)
        {
            yield return new WaitForSeconds(delay);
            ViewContext.SoundManager.PlaySound(sound, RootTransform);
        }

        // PORTED_RVA: 0x4afeafc
        public QuestBoxEventGate()
        {
            OpenSound = "sounds_builder_door_open";
            CloseSound = "sounds_builder_door_open";
        }
    }
}
