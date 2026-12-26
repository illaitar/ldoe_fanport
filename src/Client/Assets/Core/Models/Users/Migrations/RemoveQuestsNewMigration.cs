// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveQuestsNewMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveQuestsNewMigration : Migration
    {
        private readonly List<string> _questsNew;

        // PORTED_RVA: 0x60214a4
        public RemoveQuestsNewMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _questsNew = node.GetStringList("quests_new");
        }

        // PORTED_RVA: 0x602152c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var questsNewNode = playerNode.GetOrCreateNode("quests_new");
            foreach (var quest in _questsNew)
            {
                questsNewNode.Remove(quest);
            }
        }
    }
}
