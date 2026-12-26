// PORTED_CLASS: Assets.Core.Models.Builder.Grid.LockableBuilderGridDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Grid
{
    public class LockableBuilderGridDescription : TypedDescription, IBuilderGridDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IReadOnlyCollection<string> _spawnScenarioIds;
        private readonly HashSet<(int, int)> _defaultUnlockedCells;
        private readonly Dictionary<string, HashSet<(int, int)>> _regions;
        private readonly HashSet<(int, int)> _disabledCells;

        // PORTED_RVA: 0x5ed7800
        public bool HasLockMechanism => true;
        // PORTED_RVA: 0x5ed7808
        public IReadOnlyCollection<string> SpawnScenarioIds => _spawnScenarioIds;
        // PORTED_RVA: 0x5ed7810
        public IReadOnlyCollection<(int, int)> DefaultUnlockedCells => _defaultUnlockedCells;
        // PORTED_RVA: 0x5ed7818
        public IReadOnlyCollection<string> RegionNames => _regions.Keys;
        // PORTED_RVA: 0x5ed7868
        public IReadOnlyCollection<(int, int)> DisabledCells => _disabledCells;

        // PORTED_RVA: 0x5ed7870
        public LockableBuilderGridDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            List<string> spawnScenarios = descrNode.GetStringList("spawn_scenarios");
            string spawnScenario = descrNode.GetString("spawn_scenario", null);
            if (!string.IsNullOrEmpty(spawnScenario) && !spawnScenarios.Contains(spawnScenario))
            {
                spawnScenarios.Add(spawnScenario);
            }
            _spawnScenarioIds = spawnScenarios;
            _defaultUnlockedCells = ParseDefaultUnlockedCells(descrNode);
            _regions = ParseRegions(descrNode);
            _disabledCells = ParseCellList(descrNode, "disabled_cells");
        }

        // PORTED_RVA: 0x5ed80e8
        public IBuilderGridDescription Resolve(IEntity player)
        {
            return this;
        }

        // PORTED_RVA: 0x5ed80ec
        public bool IsCellLockedByDefault(int x, int y)
        {
            return !_defaultUnlockedCells.Contains((x, y));
        }

        // PORTED_RVA: 0x5ed8194
        public bool IsCellDisabled(int x, int y)
        {
            return _disabledCells.Contains((x, y));
        }

        // PORTED_RVA: 0x5ed8238
        public bool TryGetRegionCells(string region, out IReadOnlyCollection<(int, int)> cells)
        {
            if (region != null && _regions.TryGetValue(region, out HashSet<(int, int)> regionCells))
            {
                cells = regionCells;
                return true;
            }
            cells = Array.Empty<(int, int)>();
            return false;
        }

        // PORTED_RVA: 0x5ed7a34
        private static HashSet<(int, int)> ParseDefaultUnlockedCells(IDictionary<string, object> descrNode)
        {
            return ParseCellList(descrNode, "default_unlocked_cells");
        }

        // PORTED_RVA: 0x5ed7a7c
        private static Dictionary<string, HashSet<(int, int)>> ParseRegions(IDictionary<string, object> descrNode)
        {
            Dictionary<string, HashSet<(int, int)>> regions = new Dictionary<string, HashSet<(int, int)>>();
            if (!descrNode.ContainsKey("regions"))
            {
                return regions;
            }
            foreach (KeyValuePair<string, object> kvp in descrNode.GetNode("regions"))
            {
                if (kvp.Value is IDictionary<string, object> regionNode)
                {
                    regions[kvp.Key] = ParseCellList(regionNode, "cells");
                }
            }
            return regions;
        }

        // PORTED_RVA: 0x5ed7e84
        private static HashSet<(int, int)> ParseCellList(IDictionary<string, object> node, string key)
        {
            HashSet<(int, int)> cells = new HashSet<(int, int)>();
            if (!node.ContainsKey(key))
            {
                return cells;
            }
            IList<object> list = node.GetObjectList(key);
            for (int i = 0; i < list.Count; i++)
            {
                List<int> coords = list.GetIntList(i);
                if (coords.Count >= 2)
                {
                    cells.Add((coords[0], coords[1]));
                }
            }
            return cells;
        }
    }
}
