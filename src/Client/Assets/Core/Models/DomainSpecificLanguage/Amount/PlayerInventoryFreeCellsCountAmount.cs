// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerInventoryFreeCellsCountAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerInventoryFreeCellsCountAmount : Amount
    {
        private readonly string _inventory;

        // PORTED_RVA: 0x47dff30
        public PlayerInventoryFreeCellsCountAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", string.Empty);
        }

        // PORTED_RVA: 0x47dffc0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.Context.Player.PlayerInventories.Get(_inventory);
            double count = 0.0;
            for (int i = 0; i < inventories.InventoryParts.Count; i++)
            {
                IInventory part = inventories.InventoryParts[i];
                for (int j = 0; j < part.Cells.Count; j++)
                {
                    IInventoryCell cell = part.Cells[j];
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
