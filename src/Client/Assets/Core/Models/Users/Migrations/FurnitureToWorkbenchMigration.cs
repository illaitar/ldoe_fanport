// PORTED_CLASS: Assets.Core.Models.Users.Migrations.FurnitureToWorkbenchMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class FurnitureToWorkbenchMigration : Migration
    {
        private readonly string _furnitureId;
        private readonly string _inputInventories;
        private readonly string _outputInventories;
        private readonly bool _onlyHomeLocation;

        // PORTED_RVA: 0x5fe8ff8
        public FurnitureToWorkbenchMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _furnitureId = node.GetString("furniture_id", "");
            _inputInventories = node.GetString("input_inventories", "");
            _outputInventories = node.GetString("output_inventories", "");
            _onlyHomeLocation = node.GetBool("only_home_location", true);
        }

        // PORTED_RVA: 0x5fe9144
        public override void Migrate(IDictionary<string, object> node)
        {
            if (string.IsNullOrEmpty(_furnitureId) || string.IsNullOrEmpty(_inputInventories) || string.IsNullOrEmpty(_outputInventories))
            {
                return;
            }
            var locations = node.TryGetNode("locations");
            foreach (var locKvp in locations)
            {
                var locationNode = locations.GetNode(locKvp.Key);
                if (_onlyHomeLocation && locKvp.Key != "home")
                {
                    continue;
                }
                var items = locationNode.TryGetNode("builder").TryGetNode("furnitures").TryGetNode("items");
                foreach (var itemKvp in items)
                {
                    var furniture = (IDictionary<string, object>)itemKvp.Value;
                    if (furniture.TryGetValue("description_id", out var descObj) && descObj.ToString() == _furnitureId)
                    {
                        var workbench = furniture.GetOrCreateNode("building").GetOrCreateNode("workbench", true);
                        CreateInventory("input_inventories", _inputInventories, workbench);
                        CreateInventory("output_inventories", _outputInventories, workbench);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5fe990c
        private static void CreateInventory(string inventoryKey, string id, IDictionary<string, object> workbenchNode)
        {
            var inv0 = workbenchNode.GetOrCreateNode(inventoryKey, true).GetOrCreateNode("0", true);
            inv0["id"] = id;
            var inventory = inv0.GetOrCreateNode("inventory", true);
            if (!inventory.TryGetValue("cells", out _))
            {
                inventory["cells"] = new Dictionary<string, object>();
            }
        }
    }
}
