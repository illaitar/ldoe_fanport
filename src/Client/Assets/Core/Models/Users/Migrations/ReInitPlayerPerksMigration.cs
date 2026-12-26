// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReInitPlayerPerksMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ReInitPlayerPerksMigration : Migration
    {
        // PORTED_RVA: 0x6007f4c
        public ReInitPlayerPerksMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x6007f7c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var resourcesNode = playerNode.GetOrCreateNode("resources");
            var fixMigrationPerks = resourcesNode.GetOrCreateNode("fix_migration_perks");
            if (fixMigrationPerks.GetDouble("amount", 0.0) >= 1.0)
            {
                return;
            }

            var perksNode = playerNode.GetOrCreateNode("perks");
            var perkSlotsNode = playerNode.GetOrCreateNode("perk_slots");

            var autoModeNode = perksNode.GetOrCreateNode("auto_mode_perk");
            if (autoModeNode.GetInt("current_grade", 0) == 0)
            {
                autoModeNode["current_grade"] = 1;
                perksNode["auto_mode_perk"] = autoModeNode;

                var leftSlotNode = perkSlotsNode.GetOrCreateNode("left");
                leftSlotNode["current_perk"] = "auto_mode_perk";
                leftSlotNode["cooldown_ts"] = 0;
                perkSlotsNode["left"] = leftSlotNode;
            }

            var stealthModeNode = perksNode.GetOrCreateNode("stealth_mode_perk");
            if (stealthModeNode.GetInt("current_grade", 0) == 0)
            {
                stealthModeNode["current_grade"] = 1;
                perksNode["stealth_mode_perk"] = stealthModeNode;

                var rightSlotNode = perkSlotsNode.GetOrCreateNode("right");
                rightSlotNode["current_perk"] = "stealth_mode_perk";
                rightSlotNode["cooldown_ts"] = 0;
                perkSlotsNode["right"] = rightSlotNode;
            }

            playerNode["perks"] = perksNode;
            playerNode["perk_slots"] = perkSlotsNode;
        }
    }
}
