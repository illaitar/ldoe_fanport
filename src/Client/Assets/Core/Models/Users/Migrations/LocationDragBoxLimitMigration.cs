// PORTED_CLASS: Assets.Core.Models.Users.Migrations.LocationDragBoxLimitMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class LocationDragBoxLimitMigration : Migration
    {
        private readonly IDictionary<string, object> _locationDragBoxeLimits;

        // PORTED_RVA: 0x5ff7d18
        public LocationDragBoxLimitMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _locationDragBoxeLimits = node.TryGetNode("locations");
        }

        // PORTED_RVA: 0x5ff7d98
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            foreach (var locationId in _locationDragBoxeLimits.Keys)
            {
                var locationNode = locations.TryGetNode(locationId);
                if (locationNode != EmptyRaw.Default)
                {
                    MigrateLocation(locationNode, _locationDragBoxeLimits.GetNode(locationId));
                }
            }
            node["locations"] = locations;
        }

        // PORTED_RVA: 0x5ff820c
        private void MigrateLocation(IDictionary<string, object> locationNode, IDictionary<string, object> referencedDragBoxes)
        {
            var items = locationNode.TryGetNode("drag_box_objects").TryGetNode("items");
            var grouped = new Dictionary<string, object>();
            foreach (var key in items.Keys)
            {
                string descriptionId = items.GetNode(key).GetString("description_id", "");
                if (!grouped.TryGetValue(descriptionId, out var listObj))
                {
                    listObj = new List<object>();
                    grouped[descriptionId] = listObj;
                }
                ((IList<object>)listObj).Add(key);
            }
            foreach (var key in grouped.Keys)
            {
                if (referencedDragBoxes.TryGetValue(key, out var limitObj))
                {
                    int limit = Convert.ToInt32(limitObj);
                    MigrateDragBoxes(items, limit, (IList<object>)grouped[key]);
                }
            }
        }

        // PORTED_RVA: 0x5ff8a14
        private void MigrateDragBoxes(IDictionary<string, object> locationDragBoxItems, int limit, IList<object> dragBoxIndexes)
        {
            int count = dragBoxIndexes.Count;
            int min = Math.Max(0, limit);
            while (count > min)
            {
                count--;
                locationDragBoxItems.Remove(dragBoxIndexes[count].ToString());
            }
        }
    }
}
