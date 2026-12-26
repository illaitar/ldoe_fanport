// PORTED_CLASS: Assets.Core.Game.Dialogs.PanelDragThreshold
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal static class PanelDragThreshold
    {
        private const float FallbackPixels = 50f;

        // PORTED_RVA: 0x4d4050c
        public static float Get(VisualElement element)
        {
            float num = EventSystem.current != null ? EventSystem.current.pixelDragThreshold : 50f;
            if (element != null && element.panel != null)
            {
                float x = RuntimePanelUtils.ScreenToPanel(element.panel, Vector2.zero).x;
                num = Mathf.Abs(RuntimePanelUtils.ScreenToPanel(element.panel, new Vector2(num, 0f)).x - x);
            }
            return num;
        }
    }
}
