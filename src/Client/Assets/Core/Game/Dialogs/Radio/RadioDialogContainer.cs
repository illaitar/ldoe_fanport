// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.ResourceView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        [Space]
        public Slider RadioSlider;
        [Space]
        public UILineRenderer Line;
        [Space]
        public RadioDialogMessages RadioDialogMessages;
        [Space]
        public RectTransform MarkersRootTransform;
        [Space]
        public RectTransform QuestsRootTransform;
        [Space]
        public ButtonContainer ConfirmButton;
        public Button CloseButton;
        [Header("Radio Defence")]
        public StateGroup ContentState;
        public StateGroup DefencePanelState;
        public ButtonContainer ActivateButton;
        public Button ChooseDifficultyButton;
        public CustomText AttemptsCount;
        public CustomText ResetTimer;
        public CustomText RefillPriceText;
        public ResourceView RefillCurrencyView;
        [Space]
        public RadioDifficultyLevelContainer DifficultyLevel;
        [Space]
        public GameObject UnlockItemRewardGroup;
        public List<RewardCell> UnlockItemRewardCells;
        [Space]
        public GameObject InboxItemRewardGroup;
        public List<RewardCell> InboxItemRewardCells;

        // PORTED_RVA: 0x4ecf598
        public RadioDialogContainer()
        {
        }
    }
}
