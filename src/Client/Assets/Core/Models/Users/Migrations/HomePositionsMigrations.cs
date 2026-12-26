// PORTED_CLASS: Assets.Core.Models.Users.Migrations.HomePositionsMigrations
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.Migrations
{
    public class HomePositionsMigrations : Migration
    {
        private readonly Vector3 _newCenter;
        private readonly Vector3 _leftBorder;
        private readonly string _location;

        // PORTED_RVA: 0x5ff1580
        public HomePositionsMigrations(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _location = node.GetString("location", "");
            var newCenter = node.GetFloatList("new_center");
            var leftBorder = node.GetFloatList("left_border");
            _newCenter = newCenter.GetVector3();
            _leftBorder = leftBorder.GetVector3();
        }

        // PORTED_RVA: 0x5ff16a4
        public override void Migrate(IDictionary<string, object> node)
        {
            if (string.IsNullOrEmpty(_location))
            {
                return;
            }
            var location = node.TryGetNode("locations").TryGetNode(_location);
            TryMigrateNode(location.TryGetNode("location_objects"));
            TryMigrateNode(location.TryGetNode("loot_objects"));
            TryMigrateNode(location.TryGetNode("resource_objects"));
            TryMigrateNode(location.TryGetNode("transports"));
            TryMigrateNode(location.TryGetNode("campfires"));
            TryMigrateNode(location.TryGetNode("characters"));
            TryMigrateNode(location.TryGetNode("drag_box_objects"));
            var pointsOfInterest = location.TryGetNode("points_of_interest");
            foreach (var key in pointsOfInterest.Keys.ToList())
            {
                UpdatePosition(pointsOfInterest, key);
            }
        }

        // PORTED_RVA: 0x5ff18cc
        private void TryMigrateNode(IDictionary<string, object> node)
        {
            var items = node.TryGetNode("items");
            foreach (var kvp in items)
            {
                var item = ((IDictionary<string, object>)kvp.Value).TryGetNode("item");
                UpdatePosition(item, "position");
                UpdateAllPositions(item.TryGetNode("points_of_interest"));
            }
        }

        // PORTED_RVA: 0x5ff1c74
        private void UpdateAllPositions(IDictionary<string, object> node)
        {
            foreach (var key in node.Keys.ToList())
            {
                UpdatePosition(node, key);
            }
        }

        // PORTED_RVA: 0x5ff1e34
        private void UpdatePosition(IDictionary<string, object> node, string nodeKey)
        {
            var floatList = node.GetFloatList(nodeKey);
            if (floatList.Count == 0)
            {
                return;
            }
            Vector3 pos = floatList.GetVector3();
            Vector3 delta = pos == _leftBorder ? _newCenter * -2f : _newCenter;
            node[nodeKey] = new List<float>
            {
                pos.x + delta.x,
                pos.y + delta.y,
                pos.z + delta.z
            };
        }
    }
}
