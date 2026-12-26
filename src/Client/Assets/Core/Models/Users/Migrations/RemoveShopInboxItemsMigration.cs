// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveShopInboxItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveShopInboxItemsMigration : Migration
    {
        private readonly HashSet<string> _items;

        // PORTED_RVA: 0x6021724
        public RemoveShopInboxItemsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _items = new HashSet<string>(node.GetStringList("items"));
        }

        // PORTED_RVA: 0x60217fc
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            var items = shopInboxNode.GetObjectList("items");
            foreach (var itemId in _items)
            {
                for (int i = items.Count - 1; i >= 0; i--)
                {
                    var itemNode = items[i].AsNode();
                    if (itemId == itemNode.GetString("id", ""))
                    {
                        items.RemoveAt(i);
                    }
                }
            }

            shopInboxNode["items"] = items;
        }
    }
}
