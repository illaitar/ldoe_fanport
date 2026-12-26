// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerInventoryCostAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.PlayerInventories;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerInventoryCostAmount : Amount
    {
        private string _inventory;

        // PORTED_RVA: 0x47df004
        public PlayerInventoryCostAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x47df094
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double cost = 0.0;
            foreach (IInventory part in entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory).InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        cost += cell.Stack.GetCost();
                    }
                }
            }
            return cost;
        }
    }
}
