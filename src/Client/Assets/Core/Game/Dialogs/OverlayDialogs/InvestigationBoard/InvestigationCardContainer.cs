// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationCardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public class InvestigationCardContainer : MonoBehaviour
    {
        [Space]
        public CustomText DealHeaderText;
        public CustomText DealTermText;
        public CustomText StoryQuestHeaderText;
        public CustomText DailyQuestHeaderText;
        public CustomText NoteHeaderText;

        [Space]
        public CustomText DescriptionText;
        public CustomText TaskText;
        public CustomText TaskCountText;
        public CustomText PagesCountText;
        public CustomText PageNumberText;

        [Space]
        public CustomText ExperienceAmountText;
        public CustomText BattlePassAmountText;
        public Image BattlePassAmountIcon;
        public Image ExperienceAmountIcon;

        [Space]
        public Image ExperienceAmountColoredIcon;
        public Image BattlePassAmountColoredIcon;
        public StateGroup ExperiencePointsIsColoredState;
        public StateGroup BattlePassPointsIsColoredState;

        [Space]
        public CustomText UnavailableText;

        [Space]
        public List<Image> RewardImages;
        public List<StateGroup> RewardStates;

        [Space]
        public GameObject[] AvailableObjects;
        public GameObject[] UnavailableObjects;

        [Space]
        public StateGroup RewardTypeState;
        public StateGroup CompletedState;
        public StateGroup CardTypeState;

        [Space]
        public Button LeftPageButton;
        public Button RightPageButton;
        public Button GetRewardButton;
        public Button CancelQuestButton;
        public Button StartQuestButton;

        [Space]
        public StateGameObject CancelQuestButtonActiveState;
        public StateGameObject StartQuestButtonActiveState;
        public StateGameObject GetRewardButtonActiveState;

        [Space]
        public LabelNotifyController FullInventoryLabelNotifyController;
    }
}
