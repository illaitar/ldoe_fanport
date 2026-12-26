// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrateCookingRecipesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class MigrateCookingRecipesMigration : Migration
    {
        private readonly string _workbenchId;
        private readonly Dictionary<string, string> _recipeRewards;
        private readonly Dictionary<string, string> _outputReplacements;
        private readonly Dictionary<string, string> _resourceBoolFlags;

        // PORTED_RVA: 0x5ffa3c8
        public MigrateCookingRecipesMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _workbenchId = node.GetString("workbench_id", "");
            _recipeRewards = new Dictionary<string, string>();
            var recipeRewards = node.TryGetNode("recipe_rewards");
            foreach (var key in recipeRewards.Keys)
            {
                _recipeRewards[key] = recipeRewards.GetString(key, "");
            }
            _outputReplacements = new Dictionary<string, string>();
            var outputReplacements = node.TryGetNode("output_replacements");
            foreach (var key in outputReplacements.Keys)
            {
                _outputReplacements[key] = outputReplacements.GetString(key, "");
            }
            _resourceBoolFlags = new Dictionary<string, string>();
            var resourceBoolFlags = node.TryGetNode("resource_bool_flags");
            foreach (var key in resourceBoolFlags.Keys)
            {
                _resourceBoolFlags[key] = resourceBoolFlags.GetString(key, "");
            }
        }

        // PORTED_RVA: 0x5ffae30
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrateWorkbenches(node);
            ActivateBoolFlags(node);
        }

        // PORTED_RVA: 0x5ffae58
        private void MigrateWorkbenches(IDictionary<string, object> node)
        {
            var inboxItems = new List<MigrationsInboxItemInfo>();
            var home = node.GetOrCreateNode("locations").TryGetNode("home");
            if (home.Count == 0)
            {
                return;
            }
            var items = home.GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
            foreach (var kvp in items)
            {
                var furniture = items.GetNode(kvp.Key);
                if (furniture.GetString("description_id", "") != _workbenchId)
                {
                    continue;
                }
                var workbench = furniture.GetOrCreateNode("building").GetOrCreateNode("workbench");
                if (workbench.GetBool("is_working", false))
                {
                    string recipe = workbench.GetString("recipe", "");
                    if (_recipeRewards.TryGetValue(recipe, out var rewardId))
                    {
                        inboxItems.Add(new MigrationsInboxItemInfo(rewardId, 1, null, null));
                        ClearInventoryGroup(workbench, "input_inventories");
                        workbench["is_working"] = false;
                        workbench["recipe"] = "";
                        workbench["progress"] = 0d;
                        workbench["cooking_end_ts"] = 0d;
                        workbench["cooking_time"] = 0d;
                    }
                }
                ReplaceOutputItems(workbench, inboxItems);
            }
            if (inboxItems.Count > 0)
            {
                MigrationHelper.AddToShopInboxItems(Context, node, inboxItems);
            }
        }

        // PORTED_RVA: 0x5ffc0ec
        private void ReplaceOutputItems(IDictionary<string, object> workbench, List<MigrationsInboxItemInfo> inboxItems)
        {
            var outputInventories = workbench.TryGetNode("output_inventories");
            foreach (var invKvp in outputInventories)
            {
                var cells = outputInventories.GetNode(invKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    var cellNode = cells.GetNode(cellKvp.Key);
                    string stackId = cellNode.GetString("stack_id", "");
                    if (!string.IsNullOrEmpty(stackId) && _outputReplacements.TryGetValue(stackId, out var replacementId))
                    {
                        int amount = cellNode.TryGetNode("stack").GetInt("amount", 1);
                        inboxItems.Add(new MigrationsInboxItemInfo(replacementId, amount, null, null));
                        cellNode.Clear();
                    }
                }
            }
        }

        // PORTED_RVA: 0x5ffbb0c
        private void ClearInventoryGroup(IDictionary<string, object> workbench, string groupKey)
        {
            var groupNode = workbench.TryGetNode(groupKey);
            foreach (var invKvp in groupNode)
            {
                var cells = groupNode.GetNode(invKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    cells.GetNode(cellKvp.Key).Clear();
                }
            }
        }

        // PORTED_RVA: 0x5ffb814
        private void ActivateBoolFlags(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            var boolFlags = player.GetHashSetString("bool_flags");
            bool changed = false;
            foreach (var kvp in _resourceBoolFlags)
            {
                if (MigrationHelper.GetResourceValue(node, kvp.Key) >= 1.0 && !boolFlags.Contains(kvp.Value))
                {
                    changed = true;
                    boolFlags.Add(kvp.Value);
                }
            }
            if (changed)
            {
                player["bool_flags"] = boolFlags.ToList<object>();
            }
        }
    }
}
