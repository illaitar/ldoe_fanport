// PORTED_CLASS: Assets.Core.Game.UI.LayoutForceRebuild
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class LayoutForceRebuild : MonoBehaviour
    {
        private RectTransform _rectTransform;
        private WaitForEndOfFrame _wait;
        private Coroutine _coroutine;

        // PORTED_RVA: 0x47fcc10
        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _wait = new WaitForEndOfFrame();
        }

        // PORTED_RVA: 0x47fcca8
        private void OnDestroy()
        {
            StopRoutine();
            _rectTransform = null;
            _wait = null;
        }

        // PORTED_RVA: 0x47fcd1c
        private void OnEnable()
        {
            StopRoutine();
            StartCoroutine(RebuildRoutine());
        }

        // PORTED_RVA: 0x47fccd8
        private void StopRoutine()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }
        }

        // PORTED_RVA: 0x47fcd44
        private IEnumerator RebuildRoutine()
        {
            yield return _wait;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
            _coroutine = null;
        }

        // PORTED_RVA: 0x47fcdd8
        public LayoutForceRebuild()
        {
        }
    }
}
