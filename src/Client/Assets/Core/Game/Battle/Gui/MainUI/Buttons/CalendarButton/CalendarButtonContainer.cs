// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CalendarButton.CalendarButtonContainer
using Assets.Core.UI.Common.NotificationBubleView;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.CalendarButton
{
    public class CalendarButtonContainer : PushButtonContainer
    {
        // PORTED_RVA: 0x4d1681c
        // PORTED_RVA: 0x4d16824
        [field: SerializeField]
        public NotificationBubbleView NotificationBubble { get; private set; }

        // PORTED_RVA: 0x4d1682c
        public CalendarButtonContainer()
        {
        }
    }
}
