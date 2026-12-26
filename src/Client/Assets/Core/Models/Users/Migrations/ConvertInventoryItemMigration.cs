// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ConvertInventoryItemMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ConvertInventoryItemMigration : Migration
    {
        private int _itemsCount;
        private readonly HashSet<string> _items;
        private readonly string _replaceInboxItem;
        private readonly float _coefficient;
        private readonly bool _isSingleStack;
        private bool _ignoreNPC;
        private readonly bool _migrateEverywhere;
        private readonly List<(string, int, int, IDictionary<string, object>)> _extraInboxPerItem;
        private readonly ITsNow _tsNow;
        private readonly FurnitureInventoriesMigrationData _migrationReferences;

        // PORTED_RVA: 0x5fdeb58
        public ConvertInventoryItemMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _items = node.GetHashSetString("items");
            _replaceInboxItem = node.GetString("replace_inbox_item", "");
            _coefficient = node.GetFloat("coefficient", 0f);
            _isSingleStack = node.GetBool("is_single_stack", false);
            _ignoreNPC = node.GetBool("ignore_npc", false);
            _migrateEverywhere = node.GetBool("migrate_everywhere", false);
            _extraInboxPerItem = new List<(string, int, int, IDictionary<string, object>)>();
            var extraList = node.GetObjectList("extra_inbox_per_item");
            if (extraList != null)
            {
                foreach (var obj in extraList)
                {
                    if (obj is IDictionary<string, object> extraDict)
                    {
                        _extraInboxPerItem.Add((
                            extraDict.GetString("id", ""),
                            extraDict.GetInt("count", 0),
                            extraDict.GetInt("max_count", 0),
                            extraDict.TryGetNode("additional_fields")));
                    }
                }
            }
            _tsNow = context.TsNow;
            string migrationDataKey = node.GetString("migration_data_key", "furniture_inventories");
            _migrationReferences = context.References.MigrationData.Get<FurnitureInventoriesMigrationData>(migrationDataKey);
        }

        // PORTED_RVA: 0x5fdf238
        public override void Migrate(IDictionary<string, object> node)
        {
            _itemsCount = 0;
            var player = node.GetNode("player");
            var playerInventories = player.GetOrCreateNode("player_inventories");
            foreach (var kvp in playerInventories)
            {
                HandleAlwaysRemoved(playerInventories.GetNode(kvp.Key));
            }
            MigrateTradersInventories(player);
            var transport = player.GetOrCreateNode("transport");
            foreach (var kvp in transport)
            {
                if (kvp.Value is IDictionary<string, object>)
                {
                    MigrateInventories(transport.GetOrCreateNode(kvp.Key).GetOrCreateNode("inventories"));
                }
            }
            var character = player.GetOrCreateNode("character");
            MigrateInventories(character.GetOrCreateNode("inventories"));
            MigrateEquipment(character);
            var locations = node.GetOrCreateNode("locations");
            foreach (var locKvp in locations)
            {
                var locNode = locations.GetNode(locKvp.Key);
                if (!_ignoreNPC)
                {
                    var charItems = locNode.GetOrCreateNode("characters").GetOrCreateNode("items");
                    foreach (var charKvp in charItems)
                    {
                        var charItem = charItems.GetNode(charKvp.Key).GetOrCreateNode("item");
                        HandleAlwaysRemoved(charItem.GetOrCreateNode("inventories"));
                        HandleEquipmentAlwaysRemoved(charItem);
                    }
                }
                bool isHome = locKvp.Key == "home";
                var furnitureItems = locNode.GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
                foreach (var furnKvp in furnitureItems)
                {
                    var furniture = furnitureItems.GetNode(furnKvp.Key);
                    string descriptionId = furniture.GetString("description_id", "");
                    if (_migrationReferences.IsContainer(descriptionId))
                    {
                        HandleAtLocation(furniture.GetOrCreateNode("building").GetOrCreateNode("inventories"), isHome);
                    }
                    else if (_migrationReferences.IsWorkbench(descriptionId))
                    {
                        var workbench = furniture.GetOrCreateNode("building").GetOrCreateNode("workbench");
                        HandleAtLocation(workbench.GetOrCreateNode("input_inventories"), isHome);
                        HandleAtLocation(workbench.GetOrCreateNode("output_inventories"), isHome);
                        HandleAtLocation(workbench.GetOrCreateNode("fuel_inventories"), isHome);
                    }
                }
                var transportItems = locNode.GetOrCreateNode("transports").GetOrCreateNode("items");
                foreach (var trKvp in transportItems)
                {
                    var item = transportItems.GetNode(trKvp.Key).GetOrCreateNode("item");
                    HandleAtLocation(item.GetOrCreateNode("inventories"), isHome);
                    HandleAtLocation(item.GetOrCreateNode("slots"), isHome);
                }
                var lootItems = locNode.GetOrCreateNode("loot_objects").GetOrCreateNode("items");
                foreach (var lootKvp in lootItems)
                {
                    HandleAtLocation(lootItems.GetNode(lootKvp.Key).GetOrCreateNode("item").GetOrCreateNode("inventories"), isHome);
                }
            }
            if (_migrateEverywhere)
            {
                var dogs = player.GetOrCreateNode("dogs");
                foreach (var dogKvp in dogs)
                {
                    var dogChar = dogs.GetNode(dogKvp.Key).GetOrCreateNode("character");
                    HandleAlwaysRemoved(dogChar.GetOrCreateNode("inventories"));
                    HandleEquipmentAlwaysRemoved(dogChar);
                }
                MigrationHelper.ApplyToStashedCharacters(node, HandleStashedCharacter);
            }
            var shopInbox = player.GetOrCreateNode("shop_inbox");
            var shopItems = shopInbox.GetObjectList("items");
            if (_migrateEverywhere)
            {
                ConsumeFromInbox(shopItems);
            }
            double converted = Math.Round(_coefficient * _itemsCount);
            if (_itemsCount > 0)
            {
                AddItems((int)converted, shopItems);
                AddExtraItems(node);
            }
            shopInbox["items"] = shopItems;
        }

        // PORTED_RVA: 0x5fe1d08
        private void AddExtraItems(IDictionary<string, object> node)
        {
            var items = new List<MigrationsInboxItemInfo>();
            foreach (var entry in _extraInboxPerItem)
            {
                int total = _itemsCount * entry.Item2;
                int count = entry.Item3 > 0 && total > entry.Item3 ? entry.Item3 : total;
                if (count > 0)
                {
                    string slots = entry.Item4.GetString("slots", "");
                    string generationData = entry.Item4.GetString("generation_data", "");
                    items.Add(new MigrationsInboxItemInfo(entry.Item1, count, slots, generationData));
                }
            }
            MigrationHelper.AddToShopInboxItems(Context, node, items);
        }

        // PORTED_RVA: 0x5fe1a58
        private void ConsumeFromInbox(IList<object> shopItems)
        {
            for (int i = shopItems.Count - 1; i >= 0; i--)
            {
                var item = shopItems[i].AsNode();
                if (_items.Contains(item.GetString("id", "")))
                {
                    _itemsCount += item.GetInt("count", 0);
                    shopItems.RemoveAt(i);
                }
            }
        }

        // PORTED_RVA: 0x5fe0d7c
        private void MigrateTradersInventories(IDictionary<string, object> playerNode)
        {
            if (playerNode.ContainsKey("trader"))
            {
                MigrateOldTrader(playerNode);
            }
            else
            {
                MigrateNewTraders(playerNode);
            }
        }

        // PORTED_RVA: 0x5fe2d7c
        private void MigrateNewTraders(IDictionary<string, object> playerNode)
        {
            var traders = playerNode.GetOrCreateNode("traders");
            foreach (var key in traders.Keys)
            {
                HandleAlwaysRemoved(traders.GetNode(key).GetOrCreateNode("inventories"));
            }
        }

        // PORTED_RVA: 0x5fe2cf0
        private void MigrateOldTrader(IDictionary<string, object> playerNode)
        {
            HandleAlwaysRemoved(playerNode.GetOrCreateNode("trader").GetOrCreateNode("inventories"));
        }

        // PORTED_RVA: 0x5fe1488
        private void HandleAtLocation(IDictionary<string, object> inventoriesNode, bool isHome)
        {
            if (!isHome && !_migrateEverywhere)
            {
                RemoveItemFromInventories(inventoriesNode);
            }
            else
            {
                MigrateInventories(inventoriesNode);
            }
        }

        // PORTED_RVA: 0x5fe0d6c
        private void HandleAlwaysRemoved(IDictionary<string, object> inventoriesNode)
        {
            if (!_migrateEverywhere)
            {
                RemoveItemFromInventories(inventoriesNode);
            }
            else
            {
                MigrateInventories(inventoriesNode);
            }
        }

        // PORTED_RVA: 0x5fe1420
        private void HandleEquipmentAlwaysRemoved(IDictionary<string, object> characterNode)
        {
            if (!_migrateEverywhere)
            {
                RemoveItemFromEquipment(characterNode);
            }
            else
            {
                MigrateEquipment(characterNode);
            }
        }

        // PORTED_RVA: 0x5fe365c
        private void HandleStashedCharacter(IDictionary<string, object> characterNode)
        {
            HandleAlwaysRemoved(characterNode.GetOrCreateNode("inventories"));
            HandleEquipmentAlwaysRemoved(characterNode);
        }

        // PORTED_RVA: 0x5fe1ca8
        private void AddItems(int itemsCount, IList<object> shopItems)
        {
            if (_isSingleStack)
            {
                AddSingleItem(itemsCount, shopItems);
            }
            else
            {
                AddStack(itemsCount, shopItems);
            }
        }

        // PORTED_RVA: 0x5fe36d0
        private void AddSingleItem(int itemsCount, IList<object> shopItems)
        {
            for (int i = 0; i < itemsCount; i++)
            {
                AddStack(1, shopItems);
            }
        }

        // PORTED_RVA: 0x5fe3714
        private void AddStack(int itemsCount, IList<object> shopItems)
        {
            var item = new Dictionary<string, object>();
            item["id"] = _replaceInboxItem;
            item["count"] = itemsCount;
            item["start_ts"] = _tsNow.Now;
            shopItems.Add(item);
        }

        // PORTED_RVA: 0x5fe0e60
        private void MigrateInventories(IDictionary<string, object> inventoriesNode)
        {
            foreach (var invKvp in inventoriesNode)
            {
                var cells = inventoriesNode.GetNode(invKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    MigrateCell(cells.GetNode(cellKvp.Key));
                }
            }
        }

        // PORTED_RVA: 0x5fe3104
        private void RemoveItemFromInventories(IDictionary<string, object> inventoriesNode)
        {
            foreach (var invKvp in inventoriesNode)
            {
                var cells = inventoriesNode.GetNode(invKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    ClearCell(cells.GetNode(cellKvp.Key));
                }
            }
        }

        // PORTED_RVA: 0x5fe13b8
        private void MigrateEquipment(IDictionary<string, object> characterNode)
        {
            var equip = characterNode.GetOrCreateNode("equip");
            foreach (var equipKvp in equip)
            {
                var cells = equip.GetNode(equipKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    MigrateCell(cells.GetNode(cellKvp.Key));
                }
            }
        }

        // PORTED_RVA: 0x5fe3be8
        private void RemoveItemFromEquipment(IDictionary<string, object> characterNode)
        {
            var equip = characterNode.GetOrCreateNode("equip");
            foreach (var equipKvp in equip)
            {
                var cells = equip.GetNode(equipKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    ClearCell(cells.GetNode(cellKvp.Key));
                }
            }
        }

        // PORTED_RVA: 0x5fe3944
        private void MigrateCell(IDictionary<string, object> cellNode)
        {
            string stackId = cellNode.GetString("stack_id", "");
            if (!_items.Contains(stackId))
            {
                return;
            }
            var stack = cellNode.TryGetNode("stack");
            _itemsCount += stack.GetInt("amount", 1);
            cellNode.Clear();
        }

        // PORTED_RVA: 0x5fe3ac0
        private void ClearCell(IDictionary<string, object> cellNode)
        {
            string stackId = cellNode.GetString("stack_id", "");
            if (!_items.Contains(stackId))
            {
                return;
            }
            cellNode.Clear();
        }
    }
}
