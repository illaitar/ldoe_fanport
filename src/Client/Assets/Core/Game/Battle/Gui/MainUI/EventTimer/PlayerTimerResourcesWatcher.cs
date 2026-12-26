// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.PlayerTimerResourcesWatcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class PlayerTimerResourcesWatcher : global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.ITimerResourcesWatcher
    {
        private global::Assets.Core.Models.BoolFlags.BoolFlag _startTimerBoolFlag;
        private global::Assets.Core.Models.BoolFlags.BoolFlag _showTimerBoolFlag;
        private global::Assets.Core.Models.Resources.IResource _endEventTsResource;

        // PORTED_RVA: 0x4cdde20
        public event global::System.Action<bool> OnTimerStart;
        // PORTED_RVA: 0x4cddf80
        public event global::System.Action<bool> OnTimerShow;

        // PORTED_RVA: 0x4cdbfe8
        public PlayerTimerResourcesWatcher(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IDictionary<string, object> contentParam)
        {
            _startTimerBoolFlag = manager.Player.BoolFlags[contentParam.GetString("start_event_bool_flag", "")];
            _showTimerBoolFlag = manager.Player.BoolFlags[contentParam.GetString("show_event_bool_flag", "")];
            _endEventTsResource = manager.Player.Resources.Get<IResource>(contentParam.GetString("end_event_timer_resource_id", ""));
        }

        // PORTED_RVA: 0x4cde0e0
        public void Attach()
        {
            _startTimerBoolFlag.Changed += OnTimerStartBoolFlagChanged;
            _showTimerBoolFlag.Changed += OnTimerShowBoolFlagChanged;
        }

        // PORTED_RVA: 0x4cde1b8
        public void Detach()
        {
            _startTimerBoolFlag.Changed -= OnTimerStartBoolFlagChanged;
            _showTimerBoolFlag.Changed -= OnTimerShowBoolFlagChanged;
        }

        // PORTED_RVA: 0x4cde290
        public void OnTimerStartBoolFlagChanged()
        {
            OnTimerStart?.Invoke(_startTimerBoolFlag.IsActive);
        }

        // PORTED_RVA: 0x4cde2c0
        public void OnTimerShowBoolFlagChanged()
        {
            OnTimerShow?.Invoke(_showTimerBoolFlag.IsActive);
        }

        // PORTED_RVA: 0x4cde2f0
        public bool IsTimerStarted()
        {
            return _startTimerBoolFlag.IsActive;
        }

        // PORTED_RVA: 0x4cde308
        public bool IsTimerShowed()
        {
            return _showTimerBoolFlag.IsActive;
        }

        // PORTED_RVA: 0x4cde320
        public double GetEndEventTs()
        {
            return _endEventTsResource.GetAmount();
        }
    }
}
