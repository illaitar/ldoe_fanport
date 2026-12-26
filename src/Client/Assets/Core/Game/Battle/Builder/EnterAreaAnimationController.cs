// PORTED_CLASS: Assets.Core.Game.Battle.Builder.EnterAreaAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class EnterAreaAnimationController : global::Assets.Core.Game.ControllerBase
    {
        public global::UnityEngine.GameObject Root;
        public global::UnityEngine.GameObject ObjectPrefab;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.ObjectPosition> OffsetPositions;
        [global::UnityEngine.SpaceAttribute]
        public float DelayToRestartAnimation = 15f;
        private static readonly int ActionIndex;
        private static readonly int RestartAnimation;
        private static readonly int StartAnimation;
        private bool _isActive = true;
        private global::System.Collections.Generic.List<global::UnityEngine.Animator> _animators = new global::System.Collections.Generic.List<global::UnityEngine.Animator>();
        private global::UnityEngine.Coroutine _coroutine;

        // PORTED_RVA: 0x4c34198
        static EnterAreaAnimationController()
        {
            ActionIndex = global::UnityEngine.Animator.StringToHash("ActionIndex");
            RestartAnimation = global::UnityEngine.Animator.StringToHash("Restart");
            StartAnimation = global::UnityEngine.Animator.StringToHash("Start");
        }

        // PORTED_RVA: 0x4c338e4
        public void Init()
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            foreach (var offsetPosition in OffsetPositions)
            {
                var obj = global::UnityEngine.Object.Instantiate(ObjectPrefab, Root.transform);
                obj.transform.rotation = global::UnityEngine.Quaternion.Euler(offsetPosition.Rotation);
                obj.transform.localPosition = offsetPosition.Position + Root.transform.position;
                var animator = obj.GetComponent<global::UnityEngine.Animator>();
                animator.SetInteger(ActionIndex, global::UnityEngine.Random.Range(0, 2));
                animator.speed = global::UnityEngine.Random.Range(0.95f, 1.05f);
                _animators.Add(animator);
            }

            SetActive(false);
        }

        // PORTED_RVA: 0x4c33d20
        public void SetActive(bool isActive)
        {
            if (_isActive == isActive)
            {
                return;
            }

            _isActive = isActive;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Root, isActive);
            if (_isActive)
            {
                SetTriggerToAnimators(RestartAnimation, StartAnimation);
            }
            else
            {
                StopCoroutine();
            }
        }

        // PORTED_RVA: 0x4c33f58
        private void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            StopCoroutine();
            SetTriggerToAnimators(RestartAnimation, StartAnimation);
        }

        // PORTED_RVA: 0x4c33fcc
        private void OnTriggerExit(global::UnityEngine.Collider other)
        {
            StopCoroutine();
            _coroutine = StartCoroutine(WaitForResetAnimations());
        }

        // PORTED_RVA: 0x4c34020
        private global::System.Collections.IEnumerator WaitForResetAnimations()
        {
            yield return new global::UnityEngine.WaitForSeconds(DelayToRestartAnimation);
            SetTriggerToAnimators(StartAnimation, RestartAnimation);
        }

        // PORTED_RVA: 0x4c33de8
        private void SetTriggerToAnimators(int resetTrigger, int setTrigger)
        {
            foreach (var animator in _animators)
            {
                animator.ResetTrigger(resetTrigger);
                animator.SetTrigger(setTrigger);
            }
        }

        // PORTED_RVA: 0x4c33f44
        private void StopCoroutine()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }
        }

        // PORTED_RVA: 0x4c340b4
        private void OnDestroy()
        {
            StopCoroutine();
        }

        // PORTED_RVA: 0x4c340c8
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            StopCoroutine();
        }

        // PORTED_RVA: 0x4c34100
        public EnterAreaAnimationController()
        {
        }
    }
}
