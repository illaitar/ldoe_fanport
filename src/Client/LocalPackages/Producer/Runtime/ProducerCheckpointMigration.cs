// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerCheckpointMigration
using System.Collections.Generic;
using Assets.Core.Models.Users.Migrations;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerCheckpointMigration : Migration
    {
        private readonly ProducerCheckpointUpgrade _upgrade;

        // PORTED_RVA: 0x5d87e6c
        public ProducerCheckpointMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _upgrade = new ProducerCheckpointUpgrade(node);
        }

        // PORTED_RVA: 0x5d885a8
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> player = Child(node, "player");
            IDictionary<string, object> storages = Child(player, "player_storages");
            if (_upgrade.Scope == "player")
            {
                MigrateStore(Child(storages, "producer"), "checkpoints");
                return;
            }

            IDictionary<string, object> locations = Child(storages, "producer_locations");
            if (locations == null)
            {
                return;
            }

            foreach (object entry in locations.Values)
            {
                MigrateStore(entry as IDictionary<string, object>, "checkpoints");
            }
        }

        // PORTED_RVA: 0x5d88a84
        private void MigrateStore(IDictionary<string, object> owner, string key)
        {
            if (Child(owner, key) == null)
            {
                return;
            }

            ProducerCheckpointStore store = new ProducerCheckpointStore(owner[key]);
            if (_upgrade.ApplyTo(store) != null)
            {
                return;
            }

            owner[key] = store.ToRaw();
        }

        // PORTED_RVA: 0x5d889b4
        private static IDictionary<string, object> Child(IDictionary<string, object> node, string key)
        {
            if (node != null && node.TryGetValue(key, out object value))
            {
                return value as IDictionary<string, object>;
            }

            return null;
        }
    }
}
