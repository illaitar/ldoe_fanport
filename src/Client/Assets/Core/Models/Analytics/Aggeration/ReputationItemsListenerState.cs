// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.ReputationItemsListenerState
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.StackToResourceConverters;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class ReputationItemsListenerState : ILocationAnalyticsAggregatorState
    {
        private readonly CommonInventoriesContext[] _inventoriesContexts;
        private readonly GameManager _manager;
        private readonly Descriptions<IStackToResourceExchange> _converter;

        // PORTED_RVA: 0x5f57980
        public ReputationItemsListenerState(GameManager manager, string converterId)
        {
            _manager = manager;
            _inventoriesContexts = _manager.Player.References.InventoriesGetters["inventories_for_player_and_bike_and_dog_inventories"].InventoriesGetter.GetInventories(_manager.Player).ToArray();
            _converter = _manager.References.StackToResourceExchanges[converterId];
        }

        // PORTED_RVA: 0x5f57bb4
        public void ArrivedToLocation()
        {
            AttachInventoriesContexts();
        }

        // PORTED_RVA: 0x5f58278
        public void LeftLocation()
        {
            DetachInventoriesContexts();
        }

        // PORTED_RVA: 0x5f57bb8
        private void AttachInventoriesContexts()
        {
            foreach (CommonInventoriesContext context in _inventoriesContexts)
            {
                if (context.Inventories == null)
                {
                    continue;
                }

                context.Inventories.StackAdded += OnStackAdded;
                context.Inventories.StackRemoved += OnStackRemoved;

                foreach (IInventoryCell cell in context.Inventories.Cells)
                {
                    if (cell.Stack != null && _converter.ContainsKey(cell.Stack.GetDescription().Id))
                    {
                        cell.Stack.AmountChanged += OnStackAmountChanged;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5f5827c
        private void DetachInventoriesContexts()
        {
            foreach (CommonInventoriesContext context in _inventoriesContexts)
            {
                if (context.Inventories == null)
                {
                    continue;
                }

                context.Inventories.StackAdded -= OnStackAdded;
                context.Inventories.StackRemoved -= OnStackRemoved;

                foreach (IInventoryCell cell in context.Inventories.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        cell.Stack.AmountChanged -= OnStackAmountChanged;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5f588f4
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            InventoryStackDescription descr = stack.GetDescription();
            if (!_converter.ContainsKey(descr.Id))
            {
                return;
            }

            stack.AmountChanged += OnStackAmountChanged;
            TrackReputationItem(GetItemCost(_converter[descr.Id]) * stack.GetAmount());
        }

        // PORTED_RVA: 0x5f58cf4
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            InventoryStackDescription descr = stack.GetDescription();
            if (!_converter.ContainsKey(descr.Id))
            {
                return;
            }

            stack.AmountChanged -= OnStackAmountChanged;
            TrackReputationItem(-(GetItemCost(_converter[descr.Id]) * stack.GetAmount()));
        }

        // PORTED_RVA: 0x5f58f30
        private void OnStackAmountChanged(IInventoryStack inventoryStack, int oldAmount, int newAmount)
        {
            InventoryStackDescription descr = inventoryStack.GetDescription();
            TrackReputationItem(GetItemCost(_converter[descr.Id]) * (newAmount - oldAmount));
        }

        // PORTED_RVA: 0x5f58b30
        private float GetItemCost(IStackToResourceExchange exchange)
        {
            return (float)exchange.StackCost.GetAmount(_manager.Player, 1);
        }

        // PORTED_RVA: 0x5f58c6c
        private void TrackReputationItem(float value)
        {
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("reputation_item", value);
        }

        // PORTED_RVA: 0x5f59090
        public void Dispose()
        {
            DetachInventoriesContexts();
        }
    }
}
