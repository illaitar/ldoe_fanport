// PORTED_CLASS: Assets.Core.Models.Users.Migrations.FixCharacterHealthMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Resources.Description;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class FixCharacterHealthMigration : Migration
    {
        // PORTED_RVA: 0x5fe6218
        public FixCharacterHealthMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fe6220
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            if (!player.ContainsKey("character"))
            {
                return;
            }
            var character = player.GetNode("character");
            if (!character.ContainsKey("stats"))
            {
                return;
            }
            var stats = character.GetNode("stats");
            if (!stats.ContainsKey("health"))
            {
                return;
            }
            var health = stats.GetNode("health");
            int boost = player.GetOrCreateNode("perks").GetOrCreateNode("max_health_boost_perk").GetInt("current_grade", 0) * 2;
            var resources = player.GetOrCreateNode("resources");
            var perkRes = resources.GetOrCreateNode("max_health_boost_perk");
            perkRes["amount"] = boost;
            resources["max_health_boost_perk"] = perkRes;
            player["resources"] = resources;
            double maxHealth = Context.References.Avatars["player"].StatDescriptions.Get<LimitedResourceDescription>("health").MaxAmount.GetValue();
            health["boost"] = boost;
            if (health.GetInt("amount", 0) > maxHealth + boost)
            {
                health["amount"] = maxHealth + boost;
            }
        }
    }
}
