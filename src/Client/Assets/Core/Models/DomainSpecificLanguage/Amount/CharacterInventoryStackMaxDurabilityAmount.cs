// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CharacterInventoryStackMaxDurabilityAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CharacterInventoryStackMaxDurabilityAmount : Amount
    {
        private readonly int _part;
        private readonly string _inventory;
        private readonly int _cell;

        // PORTED_RVA: 0x47cb9b8
        public CharacterInventoryStackMaxDurabilityAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", string.Empty);
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x47cbaa8
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            IInventoryCell cell = entity.Get<IInventories>(_inventory).InventoryParts[_part].Cells[_cell];
            if (!cell.IsEmpty() && cell.Stack is IDurabilityInventoryStack durabilityStack)
            {
                return durabilityStack.GetDecreasedMaximumDurability();
            }
            return 0.0;
        }
    }
}
