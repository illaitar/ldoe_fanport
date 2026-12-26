// PORTED_CLASS: Assets.Core.Models.Users.Migrations.BikeUnlockMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class BikeUnlockMigration : Migration
    {
        private Dictionary<string, string> _patterns;

        // PORTED_RVA: 0x5fbcb08
        public BikeUnlockMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _patterns = node.TryGetDictionary("patterns");
        }

        // PORTED_RVA: 0x5fbcb88
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> playerNode = node.GetNode("player");
            double motorcycleAmount = playerNode.TryGetNode("resources")
                .TryGetNode("motorcycle")
                .GetDouble("amount", 0d);
            IList<object> boolFlags = playerNode.GetObjectList("bool_flags");
            boolFlags.Add("bikepattern_default");
            if (motorcycleAmount > 0d)
            {
                IDictionary<string, object> motorcycleNode = playerNode.GetNode("transport").GetNode("motorcycle");
                IDictionary<string, object> motorcycleResources = motorcycleNode.GetNode("resources");
                motorcycleResources["current_selected"] = new Dictionary<string, object>
                {
                    { "amount", 1d }
                };
                motorcycleResources["motorcycle_level"] = new Dictionary<string, object>
                {
                    { "amount", 1d }
                };
                string paintPattern = motorcycleNode.GetString("paint_pattern", "");
                if (paintPattern != "bikepattern_default")
                {
                    boolFlags.Add(_patterns[paintPattern]);
                }
            }
            playerNode["bool_flags"] = boolFlags;
        }
    }
}
