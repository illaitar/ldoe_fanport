// PORTED_CLASS: Assets.Core.Models.Users.Migrations.InitPlayerPerksMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class InitPlayerPerksMigration : Migration
    {
        // PORTED_RVA: 0x5ff2d20
        public InitPlayerPerksMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5ff2d28
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            var resources = player.GetOrCreateNode("resources");
            if (resources.GetOrCreateNode("fix_migration_perks").GetDouble("amount", 0d) >= 1.0)
            {
                return;
            }
            var perks = player.GetOrCreateNode("perks");
            var perkSlots = player.GetOrCreateNode("perk_slots");

            var autoMode = perks.GetOrCreateNode("auto_mode_perk");
            if (autoMode.GetInt("current_grade", 0) == 0)
            {
                autoMode["current_grade"] = 1;
                perks["auto_mode_perk"] = autoMode;
                var leftSlot = perkSlots.GetOrCreateNode("left");
                leftSlot["current_perk"] = "auto_mode_perk";
                leftSlot["cooldown_ts"] = 0;
                perkSlots["left"] = leftSlot;
            }

            var stealthMode = perks.GetOrCreateNode("stealth_mode_perk");
            if (stealthMode.GetInt("current_grade", 0) == 0)
            {
                stealthMode["current_grade"] = 1;
                perks["stealth_mode_perk"] = stealthMode;
                var rightSlot = perkSlots.GetOrCreateNode("right");
                rightSlot["current_perk"] = "stealth_mode_perk";
                rightSlot["cooldown_ts"] = 0;
                perkSlots["right"] = rightSlot;
            }

            var bikeDriving = perks.GetOrCreateNode("bike_driving_perk_1");
            if (resources.GetOrCreateNode("motorcycle").GetDouble("amount", 0d) > 0.0 && bikeDriving.GetInt("current_grade", 0) == 0)
            {
                bikeDriving["current_grade"] = 1;
                perks["bike_driving_perk_1"] = bikeDriving;
            }

            var coldWeather = perks.GetOrCreateNode("cold_weather_surviving_perk_1");
            if (resources.GetOrCreateNode("tier").GetDouble("amount", 0d) > 0.0 && coldWeather.GetInt("current_grade", 0) == 0)
            {
                coldWeather["current_grade"] = 1;
                perks["cold_weather_surviving_perk_1"] = coldWeather;
            }

            player["perks"] = perks;
            player["perk_slots"] = perkSlots;
        }
    }
}
