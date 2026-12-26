// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.SlotsPanelContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class SlotsPanelContainer : MonoBehaviour
    {
        public CustomText Description;
        public CustomText TimeLabel;
        public Button ResetButton;
        public List<SlotController> SlotControllers;
        [Space]
        public StateGroup DescriptionStateGroup;
        public int DefaultDescriptionState;
        public int PerkDescriptionState;
        [Space]
        public StateGroup PanelWithSlotsStateGroup;
        public int PanelWithSlotsStateOpen;
        public int PanelWithSlotsStateBlocked;
        [Space]
        public List<StateGroup> SlotConnectionsStatus;
        public int ConnectionBloked;
        public int ConnectionFree;
        public int ConnectionActive;

        // PORTED_RVA: 0x51f0880
        public SlotsPanelContainer()
        {
        }
    }
}
