// PORTED_CLASS: Assets.Core.Models.Users.Migrations.GasolineConsumptionReducePerkMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class GasolineConsumptionReducePerkMigration : Migration
    {
        private const float OneGradeIncrementAmount = 0.04f;

        // PORTED_RVA: 0x5fea3f4
        public GasolineConsumptionReducePerkMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fea3fc
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            int grade = player.GetOrCreateNode("perks").GetOrCreateNode("gasoline_consumption_reduce_perk").GetInt("current_grade", 0);
            var resources = player.GetOrCreateNode("resources");
            var perkRes = resources.GetOrCreateNode("gasoline_consumption_reduce_perk");
            perkRes["amount"] = grade * OneGradeIncrementAmount;
            resources["gasoline_consumption_reduce_perk"] = perkRes;
            player["resources"] = resources;
        }
    }
}
