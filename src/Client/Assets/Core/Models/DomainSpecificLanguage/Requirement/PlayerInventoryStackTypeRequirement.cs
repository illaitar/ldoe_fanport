// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerInventoryStackTypeRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.PlayerInventories;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerInventoryStackTypeRequirement : Requirement
    {
        private readonly string _inventory;
        private readonly string _stackType;
        private readonly int _part;
        private readonly int _cell;

        // PORTED_RVA: 0x477007c
        public string Inventory => _inventory;

        // PORTED_RVA: 0x4770084
        public int Part => _part;

        // PORTED_RVA: 0x477008c
        public int Cell => _cell;

        // PORTED_RVA: 0x476ff30
        public PlayerInventoryStackTypeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
            _stackType = descrNode.GetString("stack_type", "");
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x4770094
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventoryCell cell = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory).InventoryParts[_part].Cells[_cell];
            if (cell.IsEmpty())
            {
                return false;
            }
            return cell.Stack.GetDescription().Type == _stackType;
        }
    }
}
