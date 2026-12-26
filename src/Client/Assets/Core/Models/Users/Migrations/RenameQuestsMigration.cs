// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RenameQuestsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RenameQuestsMigration : Migration
    {
        private readonly Dictionary<string, string> _oldToNewQuestsIdsAssociation;

        // PORTED_RVA: 0x6025418
        public RenameQuestsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _oldToNewQuestsIdsAssociation = node.GetDictionaryStringString("old_to_new_quests_ids_association");
        }

        // PORTED_RVA: 0x60254a0
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var questsNewNode = playerNode.GetOrCreateNode("quests_new");
            foreach (var pair in _oldToNewQuestsIdsAssociation)
            {
                if (questsNewNode.TryGetValue(pair.Key, out var value))
                {
                    questsNewNode.Remove(pair.Key);
                    questsNewNode.Add(pair.Value, value);
                }
            }
        }
    }
}
