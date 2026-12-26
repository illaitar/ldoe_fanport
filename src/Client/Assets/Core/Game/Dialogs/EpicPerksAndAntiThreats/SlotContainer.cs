// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.SlotContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class SlotContainer : MonoBehaviour
    {
        public Image Image;
        public CustomText Title;
        public Button Button;
        [Space]
        public StateImage TypeItem;
        public int PerkState;
        public int AntiThreadState;
        [Space]
        public StateGroup SlotState;
        public int BlockedState;
        public int FreeState;
        public int ReadyToApplyState;
        public int AppliedState;
        public int AppliedAndSelectedState;

        // PORTED_RVA: 0x51f01ac
        public SlotContainer()
        {
        }
    }
}
