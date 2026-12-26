// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReturnHomeMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ReturnHomeMigration : Migration
    {
        private readonly GlobalMapDescription _globalMapDescription;
        private readonly ITsNow _tsNow;
        private readonly bool _clearLocation;
        private readonly HashSet<string> _escapeLocations;

        // PORTED_RVA: 0x60306b8
        public ReturnHomeMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _globalMapDescription = context.References.GlobalMaps["0"];
            _tsNow = context.TsNow;
            _clearLocation = node.GetBool("clear_location", false);
            _escapeLocations = node.GetHashSetString("global_map_locations");
        }

        // PORTED_RVA: 0x60307d4
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var globalMapNode = playerNode.GetOrCreateNode("global_map");
            var homeMapId = globalMapNode.GetString("home_global_map_id", "home");
            var currentLocationId = globalMapNode.GetString("global_map_location_id", homeMapId);
            if (!_escapeLocations.Contains(currentLocationId))
            {
                return;
            }

            var now = _tsNow.Now;
            globalMapNode["last_global_map_location_id"] = currentLocationId;
            globalMapNode["global_map_location_id"] = homeMapId;
            globalMapNode["ts"] = now;
            globalMapNode["inside_location"] = true;
            globalMapNode["was_entered"] = true;
            globalMapNode["prev_level"] = 0;
            globalMapNode["current_level"] = 0;
            globalMapNode["spawn_point"] = string.Empty;

            if (globalMapNode.ContainsKey("global_map_point_id"))
            {
                globalMapNode.Remove("global_map_point_id");
            }

            if (globalMapNode.ContainsKey("last_global_map_point_id"))
            {
                globalMapNode.Remove("last_global_map_point_id");
            }

            if (globalMapNode.ContainsKey("road"))
            {
                globalMapNode.Remove("road");
            }

            foreach (var (eventId, eventDescription) in _globalMapDescription.Events)
            {
                if (eventDescription.Locations.Contains(currentLocationId))
                {
                    var eventsNode = globalMapNode.GetOrCreateNode("events");
                    var eventNode = eventsNode.GetOrCreateNode(eventId);
                    var pauseDelta = eventNode.GetDouble("pause_delta_time", 0.0);
                    eventNode["ts"] = now + pauseDelta;
                    eventNode["pause_delta_time"] = 0;
                    eventsNode[eventId] = eventNode;
                    globalMapNode["events"] = eventsNode;
                    break;
                }
            }

            playerNode["global_map"] = globalMapNode;
            if (_clearLocation && _globalMapDescription.Locations.ContainsKey(currentLocationId))
            {
                var locationsNode = node.GetOrCreateNode("locations");
                var levelIds = _globalMapDescription.Locations[currentLocationId].LevelIds;
                for (int i = 0; i < levelIds.Count; i++)
                {
                    var levelId = levelIds[i];
                    if (locationsNode.ContainsKey(levelId))
                    {
                        locationsNode.Remove(levelId);
                    }
                }
            }
        }
    }
}
