// PORTED_CLASS: Assets.Core.Models.Users.Migrations.AddInboxItems
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class AddInboxItems : Migration
    {
        private readonly List<MigrationsInboxItemInfo> _inboxItemsInfoList;

        // PORTED_RVA: 0x5fb8f50
        public AddInboxItems(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            IList<IDictionary<string, object>> itemsNodes = node.GetNodeList("shop_inbox_items");
            _inboxItemsInfoList = new List<MigrationsInboxItemInfo>(itemsNodes.Count);
            foreach (IDictionary<string, object> itemNode in itemsNodes)
            {
                _inboxItemsInfoList.Add(new MigrationsInboxItemInfo(itemNode));
            }
        }

        // PORTED_RVA: 0x5fb939c
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrationHelper.AddToShopInboxItems(Context, node, _inboxItemsInfoList);
        }
    }
}
