// PORTED_CLASS: Assets.Core.Game.UI.UIUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Touch;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.UI
{
    public class UIUtility
    {
        // PORTED_RVA: 0x47fe804
        public static bool AnyOver()
        {
            return AnyPointerOver() || AnyTouchOver();
        }

        // PORTED_RVA: 0x47fe824
        public static bool AnyPointerOver()
        {
            return TouchController.IsAnyFingerOverUIElement();
        }

        // PORTED_RVA: 0x47fe874
        public static bool AnyTouchOver()
        {
            EventSystem eventSystem = EventSystem.current;
            for (int i = 0; i < Input.touchCount; i++)
            {
                if (eventSystem.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x47fe964
        public UIUtility()
        {
        }
    }
}
