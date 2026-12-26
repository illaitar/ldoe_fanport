// PORTED_CLASS: Assets.Core.Models.Analytics.Event.Model.LocationsAnalyticsAggregatorController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Analytics.Aggeration;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Analytics.Event.Model
{
    public class LocationsAnalyticsAggregatorController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly IPlayer _player;
        private readonly AnalyticsManager _analyticsManager;
        private readonly List<ILocationAggregationAnalyticsObserver> _observers = new List<ILocationAggregationAnalyticsObserver>();
        private bool _isActive;
        private readonly HashSet<string> _aggregatedAnalyticsLocations;

        // PORTED_RVA: 0x5f61c48
        public LocationsAnalyticsAggregatorController(GameManager manager, AnalyticsManager analyticsManager)
        {
            _manager = manager;
            _analyticsManager = analyticsManager;
            _player = manager.Player;
            _aggregatedAnalyticsLocations = _manager.References.Analytics.AggregatedAnalyticsLocations;
        }

        // PORTED_RVA: 0x5f61d54
        protected override void OnActivate()
        {
            _observers.Add(new ReputationItemsObserver(_manager));
            _observers.Add(new PointsOfInterestsAndBikeObserver(_manager));
            _observers.Add(new LaboratoryStatsObserver(_manager));
            _observers.Add(new RaidStatsObserver(_manager));

            if (_manager.Player.GlobalMapMovement.IsHomeLocation)
            {
                FinishAggregation(string.Empty);
            }
            else
            {
                StartAggregation(_manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id);
            }

            Attach();
        }

        // PORTED_RVA: 0x5f62734
        public void TrackPlayerCustomDamageAndDealDamage(string label, float value = 1f)
        {
            CustomTrack(label, value);
            CustomTrack("damage_deal", value);
        }

        // PORTED_RVA: 0x5f59034
        public void CustomTrack(string label, float value = 1f, string pointOfInterest = "")
        {
            _analyticsManager.LocationComplete?.Track(label, value);
            TrackAggregated(label, value, pointOfInterest);
        }

        // PORTED_RVA: 0x5f5ea10
        public void TrackAllyDamageDeal(float value)
        {
            TrackAggregated("damage_deal", value, string.Empty);
        }

        // PORTED_RVA: 0x5f627c4
        private void TrackAggregated(string label, float value, string pointOfInterest)
        {
            if (!_isActive)
            {
                return;
            }

            string locationId = _player.GlobalMapMovement.GlobalMapLocationDescription.Id;
            if (string.IsNullOrEmpty(locationId))
            {
                return;
            }

            _analyticsManager.LocationsAnalyticsAggregatorModel.CustomTrack(locationId, label, value, pointOfInterest);
        }

        // PORTED_RVA: 0x5f52544
        public void EnterInPointOfInterest(string pointOfInterestId)
        {
            _analyticsManager.LocationsAnalyticsAggregatorModel.EnterInPointOfInterest(_player.GlobalMapMovement.GlobalMapLocationDescription.Id, pointOfInterestId);
        }

        // PORTED_RVA: 0x5f52bdc
        public void ExitFromPointOfInterest(string pointOfInterestId)
        {
            _analyticsManager.LocationsAnalyticsAggregatorModel.ExitFromPointOfInterest(_player.GlobalMapMovement.GlobalMapLocationDescription.Id, pointOfInterestId);
        }

        // PORTED_RVA: 0x5f52918
        public void SetBikeEquipId(string pointOfInterest, string bikeEquipId)
        {
            _analyticsManager.LocationsAnalyticsAggregatorModel.SetBikeEquipId(_player.GlobalMapMovement.GlobalMapLocationDescription.Id, pointOfInterest, bikeEquipId);
        }

        // PORTED_RVA: 0x5f6230c
        private void StartAggregation(string locationId)
        {
            if (!_aggregatedAnalyticsLocations.Contains(locationId))
            {
                return;
            }

            _isActive = true;
            foreach (ILocationAggregationAnalyticsObserver observer in _observers)
            {
                observer.ArrivedToLocation();
            }

            _analyticsManager.LocationsAnalyticsAggregatorModel.StartAggregateEvents(locationId);
        }

        // PORTED_RVA: 0x5f62074
        private void FinishAggregation(string locationId)
        {
            if (!_isActive)
            {
                return;
            }

            if (locationId != "home" && !_manager.References.Analytics.AggregatedAnalyticsLocations.Contains(locationId))
            {
                return;
            }

            _isActive = false;
            foreach (ILocationAggregationAnalyticsObserver observer in _observers)
            {
                observer.LeftLocation();
            }

            if (!string.IsNullOrEmpty(locationId) && locationId != "home")
            {
                _analyticsManager.LocationsAnalyticsAggregatorModel.FinishAggregateEvents(locationId);
            }
            else
            {
                _analyticsManager.LocationsAnalyticsAggregatorModel.TrySentLocationAnalytic();
            }
        }

        // PORTED_RVA: 0x5f62500
        private void Attach()
        {
            _player.GlobalMapMovement.MoveStarted += OnMoveStarted;
            _player.GlobalMapMovement.Arrived += OnArrived;
            _manager.LocationsManager.OnLocationChanged += OnLocationEntered;
        }

        // PORTED_RVA: 0x5f63aec
        private void Detach()
        {
            _player.GlobalMapMovement.MoveStarted -= OnMoveStarted;
            _player.GlobalMapMovement.Arrived -= OnArrived;
            _manager.LocationsManager.OnLocationChanged -= OnLocationEntered;
        }

        // PORTED_RVA: 0x5f63d20
        private void OnLocationEntered()
        {
            _analyticsManager.LocationsAnalyticsAggregatorModel.ResetPointsOfInterests();

            if (_manager.LocationsManager.Current == null)
            {
                return;
            }

            UpdateActiveState();
            if (!_isActive)
            {
                return;
            }

            _analyticsManager.LocationsAnalyticsAggregatorModel.SetLocationSeed(
                _manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id,
                _manager.LocationsManager.Current.Seed);
            _analyticsManager.LocationsAnalyticsAggregatorModel.SetLocationEnterCount(
                _manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id,
                _manager.Player.PlayerStorages.GetModel("location_creation_counts").PropertiesNode.GetInt(_manager.LocationsManager.Current.Id));
        }

        // PORTED_RVA: 0x5f63efc
        private void UpdateActiveState()
        {
            if (!_isActive && _aggregatedAnalyticsLocations.Contains(_player.GlobalMapMovement.GlobalMapLocationDescription.Id))
            {
                StartAggregation(_player.GlobalMapMovement.GlobalMapLocationDescription.Id);
            }
            else if (_isActive && (_player.GlobalMapMovement.IsHomeLocation || !_aggregatedAnalyticsLocations.Contains(_player.GlobalMapMovement.GlobalMapLocationDescription.Id)))
            {
                FinishAggregation(_manager.Player.GlobalMapMovement.LastGlobalMapLocationDescription.Id);
            }
        }

        // PORTED_RVA: 0x5f64208
        private void OnArrived(GlobalMapMovement globalMapMovement)
        {
            StartAggregation(globalMapMovement.GlobalMapLocationDescription.Id);
        }

        // PORTED_RVA: 0x5f64228
        private void OnMoveStarted(GlobalMapMovement globalMapMovement, double timeToEnd)
        {
            FinishAggregation(globalMapMovement.LastGlobalMapLocationDescription.Id);
        }

        // PORTED_RVA: 0x5f64248
        protected override void OnDeactivate()
        {
            Detach();

            foreach (ILocationAggregationAnalyticsObserver observer in _observers)
            {
                observer.Dispose();
            }

            _observers.Clear();
            _isActive = false;
        }
    }
}
