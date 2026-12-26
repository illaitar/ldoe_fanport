// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieContractItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Client.UI.Common.ClickHoldController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts
{
    public class ZombieContractItemContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;

        [Space]
        public GameObject DefaultGo;
        public GameObject CompletedGo;
        public GameObject SelectionGo;
        public GameObject RewardIconGo;

        [Space]
        public Image AvatarIcon;

        [Space]
        public Image RewardIcon;

        [Space]
        public GuiClickController RewardClickController;
        public GuiClickController BattlePathPointsClickController;
        public GuiClickController ReputationPointsClickController;

        [Space]
        public CanvasGroup Group;

        [Space]
        public Animation Animation;

        [Space]
        public LineAnimation LineAnimation;
        public AlphaAnimation AlphaAnimation;

        [Space]
        public CustomText Name;
        public CustomText Count;
        public CustomText Time;
        public CustomText Reward;
        public CustomText BpReward;

        [Space]
        public StateImage BgState;
        public StateCustomTextColor CountState;

        [Space]
        public Button SelectButton;

        [Space]
        public Image[] Difficulty;

        [Space]
        public ZombieContractsEffect[] Effects;

        // PORTED_RVA: 0x4f1fab8
        public ZombieContractItemContainer()
        {
        }
    }
}
