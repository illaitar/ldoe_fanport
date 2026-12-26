// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ChangeBuilderGridMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ChangeBuilderGridMigration : Migration
    {
        private readonly string _location;
        private readonly string _fromGrid;
        private readonly string _toGrid;
        private readonly bool _fullRespawn;

        // PORTED_RVA: 0x5fc6ec4
        public ChangeBuilderGridMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _location = node.GetString("location", "home");
            _fromGrid = node.GetString("from_grid", null);
            _toGrid = node.GetString("to_grid", null);
            _fullRespawn = node.GetBool("full_respawn", false);
        }

        // PORTED_RVA: 0x5fc7010
        public override void Migrate(IDictionary<string, object> node)
        {
            if (string.IsNullOrEmpty(_fromGrid) || string.IsNullOrEmpty(_toGrid))
            {
                return;
            }
            var location = node.TryGetNode("locations").TryGetNode(_location);
            if (location == EmptyRaw.Default)
            {
                return;
            }
            var builder = location.TryGetNode("builder");
            if (builder == EmptyRaw.Default)
            {
                return;
            }
            if (builder.GetString("grid_id", null) != _fromGrid)
            {
                return;
            }
            var migrationData = Context.References.MigrationData;
            if (!migrationData.ContainsKey(_fromGrid) || !migrationData.ContainsKey(_toGrid))
            {
                return;
            }
            var fromGridData = migrationData.Get<BuilderGridMigrationData>(_fromGrid);
            var toGridData = migrationData.Get<BuilderGridMigrationData>(_toGrid);
            var fromRegions = ReadRegions(fromGridData);
            var toRegions = ReadRegions(toGridData);
            var unlocked = ReadCells(builder, "unlocked_cells");
            var forceUnlocked = new HashSet<string>();
            foreach (var kvp in toRegions)
            {
                if (kvp.Value.Overlaps(unlocked))
                {
                    forceUnlocked.Add(kvp.Key);
                }
            }
            RekeyAndDespawnObjects(location, fromRegions, toRegions, forceUnlocked);
            WarnOnDeferredRespawn(fromRegions, toRegions, forceUnlocked);
            WriteUnlockedCells(builder, toGridData, unlocked, toRegions, forceUnlocked);
            MarkScenariosDone(builder, toGridData);
            builder["grid_id"] = _toGrid;
        }

        // PORTED_RVA: 0x5fc7cc8
        private void RekeyAndDespawnObjects(IDictionary<string, object> location, Dictionary<string, HashSet<(int, int)>> fromRegions, Dictionary<string, HashSet<(int, int)>> toRegions, HashSet<string> forceUnlocked)
        {
            var items = location.TryGetNode("location_objects").TryGetNode("items");
            string prefix = _fromGrid + "__";
            var rekey = new Dictionary<string, string>();
            var despawn = new List<string>();
            foreach (var key in new List<string>(items.Keys))
            {
                string descriptionId = items.GetNode(key).GetString("description_id", "");
                if (string.IsNullOrEmpty(descriptionId) || !descriptionId.StartsWith(prefix))
                {
                    continue;
                }
                string regionName = descriptionId.Substring(prefix.Length);
                if (!fromRegions.TryGetValue(regionName, out var cells))
                {
                    continue;
                }
                string targetRegion = FindCellIdentical(cells, toRegions);
                if (targetRegion != null && !forceUnlocked.Contains(targetRegion))
                {
                    rekey[key] = string.Concat(_toGrid, "__", targetRegion);
                }
                else
                {
                    despawn.Add(key);
                }
            }
            foreach (var kvp in rekey)
            {
                var objNode = items.GetNode(kvp.Key);
                objNode["description_id"] = kvp.Value;
                var itemNode = objNode.TryGetNode("item");
                if (itemNode != EmptyRaw.Default)
                {
                    itemNode["location_object_id"] = kvp.Value;
                }
            }
            foreach (var key in despawn)
            {
                items.Remove(key);
            }
        }

        // PORTED_RVA: 0x5fc85c0
        private void WarnOnDeferredRespawn(Dictionary<string, HashSet<(int, int)>> fromRegions, Dictionary<string, HashSet<(int, int)>> toRegions, HashSet<string> forceUnlocked)
        {
            var kept = new HashSet<string>();
            foreach (var kvp in fromRegions)
            {
                string match = FindCellIdentical(kvp.Value, toRegions);
                if (match != null)
                {
                    kept.Add(match);
                }
            }
            foreach (var region in toRegions.Keys)
            {
                if (!kept.Contains(region) && !forceUnlocked.Contains(region))
                {
                }
            }
        }

        // PORTED_RVA: 0x5fc88f8
        private static void WriteUnlockedCells(IDictionary<string, object> builder, BuilderGridMigrationData toGrid, HashSet<(int, int)> unlocked, Dictionary<string, HashSet<(int, int)>> toRegions, HashSet<string> forceUnlocked)
        {
            var result = new HashSet<(int, int)>();
            foreach (var cell in unlocked)
            {
                if (toGrid.IsCellLockedByDefault(cell.Item1, cell.Item2))
                {
                    result.Add(cell);
                }
            }
            foreach (var region in forceUnlocked)
            {
                foreach (var cell in toRegions[region])
                {
                    result.Add(cell);
                }
            }
            var list = new List<object>();
            foreach (var cell in result)
            {
                var pair = new List<object>();
                pair.Add(cell.Item1);
                pair.Add(cell.Item2);
                list.Add(pair);
            }
            builder["unlocked_cells"] = list;
        }

        // PORTED_RVA: 0x5fc9018
        private static void MarkScenariosDone(IDictionary<string, object> builder, BuilderGridMigrationData toGrid)
        {
            var done = new HashSet<string>(builder.GetStringList("spawn_scenarios_done"));
            foreach (var scenarioId in toGrid.SpawnScenarioIds)
            {
                if (!string.IsNullOrEmpty(scenarioId))
                {
                    done.Add(scenarioId);
                }
            }
            var list = new List<object>();
            foreach (var scenarioId in done)
            {
                list.Add(scenarioId);
            }
            builder["spawn_scenarios_done"] = list;
        }

        // PORTED_RVA: 0x5fc74b4
        private static Dictionary<string, HashSet<(int, int)>> ReadRegions(BuilderGridMigrationData grid)
        {
            var result = new Dictionary<string, HashSet<(int, int)>>();
            foreach (var regionName in grid.RegionNames)
            {
                if (grid.TryGetRegionCells(regionName, out var cells))
                {
                    var set = new HashSet<(int, int)>();
                    foreach (var cell in cells)
                    {
                        set.Add(cell);
                    }
                    result[regionName] = set;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5fc7ae0
        private static HashSet<(int, int)> ReadCells(IDictionary<string, object> node, string key)
        {
            var result = new HashSet<(int, int)>();
            var list = node.GetObjectList(key);
            if (list == null)
            {
                return result;
            }
            for (int i = 0; i < list.Count; i++)
            {
                var coords = list.GetIntList(i);
                if (coords.Count > 1)
                {
                    result.Add((coords[0], coords[1]));
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5fc958c
        private static string FindCellIdentical(HashSet<(int, int)> cells, Dictionary<string, HashSet<(int, int)>> regions)
        {
            foreach (var kvp in regions)
            {
                if (kvp.Value.SetEquals(cells))
                {
                    return kvp.Key;
                }
            }
            return null;
        }
    }
}
