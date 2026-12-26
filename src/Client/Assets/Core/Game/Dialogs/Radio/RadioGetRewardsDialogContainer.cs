// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioGetRewardsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioGetRewardsDialogContainer : MonoBehaviour
    {
        public Localize HeaderText;
        [Space]
        public Button CloseButton;
        public Button InboxButton;
        [Space]
        public GameObject UnlockItemRewardGroup;
        public List<RewardCell> UnlockItemRewardCells;
        [Space]
        public GameObject InboxItemRewardGroup;
        public List<RewardCell> InboxItemRewardCells;
        [Space]
        public GameObject StatsGroup;
        public Image ProgressFill;
        public CustomText ProgressText;
        public CustomText EnemiesKilledText;
        [Space]
        public StateElementBase StateRewards;
        public StateElementBase ButtonsState;
        public StateElementBase InboxTextState;
        public Button NextButton;

        // PORTED_RVA: 0x4ed26a4
        public RadioGetRewardsDialogContainer()
        {
        }
    }
}
