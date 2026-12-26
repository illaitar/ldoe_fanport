// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.ConversionContainer
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.Inventory.Conversion;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class ConversionContainer : MonoBehaviour
    {
        public GameObject Root;
        public RectTransform RawPanelTransform;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public ConversionPanelContainer SmallPanel;
        public ConversionPanelContainer LargePanel;
        [SpaceAttribute]
        public Image Burning;
        public Image Arrow;
        [SpaceAttribute]
        public GameObject SkipButtonGo;
        public Button SkipButton;
        public Image SkipIcon;
        public CustomText SkipAmountLabel;
        public StateGameObject PriceEnabledState;
        public AdsButtonContainer AdsButtonContainer;
        [SpaceAttribute]
        public StateGameObject SupplyConsumerState;
        public GameObject ElectricitySupplyGo;
        public CustomText ElectricitySupplyAmount;
        public GameObject WaterSupplyGo;
        public CustomText WaterSupplyAmount;
        public ButtonContainer UpgradeButton;
        [SpaceAttribute]
        public Localize TipLabel;
        [SpaceAttribute]
        public GameObject RecipesNewBadge;
        public CustomText RecipesNewCount;
        [SpaceAttribute]
        [SerializeField]
        private LabelNotifyController _failNotification;

        // PORTED_RVA: 0x514419c
        public void ShowFailNotification(string label)
        {
            if (_failNotification != null)
            {
                _failNotification.Show(label);
            }
        }

        // PORTED_RVA: 0x5144234
        public ConversionContainer()
        {
        }
    }
}
