// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveExoArmorMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveExoArmorMigration : Migration
    {
        // PORTED_RVA: 0x601b438
        public RemoveExoArmorMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x601b468
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var characterNode = playerNode.GetOrCreateNode("character");
            var statesNode = characterNode.GetOrCreateNode("states");
            var suitNode = statesNode.GetOrCreateNode("suit");
            var suitActivated = suitNode.GetBool("activated", false);
            var exosuitNode = statesNode.GetOrCreateNode("exosuit");
            if (exosuitNode.GetBool("activated", false))
            {
                exosuitNode["activated"] = false;
                var suitStateNode = statesNode.GetOrCreateNode("suit");
                suitStateNode["activated"] = true;
                statesNode["suit"] = suitStateNode;
                suitActivated = true;
            }

            var globalMapNode = playerNode.GetOrCreateNode("global_map");
            var locationId = globalMapNode.GetString("global_map_location_id", "");
            if (locationId == "Wasteland_Forest_01")
            {
                globalMapNode["last_global_map_location_id"] = locationId;
                globalMapNode["global_map_location_id"] = "Wall_Gate_01";
                globalMapNode["ts"] = Context.TsNow.Now;
                globalMapNode["inside_location"] = true;
                globalMapNode["prev_level"] = 0;
                globalMapNode["current_level"] = 0;
                globalMapNode["spawn_point"] = "suit_spawn";
            }

            var locationsNode = node.GetNode("locations");
            if (!locationsNode.ContainsKey("wall_gate_01"))
            {
                return;
            }

            var lootCell = new Dictionary<string, object>
            {
                ["id"] = "loot_16"
            };
            var inventories = new Dictionary<string, object>
            {
                ["0"] = lootCell
            };
            var lootItem = new Dictionary<string, object>
            {
                ["inventories"] = inventories
            };
            var lootEntry = new Dictionary<string, object>
            {
                ["description_id"] = "wasteland_wall_distributor",
                ["item"] = lootItem
            };
            var lootItems = new Dictionary<string, object>
            {
                ["0"] = lootEntry
            };
            var lootObjects = new Dictionary<string, object>
            {
                ["index"] = 1,
                ["items"] = lootItems
            };

            var wallGateNode = locationsNode.GetNode("wall_gate_01");
            wallGateNode["loot_objects"] = lootObjects;

            var resourcesNode = playerNode.GetOrCreateNode("resources");
            var wastelandNode = resourcesNode.GetOrCreateNode("wasteland");
            var wastelandAmount = wastelandNode.GetDouble("amount", 0.0);

            var triggersNode = wallGateNode.GetOrCreateNode("triggers");
            triggersNode["door_0_state"] = wastelandAmount > 0.0 && !suitActivated;
            triggersNode["door_1_state"] = suitActivated;
            triggersNode["door_2_state"] = suitActivated;
        }
    }
}
