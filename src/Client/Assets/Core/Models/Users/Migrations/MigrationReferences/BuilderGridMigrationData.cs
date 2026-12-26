// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationReferences.BuilderGridMigrationData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationReferences
{
    public class BuilderGridMigrationData : BaseMigrationData
    {
        private readonly HashSet<(int, int)> _defaultUnlockedCells;
        private readonly Dictionary<string, HashSet<(int, int)>> _regions;
        private readonly List<string> _spawnScenarios;

        // PORTED_RVA: 0x604a654
        public IReadOnlyCollection<string> RegionNames => _regions.Keys;

        // PORTED_RVA: 0x604a6a4
        public IReadOnlyCollection<string> SpawnScenarioIds => _spawnScenarios;

        // PORTED_RVA: 0x6049e18
        public BuilderGridMigrationData(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _defaultUnlockedCells = ParseCellList(descrNode, "default_unlocked_cells");
            _regions = ParseRegions(descrNode);
            _spawnScenarios = descrNode.GetStringList("spawn_scenarios");
            string spawnScenario = descrNode.GetString("spawn_scenario", "");
            if (!string.IsNullOrEmpty(spawnScenario) && !_spawnScenarios.Contains(spawnScenario))
            {
                _spawnScenarios.Add(spawnScenario);
            }
        }

        // PORTED_RVA: 0x604a6ac
        public bool IsCellLockedByDefault(int x, int y)
        {
            return !_defaultUnlockedCells.Contains((x, y));
        }

        // PORTED_RVA: 0x604a754
        public bool TryGetRegionCells(string region, out IReadOnlyCollection<(int, int)> cells)
        {
            if (region != null && _regions.TryGetValue(region, out HashSet<(int, int)> result))
            {
                cells = result;
                return true;
            }
            cells = Array.Empty<(int, int)>();
            return false;
        }

        // PORTED_RVA: 0x604a24c
        private static Dictionary<string, HashSet<(int, int)>> ParseRegions(IDictionary<string, object> descrNode)
        {
            Dictionary<string, HashSet<(int, int)>> result = new Dictionary<string, HashSet<(int, int)>>();
            if (!descrNode.ContainsKey("regions"))
            {
                return result;
            }
            IDictionary<string, object> regionsNode = descrNode.GetNode("regions");
            foreach (KeyValuePair<string, object> kvp in regionsNode)
            {
                if (kvp.Value is IDictionary<string, object> regionNode)
                {
                    result[kvp.Key] = ParseCellList(regionNode, "cells");
                }
            }
            return result;
        }

        // PORTED_RVA: 0x6049fe8
        private static HashSet<(int, int)> ParseCellList(IDictionary<string, object> node, string key)
        {
            HashSet<(int, int)> result = new HashSet<(int, int)>();
            if (!node.ContainsKey(key))
            {
                return result;
            }
            IList<object> list = node.GetObjectList(key);
            for (int i = 0; i < list.Count; i++)
            {
                List<int> coords = list.GetIntList(i);
                if (coords.Count > 1)
                {
                    result.Add((coords[0], coords[1]));
                }
            }
            return result;
        }
    }
}
