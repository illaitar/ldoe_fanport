// PORTED_CLASS: Assets.Core.Models.Users.Migrations.TraderLocationMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class TraderLocationMigration : Migration
    {
        // PORTED_RVA: 0x60358b8
        public TraderLocationMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x60358c0
        public override void Migrate(IDictionary<string, object> node)
        {
            string mapLocationId = node
                .GetOrCreateNode("player")
                .GetOrCreateNode("global_map")
                .GetOrCreateNode("events")
                .GetOrCreateNode("trader")
                .GetString("map_location_id", "");

            IDictionary<string, object> locationsNode = node.GetOrCreateNode("locations");
            if (string.IsNullOrEmpty(mapLocationId) || !locationsNode.ContainsKey(mapLocationId))
            {
                return;
            }

            IDictionary<string, object> traderLocation = locationsNode.GetOrCreateNode(mapLocationId);
            IDictionary<string, object> transportItems = locationsNode.GetOrCreateNode("transports").GetOrCreateNode("items");
            List<string> transportsToRemove = new List<string>();
            foreach (string key in transportItems.Keys)
            {
                if (transportItems.GetOrCreateNode(key).GetOrCreateNode("item").GetString("id", "") == "bike_0")
                {
                    transportsToRemove.Add(key);
                }
            }

            for (int i = 0; i < transportsToRemove.Count; i++)
            {
                transportItems.Remove(transportsToRemove[i]);
            }

            IDictionary<string, object> characterItems = traderLocation.GetOrCreateNode("characters").GetOrCreateNode("items");
            List<string> charactersToRemove = new List<string>();
            foreach (string key in characterItems.Keys)
            {
                string avatarId = characterItems.GetOrCreateNode(key).GetOrCreateNode("item").GetString("avatar_id", "");
                if (avatarId == "halloween_event_trader_zombie_pet" || avatarId == "halloween_trader")
                {
                    charactersToRemove.Add(key);
                }
            }

            for (int i = 0; i < charactersToRemove.Count; i++)
            {
                characterItems.Remove(charactersToRemove[i]);
            }
        }
    }
}
