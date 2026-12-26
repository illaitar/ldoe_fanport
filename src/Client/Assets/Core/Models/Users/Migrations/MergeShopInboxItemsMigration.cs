// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MergeShopInboxItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class MergeShopInboxItemsMigration : Migration
    {
        private readonly HashSet<string> _noneMergeItems;

        // PORTED_RVA: 0x5ff9ac0
        public MergeShopInboxItemsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _noneMergeItems = new HashSet<string>(node.GetStringList("items"));
        }

        // PORTED_RVA: 0x5ff9b90
        public override void Migrate(IDictionary<string, object> node)
        {
            var shopInbox = node.GetNode("player").GetOrCreateNode("shop_inbox");
            var merged = new Dictionary<string, object>();
            var items = shopInbox.GetObjectList("items");
            for (int i = 0; i < items.Count; i++)
            {
                var item = (IDictionary<string, object>)items[i];
                int count = item.GetInt("count", 0);
                string slots = item.GetString("slots", "");
                bool allZeros = true;
                for (int j = 0; j < slots.Length; j++)
                {
                    if (slots[j] != '0')
                    {
                        allZeros = false;
                        break;
                    }
                }
                if (allZeros)
                {
                    slots = "";
                }
                string key = item.GetString("id", "") + slots;
                double startTs = item.GetDouble("start_ts", 0d);
                if (!_noneMergeItems.Contains(key))
                {
                    if (!merged.ContainsKey(key))
                    {
                        merged.Add(key, item);
                    }
                    else
                    {
                        var existing = (IDictionary<string, object>)merged[key];
                        int existingCount = existing.GetInt("count", 0);
                        double existingStartTs = existing.GetDouble("start_ts", 0d);
                        existing["count"] = existingCount + count;
                        existing["start_ts"] = Math.Max(existingStartTs, startTs);
                    }
                    items.RemoveAt(i);
                    i--;
                }
            }
            foreach (var kvp in merged)
            {
                items.Add(kvp.Value);
            }
            shopInbox["items"] = items;
        }
    }
}
