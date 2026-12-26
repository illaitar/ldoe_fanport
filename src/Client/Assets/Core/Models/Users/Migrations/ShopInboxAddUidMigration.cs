// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ShopInboxAddUidMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ShopInboxAddUidMigration : Migration
    {
        // PORTED_RVA: 0x603324c
        public ShopInboxAddUidMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x6033254
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            if (!playerNode.ContainsKey("shop_inbox"))
            {
                return;
            }

            var shopInboxNode = playerNode.GetNode("shop_inbox");
            var items = shopInboxNode.GetObjectList("items");
            for (int i = 0; i < items.Count; i++)
            {
                ((IDictionary<string, object>)items[i])["uid"] = i;
            }

            shopInboxNode["index"] = items.Count;
        }
    }
}
