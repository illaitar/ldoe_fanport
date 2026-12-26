// PORTED_CLASS: Assets.Core.Models.Users.Migrations.BlackMarketUniqueItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class BlackMarketUniqueItemsMigration : Migration
    {
        private struct ItemsByState
        {
            public string PoolKey;
            public int ItemStateIndex;
            public string ItemId;
        }

        private readonly string _blackMarketId;
        private readonly Dictionary<string, string> _itemsByBoolFlag;
        private readonly List<ItemsByState> _itemsByState;
        private readonly List<string> _findAndRewriteItems;
        private readonly FurnitureInventoriesMigrationData _migrationData;

        // PORTED_RVA: 0x5fbd0d8
        public BlackMarketUniqueItemsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _itemsByState = new List<ItemsByState>();
            _blackMarketId = node.GetString("black_market_id", "");
            _itemsByBoolFlag = node.GetDictionaryStringString("items_by_bool_flag");
            IList<IDictionary<string, object>> stateNodes = node.GetNodeList("items_by_state");
            foreach (IDictionary<string, object> stateNode in stateNodes)
            {
                _itemsByState.Add(new ItemsByState
                {
                    PoolKey = stateNode.GetString("pool_key", ""),
                    ItemStateIndex = stateNode.GetInt("item_state_index", 0),
                    ItemId = stateNode.GetString("item_id", "")
                });
            }
            _findAndRewriteItems = node.GetStringList("find_and_rewrite_items");
            string migrationDataKey = node.GetString("migration_data_key", "furniture_inventories");
            _migrationData = context.References.MigrationData.Get<FurnitureInventoriesMigrationData>(migrationDataKey);
        }

        // PORTED_RVA: 0x5fbd6c4
        public override void Migrate(IDictionary<string, object> node)
        {
            List<string> itemIds = new List<string>();
            IDictionary<string, object> blackMarketNode = node.TryGetNode("player")
                .GetOrCreateNode("player_storages", true)
                .GetOrCreateNode("market_dialog", true)
                .GetOrCreateNode(_blackMarketId, true);
            if (blackMarketNode == EmptyRaw.Default)
            {
                return;
            }

            HashSet<string> boolFlags = node.GetNode("player").GetHashSetString("bool_flags");
            itemIds.AddRange(_itemsByBoolFlag.Values.Where(item => boolFlags.Contains(item)));
            IDictionary<string, object> poolsNode = blackMarketNode.GetOrCreateNode("pools");
            itemIds.AddRange(GetItemsByStates(poolsNode, _itemsByState));
            if (itemIds.Count > 0)
            {
                AddUniqueItems(blackMarketNode, itemIds);
            }
            foreach ((string itemId, int count) in GetItemsBySearchInInventories(node, _migrationData, _findAndRewriteItems))
            {
                RewriteUniqueItem(blackMarketNode, itemId, count);
            }
        }

        // PORTED_RVA: 0x5fbdc54
        private static IEnumerable<string> GetItemsByStates(IDictionary<string, object> poolNode, List<ItemsByState> itemsByState)
        {
            foreach (ItemsByState item in itemsByState)
            {
                List<int> states = poolNode.GetOrCreateNode(item.PoolKey).GetIntList("states");
                if (states[item.ItemStateIndex] == 2)
                {
                    yield return item.ItemId;
                }
            }
        }

        // PORTED_RVA: 0x5fbdffc
        private static IEnumerable<(string, int)> GetItemsBySearchInInventories(IDictionary<string, object> node, FurnitureInventoriesMigrationData migrationData, List<string> itemsBySearchInInventories)
        {
            foreach (string itemId in itemsBySearchInInventories)
            {
                int count = FindItemInInventories(node, migrationData, itemId);
                if (count > 0)
                {
                    yield return (itemId, count);
                }
            }
        }

        // PORTED_RVA: 0x5fbe28c
        private static int FindItemInInventories(IDictionary<string, object> node, FurnitureInventoriesMigrationData migrationData, string itemId)
        {
            return CalculateBuildings(node, itemId) + CalculateStacks(node, migrationData, itemId);
        }

        // PORTED_RVA: 0x5fbe2d4
        private static int CalculateBuildings(IDictionary<string, object> node, string itemId)
        {
            IDictionary<string, object> builderNode = node.GetOrCreateNode("locations", true)
                .GetOrCreateNode("home", true)
                .GetOrCreateNode("builder", true);
            return CalculateBuilding(builderNode, "foundaments", itemId)
                + CalculateBuilding(builderNode, "walls", itemId)
                + CalculateBuilding(builderNode, "furnitures", itemId)
                + CalculateBuilding(builderNode, "wall_decors", itemId);
        }

        // PORTED_RVA: 0x5fbe838
        private static int CalculateBuilding(IDictionary<string, object> builderNode, string buildingsType, string itemId)
        {
            IDictionary<string, object> itemsNode = builderNode.GetOrCreateNode(buildingsType, true).GetOrCreateNode("items", true);
            return itemsNode.Select(nodePair => itemsNode.GetNode(nodePair.Key).GetString("description_id", ""))
                .Count(buildingId => buildingId == itemId);
        }

        // PORTED_RVA: 0x5fbe43c
        private static int CalculateStacks(IDictionary<string, object> node, FurnitureInventoriesMigrationData migrationData, string itemId)
        {
            int count = 0;
            count += CalculateStackInInventory(InventoriesMigrationHelper.GetPlayerInventory(node), itemId);
            count += CalculateStackInInventory(InventoriesMigrationHelper.GetPlayerEquip(node), itemId);
            count += CalculateStackInInventories(InventoriesMigrationHelper.GetPlayerInventories(node), itemId);
            count += CalculateStackInInventories(InventoriesMigrationHelper.GetPlayerTransportInventories(node), itemId);

            IDictionary<string, object> locationsNode = node.GetOrCreateNode("locations", true);
            foreach (KeyValuePair<string, object> kvp in locationsNode)
            {
                IDictionary<string, object> locationNode = locationsNode.GetNode(kvp.Key);
                count += CalculateStackInInventories(InventoriesMigrationHelper.GetCharactersInventories(locationNode), itemId);
                count += CalculateStackInInventories(InventoriesMigrationHelper.GetFurnitureInventories(locationNode, migrationData), itemId);
                count += CalculateStackInInventories(InventoriesMigrationHelper.GetTransportInventories(locationNode), itemId);
                count += CalculateStackInInventories(InventoriesMigrationHelper.GetLootObjectsInventories(locationNode), itemId);
            }

            count += CalculateStackInInventories(InventoriesMigrationHelper.GetStashedCharactersInventories(node), itemId);
            return count;
        }

        // PORTED_RVA: 0x5fbefb4
        private static int CalculateStackInInventories(IEnumerable<IDictionary<string, object>> inventories, string itemId)
        {
            int count = 0;
            foreach (IDictionary<string, object> inventory in inventories)
            {
                count += CalculateStackInInventory(inventory, itemId);
            }
            return count;
        }

        // PORTED_RVA: 0x5fbe9f8
        private static int CalculateStackInInventory(IDictionary<string, object> inventoriesNode, string itemId)
        {
            int count = 0;
            foreach (KeyValuePair<string, object> invKvp in inventoriesNode)
            {
                IDictionary<string, object> cellsNode = inventoriesNode.GetNode(invKvp.Key)
                    .GetOrCreateNode("inventory", true)
                    .GetOrCreateNode("cells", true);
                foreach (KeyValuePair<string, object> cellKvp in cellsNode)
                {
                    if (cellsNode.GetNode(cellKvp.Key).GetString("stack_id", "") == itemId)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        // PORTED_RVA: 0x5fbdcf0
        private static void AddUniqueItems(IDictionary<string, object> blackMarketNode, List<string> itemIds)
        {
            IDictionary<string, object> uniqueItemsNode = blackMarketNode.GetOrCreateNode("unique_items");
            foreach (string itemId in itemIds)
            {
                int current = uniqueItemsNode.ContainsKey(itemId) ? uniqueItemsNode.GetInt(itemId, 0) : 0;
                uniqueItemsNode[itemId] = current + 1;
            }
            blackMarketNode["unique_items"] = uniqueItemsNode;
        }

        // PORTED_RVA: 0x5fbe0ac
        private static void RewriteUniqueItem(IDictionary<string, object> blackMarketNode, string itemId, int findedItemCount)
        {
            IDictionary<string, object> uniqueItemsNode = blackMarketNode.GetOrCreateNode("unique_items");
            uniqueItemsNode[itemId] = findedItemCount;
            blackMarketNode["unique_items"] = uniqueItemsNode;
        }
    }
}
