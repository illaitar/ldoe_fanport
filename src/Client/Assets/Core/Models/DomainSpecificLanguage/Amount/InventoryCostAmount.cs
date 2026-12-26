// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryCostAmount
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class InventoryCostAmount : Amount
    {
        private readonly string _inventory;
        private readonly HashSet<string> _tagsFilter;

        // PORTED_RVA: 0x47d53b8
        public InventoryCostAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _tagsFilter = descrNode.GetHashSetString("tags_filter");
        }

        // PORTED_RVA: 0x47d5484
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double cost = 0.0;
            foreach (IInventory part in entity.Get<IInventories>(_inventory).InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && CheckStack(cell.Stack))
                    {
                        cost += cell.Stack.GetCost();
                    }
                }
            }
            return cost;
        }

        // PORTED_RVA: 0x47d5a50
        private bool CheckStack(IInventoryStack cellStack)
        {
            return _tagsFilter.Count == 0 || cellStack.GetDescription().Tags.ContainsAny(_tagsFilter);
        }
    }
}
