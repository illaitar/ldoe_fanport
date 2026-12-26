// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MoveSpeedModifierRecountMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class MoveSpeedModifierRecountMigration : Migration
    {
        private readonly IDictionary<string, WeaponMigrationInfo> _weapons = new Dictionary<string, WeaponMigrationInfo>();
        private readonly IDictionary<string, float> _boots = new Dictionary<string, float>();

        // PORTED_RVA: 0x5ffe488
        public MoveSpeedModifierRecountMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var weaponsNode = node.GetOrCreateNode("weapons");
            foreach (var weaponPair in weaponsNode)
            {
                _weapons.Add(weaponPair.Key, new WeaponMigrationInfo(weaponsNode.GetNode(weaponPair.Key)));
            }

            var bootsNode = node.GetOrCreateNode("boots");
            foreach (var bootsPair in bootsNode)
            {
                _boots.Add(bootsPair.Key, bootsNode.GetFloat(bootsPair.Key, 0f));
            }
        }

        // PORTED_RVA: 0x5fff2b8
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var characterNode = playerNode.GetOrCreateNode("character");
            var equipNode = characterNode.GetOrCreateNode("equip");
            var slot0Node = equipNode.GetOrCreateNode("0");
            var inventoryNode = slot0Node.GetOrCreateNode("inventory");
            var cellsNode = inventoryNode.GetOrCreateNode("cells");
            var cell0Node = cellsNode.GetOrCreateNode("0");
            var weaponStackId = cell0Node.GetString("stack_id", "");

            float bootsSpeed = 0f;
            float weaponSpeed = 0f;
            if (!string.IsNullOrEmpty(weaponStackId) && _weapons.ContainsKey(weaponStackId))
            {
                var weaponInfo = _weapons[weaponStackId];
                weaponSpeed = weaponInfo.Base;
                var stackNode = cell0Node.GetOrCreateNode("stack");
                var slots = stackNode.GetString("slots", "");
                for (int i = 0; i < slots.Length; i++)
                {
                    var slotKey = slots[i].ToString();
                    var slotModifiers = weaponInfo.Slots[i];
                    if (slotModifiers.ContainsKey(slotKey))
                    {
                        weaponSpeed += slotModifiers[slotKey];
                    }
                }
            }

            var cell2Node = cellsNode.GetOrCreateNode("2");
            var bootsStackId = cell2Node.GetString("stack_id", "");
            if (!string.IsNullOrEmpty(bootsStackId) && _boots.ContainsKey(bootsStackId))
            {
                bootsSpeed = _boots[bootsStackId];
            }

            var statsNode = characterNode.GetOrCreateNode("stats");
            var modifierNode = statsNode.GetOrCreateNode("move_speed_modifier");
            modifierNode["amount"] = (double)(weaponSpeed + 1f + bootsSpeed);

            double moveSpeed = weaponStackId == "minigun" ? 2.0 : 4.0;
            var dragBoxNode = characterNode.GetOrCreateNode("drag_box");
            var dragBoxSlot0 = dragBoxNode.GetOrCreateNode("0");
            var dragBoxInv = dragBoxSlot0.GetOrCreateNode("inventory");
            var dragBoxCells = dragBoxInv.GetOrCreateNode("cells");
            var dragBoxCell0 = dragBoxCells.GetOrCreateNode("0");
            var dragBoxStackId = dragBoxCell0.GetString("stack_id", "");
            if (!string.IsNullOrEmpty(dragBoxStackId))
            {
                moveSpeed *= 0.27f;
            }

            var statesNode = characterNode.GetOrCreateNode("states");
            if (statesNode.GetOrCreateNode("player_stealth").GetBool("activated", false))
            {
                moveSpeed *= 0.363f;
            }

            if (statesNode.GetOrCreateNode("exosuit").GetBool("activated", false))
            {
                moveSpeed *= 0.6f;
            }

            if (statesNode.GetOrCreateNode("freezing").GetBool("activated", false))
            {
                moveSpeed *= 0.3f;
            }

            if (statsNode.GetOrCreateNode("defecate").GetDouble("amount", 0.0) >= 100.0)
            {
                moveSpeed *= 0.275f;
            }

            statsNode.GetOrCreateNode("move_speed")["amount"] = moveSpeed;
        }
    }
}
