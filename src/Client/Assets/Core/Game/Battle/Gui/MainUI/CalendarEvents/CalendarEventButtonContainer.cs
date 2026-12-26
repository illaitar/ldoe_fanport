// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents
{
    public class CalendarEventButtonContainer : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4cf23c0
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Button EventButton { get; private set; }

        // PORTED_RVA: 0x4cf23d0
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Image EventIcon { get; private set; }

        // PORTED_RVA: 0x4cf23e0
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.UI.Common.NotificationBubleView.NotificationBubbleView NotificationView { get; private set; }

        // PORTED_RVA: 0x4cf23f0
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.UI.Common.TimerView.View.TimerView Timer { get; private set; }

        // PORTED_RVA: 0x4cf2400
        public CalendarEventButtonContainer()
        {
        }
    }
}
