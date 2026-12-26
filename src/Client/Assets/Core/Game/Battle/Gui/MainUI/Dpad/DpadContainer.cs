// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.DpadContainer
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class DpadContainer : MonoBehaviour
    {
        [Space]
        public Canvas TargetCanvas;
        public CanvasGroup CanvasGroup;

        [Space]
        public GameObject DpadObject;
        public GameObject DpadView;

        [Space]
        public RectTransform DpadTransform;
        public RectTransform JoystickTransform;
        public RectTransform DefaultPositionPoint;

        [Space]
        public Image Background;

        // PORTED_RVA: 0x4ce6760
        public void HideImmediate()
        {
            if (CanvasGroup != null)
            {
                CanvasGroup.alpha = 0f;
                CanvasGroup.interactable = false;
                CanvasGroup.blocksRaycasts = false;
            }
        }

        // PORTED_RVA: 0x4ce6810
        public DpadContainer()
        {
        }
    }
}
