// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.PlayerLevelMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class PlayerLevelMigrationRequirement : MigrationRequirement
    {
        private readonly int _level;

        // PORTED_RVA: 0x6049528
        public PlayerLevelMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _level = descrNode.GetInt("level", 0);
        }

        // PORTED_RVA: 0x6049598
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            int currentLevel = node.GetOrCreateNode("player")
                .TryGetNode("resources")
                .TryGetNode("experience")
                .GetInt("current_level", 0);
            return currentLevel >= _level;
        }
    }
}
