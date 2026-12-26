// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public sealed class AnimalFarmDialogContainer : MonoBehaviour
    {
        public GameObject Root;

        [Space]
        public InventoryCellController InputCell;

        public InventoryCellController OutputCell;

        [Space]
        public CustomText TitleLabel;

        public CustomText AnimalNameLabel;
        public Button ItemsInfoButton;

        [Space]
        public StateGroup MainState;

        public CustomText StateDescriptionLabel;
        public CustomText SpawnCountLabel;

        [Space]
        public Image ProgressBar;

        public CustomText ProgressBarAmountLabel;
        public StateGameObject ProgressBarState;

        [Space]
        public Button SkipButton;

        public GameObject SkipButtonGo;
        public CustomText SkipAmountLabel;
        public StateGameObject PriceEnabledState;
        public AdsButtonContainer AdsButtonContainer;

        [Space]
        public GameObject NotificationGo;

        public CustomText NotificationLabel;
        public AlphaAnimation NotificationAnimation;

        [Space]
        public Button RecipesButton;

        public StateGameObject FooterState;

        // PORTED_RVA: 0x48758a0
        public AnimalFarmDialogContainer()
        {
        }
    }
}
