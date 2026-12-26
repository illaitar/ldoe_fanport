// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.FreeCellsCountAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class FreeCellsCountAmount : Amount
    {
        private readonly string _inventory;

        // PORTED_RVA: 0x47d2f40
        public FreeCellsCountAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x47d2fcc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double count = 0.0;
            foreach (IInventory part in entity.Get<IInventories>(_inventory).InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (cell.IsEmpty())
                    {
                        count += 1.0;
                    }
                }
            }
            return count;
        }
    }
}
