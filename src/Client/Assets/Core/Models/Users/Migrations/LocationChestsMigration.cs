// PORTED_CLASS: Assets.Core.Models.Users.Migrations.LocationChestsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class LocationChestsMigration : Migration
    {
        private readonly Dictionary<string, string> _furnitureInventoryAssociation = new Dictionary<string, string>();

        // PORTED_RVA: 0x5ff73b0
        public LocationChestsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            var association = node.GetNode("furniture_inventory_association");
            foreach (var key in association.Keys)
            {
                _furnitureInventoryAssociation[key] = association.GetString(key, "");
            }
        }

        // PORTED_RVA: 0x5ff77bc
        public override void Migrate(IDictionary<string, object> node)
        {
            var items = node.GetOrCreateNode("locations")
                .GetOrCreateNode("home")
                .GetOrCreateNode("builder")
                .GetOrCreateNode("furnitures")
                .GetOrCreateNode("items");
            foreach (var kvp in items)
            {
                var furniture = items.GetNode(kvp.Key);
                string descriptionId = furniture.GetString("description_id", "");
                if (_furnitureInventoryAssociation.ContainsKey(descriptionId))
                {
                    furniture.GetOrCreateNode("building")
                        .GetOrCreateNode("inventories")
                        .GetOrCreateNode("0")["id"] = _furnitureInventoryAssociation[descriptionId];
                }
            }
        }
    }
}
