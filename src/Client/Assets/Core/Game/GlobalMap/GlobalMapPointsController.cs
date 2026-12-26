// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPointsController
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.GlobalMapPoint.Tutorial;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Manager;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Game.GlobalMap
{
    public sealed class GlobalMapPointsController : GlobalMapPointsController.IPointProvider
    {
        public interface IPointProvider
        {
            GameManager GameManager { get; }

            GlobalMapUiController GlobalMapUiController { get; }

            IReadOnlyDictionary<string, MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer>> LocationPointControllers { get; }

            IReadOnlyDictionary<string, MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer>> EventPointControllers { get; }

            T CreatePointController<T>(string type, GlobalMapLocationDescription mapLocation, IGlobalMapPointContainer pointContainer) where T : GlobalMapPointController;
        }

        private readonly GameManager _manager;

        private readonly GlobalMapUiController _globalMapUiController;

        private readonly Player _player;

        private readonly GlobalMapPlayerModelView _playerModelView;

        private readonly Dictionary<string, GlobalMapLocationDescription> _mapLocationDescriptions;

        private readonly GlobalMapMovement _globalMapMovement;

        private readonly GlobalMapLocationPointsContainer _locationPointsContainer;

        private readonly Dictionary<string, IGlobalMapPointListView> _globalMapPointContainers;

        private readonly GlobalMapRegionalEncounterBossPointsController _regionalEncounterBossPointsController;

        private readonly Dictionary<string, MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer>> _locationPointControllers = new Dictionary<string, MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer>>();

        private readonly Dictionary<string, MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer>> _eventPointControllers = new Dictionary<string, MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer>>();

        private readonly List<TutorialPointController> _tutorialPointControllers = new List<TutorialPointController>();

        // PORTED_RVA: 0x483b0b0
        GameManager IPointProvider.GameManager => _manager;

        // PORTED_RVA: 0x483b0b8
        GlobalMapUiController IPointProvider.GlobalMapUiController => _globalMapUiController;

        // PORTED_RVA: 0x483b0c0
        IReadOnlyDictionary<string, MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer>> IPointProvider.LocationPointControllers => _locationPointControllers;

        // PORTED_RVA: 0x483b0c8
        IReadOnlyDictionary<string, MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer>> IPointProvider.EventPointControllers => _eventPointControllers;

        // PORTED_RVA: 0x4833dc8
        public GlobalMapPointsController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, Dictionary<string, GlobalMapLocationDescription> mapLocationDescriptions, GlobalMapContainer globalMapContainer)
        {
            _manager = manager;
            _globalMapUiController = globalMapUiController;
            _player = player;
            _playerModelView = playerModelView;
            _mapLocationDescriptions = mapLocationDescriptions;
            _globalMapMovement = player.GlobalMapMovement;
            _locationPointsContainer = globalMapContainer.LocationPoints;
            _locationPointsContainer.Init(_manager);
            globalMapContainer.EventPoints.Init(_manager);
            globalMapContainer.HordePoints.Init(_manager);
            globalMapContainer.RaidPoints.Init(_manager);
            globalMapContainer.RepeatablePoints.Init(_manager);
            _globalMapPointContainers = new Dictionary<string, IGlobalMapPointListView>
            {
                ["event"] = globalMapContainer.EventPoints,
                ["start_raid"] = globalMapContainer.EventPoints,
                ["horde"] = globalMapContainer.HordePoints,
                ["raid"] = globalMapContainer.RaidPoints,
                ["repeatable"] = globalMapContainer.RepeatablePoints
            };
            _regionalEncounterBossPointsController = new GlobalMapRegionalEncounterBossPointsController(this);
        }

        // PORTED_RVA: 0x483b0d0
        public void Attach()
        {
            GlobalMapViewDescription mapView = _manager.References.GlobalMapsView[_globalMapMovement.GlobalMapDescription.Id];
            foreach (GlobalMapLocationDescription locationDescription in _mapLocationDescriptions.Values)
            {
                AttachMapPoint(mapView.Locations[locationDescription.Id], locationDescription);
            }
            _regionalEncounterBossPointsController.Activate();
            _globalMapMovement.EventSpawned += OnEventSpawned;
        }

        // PORTED_RVA: 0x483b800
        public void Update()
        {
            _regionalEncounterBossPointsController.Update();
        }

        // PORTED_RVA: 0x483b818
        public bool TrySelectLocation(string locationId)
        {
            if (_locationPointControllers.TryGetValue(locationId, out MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer> locationController))
            {
                locationController.Controller.SelectLocation();
                return true;
            }
            if (_eventPointControllers.TryGetValue(locationId, out MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer> eventController))
            {
                eventController.Controller.SelectLocation();
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x483b3ac
        private void AttachMapPoint(GlobalMapLocationViewDescription mapLocationViewDescription, GlobalMapLocationDescription mapLocationDescription)
        {
            IEither<Unit, string> eventOptional = mapLocationViewDescription.Event.AsOptional();
            if (eventOptional.IsRight)
            {
                IGlobalMapEvent globalMapEvent = _globalMapMovement.Events[eventOptional.AsRight];
                if (globalMapEvent.MapLocation == mapLocationDescription && globalMapEvent.IsVisible)
                {
                    SpawnEvent(mapLocationDescription);
                }
                return;
            }
            if (!mapLocationViewDescription.IsVisible)
            {
                return;
            }
            MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer> controller = new MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer>(this, mapLocationDescription, _locationPointsContainer, _globalMapPointContainers);
            controller.Activate();
            _locationPointControllers.Add(mapLocationDescription.Id, controller);
            if (!string.IsNullOrEmpty(mapLocationViewDescription.TutorialPointContentId))
            {
                TutorialPointController tutorialPointController = new TutorialPointController(_manager, controller.Container.TutorialPointContainer, mapLocationViewDescription.TutorialPointContentId);
                tutorialPointController.Init();
                _tutorialPointControllers.Add(tutorialPointController);
            }
        }

        // PORTED_RVA: 0x483bad8
        private void OnEventSpawned(GlobalMapMovement globalMapMovement, IGlobalMapEvent eventModel)
        {
            SpawnEvent(eventModel.MapLocation);
        }

        // PORTED_RVA: 0x483b8fc
        private void SpawnEvent(GlobalMapLocationDescription mapLocationDescription)
        {
            if (_eventPointControllers.ContainsKey(mapLocationDescription.Id))
            {
                FreeEvent(mapLocationDescription.Id);
            }
            MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer> controller = new MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer>(this, mapLocationDescription, _locationPointsContainer, _globalMapPointContainers);
            controller.Activate();
            controller.Controller.EventModel.Ended += OnEventEnded;
            _eventPointControllers.Add(mapLocationDescription.Id, controller);
        }

        // PORTED_RVA: 0x66d0ce0
        T IPointProvider.CreatePointController<T>(string type, GlobalMapLocationDescription mapLocation, IGlobalMapPointContainer pointContainer)
        {
            return (T)FactoryManager.Factory.Build<GlobalMapPointController>(type, _manager, _globalMapUiController, _player, _playerModelView, mapLocation, pointContainer);
        }

        // PORTED_RVA: 0x483bce4
        private void OnEventEnded(IGlobalMapEvent eventModel, GlobalMapLocationDescription mapLocation)
        {
            FreeEvent(mapLocation.Id);
        }

        // PORTED_RVA: 0x483bb88
        private void FreeEvent(string mapLocationId)
        {
            if (_eventPointControllers.Remove(mapLocationId, out MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer> controller))
            {
                controller.Controller.EventModel.Ended -= OnEventEnded;
                controller.Deactivate();
            }
        }

        // PORTED_RVA: 0x483bcf8
        public void Detach()
        {
            _globalMapMovement.EventSpawned -= OnEventSpawned;
            foreach (TutorialPointController tutorialController in _tutorialPointControllers)
            {
                tutorialController.Dispose();
            }
            _tutorialPointControllers.Clear();
            foreach (MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer> locationController in _locationPointControllers.Values)
            {
                locationController.Deactivate();
            }
            _locationPointControllers.Clear();
            foreach (MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer> eventController in _eventPointControllers.Values)
            {
                eventController.Controller.EventModel.Ended -= OnEventEnded;
                eventController.Deactivate();
            }
            _eventPointControllers.Clear();
            _regionalEncounterBossPointsController.Deactivate();
        }
    }
}
