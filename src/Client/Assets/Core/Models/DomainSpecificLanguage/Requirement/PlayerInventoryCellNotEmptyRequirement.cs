// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerInventoryCellNotEmptyRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerInventories;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerInventoryCellNotEmptyRequirement : Requirement
    {
        private readonly string _inventories;
        private readonly int _inventory;
        private readonly int _cell;

        // PORTED_RVA: 0x476dbb8
        public string Inventories => _inventories;

        // PORTED_RVA: 0x476dbc0
        public int Inventory => _inventory;

        // PORTED_RVA: 0x476dbc8
        public int Cell => _cell;

        // PORTED_RVA: 0x476daa4
        public PlayerInventoryCellNotEmptyRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventories = descrNode.GetString("inventories", "");
            _inventory = descrNode.GetInt("inventory", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x476dbd0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return !entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventories).InventoryParts[_inventory].Cells[_cell].IsEmpty();
        }

        // PORTED_RVA: 0x476de78
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool exists = references.PlayerInventoryDescriptions.ContainsKey(_inventories);
            if (!exists)
            {
                logFunc(this, "There is no " + _inventories + " player inventory");
            }
            return exists;
        }
    }
}
