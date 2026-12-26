// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveLocationObjectsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveLocationObjectsMigration : Migration
    {
        private readonly HashSet<string> _location_objects;
        private readonly HashSet<string> _locations;
        private readonly CustomStringBuilder _cache = new CustomStringBuilder(50);

        // PORTED_RVA: 0x601f858
        public RemoveLocationObjectsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _location_objects = node.GetHashSetString("location_objects");
            _locations = node.GetHashSetString("locations");
        }

        // PORTED_RVA: 0x601f958
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            if (_locations.Count < 1)
            {
                CleanAllLocations(locationsNode);
            }
            else
            {
                foreach (var locationId in _locations)
                {
                    var locationNode = locationsNode.TryGetNode(locationId);
                    if (locationNode != EmptyRaw.Default)
                    {
                        MigrateLocation(locationNode);
                    }
                }
            }

            node["locations"] = locationsNode;
        }

        // PORTED_RVA: 0x602035c
        private void CleanAllLocations(IDictionary<string, object> allLocationsNode)
        {
            foreach (var locationKey in allLocationsNode.Keys)
            {
                MigrateLocation(allLocationsNode.GetNode(locationKey));
            }
        }

        // PORTED_RVA: 0x601fc0c
        private void MigrateLocation(IDictionary<string, object> locationNode)
        {
            var itemsNode = locationNode.TryGetNode("location_objects").TryGetNode("items");
            var sbyteData = locationNode.TryGetNode("sbyte_data");
            var intData = locationNode.TryGetNode("int_data");
            var floatData = locationNode.TryGetNode("float_data");
            var vectorData = locationNode.TryGetNode("vector_data");
            var keysToRemove = new List<string>();

            foreach (var itemKey in itemsNode.Keys)
            {
                var itemNode = itemsNode.GetNode(itemKey);
                var descriptionId = itemNode.GetString("description_id", "");
                if (_location_objects.Contains(descriptionId))
                {
                    keysToRemove.Add(itemKey);
                }
            }

            if (keysToRemove.Count > 0)
            {
                var dataKeysBuffer = new List<string>();
                foreach (var key in keysToRemove)
                {
                    itemsNode.Remove(key);
                    CleanDataNode(key, sbyteData, dataKeysBuffer);
                    CleanDataNode(key, intData, dataKeysBuffer);
                    CleanDataNode(key, floatData, dataKeysBuffer);
                    CleanDataNode(key, vectorData, dataKeysBuffer);
                }
            }
        }

        // PORTED_RVA: 0x6020690
        private void CleanDataNode(string key, IDictionary<string, object> dataNode, List<string> keysToRemove)
        {
            keysToRemove.Clear();
            _cache.Clear();
            _cache.Append(key);
            _cache.Append("_");
            int prefixLength = _cache.GetLength();

            foreach (var dataKey in dataNode.Keys)
            {
                if (dataKey.Substring(0, Math.Min(dataKey.Length, prefixLength)) == _cache.GetString())
                {
                    keysToRemove.Add(dataKey);
                }
            }

            if (keysToRemove.Count > 0)
            {
                foreach (var dataKey in keysToRemove)
                {
                    dataNode.Remove(dataKey);
                }
            }
        }
    }
}
