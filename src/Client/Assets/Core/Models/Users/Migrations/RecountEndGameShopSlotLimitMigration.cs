// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RecountEndGameShopSlotLimitMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RecountEndGameShopSlotLimitMigration : Migration
    {
        private readonly string _newSlotId;
        private readonly string _oldSlotId;
        private readonly string _furnitureId;
        private readonly string _keymatStackId;
        private readonly int _maxAvailableItemsCount;

        // PORTED_RVA: 0x600c074
        public RecountEndGameShopSlotLimitMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _newSlotId = node.GetString("new_slot_id", "");
            _oldSlotId = node.GetString("old_slot_id", "");
            _furnitureId = node.GetString("furniture_id", "");
            _keymatStackId = node.GetString("keymat_stack_id", "");
            _maxAvailableItemsCount = node.GetInt("max_available_items_count", 0);
        }

        // PORTED_RVA: 0x600c204
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var playerShopsNode = playerNode.GetOrCreateNode("player_shops");
            var endGameShopNode = playerShopsNode.GetOrCreateNode("end_game_shop");
            var slotsNode = endGameShopNode.GetOrCreateNode("slots");

            if (slotsNode.TryGetValue(_oldSlotId, out var oldSlotObj) && oldSlotObj is IDictionary<string, object> oldSlot)
            {
                slotsNode[_newSlotId] = oldSlot;
                slotsNode.Remove(_oldSlotId);
                return;
            }

            var upgradedFurniture = CountUpgradedFurniture(node);
            var unspentKeymat = CountUnspentKeymat(node);
            var remainingLimit = Math.Max(0, _maxAvailableItemsCount - (unspentKeymat + upgradedFurniture));

            var existingSlot = slotsNode.TryGetNode(_newSlotId);
            var currentLimit = _maxAvailableItemsCount;
            if (existingSlot.Count > 0)
            {
                currentLimit = existingSlot.GetInt("items_available", currentLimit);
            }

            var newSlotNode = slotsNode.GetOrCreateNode(_newSlotId, true);
            newSlotNode["items_available"] = Math.Min(currentLimit, remainingLimit);
        }

        // PORTED_RVA: 0x600c644
        private int CountUpgradedFurniture(IDictionary<string, object> node)
        {
            int count = 0;
            var itemsNode = GetHomeFurnitureItemsNode(node);
            foreach (var itemPair in itemsNode)
            {
                var itemNode = itemsNode.GetNode(itemPair.Key);
                if (itemNode.GetString("description_id", "") == _furnitureId)
                {
                    count++;
                }
            }

            return count;
        }

        // PORTED_RVA: 0x600c978
        private int CountUnspentKeymat(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var characterNode = playerNode.GetOrCreateNode("character");
            var charInventories = characterNode.GetOrCreateNode("inventories");
            int count = CountStackInInventories(charInventories);

            var furnitureItems = GetHomeFurnitureItemsNode(node);
            foreach (var itemPair in furnitureItems)
            {
                var itemNode = furnitureItems.GetNode(itemPair.Key);
                var buildingNode = itemNode.GetOrCreateNode("building");
                var invNode = buildingNode.GetOrCreateNode("inventories");
                count += CountStackInInventories(invNode);
            }

            var shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            var shopItems = shopInboxNode.GetObjectList("items");
            foreach (var shopItemObj in shopItems)
            {
                var shopItemNode = shopItemObj.AsNode();
                if (shopItemNode.GetString("id", "") == _keymatStackId)
                {
                    count += shopItemNode.GetInt("count", 1);
                }
            }

            return count;
        }

        // PORTED_RVA: 0x600d104
        private int CountStackInInventories(IDictionary<string, object> inventoriesNode)
        {
            int count = 0;
            foreach (var invPair in inventoriesNode)
            {
                var invEntry = inventoriesNode.GetNode(invPair.Key);
                var inventoryNode = invEntry.GetOrCreateNode("inventory");
                var cellsNode = inventoryNode.GetOrCreateNode("cells");
                foreach (var cellPair in cellsNode)
                {
                    var cellNode = cellsNode.GetNode(cellPair.Key);
                    if (cellNode.GetString("stack_id", "") == _keymatStackId)
                    {
                        var stackNode = cellNode.GetOrCreateNode("stack");
                        count += stackNode.GetInt("amount", 1);
                    }
                }
            }

            return count;
        }

        // PORTED_RVA: 0x600d014
        private IDictionary<string, object> GetHomeFurnitureItemsNode(IDictionary<string, object> node)
        {
            return node
                .GetOrCreateNode("locations")
                .GetOrCreateNode("home")
                .GetOrCreateNode("builder")
                .GetOrCreateNode("furnitures")
                .GetOrCreateNode("items");
        }
    }
}
