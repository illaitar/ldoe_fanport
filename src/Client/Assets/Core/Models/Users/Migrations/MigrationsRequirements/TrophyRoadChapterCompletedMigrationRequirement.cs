// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.TrophyRoadChapterCompletedMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class TrophyRoadChapterCompletedMigrationRequirement : MigrationRequirement
    {
        private readonly string _chapterId;
        private readonly string _partId;

        // PORTED_RVA: 0x6049d30
        public TrophyRoadChapterCompletedMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _chapterId = descrNode.GetString("chapter_id", "");
            _partId = descrNode.GetString("part_id", "");
        }

        // PORTED_RVA: 0x6049dfc
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            return MigrationHelper.GetTrophyRoadChapterPartCompletedState(node, _chapterId, _partId);
        }
    }
}
