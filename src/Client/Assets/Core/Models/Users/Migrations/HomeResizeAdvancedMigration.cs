// PORTED_CLASS: Assets.Core.Models.Users.Migrations.HomeResizeAdvancedMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.Migrations
{
    public class HomeResizeAdvancedMigration : Migration
    {
        private const string SpawnPositionKey = "spawn_position";
        private const string PointsOfInterestKey = "points_of_interest";
        private const string PlayerKey = "player";
        private const string CharacterKey = "character";
        private const string GlobalMapKey = "global_map";
        private const string GlobalMapLocationIdKey = "global_map_location_id";
        private static readonly string[] _collections = new[]
        {
            "location_objects",
            "loot_objects",
            "resource_objects",
            "drag_box_objects",
            "transports",
            "campfires",
            "characters"
        };

        private readonly Vector3 _gridDelta;
        private readonly Vector3 _borderDelta;
        private readonly Vector3 _oldGridStart;
        private readonly bool _splitByGridStart;

        // PORTED_RVA: 0x5ff2104
        public HomeResizeAdvancedMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _gridDelta = node.GetFloatList("grid_delta").GetVector3();
            var borderDeltaList = node.GetFloatList("border_delta");
            var oldGridStartList = node.GetFloatList("old_grid_start");
            if (borderDeltaList.Count == 3 && oldGridStartList.Count == 3)
            {
                _splitByGridStart = true;
                _borderDelta = borderDeltaList.GetVector3();
                _oldGridStart = oldGridStartList.GetVector3();
            }
            else
            {
                _splitByGridStart = false;
                _borderDelta = _gridDelta;
                _oldGridStart = Vector3.zero;
            }
        }

        // PORTED_RVA: 0x5ff2298
        public override void Migrate(IDictionary<string, object> node)
        {
            var home = node.TryGetNode("locations").TryGetNode("home");
            foreach (var collection in _collections)
            {
                var items = home.TryGetNode(collection).TryGetNode("items").ToList();
                foreach (var kvp in items)
                {
                    if (kvp.Value is IDictionary<string, object> entry)
                    {
                        var item = entry.TryGetNode("item");
                        Shift(item, "position");
                        Shift(item, SpawnPositionKey);
                        ShiftAll(item.TryGetNode(PointsOfInterestKey));
                    }
                }
            }
            ShiftAll(home.TryGetNode(PointsOfInterestKey));
            MovePlayer(node);
        }

        // PORTED_RVA: 0x5ff29f0
        private void MovePlayer(IDictionary<string, object> node)
        {
            var player = node.TryGetNode(PlayerKey);
            if (player.TryGetNode(GlobalMapKey).GetString(GlobalMapLocationIdKey, "") != "home")
            {
                return;
            }
            Shift(player.TryGetNode(CharacterKey), "position");
        }

        // PORTED_RVA: 0x5ff2830
        private void ShiftAll(IDictionary<string, object> node)
        {
            foreach (var key in node.Keys.ToList())
            {
                Shift(node, key);
            }
        }

        // PORTED_RVA: 0x5ff25e4
        private void Shift(IDictionary<string, object> node, string key)
        {
            if (!node.TryGetValue(key, out var val) || val == null || val is string || val is IDictionary<string, object> || !(val is IEnumerable))
            {
                return;
            }
            var floatList = node.GetFloatList(key);
            if (floatList.Count != 3)
            {
                return;
            }
            Vector3 v = floatList.GetVector3();
            float dx;
            float dz;
            if (!_splitByGridStart)
            {
                dx = _gridDelta.x;
                dz = _gridDelta.z;
            }
            else
            {
                dx = v.x >= _oldGridStart.x ? _gridDelta.x : _borderDelta.x;
                dz = v.z >= _oldGridStart.z ? _gridDelta.z : _borderDelta.z;
            }
            node[key] = new List<float>
            {
                v.x + dx,
                v.y,
                v.z + dz
            };
        }
    }
}
