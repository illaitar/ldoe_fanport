// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MoveInventoryFromPlayerToFurnitureMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class MoveInventoryFromPlayerToFurnitureMigration : Migration
    {
        private readonly string _furnitureId;
        private readonly string _playerInventoryId;

        // PORTED_RVA: 0x5ffc970
        public MoveInventoryFromPlayerToFurnitureMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _furnitureId = node.GetString("furniture_id", "");
            _playerInventoryId = node.GetString("player_inventory_id", "");
        }

        // PORTED_RVA: 0x5ffca50
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var playerInventoriesNode = playerNode.GetOrCreateNode("player_inventories");
            var playerInventoryNode = playerInventoriesNode.GetOrCreateNode(_playerInventoryId);
            var playerInventories = GetPlayerInventories(playerInventoryNode);
            var furnitureNode = FindFurnitureNode(node);
            if (furnitureNode != null)
            {
                AddInventoriesToFurniture(furnitureNode, playerInventories);
                playerInventoriesNode.Remove(_playerInventoryId);
            }
        }

        // PORTED_RVA: 0x5ffcb90
        private static IEnumerable<(string, IDictionary<string, object>)> GetPlayerInventories(IDictionary<string, object> inventoriesNode)
        {
            return inventoriesNode.Select(inventoryNode => (inventoryNode.Key, inventoriesNode.GetNode(inventoryNode.Key)));
        }

        // PORTED_RVA: 0x5ffcc78
        private IDictionary<string, object> FindFurnitureNode(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var locationNode = locationsNode.GetNode(locationKey);
                var builderNode = locationNode.GetOrCreateNode("builder");
                var furnituresNode = builderNode.GetOrCreateNode("furnitures");
                var itemsNode = furnituresNode.GetOrCreateNode("items");
                foreach (var itemKey in itemsNode.Keys)
                {
                    var itemNode = itemsNode.GetNode(itemKey);
                    if (itemNode.GetString("description_id", "") == _furnitureId)
                    {
                        return itemNode;
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5ffd38c
        private static void AddInventoriesToFurniture(IDictionary<string, object> furnitureNode, IEnumerable<(string, IDictionary<string, object>)> inventoriesNodes)
        {
            var buildingNode = furnitureNode.GetOrCreateNode("building");
            var inventoriesNode = buildingNode.GetOrCreateNode("inventories");
            foreach (var (inventoryKey, inventoryNode) in inventoriesNodes)
            {
                inventoriesNode[inventoryKey] = inventoryNode;
            }
        }
    }
}
