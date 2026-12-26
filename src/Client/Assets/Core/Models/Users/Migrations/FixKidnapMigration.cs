// PORTED_CLASS: Assets.Core.Models.Users.Migrations.FixKidnapMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class FixKidnapMigration : Migration
    {
        // PORTED_RVA: 0x5fe7710
        public FixKidnapMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fe7718
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            var globalMap = player.GetOrCreateNode("global_map");
            var kidnapEvent = globalMap.GetOrCreateNode("kidnap_event");
            double ts = kidnapEvent.GetDouble("ts", 0d);
            double pauseDeltaTime = kidnapEvent.GetDouble("pause_delta_time", 0d);
            if (ts < 0.0 || pauseDeltaTime > 0.0)
            {
                return;
            }
            if (globalMap.GetString("global_map_location_id", "") == "KidnapEvent")
            {
                globalMap["global_map_location_id"] = globalMap.GetString("home_global_map_id", "home");
                if (globalMap.ContainsKey("global_map_point_id"))
                {
                    globalMap.Remove("global_map_point_id");
                }
                if (globalMap.ContainsKey("last_global_map_point_id"))
                {
                    globalMap.Remove("last_global_map_point_id");
                }
            }
            kidnapEvent["ts"] = 1;
            globalMap["kidnap_event"] = kidnapEvent;
            player["global_map"] = globalMap;
        }
    }
}
