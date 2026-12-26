// PORTED_CLASS: Assets.Core.Models.QuestsNew.GameEventHandlers.TransportInventoryGameEventHandlerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.QuestsNew.GameEventHandlers
{
    public sealed class TransportInventoryGameEventHandlerDescription : TaskGameEventHandlerDescription
    {
        private readonly IAmount _incrementAmount;
        private readonly HashSet<string> _transportId;
        private readonly HashSet<string> _possibleDragBoxSlotItems;
        private readonly HashSet<string> _possibleModuleSlotItems;
        private readonly HashSet<string> _possibleInventoryItems;
        private readonly bool _partialMatch;

        // PORTED_RVA: 0x5c7de8c
        public TransportInventoryGameEventHandlerDescription(IDictionary<string, object> initNode)
            : base(initNode)
        {
            _incrementAmount = BuildTypedDescription<IAmount>(initNode.GetValue("increment_amount", 0));
            _transportId = initNode.GetHashSetString("transport_id");
            _partialMatch = initNode.GetBool("partial_match", false);
            IDictionary<string, object> possibleItems = initNode.GetNode("possible_items");
            _possibleDragBoxSlotItems = possibleItems.GetHashSetString("drag_box");
            _possibleModuleSlotItems = possibleItems.GetHashSetString("module");
            _possibleInventoryItems = possibleItems.GetHashSetString("inventory");
        }

        // PORTED_RVA: 0x5c7e0f4
        public override void Execute(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            double value = _incrementAmount.Generate(player, arguments);
            taskModel.IncrementTaskCounter((int)value, taskModel.Description.ForceIncrement);
        }

        // PORTED_RVA: 0x5c7e260
        public override bool CheckParameters(IGameEventData data)
        {
            if (data is TransportInventoryEventData eventData &&
                _transportId.Contains(eventData.TransportId) &&
                CheckInventory(_possibleDragBoxSlotItems, eventData.DragBoxStackId) &&
                CheckInventory(_possibleModuleSlotItems, eventData.ModuleStackId))
            {
                return CheckInventory(_possibleInventoryItems, eventData.InventoryItems);
            }

            return false;
        }

        // PORTED_RVA: 0x5c7e32c
        private bool CheckInventory(HashSet<string> possibleItems, HashSet<string> items)
        {
            if (possibleItems.Count == 0)
            {
                return true;
            }

            if (items == null)
            {
                return false;
            }

            if (_partialMatch)
            {
                return possibleItems.Overlaps(items);
            }

            return possibleItems.IsSubsetOf(items);
        }
    }
}
