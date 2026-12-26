// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.EventNpcQuestContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Craft.Controllers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcQuest
{
    public class EventNpcQuestContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public GameObject HintGo;
        [Space]
        public Image Image;
        public CustomText Message;
        [Space]
        public CustomText QuestLabel;
        [Space]
        public LabelNotifyController Notify;
        [Space]
        public Button GetButton;
        [Space]
        public EventNpcQuestRewardController[] Rewards;

        // PORTED_RVA: 0x50df5f8
        public EventNpcQuestContainer()
        {
        }
    }
}
