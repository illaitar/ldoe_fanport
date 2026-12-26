// PORTED_CLASS: Assets.Core.Models.Users.Migrations.GlobalMapPointsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class GlobalMapPointsMigration : Migration
    {
        private struct LocationToEventData
        {
            public readonly int Tier;
            public readonly int PointId;
            public readonly int Time;
            public readonly string EventId;
            public readonly string LocationId;
            public readonly string EventResourceId;

            // PORTED_RVA: 0x5fea9fc
            public LocationToEventData(IDictionary<string, object> node)
            {
                Tier = node.GetInt("tier", 0);
                PointId = node.GetInt("point_id", 0);
                Time = node.GetInt("time", 0);
                EventId = node.GetString("event_id", "");
                LocationId = node.GetString("location_id", "");
                EventResourceId = node.GetString("event_resource_id", "");
            }
        }

        private readonly Dictionary<string, LocationToEventData> _raidStartLocations = new Dictionary<string, LocationToEventData>();

        // PORTED_RVA: 0x5fea648
        public GlobalMapPointsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            var raidStartLocations = node.GetNode("raid_start_locations");
            foreach (var kvp in raidStartLocations)
            {
                _raidStartLocations[kvp.Key] = new LocationToEventData(raidStartLocations.GetNode(kvp.Key));
            }
        }

        // PORTED_RVA: 0x5feab88
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            var globalMap = player.GetOrCreateNode("global_map");
            string globalMapId = globalMap.GetString("global_map_id", "0");
            var events = globalMap.GetOrCreateNode("events");
            var mapPoints = globalMap.GetOrCreateNode("map_points");
            var locationAssociations = mapPoints.GetOrCreateNode("location_associations");
            var mapDescription = Context.References.GlobalMaps[globalMapId];
            var usedPoints = new HashSet<int>();
            foreach (var kvp in locationAssociations)
            {
                usedPoints.Add(locationAssociations.GetInt(kvp.Key, 0));
            }
            foreach (var kvp in events)
            {
                var eventNode = (IDictionary<string, object>)kvp.Value;
                string mapLocationId = eventNode.GetString("map_location_id", "");
                if (!string.IsNullOrEmpty(mapLocationId) && mapDescription.Events.ContainsKey(kvp.Key))
                {
                    string pointsGroup = mapDescription.Events[kvp.Key].PointsGroup;
                    int point = 0;
                    foreach (int groupPoint in mapDescription.MapPoints.Groups[pointsGroup])
                    {
                        if (!usedPoints.Contains(groupPoint))
                        {
                            usedPoints.Add(groupPoint);
                            point = groupPoint;
                            break;
                        }
                    }
                    locationAssociations[mapLocationId] = point;
                }
            }
            var locations = node.GetNode("locations");
            var resources = player.GetOrCreateNode("resources");
            int tier = resources.GetOrCreateNode("tier").GetInt("amount", 0);
            var town = resources.GetOrCreateNode("town");
            town["amount"] = 1;
            resources["town"] = town;
            foreach (var kvp in _raidStartLocations)
            {
                var data = kvp.Value;
                if (locations.ContainsKey(data.LocationId) && data.Tier <= tier)
                {
                    var location = locations.GetNode(data.LocationId);
                    var locationResources = location.GetOrCreateNode("resources");
                    var dangerLevel = locationResources.GetOrCreateNode("danger_level");
                    dangerLevel["amount"] = 100;
                    locationResources["danger_level"] = dangerLevel;
                    location["resources"] = locationResources;

                    var eventNode = new Dictionary<string, object>();
                    eventNode["ts"] = Context.TsNow.Now + data.Time;
                    eventNode["pause_delta_time"] = data.Time;
                    eventNode["map_location_id"] = kvp.Key;
                    events[data.EventId] = eventNode;

                    locationAssociations[kvp.Key] = data.PointId;

                    var eventResource = resources.GetOrCreateNode(data.EventResourceId);
                    eventResource["amount"] = 1;
                    resources[data.EventResourceId] = eventResource;
                }
            }
            mapPoints["location_associations"] = locationAssociations;
            globalMap["map_points"] = mapPoints;
            globalMap["events"] = events;
            player["global_map"] = globalMap;
            player["resources"] = resources;
        }
    }
}
