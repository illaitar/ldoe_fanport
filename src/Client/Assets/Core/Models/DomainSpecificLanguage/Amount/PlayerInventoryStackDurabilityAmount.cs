// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerInventoryStackDurabilityAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerInventoryStackDurabilityAmount : Amount
    {
        private readonly int _part;
        private readonly string _inventory;
        private readonly int _cell;

        // PORTED_RVA: 0x47e058c
        public PlayerInventoryStackDurabilityAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", string.Empty);
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x47e0680
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IInventoryCell cell = entity.Context.Player.PlayerInventories.Get(_inventory).InventoryParts[_part].Cells[_cell];
            if (!cell.IsEmpty() && cell.Stack is IDurabilityInventoryStack stack)
            {
                return stack.Durability;
            }
            return 0.0;
        }
    }
}
