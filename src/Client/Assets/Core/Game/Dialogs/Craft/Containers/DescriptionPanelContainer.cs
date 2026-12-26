// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.DescriptionPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using I2.Loc;
using Assets.Core.Game.UI.State;
using Assets.Core.Game.Dialogs.Craft.Controllers;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class DescriptionPanelContainer : MonoBehaviour
    {
        public Image Icon;
        public StateGroup ContentModeStateGroup;
        [Space]
        public CustomText TitleLabel;
        public Localize TitleLocalize;
        public CustomText TextLabel;
        public Localize TextLocalize;
        [Space]
        public DescriptionResourceCostsController ResourceCostsController;
        [Space]
        public CustomText RecipeCostLabel;
        [Space]
        public DescriptionRequirementController RequirementPanelController;
        public DescriptionCraftButtonController CraftButtonController;
        public DescriptionCraftCountSliderController CraftCountSliderController;
        public DescriptionBuyButtonController BuyButtonController;
        public DescriptionStatsPanelController StatsPanelController;
        public CustomText LabelAboveButtons;
        private const int IconContentMode = 0;

        // PORTED_RVA: 0x521c800
        public void SetupBlueprintIcon(Sprite sprite)
        {
            ContentModeStateGroup.State = IconContentMode;
            Icon.sprite = sprite;
            Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x5221dd0
        public DescriptionPanelContainer()
        {
        }
    }
}
