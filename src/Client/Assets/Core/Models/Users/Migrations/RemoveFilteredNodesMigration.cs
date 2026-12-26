// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveFilteredNodesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class RemoveFilteredNodesMigration : Migration
    {
        private const string _itemKey = "item";
        private const string _indexKey = "index";
        private const string _idKey = "id";
        private readonly MigrationPathSegment[] _path;
        private readonly MigrationPathSegment[] _itemPath;
        private readonly MigrationPathSegment[] _gridPath;
        private readonly HashSet<string> _excludeKeys;
        private readonly HashSet<string> _values;
        private readonly string _filterKey;
        private readonly MigrationPathVisitor _processRoots;
        private readonly MigrationPathVisitor _removeMatchingItems;
        private readonly MigrationPathVisitor _clearGridCells;
        private readonly HashSet<string> _removedKeys = new HashSet<string>();
        private readonly List<string> _keysBuffer = new List<string>();

        // PORTED_RVA: 0x601c24c
        public RemoveFilteredNodesMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _path = MigrationPathParser.ParsePath(node.GetString("path", ""));
            _itemPath = MigrationPathParser.ParsePath(node.GetString("item_path", ""));
            var gridPathStr = node.GetString("grid_path", null);
            _gridPath = string.IsNullOrEmpty(gridPathStr) ? null : MigrationPathParser.ParsePath(gridPathStr);
            _excludeKeys = node.GetHashSetString("exclude_keys");
            _values = node.GetHashSetString("values");
            _filterKey = node.GetString("filter_key", "");
            _processRoots = ProcessRoots;
            _removeMatchingItems = RemoveMatchingItems;
            _clearGridCells = ClearGridCells;
        }

        // PORTED_RVA: 0x601c5b0
        public override void Migrate(IDictionary<string, object> node)
        {
            if (_values.Count == 0 || string.IsNullOrEmpty(_filterKey))
            {
                return;
            }

            MigrationPathWalker.Walk(node, _path, _processRoots);
        }

        // PORTED_RVA: 0x601c630
        private bool ProcessRoots(IDictionary<string, object> parent, string leafKey)
        {
            var rootsNode = parent.TryGetNode(leafKey);
            bool modified = false;
            foreach (var rootKey in rootsNode.Keys)
            {
                if (_excludeKeys.Contains(rootKey))
                {
                    continue;
                }

                var rootNode = rootsNode.TryGetNode(rootKey);
                if (rootNode.Count == 0)
                {
                    continue;
                }

                _removedKeys.Clear();
                MigrationPathWalker.Walk(rootNode, _itemPath, _removeMatchingItems);
                if (_removedKeys.Count != 0)
                {
                    if (_gridPath != null)
                    {
                        MigrationPathWalker.Walk(rootNode, _gridPath, _clearGridCells);
                    }

                    modified = true;
                }
            }

            return modified;
        }

        // PORTED_RVA: 0x601ca78
        private bool RemoveMatchingItems(IDictionary<string, object> parent, string leafKey)
        {
            var itemsNode = parent.TryGetNode(leafKey);
            foreach (var itemKey in itemsNode.Keys)
            {
                var itemNode = itemsNode.TryGetNode(itemKey);
                var value = itemNode.GetString(_filterKey, "");
                if (_values.Contains(value))
                {
                    _removedKeys.Add(itemKey);
                }
            }

            foreach (var removedKey in _removedKeys)
            {
                itemsNode.Remove(removedKey);
            }

            return _removedKeys.Count > 0;
        }

        // PORTED_RVA: 0x601cf50
        private bool ClearGridCells(IDictionary<string, object> parent, string leafKey)
        {
            var gridsNode = parent.TryGetNode(leafKey);
            bool modified = false;
            foreach (var gridKey in gridsNode.Keys)
            {
                var gridNode = gridsNode.TryGetNode(gridKey);
                _keysBuffer.Clear();
                foreach (var cellKey in gridNode.Keys)
                {
                    var cellNode = gridNode.TryGetNode(cellKey);
                    var itemNode = cellNode.TryGetNode(_itemKey);
                    var index = itemNode.GetString(_indexKey, "");
                    if (_removedKeys.Contains(index))
                    {
                        var id = itemNode.GetString(_idKey, "");
                        if (_values.Contains(id))
                        {
                            _keysBuffer.Add(cellKey);
                        }
                    }
                }

                foreach (var key in _keysBuffer)
                {
                    gridNode.Remove(key);
                    modified = true;
                }
            }

            return modified;
        }
    }
}
