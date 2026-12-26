// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13.EnterAreaAnimationContainer
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13
{
    public class EnterAreaAnimationContainer : LyingObjectContainer
    {
        [Space]
        public GameObject ObjectPrefab;
        [Space]
        public int ObjectsCount;
        public float ObjectSize;
        [Space]
        public float DelayToRestartAnimation;
        private static readonly int ActionIndex = Animator.StringToHash("ActionIndex");
        private static readonly int RestartAnimation = Animator.StringToHash("Restart");
        private static readonly int StartAnimation = Animator.StringToHash("Start");
        private List<Animator> _animators;
        private Coroutine _coroutine;

        // PORTED_RVA: 0x4afca54
        public override void Init(IViewContext viewContext)
        {
            base.Init(viewContext);
            List<Vector3> positions = new List<Vector3>();
            float radius = gameObject.GetComponent<SphereCollider>().radius;
            for (int i = 0; i < ObjectsCount; i++)
            {
                Vector2 inside = Random.insideUnitCircle;
                Vector3 pos = transform.position;
                Vector3 candidate = new Vector3((radius - 1f) * inside.x + pos.x, pos.y, (radius - 1f) * inside.y + pos.z);
                if (!CheckForInvalidDistance(positions, candidate))
                {
                    positions.Add(candidate);
                    GameObject go = Instantiate(ObjectPrefab, transform);
                    go.transform.rotation = Quaternion.Euler(0f, Random.Range(0, 360), 0f);
                    go.transform.localPosition = candidate;
                    Animator anim = go.GetComponent<Animator>();
                    anim.SetInteger(ActionIndex, Random.Range(0, 2));
                    anim.speed = Random.Range(0.95f, 1.05f);
                    _animators.Add(anim);
                }
            }
        }

        // PORTED_RVA: 0x4afd020
        private void OnTriggerEnter(Collider other)
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }
            SetTriggerToAnimators(RestartAnimation, StartAnimation);
        }

        // PORTED_RVA: 0x4afd1f0
        private void OnTriggerExit(Collider other)
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }
            _coroutine = StartCoroutine(WaitForResetAnimations());
        }

        // PORTED_RVA: 0x4afd244
        private IEnumerator WaitForResetAnimations()
        {
            yield return new WaitForSeconds(DelayToRestartAnimation);
            SetTriggerToAnimators(StartAnimation, RestartAnimation);
        }

        // PORTED_RVA: 0x4afce58
        private bool CheckForInvalidDistance(List<Vector3> positions, Vector3 objectPosition)
        {
            foreach (Vector3 pos in positions)
            {
                if (Vector3.Distance(pos, objectPosition) < ObjectSize)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4afd094
        private void SetTriggerToAnimators(int resetTrigger, int setTrigger)
        {
            foreach (Animator anim in _animators)
            {
                anim.ResetTrigger(resetTrigger);
                anim.SetTrigger(setTrigger);
            }
        }

        // PORTED_RVA: 0x4afd2d8
        private void OnDestroy()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }
        }

        // PORTED_RVA: 0x4afd2ec
        public EnterAreaAnimationContainer()
        {
            ObjectsCount = 5;
            ObjectSize = 1f;
            DelayToRestartAnimation = 15f;
            _animators = new List<Animator>();
        }
    }
}
