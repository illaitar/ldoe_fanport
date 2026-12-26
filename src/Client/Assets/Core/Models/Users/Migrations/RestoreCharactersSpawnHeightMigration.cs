// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RestoreCharactersSpawnHeightMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using UnityEngine;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class RestoreCharactersSpawnHeightMigration : Migration
    {
        private const float SpawnPointTolerance = 0.01f;
        private const float HeightTolerance = 0.005f;
        private readonly Dictionary<string, List<Vector3>> _spawnPoints = new Dictionary<string, List<Vector3>>();

        // PORTED_RVA: 0x602e848
        public RestoreCharactersSpawnHeightMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var pointsNode = node.GetNode("points");
            foreach (var pointKey in pointsNode.Keys)
            {
                var rawPoints = pointsNode.GetObjectList(pointKey);
                var vectors = new List<Vector3>(rawPoints.Count);
                for (int i = 0; i < rawPoints.Count; i++)
                {
                    vectors.Add(rawPoints.GetFloatList(i).GetVector3());
                }

                _spawnPoints[pointKey] = vectors;
            }
        }

        // PORTED_RVA: 0x602ee1c
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.TryGetNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var itemsNode = locationsNode.TryGetNode(locationKey).TryGetNode("characters").TryGetNode("items");
                foreach (var itemPair in itemsNode)
                {
                    var characterNode = (IDictionary<string, object>)itemPair.Value;
                    TryRestoreHeight(characterNode);
                }
            }
        }

        // PORTED_RVA: 0x602f460
        private void TryRestoreHeight(IDictionary<string, object> characterNode)
        {
            var itemNode = characterNode.TryGetNode("item");
            if (itemNode.GetDouble("death_ts", 0.0) > 0.0)
            {
                return;
            }

            var descriptionId = characterNode.GetString("description_id", "");
            if (!_spawnPoints.TryGetValue(descriptionId, out var points))
            {
                return;
            }

            var rawPosition = itemNode.GetFloatList("position");
            if (rawPosition.Count < 3)
            {
                return;
            }

            var position = rawPosition.GetVector3();
            if (TryFindSpawnHeight(points, position, out var height))
            {
                itemNode["position"] = new List<float> { position.x, height, position.z };
            }
        }

        // PORTED_RVA: 0x602f7ac
        private static bool TryFindSpawnHeight(List<Vector3> points, Vector3 position, out float height)
        {
            height = float.MinValue;
            bool found = false;
            foreach (var point in points)
            {
                if (Math.Abs(point.x - position.x) <= SpawnPointTolerance
                    && Math.Abs(point.z - position.z) <= SpawnPointTolerance
                    && point.y < position.y - HeightTolerance
                    && point.y > height)
                {
                    found = true;
                    height = point.y;
                }
            }

            return found;
        }
    }
}
