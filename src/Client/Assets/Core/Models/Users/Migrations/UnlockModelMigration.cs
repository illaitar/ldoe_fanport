// PORTED_CLASS: Assets.Core.Models.Users.Migrations.UnlockModelMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class UnlockModelMigration : Migration
    {
        // PORTED_RVA: 0x6037990
        public UnlockModelMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x6037998
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrateLootObjects(node);
            MigrateTransports(node);
            MigrateFurniture(node);
        }

        // PORTED_RVA: 0x60379cc
        private void MigrateLootObjects(IDictionary<string, object> node)
        {
            IDictionary<string, object> locations = node.GetOrCreateNode("locations");
            foreach (string locKey in locations.Keys)
            {
                IDictionary<string, object> items = locations.GetNode(locKey).GetOrCreateNode("loot_objects").GetOrCreateNode("items");
                foreach (string itemKey in items.Keys)
                {
                    IDictionary<string, object> item = items.GetNode(itemKey).GetOrCreateNode("item");
                    UpdateUnlockModelSafeFormat(item);
                }
            }
        }

        // PORTED_RVA: 0x6038054
        private void MigrateTransports(IDictionary<string, object> node)
        {
            IDictionary<string, object> playerTransport = node.GetOrCreateNode("player").GetOrCreateNode("transport");
            foreach (KeyValuePair<string, object> kvp in playerTransport)
            {
                if (kvp.Value is IDictionary<string, object>)
                {
                    UpdateUnlockModelSafeFormat(playerTransport.GetNode(kvp.Key));
                }
            }

            IDictionary<string, object> locations = node.GetOrCreateNode("locations");
            foreach (string locKey in locations.Keys)
            {
                IDictionary<string, object> items = locations.GetNode(locKey).GetOrCreateNode("transports").GetOrCreateNode("items");
                foreach (string itemKey in items.Keys)
                {
                    IDictionary<string, object> item = items.GetNode(itemKey).GetOrCreateNode("item");
                    UpdateUnlockModelSafeFormat(item);
                }
            }
        }

        // PORTED_RVA: 0x60389cc
        private void MigrateFurniture(IDictionary<string, object> node)
        {
            IDictionary<string, object> locations = node.GetOrCreateNode("locations");
            foreach (string locKey in locations.Keys)
            {
                IDictionary<string, object> items = locations.GetNode(locKey).GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
                foreach (string itemKey in items.Keys)
                {
                    IDictionary<string, object> building = items.GetNode(itemKey).GetOrCreateNode("building");
                    UpdateUnlockModelSafeFormat(building);
                }
            }
        }

        // PORTED_RVA: 0x6039084
        private void UpdateUnlockModelSafeFormat(IDictionary<string, object> item)
        {
            if (!item.ContainsKey("unlocked"))
            {
                return;
            }

            bool isUnlocked = item.GetBool("unlocked", false);
            item.Remove("unlocked");
            Dictionary<string, object> unlock = new Dictionary<string, object>();
            List<object> unlockStates = new List<object>();
            Dictionary<string, object> state = new Dictionary<string, object>();
            state.Add("is_unlocked", isUnlocked);
            unlockStates.Add(state);
            unlock.Add("unlock_states", unlockStates);
            item.Add("unlock", unlock);
        }
    }
}
