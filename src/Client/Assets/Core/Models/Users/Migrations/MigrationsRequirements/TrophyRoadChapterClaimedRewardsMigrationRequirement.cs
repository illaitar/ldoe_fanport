// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.TrophyRoadChapterClaimedRewardsMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class TrophyRoadChapterClaimedRewardsMigrationRequirement : MigrationRequirement
    {
        private readonly string _chapterId;
        private readonly string _partId;

        // PORTED_RVA: 0x6049b5c
        public TrophyRoadChapterClaimedRewardsMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _chapterId = descrNode.GetString("chapter_id", "");
            _partId = descrNode.GetString("part_id", "");
        }

        // PORTED_RVA: 0x6049c28
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            return node.GetOrCreateNode("player")
                .TryGetNode("trophy_road")
                .TryGetNode("chapters")
                .TryGetNode(_chapterId)
                .TryGetNode("parts")
                .TryGetNode(_partId)
                .GetBool("free_rewards_claimed", false);
        }
    }
}
