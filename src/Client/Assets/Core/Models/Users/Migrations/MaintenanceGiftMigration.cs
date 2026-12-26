// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MaintenanceGiftMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class MaintenanceGiftMigration : Migration
    {
        private readonly ITsNow _tsNow;

        // PORTED_RVA: 0x5ff9230
        public MaintenanceGiftMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _tsNow = context.TsNow;
        }

        // PORTED_RVA: 0x5ff9268
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            double firstLaunchTs = player.GetDouble("first_launch_ts", 0d);
            if (firstLaunchTs <= 0.0 || firstLaunchTs >= 1516638938.0)
            {
                return;
            }
            var shopInbox = player.GetOrCreateNode("shop_inbox");
            var items = shopInbox.GetObjectList("items");
            var box = new Dictionary<string, object>();
            box["id"] = "compensation_box";
            box["count"] = 1;
            box["start_ts"] = _tsNow.Now;
            items.Add(box);
            shopInbox["items"] = items;
            player["shop_inbox"] = shopInbox;
        }
    }
}
