// PORTED_CLASS: Assets.Core.Models.Users.Migrations.WeaponStandRemoveResourcesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class WeaponStandRemoveResourcesMigration : Migration
    {
        private readonly HashSet<string> _weapons;

        // PORTED_RVA: 0x603b3dc
        public WeaponStandRemoveResourcesMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _weapons = node.GetHashSetString("weapons");
        }

        // PORTED_RVA: 0x603b45c
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> locations = node.GetOrCreateNode("locations");
            foreach (KeyValuePair<string, object> locPair in locations)
            {
                IDictionary<string, object> items = locations
                    .GetNode(locPair.Key)
                    .GetOrCreateNode("builder")
                    .GetOrCreateNode("furnitures")
                    .GetOrCreateNode("items");
                foreach (KeyValuePair<string, object> itemPair in items)
                {
                    IDictionary<string, object> itemNode = items.GetNode(itemPair.Key);
                    if (itemNode.GetString("description_id", "") == "furniture_weapon_stand")
                    {
                        IDictionary<string, object> cells = itemNode
                            .GetOrCreateNode("building")
                            .GetOrCreateNode("workbench")
                            .GetOrCreateNode("input_inventories")
                            .GetOrCreateNode("0")
                            .GetOrCreateNode("inventory")
                            .GetOrCreateNode("cells");
                        foreach (KeyValuePair<string, object> cellPair in cells)
                        {
                            IDictionary<string, object> cell = cells.GetNode(cellPair.Key);
                            string stackId = cell.GetString("stack_id", "");
                            if (!_weapons.Contains(stackId))
                            {
                                cell.Clear();
                            }
                        }
                    }
                }
            }
        }
    }
}
