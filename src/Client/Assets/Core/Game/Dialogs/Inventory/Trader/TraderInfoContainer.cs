// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.TraderInfoContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public class TraderInfoContainer : MonoBehaviour
    {
        public GameObject RootGo;
        public RectTransform RootTransform;
        [Space]
        public Image SlotIcon;
        public CustomText Unknownlabel;
        public CustomText Amountlabel;
        [Space]
        public CanvasGroup CanvasGroup;

        // PORTED_RVA: 0x50949a4
        public TraderInfoContainer()
        {
        }
    }
}
