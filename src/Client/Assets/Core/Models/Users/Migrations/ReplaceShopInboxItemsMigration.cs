// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReplaceShopInboxItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class ReplaceShopInboxItemsMigration : Migration
    {
        private readonly IDictionary<string, object> _items;

        // PORTED_RVA: 0x602914c
        public ReplaceShopInboxItemsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _items = node.GetNode("items");
        }

        // PORTED_RVA: 0x60291cc
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            var shopItemsToAdd = new List<object>();
            var shopItems = shopInboxNode.GetObjectList("items");

            for (int i = shopItems.Count - 1; i >= 0; i--)
            {
                var itemNode = shopItems.GetNode(i);
                var id = itemNode.GetString("id", "");
                var count = itemNode.GetInt("count", 0);
                if (_items.ContainsKey(id))
                {
                    shopItems.RemoveAt(i);
                    AddItems((id, count), shopItemsToAdd);
                }
            }

            shopItems.AddListRange(shopItemsToAdd);
        }

        // PORTED_RVA: 0x602951c
        private void AddItems((string, int) shopItem, IList<object> shopItemsToAdd)
        {
            var replacements = _items.GetNodeList(shopItem.Item1);
            foreach (var replacement in replacements)
            {
                var itemId = replacement.GetString("item", "");
                var count = replacement.GetInt("count", shopItem.Item2);
                shopItemsToAdd.Add(BuildNewItem(itemId, count));
            }
        }

        // PORTED_RVA: 0x60298e8
        private Dictionary<string, object> BuildNewItem(string itemId, int itemsCount)
        {
            return new Dictionary<string, object>
            {
                ["id"] = itemId,
                ["count"] = itemsCount,
                ["start_ts"] = Context.TsNow.Now
            };
        }
    }
}
