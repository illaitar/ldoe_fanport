// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveSyncBattlePassMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveSyncBattlePassMigration : Migration
    {
        private readonly IReadOnlyList<IDictionary<string, int>> _rewards;
        private readonly IReadOnlyList<IDictionary<string, int>> _counters;

        // PORTED_RVA: 0x6022320
        public RemoveSyncBattlePassMigration(IDictionary<string, object> migrationNode, MigrationContext context)
            : base(migrationNode, context)
        {
            var rewards = new List<IDictionary<string, int>>();
            var counters = new List<IDictionary<string, int>>();
            var questsNode = migrationNode.GetNode("quests");
            foreach (var questObj in questsNode.Values)
            {
                var questNode = (IDictionary<string, object>)questObj;
                rewards.Add(questNode.GetNode("rewards").ToIntDictionary());
                counters.Add(questNode.GetNode("counters").ToIntDictionary());
            }

            _rewards = rewards;
            _counters = counters;
        }

        // PORTED_RVA: 0x60228a0
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            var syncBattlePassNode = playerNode.GetOrCreateNode("sync_battle_pass");
            var questsNode = syncBattlePassNode.GetOrCreateNode("quests");
            var uid = shopInboxNode.GetInt("index", 0);
            var shopItems = shopInboxNode.GetObjectList("items");
            var existentItems = MigrationHelper.GetExistentInboxItemsWithIds(shopItems);

            for (int i = 0; i < _rewards.Count; i++)
            {
                var questKey = i.ToString();
                if (!questsNode.ContainsKey(questKey))
                {
                    continue;
                }

                var questNode = questsNode.GetNode(questKey);
                if (questNode.GetBool("claimed", false))
                {
                    continue;
                }

                var counters = _counters[i];
                var tasks = questNode.GetNode("tasks").ToIntDictionary();
                if (tasks.Count != counters.Count)
                {
                    continue;
                }

                if (!counters.Keys.Aggregate(true, (current, counter) => current & counters[counter] == tasks[counter]))
                {
                    continue;
                }

                var rewards = _rewards[i];
                foreach (var rewardId in rewards.Keys)
                {
                    if (existentItems.ContainsKey(rewardId))
                    {
                        var existingItem = shopItems[existentItems[rewardId]].AsNode();
                        if (!existingItem.ContainsKey("slots")
                            || existingItem.GetString("slots", "").ToCharArray().Aggregate(true, (empty, slot) => empty & slot == '0'))
                        {
                            var count = existingItem.GetLong("count", 0L);
                            existingItem["count"] = count + rewards[rewardId];
                            continue;
                        }
                    }

                    var newItem = new Dictionary<string, object>
                    {
                        ["id"] = rewardId,
                        ["count"] = (long)rewards[rewardId],
                        ["uid"] = uid++,
                        ["start_ts"] = Context.TsNow.Now
                    };
                    existentItems[rewardId] = shopItems.Count;
                    shopItems.Add(newItem);
                }

                shopInboxNode["index"] = uid;
                shopInboxNode["items"] = shopItems;
                if (playerNode.ContainsKey("sync_battle_pass"))
                {
                    playerNode.Remove("sync_battle_pass");
                }
            }
        }
    }
}
