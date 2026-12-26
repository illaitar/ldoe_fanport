// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.ShortcutTip
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.InputModule
{
    public abstract class ShortcutTip : global::UnityEngine.MonoBehaviour
    {
        protected global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource _inputSource;
        protected string _inputActionId;
        protected bool _needForUpdate;
        private global::UnityEngine.GameObject _cachedGO;
        private global::UnityEngine.RectTransform _rectTrans;
        private global::UnityEngine.Coroutine _delayedResetRoutine;
        private bool _inited;

        // PORTED_RVA: 0x4aa398c
        public void Init(global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource inputSource, string inputActionId)
        {
            if (_inited)
            {
                return;
            }

            _cachedGO = gameObject;
            _rectTrans = GetComponent<global::UnityEngine.RectTransform>();
            _inputSource = inputSource;
            _inputActionId = inputActionId;
            OnInit();
            _inited = true;
        }

        // PORTED_RVA: 0x4aa3a54
        public void SetActive(bool active)
        {
            _cachedGO.SetSafeActive(active);
        }

        // PORTED_RVA: 0x4aa3a60
        protected void OnEnable()
        {
            UpdateIfNeeded();
        }

        protected abstract void OnInit();
        protected abstract void OnDispose();

        // PORTED_RVA: 0x4aa3a64
        private void UpdateIfNeeded()
        {
            if (!_needForUpdate)
            {
                return;
            }

            _needForUpdate = false;
            _delayedResetRoutine = StartCoroutine(DelayedLayoutRebuild());
        }

        // PORTED_RVA: 0x4aa3aa4
        private global::System.Collections.IEnumerator DelayedLayoutRebuild()
        {
            yield return new global::UnityEngine.WaitForEndOfFrame();
            global::UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(_rectTrans);
        }

        // PORTED_RVA: 0x4aa3b38
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            _needForUpdate = false;
            if (_delayedResetRoutine != null)
            {
                StopCoroutine(_delayedResetRoutine);
            }

            OnDispose();
        }

        // PORTED_RVA: 0x4aa3b7c
        protected ShortcutTip()
        {
        }
    }
}
