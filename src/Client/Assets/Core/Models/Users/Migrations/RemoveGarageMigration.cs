// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveGarageMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveGarageMigration : Migration
    {
        // PORTED_RVA: 0x601d7e8
        public RemoveGarageMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x601d818
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var globalMapNode = playerNode.GetOrCreateNode("global_map");
            var locationId = globalMapNode.GetString("global_map_location_id", "");
            if (new[] { "Wall_Gate_01", "Wasteland_Forest_01" }.Contains(locationId))
            {
                globalMapNode["last_global_map_location_id"] = "";
                globalMapNode["global_map_location_id"] = "Wall_Gate_01";
                globalMapNode["ts"] = Context.TsNow.Now;
                globalMapNode["inside_location"] = false;
                globalMapNode["prev_level"] = 0;
                globalMapNode["current_level"] = 0;
                globalMapNode["spawn_point"] = "player_spawn";
                if (globalMapNode.ContainsKey("road"))
                {
                    globalMapNode.Remove("road");
                }

                playerNode["global_map"] = globalMapNode;
            }

            var locationsNode = node.GetOrCreateNode("locations");
            var locationsToRemove = new[] { "wall_gate_01", "sync_clan_base", "wasteland_forest_01" };
            for (int i = 0; i < locationsToRemove.Length; i++)
            {
                var locKey = locationsToRemove[i];
                if (locationsNode.ContainsKey(locKey))
                {
                    locationsNode.Remove(locKey);
                }
            }

            var characterNode = playerNode.GetOrCreateNode("character");
            var suitNode = characterNode.GetOrCreateNode("states").GetOrCreateNode("suit");
            if (!suitNode.GetBool("activated", false))
            {
                return;
            }

            var bufferCell = playerNode
                .GetOrCreateNode("player_inventories")
                .GetOrCreateNode("wasteland_gate_weapon_buffer")
                .GetOrCreateNode("0")
                .GetOrCreateNode("inventory")
                .GetOrCreateNode("cells")
                .GetOrCreateNode("0");

            var equipNode = characterNode.GetOrCreateNode("equip");
            var slot0Node = equipNode.GetOrCreateNode("0");
            var invNode = slot0Node.GetOrCreateNode("inventory");
            var cellsNode = invNode.GetOrCreateNode("cells");
            cellsNode["0"] = bufferCell;
            invNode["cells"] = cellsNode;
            slot0Node["inventory"] = invNode;
            equipNode["0"] = slot0Node;
            characterNode["equip"] = equipNode;
        }
    }
}
