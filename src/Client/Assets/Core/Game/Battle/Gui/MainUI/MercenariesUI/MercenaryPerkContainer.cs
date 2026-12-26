// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenaryPerkContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenaryPerkContainer : PushButtonContainer
    {
        [Space]
        public Image MercenaryIcon;
        public GameObject TimerGO;
        public CustomText Timer;
        public StateGroup ProgressBarColorState;
        public StateGroup DeathState;
        public float MaxProgressBarAmount;
        [Space]
        public string GlowingTrigger;
        public string HideTrigger;
        public string DeadTrigger;
        public string RevivalTrigger;
        public string ImmediatelyActivateTrigger;
        public string ImmediatelyDeactivateTrigger;

        // PORTED_RVA: 0x4cf9a74
        public MercenaryPerkContainer()
        {
        }
    }
}
