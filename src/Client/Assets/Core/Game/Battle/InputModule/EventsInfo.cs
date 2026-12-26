// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.EventsInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class EventsInfo
    {
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource _performed;
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource _canceled;

        // PORTED_RVA: 0x4a82c94
        // PORTED_RVA: 0x4a82c9c
        public bool IsPressed { get; internal set; }

        // PORTED_RVA: 0x4a82ca4
        public global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource ButtonDownEventSource => _performed;

        // PORTED_RVA: 0x4a82cac
        public global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource ButtonUpEventSource => _canceled;

        // PORTED_RVA: 0x4a82cb4
        public global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource ButtonCanceledEventSource { get; }

        // PORTED_RVA: 0x4a82cbc
        public void Dispose()
        {
            _performed.Dispose();
            _canceled.Dispose();
            ButtonCanceledEventSource.Dispose();
        }

        // PORTED_RVA: 0x4a82cfc
        public EventsInfo()
        {
            ButtonCanceledEventSource = new global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource();
            _performed = new global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource();
            _canceled = new global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource();
        }
    }
}
