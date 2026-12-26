using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoriesSorters
{
    public class EmptyInventoriesSorter : IInventoryStacksInDepthSorter, IInventoriesSorter, IDescription, IIdentified
    {
        public static IInventoriesSorter Instance { get; } = new EmptyInventoriesSorter();

        public string Id => string.Empty;

        private EmptyInventoriesSorter()
        {
        }

        void IInventoriesSorter.Sort(IInventories inventories, bool inversed)
        {
        }

        public IOrderedEnumerable<IInventoryStack> ThenBy(IOrderedEnumerable<IInventoryStack> stacks, bool inversed)
        {
            return stacks;
        }
    }
}
