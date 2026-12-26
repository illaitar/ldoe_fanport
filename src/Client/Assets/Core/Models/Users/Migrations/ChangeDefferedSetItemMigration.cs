// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ChangeDefferedSetItemMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ChangeDefferedSetItemMigration : Migration
    {
        private readonly List<string> _defferedSetItems;

        // PORTED_RVA: 0x5fc9714
        public ChangeDefferedSetItemMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _defferedSetItems = node.GetStringList("items");
        }

        // PORTED_RVA: 0x5fc9794
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            if (!player.ContainsKey("shop_inbox"))
            {
                return;
            }
            var items = player.GetNode("shop_inbox").GetObjectList("items");
            for (int i = 0; i < items.Count; i++)
            {
                var item = (IDictionary<string, object>)items[i];
                if (_defferedSetItems.Contains(item.GetString("id", "")))
                {
                    MigrateDefferedSetItem(item);
                }
            }
        }

        // PORTED_RVA: 0x5fc9a78
        private void MigrateDefferedSetItem(IDictionary<string, object> node)
        {
            if (node.ContainsKey("gotten_rewards"))
            {
                int gottenRewards = node.GetNode("gotten_rewards").GetInt("0", 0);
                node.Remove("gotten_rewards");
                node.Add("gotten_coins_count_rewards", gottenRewards);
            }
        }
    }
}
