// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CalculateAndRemoveInventoryItemMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class CalculateAndRemoveInventoryItemMigration : InventoriesMigration
    {
        private readonly List<string> _items;
        private readonly string _countResourceId;
        private int _count;

        // PORTED_RVA: 0x5fc3430
        public CalculateAndRemoveInventoryItemMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _items = node.GetStringList("items");
            _countResourceId = node.GetString("count_resource", "");
        }

        // PORTED_RVA: 0x5fc3504
        protected override int MigrateInbox(IDictionary<string, object> node)
        {
            IDictionary<string, object> playerNode = node.GetNode("player");
            IDictionary<string, object> resourcesNode = playerNode.GetNode("resources");
            IDictionary<string, object> shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            IList<object> itemsList = shopInboxNode.GetObjectList("items");
            int i = 0;
            while (i < itemsList.Count)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)itemsList[i];
                if (!_items.Contains(itemNode.GetString("id", "")))
                {
                    i++;
                }
                else
                {
                    _count += itemNode.GetInt("count", 0);
                    itemsList.RemoveAt(i);
                }
            }
            shopInboxNode["items"] = itemsList;
            IDictionary<string, object> resourceNode = resourcesNode.GetOrCreateNode(_countResourceId);
            resourceNode["amount"] = _count;
            resourcesNode[_countResourceId] = resourceNode;
            return _count;
        }

        // PORTED_RVA: 0x5fc39f4
        protected override int MigrateCell(IDictionary<string, object> cellNode)
        {
            string stackId = cellNode.GetString("stack_id", "");
            if (!_items.Contains(stackId))
            {
                return 0;
            }
            int amount = cellNode.GetNode("stack").GetInt("amount", 0);
            _count += amount;
            cellNode.Clear();
            return amount;
        }

        // PORTED_RVA: 0x5fc3b74
        protected override void Compensate(IDictionary<string, object> node, int migratedCellsCount)
        {
        }
    }
}
