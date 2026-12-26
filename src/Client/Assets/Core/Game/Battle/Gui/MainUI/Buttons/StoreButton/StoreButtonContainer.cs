// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.StoreButton.StoreButtonContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.StoreButton
{
    public class StoreButtonContainer : PushButtonContainer
    {
        public Button Button;
        public CustomText NotificationLabel;
        public GameObject NotifyGo;
        [Space]
        public GameObject GiftNotificationGo;
        public StateGroup NotificationStateGroup;

        // PORTED_RVA: 0x4d108b0
        public StoreButtonContainer()
        {
        }
    }
}
