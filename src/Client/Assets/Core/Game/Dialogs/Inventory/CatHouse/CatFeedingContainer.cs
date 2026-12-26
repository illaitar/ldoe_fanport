// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatFeedingContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Cats.NewKitten;
using Assets.Core.Game.Dialogs.Inventory.InventoryCell;
using Assets.Core.Game.UI.State;
using Client.UI.Common;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatFeedingContainer : MonoBehaviour
    {
        [Space]
        public CustomText DescriptionText;
        public CatHouseInventoryCellController FishCell;
        public StateGameObject FishIconState;
        public GameObject CatPawAnimation;
        [Space]
        public Image Bar;
        public BarAnimation BarAnimation;
        public float[] SegmentsPoints = new float[] { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f };
        public CustomText[] SegmentsLabels;
        public StateGroup SegmentsLabelsStates;
        public StateGroup SegmentsMarksState;
        [Space]
        public StateGroup RewardOrCellState;
        public List<CatRewardItemContainer> RewardsList;
        public List<GameObject> DropChancesGo;
        public List<CustomText> DropChances;
        public List<CatRewardItemContainer> RewardCellsList;
        public CustomText CellsText;
        [Space]
        public GameObject RewardsLvlGo;
        public CustomText RewardsDescriptionText;
        public CustomText RewardsLvlText;
        public StateCustomTextColor LvlTextColorState;
        [Space]
        public StateGroup ProgressBarState;
        public StateGroup TakeAllButtonState;
        public Image ProgressBar;
        public CustomText ProgressBarAmountLabel;
        [Space]
        public NotificationContainer NotificationContainer;
        [Space]
        public Button StartButton;
        public Button TakeAllRewardsButton;
        [Space]
        public Button SkipButton;
        public GameObject SkipButtonGo;
        public CustomText SkipAmountLabel;
        public StateGameObject PriceEnabledState;
        public AdsButtonContainer AdsButtonContainer;

        // PORTED_RVA: 0x51689c4
        public CatFeedingContainer()
        {
        }

        // PORTED_RVA: 0x5168890
        public void SetActiveDropChances(bool isActive)
        {
            foreach (GameObject go in DropChancesGo)
            {
                go.SetSafeActive(isActive);
            }
        }
    }
}
