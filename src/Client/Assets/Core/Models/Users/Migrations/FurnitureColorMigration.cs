// PORTED_CLASS: Assets.Core.Models.Users.Migrations.FurnitureColorMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class FurnitureColorMigration : Migration
    {
        private readonly string _furnitureId;
        private readonly string _oldColor;
        private readonly string _newColor;
        private readonly bool _replaceAlways;

        // PORTED_RVA: 0x5fe7c8c
        public FurnitureColorMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _furnitureId = node.GetString("furniture_id", "");
            _oldColor = node.GetString("old_color", "");
            _newColor = node.GetString("new_color", "");
            _replaceAlways = node.GetBool("replace_always", false);
        }

        // PORTED_RVA: 0x5fe7dd8
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.TryGetNode("locations");
            foreach (var locKvp in locations)
            {
                var items = locations.GetNode(locKvp.Key).TryGetNode("builder").TryGetNode("furnitures").TryGetNode("items");
                foreach (var furnKvp in items)
                {
                    var furniture = items.GetNode(furnKvp.Key);
                    if (furniture.GetString("description_id", "") != _furnitureId)
                    {
                        continue;
                    }
                    var building = furniture.TryGetNode("building");
                    if (_replaceAlways || building.GetString("color_id", "") == _oldColor)
                    {
                        building["color_id"] = _newColor;
                    }
                }
            }
        }
    }
}
