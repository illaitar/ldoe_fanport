// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RestoreKitchenCookingMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RestoreKitchenCookingMigration : Migration
    {
        private readonly string _locationId;
        private readonly string _furnitureId;

        // PORTED_RVA: 0x602f94c
        public RestoreKitchenCookingMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _locationId = node.GetString("location", "");
            _furnitureId = node.GetString("furniture", "");
        }

        // PORTED_RVA: 0x602fa24
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            var locationNode = locationsNode.TryGetNode(_locationId);
            if (locationNode.Count == 0)
            {
                return;
            }

            var itemsNode = locationNode
                .GetOrCreateNode("builder")
                .GetOrCreateNode("furnitures")
                .GetOrCreateNode("items");

            foreach (var itemKey in itemsNode.Keys)
            {
                var itemNode = itemsNode.GetNode(itemKey);
                if (itemNode.GetString("description_id", "") != _furnitureId)
                {
                    continue;
                }

                var workbenchNode = itemNode.GetOrCreateNode("building").GetOrCreateNode("workbench");
                if (!workbenchNode.GetBool("is_working", false))
                {
                    continue;
                }

                var lastPaidPriceNode = workbenchNode.TryGetNode("last_paid_price");
                if (lastPaidPriceNode.Count == 0)
                {
                    continue;
                }

                var cellsNode = workbenchNode
                    .GetOrCreateNode("input_inventories")
                    .GetOrCreateNode("0")
                    .GetOrCreateNode("inventory")
                    .GetOrCreateNode("cells");

                int index = 0;
                foreach (var resourceId in lastPaidPriceNode.Keys)
                {
                    var amount = lastPaidPriceNode.GetInt(resourceId, 0);
                    var cellNode = cellsNode.GetOrCreateNode(index.ToString());
                    cellNode["stack_id"] = resourceId;
                    var stackNode = cellNode.GetOrCreateNode("stack");
                    stackNode["amount"] = amount;
                    cellNode["stack"] = stackNode;
                    cellsNode[index.ToString()] = cellNode;
                    index++;
                }

                workbenchNode["skip_progress"] = true;
            }
        }
    }
}
