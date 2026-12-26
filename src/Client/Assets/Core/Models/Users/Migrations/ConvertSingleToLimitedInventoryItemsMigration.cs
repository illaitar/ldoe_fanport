// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ConvertSingleToLimitedInventoryItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ConvertSingleToLimitedInventoryItemsMigration : InventoriesMigration
    {
        private readonly HashSet<string> _items;

        // PORTED_RVA: 0x5fe3c50
        public ConvertSingleToLimitedInventoryItemsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _items = node.GetHashSetString("items");
        }

        // PORTED_RVA: 0x5fe3dd8
        protected override int MigrateCell(IDictionary<string, object> cellNode)
        {
            string stackId = cellNode.GetString("stack_id", "");
            if (!_items.Contains(stackId))
            {
                return 0;
            }
            var stack = cellNode.TryGetNode("stack", new Dictionary<string, object>());
            if (!stack.ContainsKey("amount"))
            {
                stack.Add("amount", 1);
            }
            cellNode["stack"] = stack;
            return 0;
        }

        // PORTED_RVA: 0x5fe407c
        protected override int MigrateInbox(IDictionary<string, object> node)
        {
            return 0;
        }

        // PORTED_RVA: 0x5fe4084
        protected override void Compensate(IDictionary<string, object> node, int migratedCellsCount)
        {
        }
    }
}
