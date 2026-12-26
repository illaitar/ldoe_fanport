// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PushCharactersFromRectMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using UnityEngine;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PushCharactersFromRectMigration : Migration
    {
        private const string CharactersKey = "characters";
        private const string CollectionsKey = "collections";
        private const string SpawnPositionKey = "spawn_position";
        private const string PointsOfInterestKey = "points_of_interest";
        private readonly string _location;
        private readonly List<string> _collections;
        private readonly float _minX;
        private readonly float _maxX;
        private readonly float _minZ;
        private readonly float _maxZ;
        private readonly Vector4 _border;

        // PORTED_RVA: 0x6006db8
        public PushCharactersFromRectMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _location = node.GetString("location", "");
            if (string.IsNullOrEmpty(_location))
            {
                _location = "home";
            }

            _collections = node.GetStringList(CollectionsKey);
            if (_collections.Count == 0)
            {
                _collections.Add(CharactersKey);
            }

            var rect = node.GetVector4("rect");
            _minX = rect.x;
            _maxX = rect.x + rect.z;
            _minZ = rect.y;
            _maxZ = rect.y + rect.w;
            _border = node.GetVector4("border");
        }

        // PORTED_RVA: 0x6006fe8
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.TryGetNode("locations");
            var locationNode = locationsNode.TryGetNode(_location);
            foreach (var collection in _collections)
            {
                var collectionNode = locationNode.TryGetNode(collection);
                var itemsNode = collectionNode.TryGetNode("items");
                foreach (var entry in itemsNode)
                {
                    var entryNode = (IDictionary<string, object>)entry.Value;
                    var itemNode = entryNode.TryGetNode("item");
                    TryProject(itemNode, "position");
                    TryProject(itemNode, SpawnPositionKey);
                    var pointsOfInterest = itemNode.TryGetNode(PointsOfInterestKey);
                    foreach (var key in pointsOfInterest.Keys.ToList())
                    {
                        TryProject(pointsOfInterest, key);
                    }
                }
            }
        }

        // PORTED_RVA: 0x600766c
        private void TryProject(IDictionary<string, object> node, string key)
        {
            var rawPosition = node.GetFloatList(key);
            if (rawPosition.Count == 0)
            {
                return;
            }

            var position = rawPosition.GetVector3();
            if (position.x < _minX || position.x > _maxX || position.z < _minZ || position.z > _maxZ)
            {
                return;
            }

            var projected = ProjectToNearestBorder(position);
            node[key] = new List<float> { projected.x, projected.y, projected.z };
        }

        // PORTED_RVA: 0x60077f8
        private Vector3 ProjectToNearestBorder(Vector3 position)
        {
            var dxMin = position.x - _border.x;
            var maxBorderX = _border.x + _border.z;
            var dxMax = maxBorderX - position.x;
            var dzMin = position.z - _border.y;
            var maxBorderZ = _border.y + _border.w;
            var dzMax = maxBorderZ - position.z;

            var minDist = Math.Min(Math.Min(dxMin, dxMax), Math.Min(dzMin, dzMax));
            if (minDist == dxMin)
            {
                return new Vector3(_border.x, position.y, position.z);
            }

            if (minDist == dxMax)
            {
                return new Vector3(maxBorderX, position.y, position.z);
            }

            if (minDist == dzMin)
            {
                return new Vector3(position.x, position.y, _border.y);
            }

            return new Vector3(position.x, position.y, maxBorderZ);
        }
    }
}
