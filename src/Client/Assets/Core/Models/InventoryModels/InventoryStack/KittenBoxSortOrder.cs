// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.KittenBoxSortOrder
using Assets.Core.Models.Cats;
using Client.Models.References;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class KittenBoxSortOrder : IStackAwareSortOrder
    {
        private readonly KittenBoxInventoryStack _inventoryStack;
        private readonly IClientReferences _references;

        // PORTED_RVA: 0x5d7e534
        public KittenBoxSortOrder(KittenBoxInventoryStack inventoryStack, IClientReferences references)
        {
            _inventoryStack = inventoryStack;
            _references = references;
        }

        // PORTED_RVA: 0x5d7e8ec
        public int GetSortOrder()
        {
            return CatsHelper.GetGenerationDataOrDefault(_references.CatsDescription, _inventoryStack).SortOrder;
        }
    }
}
