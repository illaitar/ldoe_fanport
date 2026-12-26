// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CompensateFurnitureBuildingsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class CompensateFurnitureBuildingsMigration : Migration
    {
        private readonly IDictionary<string, string> _buildings = new Dictionary<string, string>();
        private readonly IDictionary<string, IDictionary<string, int>> _compensations = new Dictionary<string, IDictionary<string, int>>();
        private readonly Dictionary<string, List<IDictionary<string, object>>> _sortedItems = new Dictionary<string, List<IDictionary<string, object>>>();
        private readonly InboxMigrationData _inboxMigrationData;

        // PORTED_RVA: 0x5fd35bc
        public CompensateFurnitureBuildingsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            var buildingsNode = node.GetNode("buildings");
            foreach (var key in buildingsNode.Keys)
            {
                _buildings[key] = buildingsNode.GetString(key, "");
            }
            var compensationsNode = node.GetNode("compensations");
            foreach (var key in compensationsNode.Keys)
            {
                _compensations[key] = compensationsNode.GetDictionaryStringInt(key);
            }
            string migrationDataKey = node.GetString("migration_data_key", "");
            _inboxMigrationData = context.References.MigrationData.Get<InboxMigrationData>(migrationDataKey);
        }

        // PORTED_RVA: 0x5fd3e88
        public override void Migrate(IDictionary<string, object> node)
        {
            var shopItems = node.GetOrCreateNode("player").GetOrCreateNode("shop_inbox").GetObjectList("items");
            var furnitures = node.TryGetNode("locations").TryGetNode("home").GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
            FillShopItemsSortedList(shopItems);
            var toRemove = new List<string>();
            foreach (var kvp in furnitures)
            {
                var furniture = furnitures.GetNode(kvp.Key);
                string descriptionId = furniture.GetString("description_id", "");
                if (_buildings.ContainsKey(descriptionId))
                {
                    string replacementId = _buildings[descriptionId];
                    var building = furniture.GetOrCreateNode("building");
                    CompensateInvestedItems(building);
                    if (string.IsNullOrEmpty(replacementId))
                    {
                        toRemove.Add(kvp.Key);
                    }
                    else
                    {
                        furniture["description_id"] = replacementId;
                        var newBuilding = new Dictionary<string, object>();
                        newBuilding["x"] = building["x"];
                        newBuilding["y"] = building["y"];
                        newBuilding["rotation"] = 0;
                        furniture["building"] = newBuilding;
                    }
                    CompensateBuilding(descriptionId);
                }
            }
            foreach (var key in toRemove)
            {
                furnitures.Remove(key);
            }
            SaveShopItems(shopItems);
        }

        // PORTED_RVA: 0x5fd55c4
        private void SaveShopItems(IList<object> shopItems)
        {
            shopItems.Clear();
            foreach (var list in _sortedItems.Values)
            {
                foreach (var item in list)
                {
                    shopItems.Add(item);
                }
            }
        }

        // PORTED_RVA: 0x5fd4940
        private void FillShopItemsSortedList(IList<object> shopItems)
        {
            foreach (var obj in shopItems)
            {
                var item = (IDictionary<string, object>)obj;
                int stackMaxAmount = _inboxMigrationData.GetStackMaxAmount(item.GetString("id", ""));
                MigrationHelper.AddSortItem(_sortedItems, item, stackMaxAmount);
            }
        }

        // PORTED_RVA: 0x5fd50d0
        private void CompensateBuilding(string descriptionId)
        {
            if (!_compensations.ContainsKey(descriptionId))
            {
                return;
            }
            var compensation = _compensations[descriptionId];
            foreach (var itemId in compensation.Keys)
            {
                var item = GetItem(itemId, compensation[itemId]);
                int stackMaxAmount = _inboxMigrationData.GetStackMaxAmount(item.GetString("id", ""));
                MigrationHelper.AddSortItem(_sortedItems, item, stackMaxAmount);
            }
        }

        // PORTED_RVA: 0x5fd4cb0
        private void CompensateInvestedItems(IDictionary<string, object> furnitureBuildingNode)
        {
            var collections = furnitureBuildingNode.GetOrCreateNode("collection").GetOrCreateNode("collections");
            foreach (var key in collections.Keys)
            {
                int count = collections.GetInt(key, 0);
                if (count > 0)
                {
                    var item = GetItem(key, count);
                    int stackMaxAmount = _inboxMigrationData.GetStackMaxAmount(item.GetString("id", ""));
                    MigrationHelper.AddSortItem(_sortedItems, item, stackMaxAmount);
                }
            }
        }

        // PORTED_RVA: 0x5fd5908
        private Dictionary<string, object> GetItem(string itemId, int itemsCount)
        {
            var dict = new Dictionary<string, object>();
            dict["id"] = itemId;
            dict["count"] = itemsCount;
            dict["start_ts"] = Context.TsNow.Now;
            return dict;
        }
    }
}
