// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveInventoryItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveInventoryItemsMigration : InventoriesMigration
    {
        private readonly HashSet<string> _items;

        // PORTED_RVA: 0x601e53c
        public RemoveInventoryItemsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _items = node.GetHashSetString("items");
        }

        // PORTED_RVA: 0x601e5bc
        protected override void MigrateEquipment(IDictionary<string, object> characterNode)
        {
        }

        // PORTED_RVA: 0x601e5c0
        protected override int MigrateCell(IDictionary<string, object> cellNode)
        {
            var stackId = cellNode.GetString("stack_id", "");
            if (!_items.Contains(stackId))
            {
                return 0;
            }

            var amount = cellNode.TryGetNode("stack").GetInt("amount", 1);
            cellNode.Clear();
            return amount;
        }

        // PORTED_RVA: 0x601e734
        protected override int MigrateInbox(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            var items = shopInboxNode.GetObjectList("items");
            int total = 0;

            foreach (var itemId in _items)
            {
                for (int i = items.Count - 1; i >= 0; i--)
                {
                    var itemNode = items[i].AsNode();
                    if (itemId == itemNode.GetString("id", ""))
                    {
                        total += itemNode.GetInt("count", 0);
                        items.RemoveAt(i);
                    }
                }
            }

            shopInboxNode["items"] = items;
            return total;
        }

        // PORTED_RVA: 0x601eba0
        protected override void Compensate(IDictionary<string, object> node, int migratedCellsCount)
        {
        }
    }
}
