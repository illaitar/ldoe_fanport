// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveWeaponWithCompensationMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using UnityEngine.Pool;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveWeaponWithCompensationMigration : InventoriesMigration
    {
        private readonly WeaponItemWithSlots _weapon;
        private readonly IDictionary<string, object> _inboxItem;
        private readonly int _max;

        // PORTED_RVA: 0x60243c4
        public RemoveWeaponWithCompensationMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var weaponNode = node.GetNode("weapon");
            var id = weaponNode.GetString("id", "");
            var slots = weaponNode.GetStringList("slots");
            _weapon = new WeaponItemWithSlots(id, slots);

            var compensationNode = node.GetNode("compensation");
            _inboxItem = compensationNode.GetNode("inbox_item");
            _max = compensationNode.GetInt("max_amount", 0);
        }

        // PORTED_RVA: 0x60245c0
        protected override int MigrateCell(IDictionary<string, object> cellNode)
        {
            var stackId = cellNode.GetString("stack_id", "");
            var stackNode = cellNode.TryGetNode("stack");
            var slots = stackNode.GetString("slots", "");
            if (!_weapon.CheckModules(stackId, slots))
            {
                return 0;
            }

            cellNode.Clear();
            return 1;
        }

        // PORTED_RVA: 0x60248dc
        protected override int MigrateInbox(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            var shopItems = shopInboxNode.GetObjectList("items");
            var itemsToRemove = CollectionPool<List<object>, object>.Get();

            int count = 0;
            foreach (var itemObj in shopItems)
            {
                var itemNode = itemObj.AsNode();
                var id = itemNode.GetString("id", "");
                var slots = itemNode.GetString("slots", "");
                if (_weapon.CheckModules(id, slots))
                {
                    count += itemNode.GetInt("count", 0);
                    itemsToRemove.Add(itemObj);
                }
            }

            foreach (var itemObj in itemsToRemove)
            {
                shopItems.Remove(itemObj);
            }

            CollectionPool<List<object>, object>.Release(itemsToRemove);
            shopInboxNode["items"] = shopItems;
            return count;
        }

        // PORTED_RVA: 0x6024fe4
        protected override void Compensate(IDictionary<string, object> node, int migratedCellsCount)
        {
            var count = Math.Min(_max, migratedCellsCount);
            var list = CollectionPool<List<MigrationsInboxItemInfo>, MigrationsInboxItemInfo>.Get();
            list.Add(new MigrationsInboxItemInfo(
                _inboxItem.GetString("id", ""),
                count,
                _inboxItem.GetString("slots", ""),
                _inboxItem.GetString("generation_data", "")));

            MigrationHelper.AddToShopInboxItems(Context, node, list);
            CollectionPool<List<MigrationsInboxItemInfo>, MigrationsInboxItemInfo>.Release(list);
        }
    }
}
