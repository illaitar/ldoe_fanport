// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerInventoryPetPerkRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerInventories;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerInventoryPetPerkRequirement : Requirement
    {
        private readonly string _inventories;
        private readonly int _inventory;
        private readonly int _cell;
        private readonly string _perk;

        // PORTED_RVA: 0x476e13c
        public PlayerInventoryPetPerkRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventories = descrNode.GetString("inventories", "");
            _inventory = descrNode.GetInt("inventory", 0);
            _cell = descrNode.GetInt("cell", 0);
            _perk = descrNode.GetString("perk", "");
        }

        // PORTED_RVA: 0x476e284
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventoryCell cell = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventories).InventoryParts[_inventory].Cells[_cell];
            if (!cell.IsEmpty() && cell.Stack is IPetInventoryStack petStack)
            {
                return petStack.ContainsPerk(_perk);
            }
            return false;
        }
    }
}
