// PORTED_CLASS: Assets.Core.Game.Battle.Transport.AtvTurretContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public class AtvTurretContainer : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Any.SfxInstanceController VfxRoot;
        public global::UnityEngine.Animator Animator;
        public global::UnityEngine.Transform RotationTransform;
        public global::Assets.Core.Game.Battle.Target.AtvTurretTargetSelector Selector;
        private readonly global::UnityEngine.WaitForEndOfFrame _routine;
        private global::UnityEngine.Coroutine _coroutine;

        // PORTED_RVA: 0x4a4f2a8
        public void AnimateReturning()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }

            if (gameObject.activeSelf)
            {
                _coroutine = StartCoroutine(Rotate());
            }
            else
            {
                RotationTransform.localRotation = global::UnityEngine.Quaternion.identity;
            }
        }

        // PORTED_RVA: 0x4a4f380
        private global::System.Collections.IEnumerator Rotate()
        {
            while (RotationTransform.localRotation != global::UnityEngine.Quaternion.identity)
            {
                RotationTransform.localRotation = global::UnityEngine.Quaternion.RotateTowards(
                    RotationTransform.localRotation,
                    global::UnityEngine.Quaternion.identity,
                    global::UnityEngine.Time.deltaTime * 360f);
                yield return _routine;
            }

            _coroutine = null;
        }

        // PORTED_RVA: 0x4a4f414
        public AtvTurretContainer()
        {
            _routine = new global::UnityEngine.WaitForEndOfFrame();
        }
    }
}
