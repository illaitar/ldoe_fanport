// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.LaboratoryStatsObserver
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class LaboratoryStatsObserver : ILocationAggregationAnalyticsObserver
    {
        public const string CurrencyKey = "currency";
        public const string RoomsPassedKey = "lab_rooms_passed";

        private readonly GameManager _manager;
        private readonly LaboratoryStatsAnalyticsDescription _description;
        private readonly HashSet<string> _countedTriggers = new HashSet<string>();
        private LocationModel _observedLocation;
        private IResource _currencyResource;
        private string _currentSectorId;
        private bool _isInLaboratory;
        private bool _isActive;

        // PORTED_RVA: 0x5f508c0
        public LaboratoryStatsObserver(GameManager manager)
        {
            _manager = manager;
            _description = manager.References.Analytics.LaboratoryStats;
        }

        // PORTED_RVA: 0x5f5098c
        public void ArrivedToLocation()
        {
            if (_isActive || string.IsNullOrEmpty(_description.GlobalMapLocationId))
            {
                return;
            }
            if (_manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id != _description.GlobalMapLocationId)
            {
                return;
            }
            _isActive = true;
            _countedTriggers.Clear();
            _manager.LocationsManager.OnLocationChanged += OnLocationChanged;
            AttachCurrencyResource();
            OnLocationChanged();
        }

        // PORTED_RVA: 0x5f50d1c
        public void LeftLocation()
        {
            if (!_isActive)
            {
                return;
            }
            _isActive = false;
            LeaveLaboratory();
            ObserveLocation(null);
            _manager.LocationsManager.OnLocationChanged -= OnLocationChanged;
            DetachCurrencyResource();
        }

        // PORTED_RVA: 0x5f51030
        public void Dispose()
        {
            LeftLocation();
        }

        // PORTED_RVA: 0x5f50c74
        private void OnLocationChanged()
        {
            LocationModel current = _manager.LocationsManager.Current;
            if (current == null)
            {
                return;
            }
            ObserveLocation(current);
            if (_description.LocationLevels.Contains(current.Id))
            {
                EnterLaboratory();
            }
            else
            {
                LeaveLaboratory();
            }
        }

        // PORTED_RVA: 0x5f50e1c
        private void ObserveLocation(LocationModel location)
        {
            if (_observedLocation == location)
            {
                return;
            }
            if (_observedLocation != null)
            {
                _observedLocation.TriggerChanged -= OnTriggerChanged;
            }
            _observedLocation = location;
            if (_observedLocation != null)
            {
                _observedLocation.TriggerChanged += OnTriggerChanged;
            }
        }

        // PORTED_RVA: 0x5f51034
        private void EnterLaboratory()
        {
            if (!_isInLaboratory)
            {
                _isInLaboratory = true;
                EnterPoint(_description.LocationId);
            }
            ScanObservedLocationTriggers();
        }

        // PORTED_RVA: 0x5f50de0
        private void LeaveLaboratory()
        {
            if (!_isInLaboratory)
            {
                return;
            }
            LeaveSector();
            _isInLaboratory = false;
            ExitPoint(_description.LocationId);
        }

        // PORTED_RVA: 0x5f513e8
        private void EnterSector(string sectorId)
        {
            if (_currentSectorId == sectorId)
            {
                return;
            }
            LeaveSector();
            _currentSectorId = sectorId;
            EnterPoint(sectorId);
        }

        // PORTED_RVA: 0x5f51360
        private void LeaveSector()
        {
            if (string.IsNullOrEmpty(_currentSectorId))
            {
                return;
            }
            ExitPoint(_currentSectorId);
            _currentSectorId = null;
        }

        // PORTED_RVA: 0x5f51444
        private void OnTriggerChanged(string triggerId, bool value)
        {
            if (!value || !_isInLaboratory)
            {
                return;
            }
            if (_description.SectorEnterTriggers.TryGetValue(triggerId, out string sectorId))
            {
                EnterSector(sectorId);
            }
            TryToCountTrigger(triggerId);
        }

        // PORTED_RVA: 0x5f510a8
        private void ScanObservedLocationTriggers()
        {
            if (_observedLocation == null)
            {
                return;
            }
            foreach (string roomTrigger in _description.RoomTriggers)
            {
                if (_observedLocation.CheckTrigger(roomTrigger))
                {
                    TryToCountTrigger(roomTrigger);
                }
            }
            foreach (string sectorTrigger in _description.SectorCompleteTriggers.Keys)
            {
                if (_observedLocation.CheckTrigger(sectorTrigger))
                {
                    TryToCountTrigger(sectorTrigger);
                }
            }
        }

        // PORTED_RVA: 0x5f514e4
        private void TryToCountTrigger(string triggerId)
        {
            if (_countedTriggers.Contains(triggerId))
            {
                return;
            }
            if (_description.RoomTriggers.Contains(triggerId))
            {
                _countedTriggers.Add(triggerId);
                Track(RoomsPassedKey, 1f, _description.LocationId);
            }
            else if (_description.SectorCompleteTriggers.TryGetValue(triggerId, out string label))
            {
                _countedTriggers.Add(triggerId);
                Track(label, 1f, _description.LocationId);
            }
        }

        // PORTED_RVA: 0x5f50ac4
        private void AttachCurrencyResource()
        {
            if (string.IsNullOrEmpty(_description.CurrencyResourceId))
            {
                return;
            }
            if (_manager.Player.Resources.TryGetValue(_description.CurrencyResourceId, out _currencyResource))
            {
                _currencyResource.AmountChanged += OnCurrencyAmountChanged;
            }
        }

        // PORTED_RVA: 0x5f50f1c
        private void DetachCurrencyResource()
        {
            if (_currencyResource == null)
            {
                return;
            }
            _currencyResource.AmountChanged -= OnCurrencyAmountChanged;
            _currencyResource = null;
        }

        // PORTED_RVA: 0x5f51684
        private void OnCurrencyAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue <= oldvalue || !_isInLaboratory)
            {
                return;
            }
            Track(CurrencyKey, (float)(newvalue - oldvalue));
        }

        // PORTED_RVA: 0x5f51070
        private void EnterPoint(string pointId)
        {
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorModel.EnterInVirtualPointOfInterest(_description.GlobalMapLocationId, pointId);
        }

        // PORTED_RVA: 0x5f513b0
        private void ExitPoint(string pointId)
        {
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorModel.ExitFromVirtualPointOfInterest(_description.GlobalMapLocationId, pointId);
        }

        // PORTED_RVA: 0x5f51648
        private void Track(string label, float value, string pointOfInterest = "")
        {
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorModel.CustomTrack(_description.GlobalMapLocationId, label, value, pointOfInterest);
        }
    }
}
