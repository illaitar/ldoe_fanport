// PORTED_CLASS: Assets.Core.Game.UI.UIContainerLayout
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI
{
    public class UIContainerLayout : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _viewport;
        [SerializeField]
        private RectTransform _content;
        [SerializeField]
        private RectTransform _parent;
        [Range(0.1f, 1f)]
        [SerializeField]
        private float _rateInSeconds = 0.1f;
        private float _currentTime;

        // PORTED_RVA: 0x47fe298
        private void LateUpdate()
        {
            _currentTime += Time.deltaTime;
            if (_currentTime >= _rateInSeconds)
            {
                _currentTime -= _rateInSeconds;
                AdjustContainer();
            }
        }

        // PORTED_RVA: 0x47fe2e8
        private void AdjustContainer()
        {
            float targetHeight = Mathf.Min(_content.rect.height, _parent.rect.height);
            Vector2 sizeDelta = _viewport.sizeDelta;
            if (Math.Abs(sizeDelta.y - targetHeight) > 1f)
            {
                _viewport.sizeDelta = new Vector2(sizeDelta.x, targetHeight);
            }
        }

        // PORTED_RVA: 0x47fe3ec
        public UIContainerLayout()
        {
        }
    }
}
