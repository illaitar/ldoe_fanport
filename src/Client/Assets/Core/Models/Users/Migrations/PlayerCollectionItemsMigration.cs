// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PlayerCollectionItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PlayerCollectionItemsMigration : Migration
    {
        private readonly string _collectionId;
        private readonly Dictionary<string, Tuple<int, string>> _items;
        private readonly Dictionary<string, List<IDictionary<string, object>>> _sortedItems = new Dictionary<string, List<IDictionary<string, object>>>();
        private readonly InboxMigrationData _inboxMigrationData;

        // PORTED_RVA: 0x600197c
        public PlayerCollectionItemsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _collectionId = node.GetString("collection_id", "");
            var itemsNode = node.TryGetNode("items");
            _items = new Dictionary<string, Tuple<int, string>>();
            foreach (var itemPair in itemsNode)
            {
                var itemNode = (IDictionary<string, object>)itemPair.Value;
                var count = itemNode.GetInt("count", 0);
                var inboxItemId = itemNode.GetString("inbox_item_id", "");
                _items[itemPair.Key] = new Tuple<int, string>(count, inboxItemId);
            }

            var migrationDataKey = node.GetString("migration_data_key", "");
            _inboxMigrationData = context.References.MigrationData.Get<InboxMigrationData>(migrationDataKey);
        }

        // PORTED_RVA: 0x6001f38
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var collectionsNode = playerNode.GetOrCreateNode("collections");
            var shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            var shopItems = shopInboxNode.GetObjectList("items");
            FillShopItemsSortedList(shopItems);

            var collectionNode = collectionsNode.TryGetNode(_collectionId);
            if (collectionNode.Count != 0)
            {
                MigrateCollection(collectionNode, playerNode, collectionsNode);
            }

            SaveShopItems(shopItems);
            shopInboxNode["items"] = shopItems;
            playerNode["shop_inbox"] = shopInboxNode;
            node["player"] = playerNode;
        }

        // PORTED_RVA: 0x60025a8
        private void MigrateCollection(IDictionary<string, object> collectionNode, IDictionary<string, object> playerNode, IDictionary<string, object> collectionsNode)
        {
            if (collectionNode.GetBool("completed", false))
            {
                return;
            }

            var collectionItemsNode = collectionNode.GetOrCreateNode("collections");
            foreach (var itemPair in _items)
            {
                if (collectionItemsNode.ContainsKey(itemPair.Key))
                {
                    var currentCount = collectionItemsNode.GetInt(itemPair.Key, 0);
                    var targetCount = itemPair.Value.Item1;
                    if (targetCount == 0)
                    {
                        collectionItemsNode.Remove(itemPair.Key);
                    }

                    var delta = currentCount - targetCount;
                    if (delta > 0)
                    {
                        collectionItemsNode[itemPair.Key] = targetCount;
                        var inboxItemId = itemPair.Value.Item2;
                        var item = GetItem(inboxItemId, delta);
                        var maxAmount = _inboxMigrationData.GetStackMaxAmount(inboxItemId);
                        MigrationHelper.AddSortItem(_sortedItems, item, maxAmount);
                    }
                }
            }

            collectionNode["collections"] = collectionItemsNode;
            playerNode["collections"] = collectionsNode;
        }

        // PORTED_RVA: 0x6002dd4
        private Dictionary<string, object> GetItem(string itemId, int itemsCount)
        {
            return new Dictionary<string, object>
            {
                ["id"] = itemId,
                ["count"] = itemsCount,
                ["start_ts"] = Context.TsNow.Now
            };
        }

        // PORTED_RVA: 0x6002238
        private void FillShopItemsSortedList(IList<object> shopItems)
        {
            foreach (var itemObj in shopItems)
            {
                var itemNode = (IDictionary<string, object>)itemObj;
                var itemId = itemNode.GetString("id", "");
                var maxAmount = _inboxMigrationData.GetStackMaxAmount(itemId);
                MigrationHelper.AddSortItem(_sortedItems, itemNode, maxAmount);
            }
        }

        // PORTED_RVA: 0x6002a90
        private void SaveShopItems(IList<object> shopItems)
        {
            shopItems.Clear();
            foreach (var itemList in _sortedItems.Values)
            {
                foreach (var item in itemList)
                {
                    shopItems.Add(item);
                }
            }
        }
    }
}
