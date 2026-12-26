// PORTED_CLASS: Models.Workbench.FuelWorkbenchUtils
using System.Collections.Generic;
using System.Linq;
using Models.InventoryInfoAgent;
using Models.Model.Inventory;
using Models.Model.InventoryItem;
using Models.Model.WorkbenchDescription;
using Models.Model.WorkbenchRecipeDescription;

namespace Models.Workbench
{
    public class FuelWorkbenchUtils : IFuelWorkbenchUtils
    {
        private readonly IInventoryInfoAgent _source;
        private readonly IInventory _result;
        private readonly IFuelWorkbenchDescription _description;
        private readonly IInventory _fuel;

        // PORTED_RVA: 0x8a86e14
        public FuelWorkbenchUtils(IFuelWorkbenchDescription description, IInventory fuel, IInventoryInfoAgent source, IInventory result)
        {
            _description = description;
            _fuel = fuel;
            _source = source;
            _result = result;
        }

        // PORTED_RVA: 0x8a86e88
        public IWorkbenchRecipeDescription GetRecipe()
        {
            return _description.Recipes.FirstOrDefault(CanRemoveSourceItems);
        }

        // PORTED_RVA: 0x8a86f94
        public bool CanRemoveSourceItems(IWorkbenchRecipeDescription recipe)
        {
            foreach (KeyValuePair<IInventoryItemDescription, int> sourceItem in recipe.SourceItems)
            {
                if (!_source.CheckRemove(sourceItem.Key, sourceItem.Value))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8a87364
        public bool CanAddResultItems(IWorkbenchRecipeDescription recipe)
        {
            if (_result.IsEmpty("0"))
            {
                return true;
            }
            IReadOnlyInventoryItem slot = _result.GetSlot("0");
            IInventoryItemDescription itemDescription = slot.ItemDescription;
            if (itemDescription == recipe.ResultItem)
            {
                return slot.Amount + recipe.ResultAmount <= itemDescription.Size;
            }
            return false;
        }
    }
}
