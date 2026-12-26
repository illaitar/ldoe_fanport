// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDifficultyPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioDifficultyPanelContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button SelectButton;
        [Space]
        public StateElementBase FrameSelect;
        [Space]
        public RadioDifficultyLevelContainer Level;
        [Space]
        public GameObject UnlockItemRewardGroup;
        public List<RewardCell> UnlockItemRewardCells;
        [Space]
        public GameObject InboxItemRewardGroup;
        public List<RewardCell> InboxItemRewardCells;

        // PORTED_RVA: 0x4ecff80
        public RadioDifficultyPanelContainer()
        {
        }
    }
}
