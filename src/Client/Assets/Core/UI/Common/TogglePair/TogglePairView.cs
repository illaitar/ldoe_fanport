using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.UI.Common.TogglePair
{
    public class TogglePairView : ViewBase
    {
        [SerializeField]
        private Toggle _toggleA;
        [SerializeField]
        private Toggle _toggleB;
        private bool _isUpdating;

        // PORTED_RVA: 0x53e32f8
        // PORTED_RVA: 0x53e3394
        public event Action Changed;

        // PORTED_RVA: 0x53e3430
        public bool IsToggleASelected => _toggleA.isOn;

        // PORTED_RVA: 0x53e3448
        public bool IsToggleBSelected => _toggleB.isOn;

        // PORTED_RVA: 0x53e3460
        protected override void OnInit()
        {
            _toggleA.onValueChanged.AddListener(OnToggleAChanged);
            _toggleB.onValueChanged.AddListener(OnToggleBChanged);
        }

        // PORTED_RVA: 0x53e355c
        protected override void OnDispose()
        {
            _toggleA.onValueChanged.RemoveListener(OnToggleAChanged);
            _toggleB.onValueChanged.RemoveListener(OnToggleBChanged);
        }

        // PORTED_RVA: 0x53e3658
        public void ClearToggles()
        {
            _isUpdating = true;
            _toggleA.isOn = false;
            _toggleB.isOn = false;
            _isUpdating = false;
        }

        // PORTED_RVA: 0x53e36a0
        private void OnToggleAChanged(bool isOn)
        {
            if (_isUpdating)
            {
                return;
            }
            if (isOn)
            {
                _isUpdating = true;
                _toggleB.isOn = false;
                _isUpdating = false;
            }
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x53e36fc
        private void OnToggleBChanged(bool isOn)
        {
            if (_isUpdating)
            {
                return;
            }
            if (isOn)
            {
                _isUpdating = true;
                _toggleA.isOn = false;
                _isUpdating = false;
            }
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x53e3758
        public TogglePairView()
        {
        }
    }
}
