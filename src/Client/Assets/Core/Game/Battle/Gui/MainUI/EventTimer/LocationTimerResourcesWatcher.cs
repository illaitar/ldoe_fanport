// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.LocationTimerResourcesWatcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class LocationTimerResourcesWatcher : global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.ITimerResourcesWatcher
    {
        private global::Assets.Core.Models.Users.LocationModel _location;
        private string _startTimerTrigger;
        private string _showTimerTrigger;
        private global::Assets.Core.Models.Resources.IResource _endEventTsResource;

        // PORTED_RVA: 0x4cdd1dc
        public event global::System.Action<bool> OnTimerStart;
        // PORTED_RVA: 0x4cdd33c
        public event global::System.Action<bool> OnTimerShow;

        // PORTED_RVA: 0x4cdc208
        public LocationTimerResourcesWatcher(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IDictionary<string, object> contentParam)
        {
            _location = manager.LocationsManager.Current;
            _startTimerTrigger = contentParam.GetString("start_event_location_trigger_id", "");
            _showTimerTrigger = contentParam.GetString("show_timer_location_trigger_id", "");
            _endEventTsResource = _location.Resources.Get<IResource>(contentParam.GetString("end_event_timer_resource_id", ""));
        }

        // PORTED_RVA: 0x4cdd49c
        public void Attach()
        {
            _location.TriggerChanged += OnLocationTriggerChanged;
        }

        // PORTED_RVA: 0x4cdd52c
        public void Detach()
        {
            _location.TriggerChanged -= OnLocationTriggerChanged;
        }

        // PORTED_RVA: 0x4cdd5bc
        private void OnLocationTriggerChanged(string triggerid, bool value)
        {
            if (triggerid == _startTimerTrigger)
            {
                OnTimerStart?.Invoke(value);
            }
            if (triggerid == _showTimerTrigger)
            {
                OnTimerShow?.Invoke(value);
            }
        }

        // PORTED_RVA: 0x4cdd648
        public bool IsTimerStarted()
        {
            return _location.CheckTrigger(_startTimerTrigger);
        }

        // PORTED_RVA: 0x4cdd668
        public bool IsTimerShowed()
        {
            return _location.CheckTrigger(_showTimerTrigger);
        }

        // PORTED_RVA: 0x4cdd688
        public double GetEndEventTs()
        {
            return _endEventTsResource.GetAmount();
        }
    }
}
