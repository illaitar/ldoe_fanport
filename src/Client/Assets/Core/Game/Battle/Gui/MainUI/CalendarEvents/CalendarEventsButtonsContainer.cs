// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventsButtonsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents
{
    public class CalendarEventsButtonsContainer : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4cf2f1c
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.GameObject Root { get; private set; }

        // PORTED_RVA: 0x4cf2f2c
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.Transform ButtonsRoot { get; private set; }

        // PORTED_RVA: 0x4cf2f3c
        [field: global::UnityEngine.SerializeField]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonContainer> ButtonsContainersList { get; private set; }

        // PORTED_RVA: 0x4cf2f4c
        public CalendarEventsButtonsContainer()
        {
        }
    }
}
