// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.IceBossStatesView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers
{
    public class IceBossStatesView : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.SkinnedMeshRenderer _limbs;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.MicroBehaviours.MeshMaterialDissolver _iceShardsDissolver;
        [global::UnityEngine.SerializeField]
        private float _fadeDelay;
        [global::UnityEngine.SerializeField]
        private float _fadeDuration;
        private global::UnityEngine.Coroutine _fadeIceCoroutine;

        // PORTED_RVA: 0x4bdc500
        public void StartState()
        {
            Stop();
            _limbs.enabled = false;
        }

        // PORTED_RVA: 0x4bdc578
        public void FadeIce(bool immediate)
        {
            _limbs.enabled = true;
            _fadeIceCoroutine = StartCoroutine(FadeIceRoutine(immediate));
        }

        // PORTED_RVA: 0x4bdc5d4
        private global::System.Collections.IEnumerator FadeIceRoutine(bool immediate)
        {
            if (!immediate)
            {
                yield return new global::UnityEngine.WaitForSeconds(_fadeDelay);
            }

            _iceShardsDissolver.DissolveOut(immediate ? 0f : _fadeDuration);
            _fadeIceCoroutine = null;
        }

        // PORTED_RVA: 0x4bdc528
        public void Stop()
        {
            if (_fadeIceCoroutine != null)
            {
                StopCoroutine(_fadeIceCoroutine);
                _fadeIceCoroutine = null;
            }

            _iceShardsDissolver.StopAndResetCoroutine();
        }

        // PORTED_RVA: 0x4bdc67c
        public IceBossStatesView()
        {
        }
    }
}
