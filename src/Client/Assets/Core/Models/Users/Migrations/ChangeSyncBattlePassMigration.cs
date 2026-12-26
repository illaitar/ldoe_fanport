// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ChangeSyncBattlePassMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ChangeSyncBattlePassMigration : Migration
    {
        private readonly IDictionary<string, IDictionary<string, int>> _counters;

        // PORTED_RVA: 0x5fca3b4
        public ChangeSyncBattlePassMigration(IDictionary<string, object> migrationNode, MigrationContext context) : base(migrationNode, context)
        {
            _counters = migrationNode.GetNode("counters").ToDictionary(
                x => x.Key,
                y =>
                {
                    var node = (IDictionary<string, object>)y.Value;
                    var dict = new Dictionary<string, int>();
                    foreach (var key in node.Keys)
                    {
                        dict.Add(key, node.GetInt(key, 0));
                    }
                    return (IDictionary<string, int>)dict;
                });
        }

        // PORTED_RVA: 0x5fca5b4
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            if (!player.ContainsKey("sync_battle_pass"))
            {
                return;
            }
            var battlePass = player.GetNode("sync_battle_pass");
            int currentQuest = battlePass.GetInt("current_quest", -1);
            if (currentQuest < 0)
            {
                return;
            }
            string currentQuestStr = currentQuest.ToString();
            var quests = battlePass.GetNode("quests");
            foreach (var key in quests.Keys)
            {
                var quest = quests.GetNode(key);
                if (!quest.GetBool("claimed", false) && key == currentQuestStr)
                {
                    ClearCurrentQuest(quest);
                }
                else
                {
                    var tasks = quest.GetNode("tasks");
                    foreach (var taskKey in _counters[key].Keys)
                    {
                        tasks[taskKey] = _counters[key][taskKey];
                    }
                }
            }
        }

        // PORTED_RVA: 0x5fcaf68
        private void ClearCurrentQuest(IDictionary<string, object> quest)
        {
            var tasks = quest.GetNode("tasks");
            var keys = new List<string>();
            foreach (var key in tasks.Keys)
            {
                keys.Add(key);
            }
            foreach (var key in keys)
            {
                tasks[key] = 0;
            }
        }
    }
}
