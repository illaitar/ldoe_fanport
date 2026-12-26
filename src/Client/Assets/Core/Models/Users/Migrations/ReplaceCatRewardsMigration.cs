// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReplaceCatRewardsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class ReplaceCatRewardsMigration : Migration
    {
        private readonly Dictionary<string, string> _replacements;

        // PORTED_RVA: 0x6026d98
        public ReplaceCatRewardsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _replacements = new Dictionary<string, string>();
            var replacementsNode = node.TryGetNode("replacements");
            foreach (var pair in replacementsNode)
            {
                _replacements[pair.Key] = pair.Value.ToString();
            }
        }

        // PORTED_RVA: 0x6027134
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var playerInventories = playerNode.GetOrCreateNode("player_inventories");
            var catsAtHome = playerInventories.TryGetNode("cats_at_home");
            if (catsAtHome == null)
            {
                return;
            }

            foreach (var catKey in catsAtHome.Keys)
            {
                var catNode = catsAtHome.GetNode(catKey);
                var cellsNode = catNode.GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKey in cellsNode.Keys)
                {
                    var cellNode = cellsNode.GetNode(cellKey);
                    var stackNode = cellNode.TryGetNode("stack");
                    if (stackNode != null)
                    {
                        var rewards = stackNode.GetObjectList("rewards");
                        for (int i = 0; i < rewards.Count; i++)
                        {
                            var rewardId = rewards[i]?.ToString();
                            if (rewardId != null && _replacements.TryGetValue(rewardId, out var newRewardId))
                            {
                                rewards[i] = newRewardId;
                            }
                        }

                        stackNode["rewards"] = rewards;
                    }
                }
            }
        }
    }
}
