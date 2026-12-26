// PORTED_CLASS: Assets.Core.Game.UI.RectTransformChangeNotifier
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI
{
    public class RectTransformChangeNotifier : MonoBehaviour
    {
        // PORTED_RVA: 0x47fd194
        // PORTED_RVA: 0x47fd698
        public event Action Changed;

        // PORTED_RVA: 0x47fd8f4
        private void OnEnable()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x47fd910
        private void OnRectTransformDimensionsChange()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x47fd92c
        public RectTransformChangeNotifier()
        {
        }
    }
}
