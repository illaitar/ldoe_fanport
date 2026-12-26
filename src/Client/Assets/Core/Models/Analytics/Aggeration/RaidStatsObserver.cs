// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.RaidStatsObserver
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using ToolUsageDescription = Assets.Core.Manager.RaidStatsAnalyticsDescription.ToolUsageDescription;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public sealed class RaidStatsObserver : ILocationAggregationAnalyticsObserver
    {
        public const string StorageId = "halloween_26_raid_stats_analytics";
        public const string LastRaidIdKeyPrefix = "last_raid_id_";
        public const string ExitCountKeyPrefix = "exit_count_";
        public const string RaidIdKeyPrefix = "raid_id_";
        public const string RaidLocationKeyPrefix = "raid_location_";

        private readonly GameManager _manager;
        private readonly Dictionary<UnlockModel, Action<bool>> _unlockHandlers = new Dictionary<UnlockModel, Action<bool>>();
        private readonly Dictionary<UnlockModel, bool> _unlockStates = new Dictionary<UnlockModel, bool>();
        private readonly HashSet<string> _countedWalls = new HashSet<string>();
        private readonly HashSet<string> _countedObjects = new HashSet<string>();
        private readonly HashSet<IInventoryStack> _observedToolStacks = new HashSet<IInventoryStack>();
        private CommonInventoriesContext[] _toolInventoriesContexts = Array.Empty<CommonInventoriesContext>();
        private LocationModel _observedLocation;
        private string _globalLocationId;
        private bool _isActive;

        private RaidStartAnalyticsDescription StartDescription
        {
            // PORTED_RVA: 0x5f53200
            get => _manager.References.Analytics.RaidStart;
        }

        private RaidStatsAnalyticsDescription StatsDescription
        {
            // PORTED_RVA: 0x5f53230
            get => _manager.References.Analytics.RaidStats;
        }

        // PORTED_RVA: 0x5f53260
        public RaidStatsObserver(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5f53494
        public void ArrivedToLocation()
        {
            if (_isActive)
            {
                return;
            }

            string locationId = _manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id;
            if (string.IsNullOrEmpty(locationId) || !StatsDescription.GlobalMapLocations.Contains(locationId))
            {
                return;
            }

            _globalLocationId = locationId;
            _isActive = true;
            _countedWalls.Clear();
            _countedObjects.Clear();
            AttachToolInventories();
            _manager.LocationsManager.OnLocationChanged += OnLocationChanged;
            OnLocationChanged();
        }

        // PORTED_RVA: 0x5f53cac
        public void LeftLocation()
        {
            if (!_isActive)
            {
                return;
            }

            DetachToolInventories();
            ObserveLocation(null);
            _manager.LocationsManager.OnLocationChanged -= OnLocationChanged;
            _globalLocationId = null;
            _isActive = false;
            _countedWalls.Clear();
        }

        // PORTED_RVA: 0x5f54174
        public void Dispose()
        {
            LeftLocation();
        }

        // PORTED_RVA: 0x5f53c3c
        private void OnLocationChanged()
        {
            LocationModel location = _manager.LocationsManager.Current;
            LocationModel target = null;
            if (RaidStartAnalyticsTrack.IsSupportedLocation(StartDescription, location?.Description.Id))
            {
                StoreRaidInfo(location);
                target = location;
            }

            ObserveLocation(target);
        }

        // PORTED_RVA: 0x5f54178
        private void StoreRaidInfo(LocationModel location)
        {
            PlayerStorageModel storage = _manager.Player.PlayerStorages.GetModel(StorageId);
            storage.PropertiesNode[RaidIdKeyPrefix + _globalLocationId] = location.LifecycleId;
            storage.PropertiesNode[RaidLocationKeyPrefix + _globalLocationId] = location.Description.Id;
            storage.SetChanged();
        }

        // PORTED_RVA: 0x5f54124
        private void ObserveLocation(LocationModel location)
        {
            if (_observedLocation == location)
            {
                return;
            }

            DetachLocation();
            _observedLocation = location;
            AttachLocation();
        }

        // PORTED_RVA: 0x5f54b4c
        private void AttachLocation()
        {
            if (_observedLocation == null)
            {
                return;
            }

            foreach (IGradableBuilding wall in _observedLocation.BuilderModel.Walls.Values)
            {
                wall.BrokenStateChanged += OnWallBrokenStateChanged;
            }

            foreach (IFurnitureBuilding furniture in _observedLocation.BuilderModel.Furnitures.Values)
            {
                AttachFurniture(furniture);
            }

            _observedLocation.DragBoxObjects.Removed += OnDragBoxRemoved;
            _observedLocation.DragBoxObjects.Added += OnDragBoxAdded;
        }

        // PORTED_RVA: 0x5f542a8
        private void DetachLocation()
        {
            if (_observedLocation == null)
            {
                return;
            }

            foreach (IGradableBuilding wall in _observedLocation.BuilderModel.Walls.Values)
            {
                wall.BrokenStateChanged -= OnWallBrokenStateChanged;
            }

            foreach (IFurnitureBuilding furniture in _observedLocation.BuilderModel.Furnitures.Values)
            {
                DetachFurniture(furniture);
            }

            _observedLocation.DragBoxObjects.Removed -= OnDragBoxRemoved;
            _observedLocation.DragBoxObjects.Added -= OnDragBoxAdded;
            _unlockHandlers.Clear();
            _unlockStates.Clear();
        }

        // PORTED_RVA: 0x5f553a8
        private void AttachFurniture(IFurnitureBuilding furniture)
        {
            furniture.BrokenStateChanged += OnFurnitureBrokenStateChanged;
            UnlockModel unlockModel = GetUnlockModel(furniture);
            if (unlockModel == null)
            {
                return;
            }

            Action<bool> handler = Handler;
            _unlockHandlers[unlockModel] = handler;
            _unlockStates[unlockModel] = unlockModel.IsUnlocked;
            unlockModel.OnChanged += handler;

            void Handler(bool isUnlocked)
            {
                OnFurnitureUnlockChanged(furniture, unlockModel, isUnlocked);
            }
        }

        // PORTED_RVA: 0x5f55628
        private void DetachFurniture(IFurnitureBuilding furniture)
        {
            furniture.BrokenStateChanged -= OnFurnitureBrokenStateChanged;
            UnlockModel unlockModel = GetUnlockModel(furniture);
            if (unlockModel == null || !_unlockHandlers.TryGetValue(unlockModel, out Action<bool> handler))
            {
                return;
            }

            unlockModel.OnChanged -= handler;
            _unlockHandlers.Remove(unlockModel);
            _unlockStates.Remove(unlockModel);
        }

        // PORTED_RVA: 0x5f557d4
        private static UnlockModel GetUnlockModel(IFurnitureBuilding furniture)
        {
            if (furniture is IContainerFurnitureBuilding container)
            {
                return container.UnlockModel;
            }

            return furniture.TryGet<UnlockModel>("unlock");
        }

        // PORTED_RVA: 0x5f55930
        private void OnWallBrokenStateChanged(IBuilding building, bool isBroken)
        {
            if (!isBroken || !(building is IGradableBuilding wall))
            {
                return;
            }

            if (!_countedWalls.Add(GetBuildingKey(building)))
            {
                return;
            }

            string wallField = GetWallField(wall);
            if (!string.IsNullOrEmpty(wallField))
            {
                Track(wallField, 1f);
            }

            TrackWallDestroyedByTool(building);
        }

        // PORTED_RVA: 0x5f56128
        private void OnFurnitureBrokenStateChanged(IBuilding building, bool isBroken)
        {
            if (!isBroken || !(building is IFurnitureBuilding furniture))
            {
                return;
            }

            TrackWallFurnitureProgress(furniture);
            TrackFurnitureProgress(furniture);
        }

        // PORTED_RVA: 0x5f561b4
        private void TrackWallFurnitureProgress(IFurnitureBuilding furniture)
        {
            if (!StartDescription.WallFurnitureFieldsById.TryGetValue(furniture.Id, out string field))
            {
                return;
            }

            if (_countedWalls.Add(GetBuildingKey(furniture)))
            {
                Track(field, 1f);
                TrackWallDestroyedByTool(furniture);
            }
        }

        // PORTED_RVA: 0x5f55e54
        private void TrackWallDestroyedByTool(IBuilding building)
        {
            string toolId = building.LastDamageToolId;
            if (string.IsNullOrEmpty(toolId))
            {
                return;
            }

            foreach ((string field, ToolUsageDescription usage) in StatsDescription.ToolUsagesByField)
            {
                if (usage.CountDestroyedWalls && usage.Stacks.Contains(toolId))
                {
                    Track(field, 1f);
                }
            }
        }

        // PORTED_RVA: 0x5f56430
        private void OnFurnitureUnlockChanged(IFurnitureBuilding furniture, UnlockModel unlockModel, bool isUnlocked)
        {
            _unlockStates.TryGetValue(unlockModel, out bool wasUnlocked);
            _unlockStates[unlockModel] = isUnlocked;
            if (!isUnlocked)
            {
                return;
            }

            if (!wasUnlocked)
            {
                TrackUnlockToolUsages(unlockModel);
            }

            TrackFurnitureProgress(furniture);
        }

        // PORTED_RVA: 0x5f562f8
        private void TrackFurnitureProgress(IFurnitureBuilding furniture)
        {
            if (!StartDescription.FurnitureFieldsById.TryGetValue(furniture.Id, out string field))
            {
                return;
            }

            if (_countedObjects.Add(GetBuildingKey(furniture)))
            {
                Track(field, 1f);
            }
        }

        // PORTED_RVA: 0x5f56b88
        private void OnDragBoxRemoved(IndexedCollection<DragBoxObjectModel, DragBoxObjectsContext> collection, DragBoxObjectModel dragBox)
        {
            TrackDragBox(dragBox, 1);
        }

        // PORTED_RVA: 0x5f56c38
        private void OnDragBoxAdded(IndexedCollection<DragBoxObjectModel, DragBoxObjectsContext> collection, DragBoxObjectModel dragBox)
        {
            TrackDragBox(dragBox, -1);
        }

        // PORTED_RVA: 0x5f56b94
        private void TrackDragBox(DragBoxObjectModel dragBox, int value)
        {
            if (StartDescription.DragBoxFieldsById.TryGetValue(dragBox.DragBoxObjectId, out string field))
            {
                Track(field, value);
            }
        }

        // PORTED_RVA: 0x5f564fc
        private void TrackUnlockToolUsages(UnlockModel unlockModel)
        {
            if (unlockModel.UnlockedCount == 0)
            {
                return;
            }

            ILockModel lockModel = unlockModel.GetCurrentLockModel();
            if (!(lockModel.Description is SimpleLockDescription simpleLock))
            {
                return;
            }

            if (!(simpleLock.UnlockPrice is IInventoryStacksPrice price))
            {
                return;
            }

            foreach ((string stackId, IntPrivate amount) in price.Stacks)
            {
                foreach ((string field, ToolUsageDescription usage) in StatsDescription.ToolUsagesByField)
                {
                    if (usage.SpentOnUnlock && usage.Stacks.Contains(stackId))
                    {
                        Track(field, amount.GetValue());
                    }
                }
            }
        }

        // PORTED_RVA: 0x5f53608
        private void AttachToolInventories()
        {
            _toolInventoriesContexts = _manager.References.InventoriesGetters[StatsDescription.InventoriesGetter].InventoriesGetter.GetInventories(_manager.Player).ToArray();

            foreach (CommonInventoriesContext context in _toolInventoriesContexts)
            {
                if (context.Inventories == null)
                {
                    continue;
                }

                context.Inventories.StackAdded += OnToolInventoryStackAdded;
                context.Inventories.StackRemoved += OnToolInventoryStackRemoved;

                foreach (IInventoryStack stack in context.Inventories.Stacks)
                {
                    AttachToolStack(stack);
                }
            }
        }

        // PORTED_RVA: 0x5f53db0
        private void DetachToolInventories()
        {
            foreach (CommonInventoriesContext context in _toolInventoriesContexts)
            {
                if (context.Inventories == null)
                {
                    continue;
                }

                context.Inventories.StackAdded -= OnToolInventoryStackAdded;
                context.Inventories.StackRemoved -= OnToolInventoryStackRemoved;
            }

            _toolInventoriesContexts = Array.Empty<CommonInventoriesContext>();

            foreach (IInventoryStack stack in _observedToolStacks)
            {
                UnsubscribeToolStack(stack);
            }

            _observedToolStacks.Clear();
        }

        // PORTED_RVA: 0x5f57088
        private void OnToolInventoryStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            AttachToolStack(stack);
        }

        // PORTED_RVA: 0x5f57090
        private void OnToolInventoryStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            if (!_observedToolStacks.Remove(stack))
            {
                return;
            }

            UnsubscribeToolStack(stack);
        }

        // PORTED_RVA: 0x5f56c44
        private void AttachToolStack(IInventoryStack stack)
        {
            if (!IsTrackedByInventory(stack.Id) || !_observedToolStacks.Add(stack))
            {
                return;
            }

            stack.AmountChanged += OnToolStackAmountChanged;
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                durabilityStack.DurabilityChanged += OnToolStackDurabilityChanged;
            }
        }

        // PORTED_RVA: 0x5f56eb8
        private void UnsubscribeToolStack(IInventoryStack stack)
        {
            stack.AmountChanged -= OnToolStackAmountChanged;
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                durabilityStack.DurabilityChanged -= OnToolStackDurabilityChanged;
            }
        }

        // PORTED_RVA: 0x5f57324
        private void OnToolStackAmountChanged(IInventoryStack stack, int oldAmount, int newAmount)
        {
            int diff = oldAmount - newAmount;
            if (diff <= 0)
            {
                return;
            }

            foreach ((string field, ToolUsageDescription usage) in StatsDescription.ToolUsagesByField)
            {
                if (usage.TrackedByInventory && !usage.UseDurability && usage.Stacks.Contains(stack.Id))
                {
                    Track(field, diff);
                }
            }
        }

        // PORTED_RVA: 0x5f57638
        private void OnToolStackDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            int diff = oldDurability - newDurability;
            if (diff <= 0)
            {
                return;
            }

            foreach ((string field, ToolUsageDescription usage) in StatsDescription.ToolUsagesByField)
            {
                if (usage.TrackedByInventory && usage.UseDurability && usage.Stacks.Contains(stack.Id))
                {
                    Track(field, (float)diff / usage.DurabilityPrice);
                }
            }
        }

        // PORTED_RVA: 0x5f57104
        private bool IsTrackedByInventory(string stackId)
        {
            foreach (ToolUsageDescription usage in StatsDescription.ToolUsagesByField.Values)
            {
                if (usage.TrackedByInventory && usage.Stacks.Contains(stackId))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5f55db8
        private void Track(string label, float value)
        {
            if (string.IsNullOrEmpty(_globalLocationId))
            {
                return;
            }

            _manager.AnalyticsManager.LocationsAnalyticsAggregatorModel.CustomTrack(_globalLocationId, label, value);
        }

        // PORTED_RVA: 0x5f55a14
        private static string GetBuildingKey(IBuilding building)
        {
            if (!string.IsNullOrEmpty(building.Guid))
            {
                return building.Guid;
            }

            return $"{building.Id}_{building.X}_{building.Y}";
        }

        // PORTED_RVA: 0x5f55cb8
        private static string GetWallField(IGradableBuilding wall)
        {
            int tier = wall.GradeIndex;
            if ((uint)tier < 5u)
            {
                return $"wall_t{tier + 1}";
            }

            return string.Empty;
        }
    }
}
