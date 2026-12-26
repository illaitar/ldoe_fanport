// PORTED_CLASS: Assets.Core.Game.UI.ScrollbarFadeout
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI
{
    public class ScrollbarFadeout : MonoBehaviour
    {
        [SerializeField]
        private ScrollRect _scrollRect;
        [SerializeField]
        private CanvasGroup _canvasGroup;
        [SerializeField]
        private float _speed = 1f;

        // PORTED_RVA: 0x47fda68
        // PORTED_RVA: 0x47fda70
        public float Speed
        {
            get => _speed;
            set => _speed = value;
        }

        // PORTED_RVA: 0x47fda78
        private void OnDestroy()
        {
            _scrollRect = null;
            _canvasGroup = null;
        }

        // PORTED_RVA: 0x47fdaa0
        private void Update()
        {
            if (_scrollRect.velocity.sqrMagnitude > 0f)
            {
                _canvasGroup.alpha = 1f;
            }

            if (_scrollRect.velocity.sqrMagnitude == 0f && _canvasGroup.alpha > 0f)
            {
                _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, 0f, Time.deltaTime * _speed);
            }
        }

        // PORTED_RVA: 0x47fdb8c
        public ScrollbarFadeout()
        {
        }
    }
}
