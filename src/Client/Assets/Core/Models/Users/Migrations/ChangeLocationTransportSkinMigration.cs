// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ChangeLocationTransportSkinMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ChangeLocationTransportSkinMigration : Migration
    {
        private string _locationId;
        private string _transportId;
        private string _skinPattern;

        // PORTED_RVA: 0x5fc9c78
        public ChangeLocationTransportSkinMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _locationId = node.GetString("location_id", "");
            _transportId = node.GetString("transport_id", "");
            _skinPattern = node.GetString("skin_pattern", "");
        }

        // PORTED_RVA: 0x5fc9d90
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            if (!locations.ContainsKey(_locationId))
            {
                return;
            }
            var location = locations.GetOrCreateNode(_locationId);
            if (!location.ContainsKey("transports"))
            {
                return;
            }
            var items = location.GetOrCreateNode("transports").GetOrCreateNode("items");
            foreach (var key in items.Keys)
            {
                var item = items.GetOrCreateNode(key).GetOrCreateNode("item");
                if (item.ContainsKey("id") && item.GetString("id", "") == _transportId)
                {
                    item["paint_pattern"] = _skinPattern;
                }
            }
        }
    }
}
