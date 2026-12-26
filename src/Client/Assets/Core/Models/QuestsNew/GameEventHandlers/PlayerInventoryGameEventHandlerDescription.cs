// PORTED_CLASS: Assets.Core.Models.QuestsNew.GameEventHandlers.PlayerInventoryGameEventHandlerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.QuestsNew.GameEventHandlers
{
    public sealed class PlayerInventoryGameEventHandlerDescription : TaskGameEventHandlerDescription
    {
        private readonly IAmount _incrementAmount;
        private readonly HashSet<string> _requiredItems;
        private readonly Dictionary<string, int> _requiredItemsAmounts;
        private readonly bool _partialMatch;

        // PORTED_RVA: 0x5c7d028
        public PlayerInventoryGameEventHandlerDescription(IDictionary<string, object> initNode)
            : base(initNode)
        {
            _incrementAmount = BuildTypedDescription<IAmount>(initNode.GetValue("increment_amount", 0));
            _requiredItems = initNode.GetHashSetString("required_items");
            _requiredItemsAmounts = CreateRequiredItemsAmounts(initNode, _requiredItems);
            _partialMatch = initNode.GetBool("partial_match", false);
        }

        // PORTED_RVA: 0x5c7d1e0
        private static Dictionary<string, int> CreateRequiredItemsAmounts(IDictionary<string, object> initNode, HashSet<string> requiredItems)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            foreach (string item in requiredItems)
            {
                result[item] = 1;
            }

            IDictionary<string, object> amountsNode = initNode.TryGetNode("required_items_amounts");
            if (amountsNode != null)
            {
                foreach (KeyValuePair<string, object> kv in amountsNode)
                {
                    result[kv.Key] = amountsNode.GetInt(kv.Key, 1);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5c7d654
        public override void Execute(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            double value = _incrementAmount.Generate(player, arguments);
            taskModel.IncrementTaskCounter((int)value, taskModel.Description.ForceIncrement);
        }

        // PORTED_RVA: 0x5c7d7c0
        public override bool CheckParameters(IGameEventData data)
        {
            if (data is PlayerInventoryEventData eventData)
            {
                return CheckInventories(eventData.Inventories);
            }

            return false;
        }

        // PORTED_RVA: 0x5c7d830
        private bool CheckInventories(IInventories inventories)
        {
            if (!HasRequiredItems())
            {
                return true;
            }

            if (inventories == null)
            {
                return false;
            }

            foreach (KeyValuePair<string, int> kv in _requiredItemsAmounts)
            {
                bool enough = inventories.GetStackAmount(kv.Key) >= kv.Value;
                if (_partialMatch)
                {
                    if (enough)
                    {
                        return true;
                    }
                }
                else
                {
                    if (!enough)
                    {
                        return false;
                    }
                }
            }

            return !_partialMatch;
        }

        // PORTED_RVA: 0x5c7da64
        public override bool TryExecuteByCurrentState(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            if (HasRequiredItems() && CheckInventories(player.Character?.Inventories))
            {
                Execute(taskModel, player, arguments);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5c7db6c
        private bool HasRequiredItems()
        {
            return _requiredItems.Count > 0 || _requiredItemsAmounts.Count > 0;
        }
    }
}
