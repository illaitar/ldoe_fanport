// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ResearchesToResourceMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ResearchesToResourceMigration : Migration
    {
        private Dictionary<string, ResearchMigrationItem> _researches;

        // PORTED_RVA: 0x602ccc0
        public ResearchesToResourceMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _researches = new Dictionary<string, ResearchMigrationItem>();
            var researchesNode = node.TryGetNode("researches");
            foreach (var researchId in researchesNode.Keys)
            {
                _researches[researchId] = new ResearchMigrationItem(researchId, researchesNode.GetNode(researchId));
            }
        }

        // PORTED_RVA: 0x602d208
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.TryGetNode("player");
            foreach (var item in _researches.Values)
            {
                item.MigratePlayerNode(playerNode);
            }

            node["player"] = playerNode;
        }
    }
}
