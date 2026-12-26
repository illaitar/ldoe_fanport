// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.GlobalMapRegionalEncounterBossPointsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.MapUI.Pointers;
using Assets.Core.Game.GlobalMap.Models;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class GlobalMapRegionalEncounterBossPointsController : BaseCoreController
    {
        private readonly GlobalMapPointsController.IPointProvider _provider;
        private readonly IReadOnlyDictionary<string, GlobalMapLocationDescription> _locations;
        private readonly RegionalEncountersModelProvider _regionalEncountersModelProvider;
        private readonly MapPointersController _mapPointersController;
        private readonly Dictionary<string, RegionalMapPointerController> _regionalMapPointers;
        private readonly Dictionary<RegionalEncountersModel, ValueTuple<float, RegionalMapPointerController>> _nearestEncounterMapPointers;
        private readonly Dictionary<string, Queue<CachedPointerController>> _eventPointersPool;

        // PORTED_RVA: 0x5e1b8fc
        public GlobalMapRegionalEncounterBossPointsController(GlobalMapPointsController.IPointProvider provider)
        {
            _provider = provider;
            _locations = _provider.GameManager.Player.GlobalMapMovement.GlobalMapDescription.Locations;
            _regionalEncountersModelProvider = _provider.GameManager.Player.RegionalEncountersModelProvider;
            _mapPointersController = _provider.GlobalMapUiController.Container.MapPointersController;
            _regionalMapPointers = new Dictionary<string, RegionalMapPointerController>();
            _nearestEncounterMapPointers = new Dictionary<RegionalEncountersModel, ValueTuple<float, RegionalMapPointerController>>();
            _eventPointersPool = new Dictionary<string, Queue<CachedPointerController>>();
        }

        // PORTED_RVA: 0x5e1bbe4
        protected override void OnActivate()
        {
            UpdatePointers();
        }

        // PORTED_RVA: 0x5e1c00c
        public void Update()
        {
            UpdatePointers();
        }

        // PORTED_RVA: 0x5e1bbe8
        // PORTED_RVA: 0x5e1c4a8
        // PORTED_RVA: 0x5e1c59c
        // PORTED_RVA: 0x5e1c644
        private void UpdatePointers()
        {
            foreach (RegionalEncountersModelProvider.LocationUsedInfo info in _regionalEncountersModelProvider.UpdateLocationUsedInfos())
            {
                bool isAttached = _regionalMapPointers.ContainsKey(info.LocationId);
                if (!isAttached && info.Used)
                {
                    TryAttachPointer(info.LocationId, info.HasBoss);
                }
                else if (isAttached && !info.Used)
                {
                    TryDetachPointer(info.LocationId);
                }
                else if (isAttached && info.Used)
                {
                    if (IsAttachedPointOutdated(info.LocationId, out GlobalMapPointController currentPointController))
                    {
                        _regionalMapPointers[info.LocationId].MoveTo(currentPointController);
                    }

                    if (IsAttachedModelOutdated(info.LocationId) || IsAttachedPoolItemIdsOutdated(info.LocationId, info.HasBoss))
                    {
                        TryDetachPointer(info.LocationId);
                        TryAttachPointer(info.LocationId, info.HasBoss);
                    }
                }

                TrySetPointLocationState(
                    info.LocationId,
                    info.Used ? GlobalMapEventPointContainer.LocationState.RegionalEncounter : GlobalMapEventPointContainer.LocationState.Simple);
            }

            RefreshEncountersEventPointers();

            bool IsAttachedModelOutdated(string locationId)
            {
                if (!_regionalEncountersModelProvider.TryGetAvailableModelByLocation(locationId, RegionalEncountersModelProvider.Filter.All, out RegionalEncountersModel model, out string _))
                {
                    return false;
                }

                return _regionalMapPointers[locationId].Model != model;
            }

            bool IsAttachedPointOutdated(string locationId, out GlobalMapPointController currentPointController)
            {
                if (!TryGetPointController(locationId, out currentPointController))
                {
                    return false;
                }

                return _regionalMapPointers[locationId].ParentPointController != currentPointController;
            }

            bool IsAttachedPoolItemIdsOutdated(string locationId, bool hasBoss)
            {
                RegionalMapPointerController pointer = _regionalMapPointers[locationId];
                ValueTuple<string, string> poolItemIds = GetPoolItemIds(pointer.Model, locationId, hasBoss);
                return poolItemIds.Item1 != pointer.MapPointPoolItemId || !poolItemIds.Item2.Equals(pointer.EventPointerPoolItemId);
            }
        }

        // PORTED_RVA: 0x5e1cf10
        private bool TryGetPointController(string locationId, out GlobalMapPointController pointController)
        {
            pointController = null;
            if (_provider.LocationPointControllers.TryGetValue(locationId, out MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer> locationController))
            {
                pointController = locationController.Controller;
            }
            else if (_provider.EventPointControllers.TryGetValue(locationId, out MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer> eventController))
            {
                pointController = eventController.Controller;
            }

            return pointController != null;
        }

        // PORTED_RVA: 0x5e1c6fc
        private void TrySetPointLocationState(string locationId, GlobalMapEventPointContainer.LocationState state)
        {
            if (_provider.LocationPointControllers.TryGetValue(locationId, out MapPointerController<GlobalMapPointController, GlobalMapLocationPointContainer> locationController))
            {
                if (locationController.Container.MapPointContainer != null)
                {
                    locationController.Container.MapPointContainer.SetLocationState(state);
                }
            }
            else if (_provider.EventPointControllers.TryGetValue(locationId, out MapPointerController<GlobalMapEventPointController, IGlobalMapPointContainer> eventController))
            {
                eventController.Controller.SetLocationState(state);
            }
        }

        // PORTED_RVA: 0x5e1c010
        private void TryAttachPointer(string locationId, bool hasBoss)
        {
            _regionalEncountersModelProvider.TryGetAvailableModelByLocation(locationId, RegionalEncountersModelProvider.Filter.All, out RegionalEncountersModel model, out string _);
            if (!TryGetPointController(locationId, out GlobalMapPointController parentPointController))
            {
                return;
            }

            string controllerType = hasBoss ? "regional_boss" : "regional_encounter";
            ValueTuple<string, string> poolItemIds = GetPoolItemIds(model, locationId, hasBoss);
            GlobalMapLocationDescription locationDescription = _locations[locationId];
            bool activeByDefault = model.TryGetBossEncounterByLocation(locationId, out string _);
            if (!_eventPointersPool.TryGetValue(poolItemIds.Item2, out Queue<CachedPointerController> queue))
            {
                queue = new Queue<CachedPointerController>();
                _eventPointersPool.Add(poolItemIds.Item2, queue);
            }

            IEither<string, CachedPointerController> eitherPointer = queue.Count > 0
                ? (IEither<string, CachedPointerController>)new Right<string, CachedPointerController>(queue.Dequeue())
                : new Left<string, CachedPointerController>(poolItemIds.Item2);

            RegionalMapPointerController pointer = new RegionalMapPointerController(
                _provider,
                poolItemIds.Item1,
                controllerType,
                locationDescription,
                model,
                parentPointController,
                _mapPointersController,
                poolItemIds.Item2,
                new ValueTuple<bool, IEither<string, CachedPointerController>>(activeByDefault, eitherPointer));
            pointer.Activate();
            _regionalMapPointers.Add(locationId, pointer);
        }

        // PORTED_RVA: 0x5e1d198
        private static ValueTuple<string, string> GetPoolItemIds(RegionalEncountersModel model, string locationId, bool hasBoss)
        {
            if (hasBoss)
            {
                return new ValueTuple<string, string>(
                    model.Description.BossStage.GlobalMapPointPoolItemId,
                    model.Description.BossStage.GlobalEventPointerPoolItemId);
            }

            return model.Description.EncountersStage.GetPoolItemIds(model.ActiveEncounters.GetValueOrDefault(locationId, string.Empty));
        }

        // PORTED_RVA: 0x5e1c3cc
        private void TryDetachPointer(string locationId)
        {
            if (!_regionalMapPointers.Remove(locationId, out RegionalMapPointerController pointer))
            {
                return;
            }

            pointer.Deactivate();
            _eventPointersPool[pointer.EventPointerPoolItemId].Enqueue(pointer.EventPointer);
        }

        // PORTED_RVA: 0x5e1c9d4
        private void RefreshEncountersEventPointers()
        {
            foreach (ValueTuple<float, RegionalMapPointerController> value in _nearestEncounterMapPointers.Values)
            {
                value.Item2?.EventPointer.SetActive(false);
            }

            _nearestEncounterMapPointers.Clear();
            foreach (KeyValuePair<string, RegionalMapPointerController> pair in _regionalMapPointers)
            {
                pair.Deconstruct(out string locationId, out RegionalMapPointerController pointer);
                RegionalEncountersModel model = pointer.Model;
                if (model.TryGetBossEncounterByLocation(locationId, out string _))
                {
                    continue;
                }

                _nearestEncounterMapPointers.TryAdd(model, new ValueTuple<float, RegionalMapPointerController>(float.MaxValue, null));
                float minSqrDistance = _nearestEncounterMapPointers[model].Item1;
                ValueTuple<bool, float> distanceInfo = pointer.EventPointer.Pointer.GetOutsideScreenSqrDistanceToPoint();
                if (distanceInfo.Item1 && distanceInfo.Item2 < minSqrDistance)
                {
                    _nearestEncounterMapPointers[model] = new ValueTuple<float, RegionalMapPointerController>(distanceInfo.Item2, pointer);
                }
            }

            foreach (ValueTuple<float, RegionalMapPointerController> value in _nearestEncounterMapPointers.Values)
            {
                value.Item2?.EventPointer.SetActive(true);
            }
        }

        // PORTED_RVA: 0x5e1d3ac
        protected override void OnDeactivate()
        {
            foreach (RegionalEncountersModelProvider.LocationUsedInfo info in _regionalEncountersModelProvider.UpdateLocationUsedInfos())
            {
                TryDetachPointer(info.LocationId);
                TrySetPointLocationState(info.LocationId, GlobalMapEventPointContainer.LocationState.Simple);
            }

            foreach (Queue<CachedPointerController> queue in _eventPointersPool.Values)
            {
                foreach (CachedPointerController pointer in queue)
                {
                    _mapPointersController.UnfollowTarget(pointer);
                    _mapPointersController.RemovePriorityEventNearPoint(pointer);
                }
            }

            _eventPointersPool.Clear();
        }
    }
}
