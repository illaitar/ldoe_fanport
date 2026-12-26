// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.GasStation.OneRewardDialogContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.GasStation
{
    public class OneRewardDialogContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        [Space]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [Space]
        public Image NpcIcon;
        public CustomText NpcMessageLabel;
        [Space]
        public Image RewardIcon;
        public CustomText RewardNameLabel;
        [Space]
        public CustomText PriceAmountLabel;
        public CustomText PriceCaptionLabel;
        [Space]
        public Button RewardButton;
        public CustomText RewardButtonLabel;
        [Space]
        public GameObject GoToShopLabelGo;
        public GameObject PriceTextRootGo;

        // PORTED_RVA: 0x50d1724
        public OneRewardDialogContainer()
        {
        }
    }
}
