using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.InventoryCheckers
{
    public class TrueInventoryChecker : IInventoryChecker, IDescription, IIdentified
    {
        public static TrueInventoryChecker Instance { get; } = new TrueInventoryChecker();

        public string Id => string.Empty;

        private TrueInventoryChecker()
        {
        }

        public bool Check(IInventoryStack stack)
        {
            return true;
        }
    }
}
