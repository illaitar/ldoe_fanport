// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SeasonButton.SeasonButtonContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.SeasonButton
{
    public class SeasonButtonContainer : PushButtonContainer
    {
        public Button Button;
        [Space]
        public GameObject NotificationGo;
        public CustomText NotificationLabel;
        public StateGroup NotificationState;

        // PORTED_RVA: 0x4d14fe8
        public SeasonButtonContainer()
        {
        }
    }
}
