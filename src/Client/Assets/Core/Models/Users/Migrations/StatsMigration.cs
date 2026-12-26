// PORTED_CLASS: Assets.Core.Models.Users.Migrations.StatsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class StatsMigration : Migration
    {
        private readonly IDictionary<string, object> _stats;

        // PORTED_RVA: 0x6035214
        public StatsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _stats = node.GetNode("stats");
        }

        // PORTED_RVA: 0x6035294
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> player = node.TryGetNode("player");
            MigrateStats(player);
            node["player"] = player;
        }

        // PORTED_RVA: 0x6035380
        private void MigrateStats(IDictionary<string, object> playerNode)
        {
            IDictionary<string, object> characterNode = playerNode.GetOrCreateNode("character");
            IDictionary<string, object> statsNode = characterNode.GetOrCreateNode("stats");
            foreach (string key in _stats.Keys)
            {
                statsNode[key] = _stats[key];
            }

            characterNode["stats"] = statsNode;
            playerNode["character"] = characterNode;
        }
    }
}
