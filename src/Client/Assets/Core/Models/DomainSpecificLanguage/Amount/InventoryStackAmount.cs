// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryStackAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class InventoryStackAmount : Amount
    {
        private readonly string _inventory;
        private readonly string _stackId;

        // PORTED_RVA: 0x47d6018
        public InventoryStackAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _stackId = descrNode.GetString("stack_id", string.Empty);
        }

        // PORTED_RVA: 0x47d60fc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double amount = 0.0;
            foreach (IInventory part in entity.Get<IInventories>(_inventory).InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Id == _stackId)
                    {
                        amount += cell.Stack.GetAmount();
                    }
                }
            }
            return amount;
        }
    }
}
