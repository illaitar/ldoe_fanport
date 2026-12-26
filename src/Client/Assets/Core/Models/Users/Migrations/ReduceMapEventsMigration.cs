// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReduceMapEventsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ReduceMapEventsMigration : Migration
    {
        private readonly HashSet<string> _globalMapLocations;
        private readonly HashSet<string> _locations;

        // PORTED_RVA: 0x6011a50
        public ReduceMapEventsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _globalMapLocations = new HashSet<string>(node.GetStringList("global_map_locations"));
            _locations = new HashSet<string>(node.GetStringList("locations"));
        }

        // PORTED_RVA: 0x6011b84
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            if (playerNode.ContainsKey("global_map"))
            {
                var globalMapNode = playerNode.TryGetNode("global_map");
                var eventsNode = globalMapNode.TryGetNode("events");
                foreach (var eventKey in eventsNode.Keys)
                {
                    var eventNode = eventsNode.TryGetNode(eventKey);
                    var mapLocationId = eventNode.GetString("map_location_id", "");
                    if (_globalMapLocations.Contains(mapLocationId))
                    {
                        eventNode["map_location_id"] = string.Empty;
                        if (eventNode.GetLong("ts", 0L) > 0L)
                        {
                            eventNode["pause_delta_time"] = 0;
                            eventNode["ts"] = 1;
                        }
                    }
                }

                var mapPointsNode = globalMapNode.GetOrCreateNode("map_points");
                var associationsNode = mapPointsNode.GetOrCreateNode("location_associations");
                foreach (var globalMapLocation in _globalMapLocations)
                {
                    associationsNode.Remove(globalMapLocation);
                }

                mapPointsNode["location_associations"] = associationsNode;
                globalMapNode["map_points"] = mapPointsNode;
            }

            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationId in _locations)
            {
                locationsNode.Remove(locationId);
            }
        }
    }
}
