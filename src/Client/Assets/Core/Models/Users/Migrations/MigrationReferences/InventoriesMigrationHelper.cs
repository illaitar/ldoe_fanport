// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationReferences.InventoriesMigrationHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationReferences
{
    public class InventoriesMigrationHelper
    {
        // PORTED_RVA: 0x604ad10
        public static IDictionary<string, object> GetPlayerCharacter(IDictionary<string, object> node)
        {
            return node.GetOrCreateNode("player").GetOrCreateNode("character");
        }

        // PORTED_RVA: 0x604ad8c
        public static IDictionary<string, object> GetPlayerInventory(IDictionary<string, object> node)
        {
            return GetPlayerCharacter(node).GetOrCreateNode("inventories");
        }

        // PORTED_RVA: 0x604ade0
        public static IDictionary<string, object> GetPlayerEquip(IDictionary<string, object> node)
        {
            return GetPlayerCharacter(node).GetOrCreateNode("equip");
        }

        // PORTED_RVA: 0x604ae34
        public static IEnumerable<IDictionary<string, object>> GetPlayerInventories(IDictionary<string, object> node)
        {
            IDictionary<string, object> playerInventories = node.GetOrCreateNode("player").GetOrCreateNode("player_inventories");
            foreach (KeyValuePair<string, object> kvp in playerInventories)
            {
                yield return playerInventories.GetNode(kvp.Key);
            }
        }

        // PORTED_RVA: 0x604aee8
        public static IEnumerable<IDictionary<string, object>> GetPlayerTransportInventories(IDictionary<string, object> node)
        {
            IDictionary<string, object> transport = node.GetOrCreateNode("player").GetOrCreateNode("transport");
            foreach (KeyValuePair<string, object> kvp in transport)
            {
                if (kvp.Value is IDictionary<string, object>)
                {
                    yield return transport.GetNode(kvp.Key).GetOrCreateNode("inventories");
                }
            }
        }

        // PORTED_RVA: 0x604af9c
        public static IEnumerable<IDictionary<string, object>> GetCharactersInventories(IDictionary<string, object> locationNode)
        {
            IDictionary<string, object> items = locationNode.GetOrCreateNode("characters").GetOrCreateNode("items");
            foreach (KeyValuePair<string, object> kvp in items)
            {
                IDictionary<string, object> item = items.GetNode(kvp.Key).GetOrCreateNode("item");
                yield return item.GetOrCreateNode("inventories");
                yield return item.GetOrCreateNode("equip");
            }
        }

        // PORTED_RVA: 0x604b050
        public static IEnumerable<IDictionary<string, object>> GetStashedCharactersInventories(IDictionary<string, object> node)
        {
            IDictionary<string, object> stash = node.GetNode("player").GetOrCreateNode("stash");
            foreach (KeyValuePair<string, object> stashKvp in stash)
            {
                IDictionary<string, object> items = stash.GetNode(stashKvp.Key).GetOrCreateNode("items");
                foreach (KeyValuePair<string, object> itemKvp in items)
                {
                    IDictionary<string, object> item = items.GetNode(itemKvp.Key).GetOrCreateNode("item");
                    yield return item.GetOrCreateNode("inventories");
                    yield return item.GetOrCreateNode("equip");
                }
            }
        }

        // PORTED_RVA: 0x604b104
        public static IEnumerable<IDictionary<string, object>> GetFurnitureInventories(IDictionary<string, object> locationNode, FurnitureInventoriesMigrationData migrationData)
        {
            IDictionary<string, object> items = locationNode.GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
            foreach (KeyValuePair<string, object> kvp in items)
            {
                IDictionary<string, object> furniture = items.GetNode(kvp.Key);
                string descriptionId = furniture.GetString("description_id", "");
                if (migrationData.IsContainer(descriptionId))
                {
                    yield return furniture.GetOrCreateNode("building").GetOrCreateNode("inventories");
                }
                else if (migrationData.IsWorkbench(descriptionId))
                {
                    IDictionary<string, object> workbench = furniture.GetOrCreateNode("building").GetOrCreateNode("workbench");
                    yield return workbench.GetOrCreateNode("input_inventories");
                    yield return workbench.GetOrCreateNode("output_inventories");
                    yield return workbench.GetOrCreateNode("fuel_inventories");
                }
            }
        }

        // PORTED_RVA: 0x604b1d4
        public static IEnumerable<IDictionary<string, object>> GetTransportInventories(IDictionary<string, object> locationNode)
        {
            IDictionary<string, object> items = locationNode.GetOrCreateNode("transports").GetOrCreateNode("items");
            foreach (KeyValuePair<string, object> kvp in items)
            {
                IDictionary<string, object> item = items.GetNode(kvp.Key).GetOrCreateNode("item");
                yield return item.GetOrCreateNode("inventories");
                yield return item.GetOrCreateNode("slots");
            }
        }

        // PORTED_RVA: 0x604b288
        public static IEnumerable<IDictionary<string, object>> GetLootObjectsInventories(IDictionary<string, object> locationNode)
        {
            IDictionary<string, object> items = locationNode.GetOrCreateNode("loot_objects").GetOrCreateNode("items");
            foreach (KeyValuePair<string, object> kvp in items)
            {
                yield return items.GetNode(kvp.Key).GetOrCreateNode("item").GetOrCreateNode("inventories");
            }
        }

        // PORTED_RVA: 0x604b33c
        public InventoriesMigrationHelper()
        {
        }
    }
}
