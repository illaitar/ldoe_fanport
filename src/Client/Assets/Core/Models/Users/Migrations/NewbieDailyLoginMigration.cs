// PORTED_CLASS: Assets.Core.Models.Users.Migrations.NewbieDailyLoginMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class NewbieDailyLoginMigration : Migration
    {
        private int NewbieDailyLoginDuration;

        // PORTED_RVA: 0x5fffcf8
        public NewbieDailyLoginMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            NewbieDailyLoginDuration = node.GetInt("newbie_daily_login_duration", 0);
        }

        // PORTED_RVA: 0x5fffd7c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var firstLaunchTs = playerNode.GetDouble("first_launch_ts", 0.0);
            var now = Context.TsNow.Now;
            var periodEndTs = firstLaunchTs + NewbieDailyLoginDuration;
            if (now > firstLaunchTs + 1.0 || now <= periodEndTs)
            {
                var resourcesNode = playerNode.GetOrCreateNode("resources");
                var showedDays = resourcesNode.GetOrCreateNode("daily_dialog_checked_days_showed").GetDouble("amount", 0.0);
                var checkedDays = resourcesNode.GetOrCreateNode("daily_dialog_checked_days").GetDouble("amount", 0.0);
                var claimedDays = resourcesNode.GetOrCreateNode("daily_login_reward_claimed").GetDouble("amount", 0.0);

                var dailyLoginNode = playerNode.GetOrCreateNode("daily_login");
                dailyLoginNode["showed_days_count"] = showedDays;
                dailyLoginNode["checked_days_count"] = checkedDays;
                dailyLoginNode["claimed_days_count"] = claimedDays;
                dailyLoginNode["current_period_start_ts"] = firstLaunchTs;
                dailyLoginNode["current_period_end_ts"] = periodEndTs;
                dailyLoginNode["current_set_id"] = "newbie";
            }
        }
    }
}
