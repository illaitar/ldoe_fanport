// PORTED_CLASS: Assets.Core.Game.Dialogs.EventQuestsBoard.QuestTaskContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.EventQuestsBoard
{
    public class QuestTaskContainer : MonoBehaviour
    {
        [Space]
        [SerializeField]
        private CustomText Name;
        [SerializeField]
        private CustomText Count;
        [Space]
        [SerializeField]
        private StateGroup TaskStates;

        // PORTED_RVA: 0x519c834
        public void Setup(string taskName, string amount, string max, bool complete)
        {
            Name.text = taskName;
            Count.text = string.Concat("(", complete ? max : amount, "/", max, ")");
            TaskStates.State = complete ? 1 : 0;
        }

        // PORTED_RVA: 0x519cf4c
        public QuestTaskContainer()
        {
        }
    }
}
