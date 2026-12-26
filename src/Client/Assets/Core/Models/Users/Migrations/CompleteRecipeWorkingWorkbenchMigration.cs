// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CompleteRecipeWorkingWorkbenchMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class CompleteRecipeWorkingWorkbenchMigration : Migration
    {
        private readonly string _workbench;
        private readonly HashSet<string> _inventoryCellsKeys;
        private readonly Dictionary<string, List<(string, IntPrivate)>> _recipes = new Dictionary<string, List<(string, IntPrivate)>>();

        // PORTED_RVA: 0x5fd5acc
        public CompleteRecipeWorkingWorkbenchMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _workbench = node.GetString("workbench", "");
            _inventoryCellsKeys = node.GetHashSetString("inventory_cells_keys");
            var recipesNode = node.GetNode("recipes");
            foreach (var key in recipesNode.Keys)
            {
                var recipeItems = new List<(string, IntPrivate)>();
                foreach (var itemObj in recipesNode.GetObjectList(key))
                {
                    var itemList = itemObj as IList<object>;
                    string itemId = itemList.GetString(0, "");
                    int count = itemList.GetInt(1, 0);
                    recipeItems.Add((itemId, new IntPrivate(count)));
                }
                _recipes.Add(key, recipeItems);
            }
        }

        // PORTED_RVA: 0x5fd632c
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            foreach (var locKvp in locations)
            {
                var locNode = locations.GetNode(locKvp.Key);
                var items = locNode.GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
                foreach (var itemKvp in items)
                {
                    var furniture = items.GetNode(itemKvp.Key);
                    if (furniture.GetString("description_id", "") == _workbench)
                    {
                        var workbench = furniture.GetOrCreateNode("building").GetOrCreateNode("workbench");
                        string recipe = workbench.GetString("recipe", "");
                        if (_recipes.TryGetValue(recipe, out var recipeItems) && workbench.GetBool("is_working", false))
                        {
                            var cells = workbench.GetOrCreateNode("input_inventories").GetOrCreateNode("0").GetOrCreateNode("inventory").GetOrCreateNode("cells");
                            var foundStacks = new HashSet<string>();
                            foreach (var recipeItem in recipeItems)
                            {
                                foreach (var cellKvp in cells)
                                {
                                    var cellNode = cells.GetNode(cellKvp.Key);
                                    string stackId = cellNode.GetString("stack_id", "");
                                    if (stackId != recipeItem.Item1)
                                    {
                                        continue;
                                    }
                                    foundStacks.Add(stackId);
                                    var stackNode = cellNode.GetNode("stack");
                                    if (stackNode.GetInt("amount", 0) < recipeItem.Item2.GetValue())
                                    {
                                        stackNode["amount"] = recipeItem.Item2.GetValue();
                                    }
                                }
                            }
                            foreach (var missingItem in recipeItems.Where(recipeItem => !foundStacks.Contains(recipeItem.Item1)).ToList())
                            {
                                foreach (var cellKey in _inventoryCellsKeys)
                                {
                                    if (!cells.ContainsKey(cellKey) || string.IsNullOrEmpty(cells.GetNode(cellKey).GetString("stack_id", "")))
                                    {
                                        var cellNode = cells.GetOrCreateNode(cellKey);
                                        var stackNode = cellNode.GetOrCreateNode("stack");
                                        stackNode["amount"] = missingItem.Item2.GetValue();
                                        cellNode["stack_id"] = missingItem.Item1;
                                        cellNode["stack"] = stackNode;
                                        cells[cellKey] = cellNode;
                                        break;
                                    }
                                }
                            }
                            workbench["skip_progress"] = true;
                        }
                    }
                }
            }
        }
    }
}
