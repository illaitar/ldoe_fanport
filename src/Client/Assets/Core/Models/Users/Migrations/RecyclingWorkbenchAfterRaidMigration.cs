// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RecyclingWorkbenchAfterRaidMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RecyclingWorkbenchAfterRaidMigration : Migration
    {
        private readonly TagInventoryCellDescription _cellDescription;

        // PORTED_RVA: 0x600f1f0
        public RecyclingWorkbenchAfterRaidMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var workbenchDescription = context.References.Workbenches["workbench_recycling"];
            var inventoryDescription = context.References.Inventories[workbenchDescription.InputInventory];
            _cellDescription = (TagInventoryCellDescription)inventoryDescription.Cells["0"];
        }

        // PORTED_RVA: 0x600f404
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationPair in locationsNode)
            {
                var locationNode = locationsNode.GetNode(locationPair.Key);
                var furnituresItems = locationNode
                    .GetOrCreateNode("builder")
                    .GetOrCreateNode("furnitures")
                    .GetOrCreateNode("items");

                foreach (var furniturePair in furnituresItems)
                {
                    var furnitureNode = furnituresItems.GetNode(furniturePair.Key);
                    if (furnitureNode.GetString("description_id", "") == "workbench_recycling")
                    {
                        var cellsNode = furnitureNode
                            .GetOrCreateNode("building")
                            .GetOrCreateNode("workbench")
                            .GetOrCreateNode("input_inventories")
                            .GetOrCreateNode("0")
                            .GetOrCreateNode("inventory")
                            .GetOrCreateNode("cells");

                        foreach (var cellPair in cellsNode)
                        {
                            var cellNode = cellsNode.GetNode(cellPair.Key);
                            var stackId = cellNode.GetString("stack_id", "");
                            if (!Context.References.InventoryStacks.TryGetValue(stackId, out var stackDescription)
                                || !stackDescription.Tags.Contains(_cellDescription.Tag))
                            {
                                cellNode.Clear();
                            }
                        }
                    }
                }
            }
        }
    }
}
