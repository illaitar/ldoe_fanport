// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CollectionItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class CollectionItemsMigration : Migration
    {
        private readonly string _furnitureDescriptionId;
        private readonly string _locationId;
        private readonly Dictionary<string, Tuple<int, string>> _items;

        // PORTED_RVA: 0x5fd0ee8
        public CollectionItemsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _furnitureDescriptionId = node.GetString("furniture_description_id", "");
            _locationId = node.GetString("location_id", "home");
            var itemsNode = node.TryGetNode("items");
            _items = new Dictionary<string, Tuple<int, string>>();
            foreach (var kvp in itemsNode)
            {
                var itemNode = (IDictionary<string, object>)kvp.Value;
                _items[kvp.Key] = new Tuple<int, string>(itemNode.GetInt("count", 0), itemNode.GetString("inbox_item_id", ""));
            }
        }

        // PORTED_RVA: 0x5fd140c
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            if (!locations.ContainsKey(_locationId))
            {
                return;
            }
            var location = locations.GetOrCreateNode(_locationId);
            var builder = location.GetOrCreateNode("builder");
            var furnitures = builder.GetOrCreateNode("furnitures");
            var furnitureItems = furnitures.GetOrCreateNode("items");
            var player = node.GetOrCreateNode("player");
            var shopInbox = player.GetOrCreateNode("shop_inbox");
            var shopItems = shopInbox.GetObjectList("items");
            foreach (var kvp in furnitureItems)
            {
                var furniture = (IDictionary<string, object>)kvp.Value;
                if (furniture.GetString("description_id", "") == _furnitureDescriptionId)
                {
                    var building = furniture.GetOrCreateNode("building");
                    var collection = building.GetOrCreateNode("collection");
                    var collections = collection.GetOrCreateNode("collections");
                    bool completed = collection.GetBool("completed", false);
                    foreach (var itemKvp in _items)
                    {
                        if (collections.ContainsKey(itemKvp.Key))
                        {
                            int currentCount = collections.GetInt(itemKvp.Key, 0);
                            int requiredCount = itemKvp.Value.Item1;
                            if (requiredCount == 0)
                            {
                                collections.Remove(itemKvp.Key);
                            }
                            int diff = currentCount - requiredCount;
                            if (!completed && diff > 0)
                            {
                                AddItems(itemKvp.Value.Item2, diff, shopItems);
                            }
                        }
                    }
                    shopInbox["items"] = shopItems;
                    player["shop_inbox"] = shopInbox;
                    node["player"] = player;
                    collection["collections"] = collections;
                    building["collection"] = collection;
                    furniture["building"] = building;
                    furnitureItems[kvp.Key] = furniture;
                    furnitures["items"] = furnitureItems;
                    builder["furnitures"] = furnitures;
                    location["builder"] = builder;
                    locations[_locationId] = location;
                    node["locations"] = locations;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5fd220c
        private void AddItems(string itemId, int itemsCount, IList<object> shopItems)
        {
            var dict = new Dictionary<string, object>();
            dict["id"] = itemId;
            dict["count"] = itemsCount;
            dict["start_ts"] = Context.TsNow.Now;
            shopItems.Add(dict);
        }
    }
}
