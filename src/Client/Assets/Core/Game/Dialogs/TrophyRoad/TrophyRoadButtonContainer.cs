// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.TrophyRoadButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public class TrophyRoadButtonContainer : PushButtonContainer
    {
        public Button Button;
        public GameObject AnimationGo;
        public GameObject NotifyGo;
        public CustomText NotifyText;
        public StateGroup NotificationStateGroup;

        // PORTED_RVA: 0x4df1a6c
        public TrophyRoadButtonContainer()
        {
        }
    }
}
