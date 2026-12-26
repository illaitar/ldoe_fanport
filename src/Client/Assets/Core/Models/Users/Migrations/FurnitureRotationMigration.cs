// PORTED_CLASS: Assets.Core.Models.Users.Migrations.FurnitureRotationMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class FurnitureRotationMigration : Migration
    {
        private readonly string _furnitureId;
        private readonly Dictionary<int, int> _rotations;

        // PORTED_RVA: 0x5fe84d4
        public FurnitureRotationMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _furnitureId = node.GetString("furniture_id", "");
            _rotations = new Dictionary<int, int>();
            var rotationsNode = node.GetNode("rotations");
            foreach (var kvp in rotationsNode)
            {
                _rotations[int.Parse(kvp.Key)] = rotationsNode.GetInt(kvp.Key, 0);
            }
        }

        // PORTED_RVA: 0x5fe88bc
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
                    int rotation = building.GetInt("rotation", 0);
                    if (_rotations.TryGetValue(rotation, out int newRotation))
                    {
                        building["rotation"] = newRotation;
                    }
                }
            }
        }
    }
}
