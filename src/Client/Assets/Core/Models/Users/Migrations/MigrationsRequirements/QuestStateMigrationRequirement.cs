// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.QuestStateMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class QuestStateMigrationRequirement : MigrationRequirement
    {
        private readonly string _questId;
        private readonly int _questState;

        // PORTED_RVA: 0x6049670
        public QuestStateMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _questId = descrNode.GetString("quest", "");
            _questState = descrNode.GetInt("state", 0);
        }

        // PORTED_RVA: 0x6049734
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            return MigrationHelper.GetQuestState(node, _questId) == _questState;
        }
    }
}
