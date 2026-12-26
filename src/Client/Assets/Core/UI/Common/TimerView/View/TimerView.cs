using Assets.Core.Extensions;
using TMPro;
using UnityEngine;
using Extensions;

namespace Assets.Core.UI.Common.TimerView.View
{
    public sealed class TimerView : ViewBase, ITimerView
    {
        [SerializeField]
        private CustomText _timerText;

        // PORTED_RVA: 0x53e4078
        public void Draw(string text)
        {
            _timerText.text = text;
        }

        // PORTED_RVA: 0x53e4090
        public void SetActive(bool isActive)
        {
            GameObject.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x53e40ac
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x53e40b0
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x53e40b4
        public TimerView()
        {
        }
    }
}
