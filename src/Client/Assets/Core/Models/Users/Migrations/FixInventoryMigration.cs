// PORTED_CLASS: Assets.Core.Models.Users.Migrations.FixInventoryMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Equip;
using Assets.Core.Models.Items;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class FixInventoryMigration : Migration
    {
        // PORTED_RVA: 0x5fe6874
        public FixInventoryMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fe687c
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            if (!player.ContainsKey("character"))
            {
                return;
            }
            var character = player.GetNode("character");
            var stats = character.GetOrCreateNode("stats");
            if (!stats.ContainsKey("health"))
            {
                return;
            }
            if (stats.GetNode("health").GetInt("amount", 0) <= 0)
            {
                return;
            }
            if (!character.ContainsKey("inventories"))
            {
                return;
            }
            var inventories = character.GetNode("inventories");
            var inv0 = inventories.GetOrCreateNode("0");
            string inv0Id = inv0.GetString("id", "");
            if (inv0Id != "loot_16" && inv0Id != "loot_24")
            {
                return;
            }
            inv0["id"] = "character";
            var cells0 = inv0.GetOrCreateNode("inventory").GetOrCreateNode("cells");
            var items = new List<object>();
            foreach (var kvp in cells0)
            {
                if (cells0.GetNode(kvp.Key).Count > 0)
                {
                    items.Add(kvp.Value);
                }
            }
            cells0.Clear();
            var charDescr = Context.References.Inventories["character"];
            int index = 0;
            foreach (var cellDescr in charDescr.Cells)
            {
                if (index >= items.Count)
                {
                    break;
                }
                cells0[index.ToString()] = items[index];
                index++;
            }
            inventories["0"] = inv0;
            if (character.ContainsKey("equip"))
            {
                var equip = character.GetNode("equip");
                var equip0 = equip.GetOrCreateNode("0");
                var equip0Inv = equip0.GetOrCreateNode("inventory");
                var equip0Cells = equip0Inv.GetOrCreateNode("cells");
                var equipCell1 = equip0Cells.GetOrCreateNode("1");
                string stackId = equipCell1.GetString("stack_id", "");
                if (!string.IsNullOrEmpty(stackId) &&
                    Context.References.Items.ContainsKey(stackId) &&
                    Context.References.Items[stackId] is EquipItemDescription equipItem &&
                    equipItem.EquipBehaviour is BackpackEquipBehaviour backpack)
                {
                    var inv1 = inventories.GetOrCreateNode("1");
                    var inv1Inv = inv1.GetOrCreateNode("inventory");
                    var inv1Cells = inv1Inv.GetOrCreateNode("cells");
                    inv1Cells.Clear();
                    bool clearEquipSlot = true;
                    if (!string.IsNullOrEmpty(backpack.BackpackInventoryId) &&
                        Context.References.Inventories.ContainsKey(backpack.BackpackInventoryId))
                    {
                        inv1["id"] = backpack.BackpackInventoryId;
                        var bpDescr = Context.References.Inventories[backpack.BackpackInventoryId];
                        int bpIndex = 0;
                        foreach (var cellDescr in bpDescr.Cells)
                        {
                            if (index >= items.Count)
                            {
                                break;
                            }
                            inv1Cells[bpIndex.ToString()] = items[index];
                            bpIndex++;
                            index++;
                        }
                        clearEquipSlot = false;
                    }
                    inv1Inv["cells"] = inv1Cells;
                    inv1["inventory"] = inv1Inv;
                    inventories["1"] = inv1;
                    if (!clearEquipSlot)
                    {
                        character["drop_made"] = false;
                        return;
                    }
                }
                equipCell1.Clear();
                equip0Cells["1"] = equipCell1;
                equip0Inv["cells"] = equip0Cells;
                equip0["inventory"] = equip0Inv;
                equip["0"] = equip0;
            }
            character["drop_made"] = false;
        }
    }
}
