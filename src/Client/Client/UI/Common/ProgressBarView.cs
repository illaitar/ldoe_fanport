using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.UI.Common;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Client.UI.Common
{
    public class ProgressBarView : ViewBase
    {
        [SerializeField]
        private Slider _slider;
        [SerializeField]
        private float _startOffset;
        [SerializeField]
        private Transform _segmentParent;
        [SerializeField]
        private GameObject _segmentPrefab;
        private readonly List<GameObject> _segments = new List<GameObject>();

        // PORTED_RVA: 0x48ebd48
        public void InitSegments(int segmentsCount)
        {
            int i;
            for (i = 0; i < segmentsCount; i++)
            {
                if (i == _segments.Count)
                {
                    _segments.Add(Object.Instantiate(_segmentPrefab, _segmentParent));
                }
                _segments[i].SetSafeActive(true);
            }
            for (; i < _segments.Count; i++)
            {
                _segments[i].SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x48ebf00
        public void SetProgress(float progress)
        {
            _slider.value = _startOffset + (1f - _startOffset) * progress;
        }

        // PORTED_RVA: 0x48ebf38
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x48ebf3c
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x48ebf40
        public ProgressBarView()
        {
        }
    }
}
