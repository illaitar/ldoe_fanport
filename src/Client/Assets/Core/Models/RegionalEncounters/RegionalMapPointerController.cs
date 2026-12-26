// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalMapPointerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.MapUI.Pointers;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Extensions;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalMapPointerController : BaseCoreController
    {
        private readonly GlobalMapPointsController.IPointProvider _provider;
        private readonly string _controllerType;
        private readonly GlobalMapLocationDescription _mapLocationDescription;
        private readonly MapPointersController _mapPointersController;
        private readonly ValueTuple<bool, IEither<string, CachedPointerController>> _eventPointer;

        // PORTED_RVA: 0x5e1e2fc
        // PORTED_RVA: 0x5e1e304
        private GlobalMapRegionalEncounterPointController Controller { get; set; }

        // PORTED_RVA: 0x5e1e30c
        // PORTED_RVA: 0x5e1e314
        private CachedGlobalMapPointContainer Container { get; set; }

        // PORTED_RVA: 0x5e1e31c
        // PORTED_RVA: 0x5e1e324
        public CachedPointerController EventPointer { get; private set; }

        // PORTED_RVA: 0x5e1e32c
        public RegionalEncountersModel Model { get; }

        // PORTED_RVA: 0x5e1e334
        public string MapPointPoolItemId { get; }

        // PORTED_RVA: 0x5e1e33c
        public string EventPointerPoolItemId { get; }

        // PORTED_RVA: 0x5e1e344
        // PORTED_RVA: 0x5e1e34c
        public GlobalMapPointController ParentPointController { get; private set; }

        // PORTED_RVA: 0x5e1d2b8
        public RegionalMapPointerController(GlobalMapPointsController.IPointProvider provider, string mapPointPoolItemId, string controllerType, GlobalMapLocationDescription mapLocationDescription, RegionalEncountersModel model, GlobalMapPointController parentPointController, MapPointersController mapPointersController, string eventPointerPoolItemId, ValueTuple<bool, IEither<string, CachedPointerController>> eventPointer)
        {
            _provider = provider;
            MapPointPoolItemId = mapPointPoolItemId;
            _controllerType = controllerType;
            _mapLocationDescription = mapLocationDescription;
            Model = model;
            ParentPointController = parentPointController;
            _mapPointersController = mapPointersController;
            EventPointerPoolItemId = eventPointerPoolItemId;
            _eventPointer = eventPointer;
        }

        // PORTED_RVA: 0x5e1e354
        protected override void OnActivate()
        {
            Container = _provider.GameManager.CacheManager.Take<CachedGlobalMapPointContainer>(CacheType.Object, MapPointPoolItemId);
            Container.ManagerInit(_provider.GameManager);
            Controller = _provider.CreatePointController<GlobalMapRegionalEncounterPointController>(_controllerType, _mapLocationDescription, Container);
            Controller.Setup(Model, ParentPointController);
            Controller.Attach();
            EventPointer = _eventPointer.Item2.IsRight
                ? _eventPointer.Item2.AsRight
                : _mapPointersController.CreateEventPointer(_eventPointer.Item2.AsLeft);
            FollowEventPointer();
            _mapPointersController.AddPriorityEventNearPoint(EventPointer);
        }

        // PORTED_RVA: 0x5e1c540
        public void MoveTo(GlobalMapPointController parentPointController)
        {
            ParentPointController = parentPointController;
            Controller.MoveTo(parentPointController);
            FollowEventPointer();
        }

        // PORTED_RVA: 0x5e1e730
        private void FollowEventPointer()
        {
            EventPointer.Follow(Controller.RootTransform);
            EventPointer.gameObject.SetSafeActive(_eventPointer.Item1);
        }

        // PORTED_RVA: 0x5e1e788
        protected override void OnDeactivate()
        {
            EventPointer.SetActive(true);
            EventPointer.StopFollow();
            _mapPointersController.RemovePriorityEventNearPoint(EventPointer);
            Controller.Detach();
            Container.Dispose();
        }
    }
}
