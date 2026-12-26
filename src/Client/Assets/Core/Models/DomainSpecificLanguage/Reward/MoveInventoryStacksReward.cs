// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.MoveInventoryStacksReward
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerInventories;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class MoveInventoryStacksReward : Reward
    {
        private readonly string _inventoryFrom;
        private readonly string _inventoryTo;
        private readonly bool _isInventoryFromPlayerInventory;
        private readonly bool _isInventoryToPlayerInventory;
        private readonly bool _considerCost;
        private readonly List<string> _tags;
        private readonly HashSet<string> _onlyStacksWithOneOfTags;

        // PORTED_RVA: 0x4704770
        public MoveInventoryStacksReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventoryFrom = descrNode.GetString("inventory_from", "");
            _isInventoryFromPlayerInventory = descrNode.GetBool("is_inventory_from_player_inventory", true);
            _inventoryTo = descrNode.GetString("inventory_to", "");
            _isInventoryToPlayerInventory = descrNode.GetBool("is_inventory_to_player_inventory", true);
            _considerCost = descrNode.GetBool("consider_cost", true);
            _tags = descrNode.GetStringList("tags");
            _onlyStacksWithOneOfTags = descrNode.GetHashSetString("only_stacks_with_one_of_tags");
        }

        // PORTED_RVA: 0x4704944
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories fromInventories = GetInventories(entity, _inventoryFrom, _isInventoryFromPlayerInventory);
            IInventories toInventories = GetInventories(entity, _inventoryTo, _isInventoryToPlayerInventory);
            foreach (IInventory inventory in fromInventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && CheckTag(cell) && CheckStackTag(cell.Stack) && AddToInventory(toInventories, cell.Stack))
                    {
                        cell.Clear();
                    }
                }
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4704ee4
        private IInventories GetInventories(IEntity entity, string inventoryName, bool isPlayerInventory)
        {
            return isPlayerInventory
                ? entity.Get<PlayerInventoriesModel>("player_inventories").Get(inventoryName)
                : entity.Get<CharacterModel>("character").Get<IInventories>(inventoryName);
        }

        // PORTED_RVA: 0x470530c
        private bool AddToInventory(IInventories inventories, IInventoryStack stack)
        {
            if (!HaveEmptyCell(inventories) && !inventories.CanPlaceAll(stack))
            {
                if (!_considerCost)
                {
                    return false;
                }

                IInventoryStack leastCostStack = FindLeastCostStack(inventories);
                if (GetInventoryCost(stack) <= GetInventoryCost(leastCostStack))
                {
                    return false;
                }

                inventories.RemoveStack(leastCostStack);
            }

            inventories.Add(stack);
            return true;
        }

        // PORTED_RVA: 0x4705d0c
        private float GetInventoryCost(IInventoryStack stack)
        {
            if (stack.AdditionalData.TryGetValue("inventory_cost", out object value))
            {
                return Convert.ToSingle(value, CultureInfo.InvariantCulture);
            }

            return 0f;
        }

        // PORTED_RVA: 0x4705520
        private bool HaveEmptyCell(IInventories inventories)
        {
            return inventories.InventoryParts.SelectMany(inventory => inventory.Cells).Any(cell => cell.IsEmpty());
        }

        // PORTED_RVA: 0x470575c
        private IInventoryStack FindLeastCostStack(IInventories inventories)
        {
            IInventoryStack leastCostStack = inventories.InventoryParts.GetFirst().Cells.GetFirst().Stack;
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (GetInventoryCost(cell.Stack) < GetInventoryCost(leastCostStack))
                    {
                        leastCostStack = cell.Stack;
                    }
                }
            }

            return leastCostStack;
        }

        // PORTED_RVA: 0x47050ac
        private bool CheckTag(IInventoryCell cell)
        {
            if (_tags.Count == 0)
            {
                return true;
            }

            return cell is TagInventoryCell tagCell && _tags.Contains(tagCell.Tag);
        }

        // PORTED_RVA: 0x4705184
        private bool CheckStackTag(IInventoryStack stack)
        {
            if (_onlyStacksWithOneOfTags.Count == 0)
            {
                return true;
            }

            HashSet<string> stackTags = stack.GetDescription().Tags;
            return _onlyStacksWithOneOfTags.Any(tag => stackTags.Contains(tag));
        }
    }
}
