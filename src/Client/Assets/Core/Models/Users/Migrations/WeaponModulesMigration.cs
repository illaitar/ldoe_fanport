// PORTED_CLASS: Assets.Core.Models.Users.Migrations.WeaponModulesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class WeaponModulesMigration : InventoriesMigration
    {
        private readonly HashSet<string> _stackIds;
        private readonly IDictionary<string, WeaponStackMigrationInfo> _stacks;

        // PORTED_RVA: 0x603a1a0
        public WeaponModulesMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _stacks = new Dictionary<string, WeaponStackMigrationInfo>();
            _stackIds = node.GetHashSetString("stack_ids");
            IDictionary<string, object> stacksNode = node.GetNode("stacks");
            foreach (KeyValuePair<string, object> kvp in stacksNode)
            {
                _stacks.Add(kvp.Key, new WeaponStackMigrationInfo(stacksNode.GetNode(kvp.Key)));
            }
        }

        // PORTED_RVA: 0x603a744
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> player = node.GetNode("player");
            IDictionary<string, object> character = player.GetOrCreateNode("character");
            string equipStackId = character
                .GetOrCreateNode("equip")
                .GetOrCreateNode("0")
                .GetOrCreateNode("inventory")
                .GetOrCreateNode("cells")
                .GetOrCreateNode("0")
                .GetString("stack_id", "");

            if (_stackIds.Contains(equipStackId))
            {
                WeaponStackMigrationInfo weaponInfo = _stacks[equipStackId];
                IDictionary<string, object> stats = character.GetNode("stats");
                IDictionary<string, object> moveSpeedModifier = stats.GetNode("move_speed_modifier");
                double amount = moveSpeedModifier.GetDouble("amount", 0.0);
                moveSpeedModifier["amount"] = amount + weaponInfo.MoveSpeedModification;
                stats["move_speed_modifier"] = moveSpeedModifier;
            }

            IList<IDictionary<string, object>> shopInboxItems = player.GetOrCreateNode("shop_inbox").GetNodeList("items");
            foreach (IDictionary<string, object> item in shopInboxItems)
            {
                string id = item.GetString("id", "");
                if (_stackIds.Contains(id))
                {
                    WeaponStackMigrationInfo weaponInfo = _stacks[id];
                    item["id"] = weaponInfo.Stack;
                    item["slots"] = weaponInfo.Slots;
                }
            }

            base.Migrate(node);
        }

        // PORTED_RVA: 0x603afc4
        protected override int MigrateCell(IDictionary<string, object> cellNode)
        {
            string stackId = cellNode.GetString("stack_id", "");
            if (!_stackIds.Contains(stackId))
            {
                return 0;
            }

            WeaponStackMigrationInfo weaponInfo = _stacks[stackId];
            cellNode["stack_id"] = weaponInfo.Stack;
            IDictionary<string, object> stackNode = cellNode.GetOrCreateNode("stack");
            stackNode["slots"] = weaponInfo.Slots;
            int durability = stackNode.GetInt("durability", 0);
            int scaledDurability = Math.Max(1, (int)((double)durability / weaponInfo.OldDurability * weaponInfo.CurrentDurability));
            stackNode["durability"] = scaledDurability;
            cellNode["stack"] = stackNode;
            return 0;
        }

        // PORTED_RVA: 0x603b380
        protected override int MigrateInbox(IDictionary<string, object> node)
        {
            return 0;
        }

        // PORTED_RVA: 0x603b388
        protected override void Compensate(IDictionary<string, object> node, int migratedCellsCount)
        {
        }
    }
}
