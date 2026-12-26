// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveQuestsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveQuestsMigration : Migration
    {
        private readonly List<string> _quests;

        // PORTED_RVA: 0x6021224
        public RemoveQuestsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _quests = node.GetStringList("quests");
        }

        // PORTED_RVA: 0x60212ac
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var questsNode = playerNode.GetOrCreateNode("quests");
            foreach (var quest in _quests)
            {
                questsNode.Remove(quest);
            }
        }
    }
}
