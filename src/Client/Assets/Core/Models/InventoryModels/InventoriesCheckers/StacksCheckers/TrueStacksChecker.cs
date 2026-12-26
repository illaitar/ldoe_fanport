using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.Inventory;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.StacksCheckers
{
    public class TrueStacksChecker : IInventoryStacksChecker, IDescription, IIdentified
    {
        public static TrueStacksChecker Instance { get; } = new TrueStacksChecker();

        public string Id => string.Empty;

        private TrueStacksChecker()
        {
        }

        public bool Check(IInventory inventory)
        {
            return true;
        }
    }
}
