// PORTED_CLASS: Assets.Core.Models.Users.Migrations.BlackMarketUniqueItemsReplaceMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class BlackMarketUniqueItemsReplaceMigration : Migration
    {
        private struct ReplacingItem
        {
            public string ItemId;
            public int MaxItemCount;
            public string ReplacementResourceId;
            public int ReplacementResourceAmount;
        }

        private readonly string _blackMarketId;
        private readonly HashSet<ReplacingItem> _replacingItems;
        private readonly FurnitureInventoriesMigrationData _migrationData;

        // PORTED_RVA: 0x5fbfae4
        public BlackMarketUniqueItemsReplaceMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _replacingItems = new HashSet<ReplacingItem>();
            _blackMarketId = node.GetString("black_market_id", "");
            string migrationDataKey = node.GetString("migration_data_key", "furniture_inventories");
            _migrationData = context.References.MigrationData.Get<FurnitureInventoriesMigrationData>(migrationDataKey);
            IList<IDictionary<string, object>> itemNodes = node.GetNodeList("replacing_items");
            foreach (IDictionary<string, object> itemNode in itemNodes)
            {
                _replacingItems.Add(new ReplacingItem
                {
                    ItemId = itemNode.GetString("item_id", ""),
                    MaxItemCount = itemNode.GetInt("max_item_count", 0),
                    ReplacementResourceId = itemNode.GetString("replacement_resource_id", ""),
                    ReplacementResourceAmount = itemNode.GetInt("replacement_resource_amount", 0)
                });
            }
        }

        // PORTED_RVA: 0x5fc0018
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> blackMarketNode = node.GetOrCreateNode("player", true)
                .GetOrCreateNode("player_storages", true)
                .GetOrCreateNode("market_dialog", true)
                .GetOrCreateNode(_blackMarketId, true);
            int replacingItemCount = 0;
            foreach (ReplacingItem replacingItem in _replacingItems)
            {
                replacingItemCount = CalculateAndRemoveBuildings(node, replacingItem, replacingItemCount);
                replacingItemCount = CalculateAndRemoveStacks(node, replacingItem, replacingItemCount);
                CompensateItem(node, replacingItem, replacingItemCount);
                AddBlackMarketUniqueItem(blackMarketNode, replacingItem.ItemId, Math.Min(replacingItemCount, replacingItem.MaxItemCount));
            }
        }

        // PORTED_RVA: 0x5fc0318
        private int CalculateAndRemoveBuildings(IDictionary<string, object> node, ReplacingItem replacingItem, int replacingItemCount)
        {
            IDictionary<string, object> builderNode = node.GetOrCreateNode("locations", true)
                .GetOrCreateNode("home", true)
                .GetOrCreateNode("builder", true);
            replacingItemCount = CalculateAndRemoveBuilding(builderNode, "foundaments", replacingItem, replacingItemCount);
            replacingItemCount = CalculateAndRemoveBuilding(builderNode, "walls", replacingItem, replacingItemCount);
            replacingItemCount = CalculateAndRemoveBuilding(builderNode, "furnitures", replacingItem, replacingItemCount);
            return CalculateAndRemoveBuilding(builderNode, "wall_decors", replacingItem, replacingItemCount);
        }

        // PORTED_RVA: 0x5fc0ca8
        private int CalculateAndRemoveBuilding(IDictionary<string, object> builderNode, string buildingsType, ReplacingItem replacingItem, int replacingItemCount)
        {
            IDictionary<string, object> itemsNode = builderNode.GetOrCreateNode(buildingsType, true).GetOrCreateNode("items", true);
            foreach (KeyValuePair<string, object> kvp in itemsNode)
            {
                if (itemsNode.GetNode(kvp.Key).GetString("description_id", "") == replacingItem.ItemId)
                {
                    replacingItemCount++;
                    if (replacingItemCount > replacingItem.MaxItemCount)
                    {
                        itemsNode.GetNode(kvp.Key).Clear();
                    }
                }
            }
            return replacingItemCount;
        }

        // PORTED_RVA: 0x5fc04a8
        private int CalculateAndRemoveStacks(IDictionary<string, object> node, ReplacingItem replacingItem, int replacingItemCount)
        {
            replacingItemCount = CalculateAndRemoveStackInInventory(InventoriesMigrationHelper.GetPlayerInventory(node), replacingItem, replacingItemCount);
            replacingItemCount = CalculateAndRemoveStackInInventory(InventoriesMigrationHelper.GetPlayerEquip(node), replacingItem, replacingItemCount);
            replacingItemCount = CalculateAndRemoveStackInInventories(InventoriesMigrationHelper.GetPlayerInventories(node), replacingItem, replacingItemCount);
            replacingItemCount = CalculateAndRemoveStackInInventories(InventoriesMigrationHelper.GetPlayerTransportInventories(node), replacingItem, replacingItemCount);

            IDictionary<string, object> locationsNode = node.GetOrCreateNode("locations", true);
            foreach (KeyValuePair<string, object> kvp in locationsNode)
            {
                IDictionary<string, object> locationNode = locationsNode.GetNode(kvp.Key);
                replacingItemCount = CalculateAndRemoveStackInInventories(InventoriesMigrationHelper.GetCharactersInventories(locationNode), replacingItem, replacingItemCount);
                replacingItemCount = CalculateAndRemoveStackInInventories(InventoriesMigrationHelper.GetFurnitureInventories(locationNode, _migrationData), replacingItem, replacingItemCount);
                replacingItemCount = CalculateAndRemoveStackInInventories(InventoriesMigrationHelper.GetTransportInventories(locationNode), replacingItem, replacingItemCount);
                replacingItemCount = CalculateAndRemoveStackInInventories(InventoriesMigrationHelper.GetLootObjectsInventories(locationNode), replacingItem, replacingItemCount);
            }

            return CalculateAndRemoveStackInInventories(InventoriesMigrationHelper.GetStashedCharactersInventories(node), replacingItem, replacingItemCount);
        }

        // PORTED_RVA: 0x5fc16f8
        private int CalculateAndRemoveStackInInventories(IEnumerable<IDictionary<string, object>> inventories, ReplacingItem replacingItem, int replacingItemCount)
        {
            foreach (IDictionary<string, object> inventory in inventories)
            {
                replacingItemCount = CalculateAndRemoveStackInInventory(inventory, replacingItem, replacingItemCount);
            }
            return replacingItemCount;
        }

        // PORTED_RVA: 0x5fc10b0
        private int CalculateAndRemoveStackInInventory(IDictionary<string, object> inventoriesNode, ReplacingItem replacingItem, int replacingItemCount)
        {
            foreach (KeyValuePair<string, object> invKvp in inventoriesNode)
            {
                IDictionary<string, object> cellsNode = inventoriesNode.GetNode(invKvp.Key)
                    .GetOrCreateNode("inventory", true)
                    .GetOrCreateNode("cells", true);
                foreach (KeyValuePair<string, object> cellKvp in cellsNode)
                {
                    IDictionary<string, object> cellNode = cellsNode.GetNode(cellKvp.Key);
                    if (replacingItem.ItemId == cellNode.GetString("stack_id", ""))
                    {
                        replacingItemCount++;
                        if (replacingItemCount > replacingItem.MaxItemCount)
                        {
                            cellNode.Clear();
                        }
                    }
                }
            }
            return replacingItemCount;
        }

        // PORTED_RVA: 0x5fc0938
        private void CompensateItem(IDictionary<string, object> node, ReplacingItem replacingItem, int replacingItemCount)
        {
            if (replacingItemCount <= replacingItem.MaxItemCount)
            {
                return;
            }
            IDictionary<string, object> resourceNode = node.TryGetNode("player")
                .GetNode("resources")
                .GetOrCreateNode(replacingItem.ReplacementResourceId, true);
            int amount = resourceNode.GetInt("amount", 0);
            resourceNode["amount"] = amount + replacingItem.ReplacementResourceAmount * (replacingItemCount - replacingItem.MaxItemCount);
        }

        // PORTED_RVA: 0x5fc0ab4
        private static void AddBlackMarketUniqueItem(IDictionary<string, object> blackMarketNode, string itemId, int itemAmount)
        {
            IDictionary<string, object> uniqueItemsNode = blackMarketNode.GetOrCreateNode("unique_items", true);
            if (uniqueItemsNode.ContainsKey(itemId))
            {
                itemAmount += uniqueItemsNode.GetInt(itemId, 0);
            }
            uniqueItemsNode[itemId] = itemAmount;
            blackMarketNode["unique_items"] = uniqueItemsNode;
        }
    }
}
