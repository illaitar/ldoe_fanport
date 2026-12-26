// PORTED_CLASS: Assets.Core.Any.FpsCounter
using System;
using TMPro;
using UnityEngine;

namespace Assets.Core.Any
{
    public class FpsCounter : MonoBehaviour
    {
        private float _deltaTime;
        private TextMeshProUGUI _text;

        // PORTED_RVA: 0x531bd58
        private void Update()
        {
            _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
            _text.text = Convert.ToInt32(1f / _deltaTime).ToString();
        }

        // PORTED_RVA: 0x531be20
        public void SetText(TextMeshProUGUI text)
        {
            _text = text;
        }

        // PORTED_RVA: 0x531be28
        public FpsCounter()
        {
        }
    }
}
