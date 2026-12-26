// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.UI.State;
using Client.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class StPatrickCauldronContainer : MonoBehaviour
    {
        public GameObject Root;
        [Space]
        public InventoryCellController InputCell;
        public InventoryCellController OutputCell;
        [Space]
        public Button ItemsInfoButton;
        public Button RewardsInfoButton;
        [Space]
        public Image PointsBar;
        public BarAnimation PointsBarAnimation;
        public CustomText MaxPointsLabel;
        public CustomText RemainingPointsLabel;
        public CustomText RewardLevelLabel;
        public CustomText StateDescriptionLabel;
        [Space]
        public StateGroup ButtonsState;
        public Button StartButton;
        [Space]
        public Button LevelUpButton;
        public CustomText CurrentLevelLabel;
        public CustomText NextLevelLabel;
        public CustomText NextLevelCostLabel;
        public StateElementBase CurrentLevelElement;
        public StateElementBase NextLevelElement;
        [Space]
        public Image ProgressBar;
        public CustomText ProgressBarAmountLabel;
        public StateGameObject ProgressBarState;
        [Space]
        public StateGroup BottomPanelState;
        public StateGroup RewardPanelState;
        public StateGroup RewardRareState;
        [Space]
        public Button SkipButton;
        public GameObject SkipButtonGo;
        public CustomText SkipAmountLabel;
        public StateGameObject PriceEnabledState;
        public AdsButtonContainer AdsButtonContainer;
        [Space]
        public GameObject NotificationGo;
        public AlphaAnimation NotificationAnimation;

        // PORTED_RVA: 0x4861354
        public StPatrickCauldronContainer()
        {
        }
    }
}
