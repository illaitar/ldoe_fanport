// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.SyncStacksSynchronizer
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.SyncSynchronization.Description;
using Assets.Core.Models.InventoryModels.SyncSynchronization.InventoryStackPresenters;
using Extensions;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Resource;
using Models.Model.HybridStorageModel;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization
{
    public class SyncStacksSynchronizer
    {
        private readonly EntityContext _context;
        private readonly SyncSynchronizationDescription _syncDescription;

        // PORTED_RVA: 0x5d68534
        public SyncStacksSynchronizer(ISyncSynchronizerContext synchronizerContext)
        {
            _context = synchronizerContext.Context;
            _syncDescription = synchronizerContext.SyncSynchronizationDescription;
        }

        // PORTED_RVA: 0x5d6865c
        public bool Synchronize()
        {
            Dictionary<string, (List<IInventoryStackPresenter>, int)> clientStacks = GetAllStacksCategorized(_syncDescription.CheckStack);
            bool result = true;
            foreach (string stackId in _syncDescription.SyncStacksToSynchronize)
            {
                result &= SyncStackBySyncResources(stackId, clientStacks);
            }
            foreach (InventoryStackToSyncStashAssociation association in _syncDescription.InventoryStackToSyncStashAssociations)
            {
                result &= SyncStackBySyncStash(association, clientStacks);
            }
            Dictionary<string, (List<IInventoryStackPresenter>, int)> droneStacks = GetAllStacksCategorized(_syncDescription.CheckDroneStack);
            return result & SyncDrone(_syncDescription.DroneSynchronizeDescription.InventoriesToPut, droneStacks);
        }

        // PORTED_RVA: 0x5d69660
        private bool SyncStackBySyncStash(InventoryStackToSyncStashAssociation stackAssociation, Dictionary<string, (List<IInventoryStackPresenter>, int)> clientStacks)
        {
            HybridStorageModel stash = _context.SyncModels.UserEntities.UserEntity.PrimitiveBuilderModel.GetProperty<HybridStorageModel>("stash").Item2;
            if (!stash.TryGetProperty(stackAssociation.SyncStashId, out IntProperty syncProperty) || syncProperty.Value == 0)
            {
                RemoveAllStacks(stackAssociation.StackId, clientStacks);
                return true;
            }
            if (!clientStacks.TryGetValue(stackAssociation.StackId, out (List<IInventoryStackPresenter>, int) clientEntry))
            {
                clientEntry = (new List<IInventoryStackPresenter>(0), 0);
                clientStacks[stackAssociation.StackId] = clientEntry;
            }
            int diff = syncProperty.Value - clientEntry.Item2;
            if (diff == 0)
            {
                return true;
            }
            if (diff > 0)
            {
                return AddStack(stackAssociation.StackId, diff, BuildStack, GetInventoriesToPutStacks());
            }
            ReduceStack(stackAssociation.StackId, -diff, clientStacks);
            return true;
        }

        // PORTED_RVA: 0x5d69248
        private bool SyncStackBySyncResources(string stackId, Dictionary<string, (List<IInventoryStackPresenter>, int)> clientStacks)
        {
            if (!_context.SyncModels.UserModel.Resources.TryGetValue(stackId, out IResource syncResource) || syncResource.Amount == 0)
            {
                RemoveAllStacks(stackId, clientStacks);
                return true;
            }
            if (!clientStacks.TryGetValue(stackId, out (List<IInventoryStackPresenter>, int) clientEntry))
            {
                clientEntry = (new List<IInventoryStackPresenter>(0), 0);
                clientStacks[stackId] = clientEntry;
            }
            int diff = (int)syncResource.Amount - clientEntry.Item2;
            if (diff == 0)
            {
                return true;
            }
            if (diff > 0)
            {
                return AddStack(stackId, diff, BuildStack, GetInventoriesToPutStacks());
            }
            ReduceStack(stackId, -diff, clientStacks);
            return true;
        }

        // PORTED_RVA: 0x5d69a28
        private bool SyncDrone(HashSet<string> inventoriesToPut, Dictionary<string, (List<IInventoryStackPresenter>, int)> clientStacks)
        {
            if (!_context.SyncModels.UserEntities.UserEntity.Drone.DroneCollection.DroneExists())
            {
                RemoveAllStacks(_context.References.DronesDescription.Drones.First().Value.DroneStack, clientStacks);
                return true;
            }
            string droneStack = _context.Player.Drone.CurrentPlayerDroneDescription.DroneStack;
            if (!clientStacks.TryGetValue(droneStack, out (List<IInventoryStackPresenter>, int) entry) || entry.Item2 != 1)
            {
                RemoveAllStacks(droneStack, clientStacks);
                return AddStack(
                    droneStack,
                    1,
                    BuildDroneStack,
                    SyncSynchronizerHelper.GetPlayerInventories(_context, inventoriesToPut.Contains),
                    false);
            }
            WeaponInventoryStack weaponStack = entry.Item1.First().GetStack<WeaponInventoryStack>();
            _context.Player.Drone.UpdateDroneStackSlots(weaponStack, _context.Player.Drone.GetCurrentDrone());
            return true;
        }

        // PORTED_RVA: 0x5d6a868
        private bool ReduceStack(string stackId, int reduceAmount, Dictionary<string, (List<IInventoryStackPresenter>, int)> clientStacks)
        {
            List<IInventoryStackPresenter> list = clientStacks[stackId].Item1;
            while (reduceAmount > 0 && list.Count > 0)
            {
                IInventoryStackPresenter presenter = list.Last();
                int currentAmount = presenter.GetAmount();
                int toRemove = currentAmount < reduceAmount ? currentAmount : reduceAmount;
                _context.AnalyticsManager.CustomRemoveSyncStackAnalytics(stackId, toRemove, presenter.SourceSection, presenter.SourceId);
                presenter.SetAmount(currentAmount - toRemove);
                if (currentAmount <= reduceAmount)
                {
                    presenter.RemoveFromInventory();
                }
                reduceAmount -= toRemove;
                list.RemoveAt(list.Count - 1);
            }
            return true;
        }

        // PORTED_RVA: 0x5d6a304
        private bool AddStack(
            string stackId,
            int addAmount,
            Func<string, int, (IInventoryStack, int)> buildStackFactory,
            IEnumerable<IInventories> inventoriesToPut,
            bool addToInbox = true)
        {
            _context.AnalyticsManager.CustomTrack(true, true, "new_base_sync", "inventory_stack", "added", addAmount, stackId);
            if (addAmount == 0)
            {
                return true;
            }
            while (true)
            {
                (IInventoryStack stack, int rest) = buildStackFactory(stackId, addAmount);
                addAmount = rest;
                bool placed = false;
                foreach (IInventories inventories in inventoriesToPut)
                {
                    if (inventories.Add(stack).Result)
                    {
                        if (addAmount == 0)
                        {
                            return true;
                        }
                        placed = true;
                        break;
                    }
                }
                if (!stack.IsEmpty())
                {
                    addAmount += stack.GetAmount();
                }
                if (!placed)
                {
                    break;
                }
            }
            if (addToInbox && addAmount != 0)
            {
                AddToInbox(stackId, addAmount);
            }
            return true;
        }

        // PORTED_RVA: 0x5d6ac34
        private void AddToInbox(string stackId, int addAmount)
        {
            _context.Player.ShopInbox.Add(stackId, addAmount, _context.Player);
        }

        // PORTED_RVA: 0x5d6ad24
        private static int FillStackToMax(int addAmount, IInventoryStackPresenter stack)
        {
            int currentAmount = stack.GetAmount();
            int maxAmount = stack.GetMaxAmount();
            int available = maxAmount - currentAmount;
            int toAdd = addAmount <= available ? addAmount : available;
            stack.SetAmount(currentAmount + toAdd);
            return addAmount - toAdd;
        }

        // PORTED_RVA: 0x5d6aea8
        private (IInventoryStack, int) BuildStack(string stackId, int addAmount)
        {
            InventoryStackDescription description = _context.References.InventoryStacks[stackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, stackId, description, EmptyRaw.Default);
            int maxAmount = stack.DefaultMaxAmount();
            int amount = addAmount <= maxAmount ? addAmount : maxAmount;
            stack.SetAmount(amount);
            return (stack, addAmount - amount);
        }

        // PORTED_RVA: 0x5d6b188
        private (IInventoryStack, int) BuildDroneStack(string stackId, int addAmount)
        {
            return (_context.Player.Drone.GetPlayerDroneStack(), 1);
        }

        // PORTED_RVA: 0x5d69e94
        private void RemoveAllStacks(string stackId, Dictionary<string, (List<IInventoryStackPresenter>, int)> clientStacks)
        {
            if (!clientStacks.TryGetValue(stackId, out (List<IInventoryStackPresenter>, int) entry))
            {
                return;
            }
            foreach (IInventoryStackPresenter presenter in entry.Item1)
            {
                _context.AnalyticsManager.CustomRemoveSyncStackAnalytics(stackId, presenter.GetAmount(), presenter.SourceSection, presenter.SourceId);
                presenter.SetAmount(0);
                presenter.RemoveFromInventory();
            }
            clientStacks.Remove(stackId);
        }

        // PORTED_RVA: 0x5d68af8
        private Dictionary<string, (List<IInventoryStackPresenter>, int)> GetAllStacksCategorized(Func<string, bool> checkStack)
        {
            IEnumerable<IInventoryStackPresenter> allStacks = SyncSynchronizerHelper.GetEquippedStacks(_context, checkStack)
                .Concat(SyncSynchronizerHelper.GetStacksInLocations(_context, checkStack))
                .Concat(SyncSynchronizerHelper.GetStacksInLocationsWorkbenches(_context, checkStack))
                .Concat(SyncSynchronizerHelper.GetStacksInPlayerInventories(_context, checkStack))
                .Concat(SyncSynchronizerHelper.GetStacksInInbox(_context, checkStack))
                .Concat(SyncSynchronizerHelper.GetStacksInLocationsBuilderCollections(_context, checkStack))
                .Concat(SyncSynchronizerHelper.GetStacksInTransport(_context, checkStack))
                .Concat(SyncSynchronizerHelper.GetStacksInPlayerCollections(_context, checkStack))
                .Concat(SyncSynchronizerHelper.GetStacksInPlayerWorkbenches(_context, checkStack))
                .Concat(SyncSynchronizerHelper.GetStacksInDogsInventories(_context, checkStack));

            Dictionary<string, (List<IInventoryStackPresenter>, int)> result = new Dictionary<string, (List<IInventoryStackPresenter>, int)>();
            foreach (IInventoryStackPresenter presenter in allStacks)
            {
                int amount = presenter.GetAmount();
                if (amount == 0)
                {
                    continue;
                }
                if (!result.TryGetValue(presenter.Id, out (List<IInventoryStackPresenter>, int) entry))
                {
                    entry = (new List<IInventoryStackPresenter>(), 0);
                }
                entry.Item1.Add(presenter);
                result[presenter.Id] = (entry.Item1, entry.Item2 + amount);
            }
            return result;
        }

        // PORTED_RVA: 0x5d6a280
        private IEnumerable<IInventories> GetInventoriesToPutStacks()
        {
            return SyncSynchronizerHelper.GetPlayerInventories(_context, CheckPlayerInventories);
        }

        // PORTED_RVA: 0x5d6b82c
        private bool CheckPlayerInventories(string inventoriesId)
        {
            return _syncDescription.PutPlayerInventoriesId.Contains(inventoriesId);
        }
    }
}
