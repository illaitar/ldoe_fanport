// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ResearchReversionMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ResearchReversionMigration : Migration
    {
        private List<ResearchReversionItem> _researchReversionItems;

        // PORTED_RVA: 0x602c1d0
        public ResearchReversionMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var researchesNode = node.GetNode("researches");
            _researchReversionItems = new List<ResearchReversionItem>();
            foreach (var pair in researchesNode)
            {
                _researchReversionItems.Add(new ResearchReversionItem(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }

        // PORTED_RVA: 0x602c72c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.TryGetNode("player");
            foreach (var item in _researchReversionItems)
            {
                item.MigratePlayer(playerNode);
            }
        }
    }
}
