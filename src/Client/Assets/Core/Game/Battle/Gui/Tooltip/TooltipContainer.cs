// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.TooltipContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class TooltipContainer : MonoBehaviour
    {
        public Canvas Canvas;

        [Space]
        public RectTransform RectTransform;

        public CanvasGroup CanvasGroup;

        [Space]
        public CustomText CaptionLabel;

        public CustomText TextLabel;

        public CustomText AdditionalTextLabel;

        public Image Separator;

        // PORTED_RVA: 0x4c926c4
        public TooltipContainer()
        {
        }
    }
}
