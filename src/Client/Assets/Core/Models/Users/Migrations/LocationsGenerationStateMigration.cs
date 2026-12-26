// PORTED_CLASS: Assets.Core.Models.Users.Migrations.LocationsGenerationStateMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class LocationsGenerationStateMigration : Migration
    {
        private readonly HashSet<string> _locations;
        private readonly bool _include;
        private readonly int _generationState;

        // PORTED_RVA: 0x5ff8be4
        public LocationsGenerationStateMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _locations = node.GetHashSetString("locations");
            _include = node.GetBool("include", false);
            _generationState = node.GetInt("generation_state", 0);
        }

        // PORTED_RVA: 0x5ff8ccc
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            foreach (var key in locations.Keys)
            {
                if (CheckToMigrate(key))
                {
                    MigrateLocation(locations.GetNode(key));
                }
            }
            node["locations"] = locations;
        }

        // PORTED_RVA: 0x5ff9140
        private void MigrateLocation(IDictionary<string, object> locationNode)
        {
            locationNode["generation_state"] = _generationState;
        }

        // PORTED_RVA: 0x5ff90b8
        private bool CheckToMigrate(string locationId)
        {
            if (_locations.Count == 0)
            {
                return true;
            }
            return _include == _locations.Contains(locationId);
        }
    }
}
