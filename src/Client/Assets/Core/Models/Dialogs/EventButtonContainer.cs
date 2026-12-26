// PORTED_CLASS: Assets.Core.Models.Dialogs.EventButtonContainer
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.UI.Common.NotificationBubleView;
using Assets.Core.UI.Common.TimerView.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Models.Dialogs
{
    public class EventButtonContainer : PushButtonContainer
    {
        public Button Button;
        public CustomText TimerText;
        public GameObject AnimationGo;
        public TimerView Timer;
        public NotificationBubbleView NotificationBubbleView;

        // PORTED_RVA: 0x5f6dce0
        public EventButtonContainer()
        {
        }
    }
}
