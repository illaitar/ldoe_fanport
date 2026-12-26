// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SpecialOfferBuyDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class SpecialOfferBuyDialogContainer : MonoBehaviour
    {
        public Localize NameLocalize;
        public Localize DescriptionLocalize;
        public Image Image;
        public CustomText PriceLabel;
        public CustomText OldPriceLabel;
        public CustomText ProfitLabel;
        public Button BuyButton;
        public Material StandardMaterial;

        [Space]
        public GameObject VipPointsGO;
        public CustomText VipPointsAmount;

        // PORTED_RVA: 0x4f19f74
        public SpecialOfferBuyDialogContainer()
        {
        }
    }
}
