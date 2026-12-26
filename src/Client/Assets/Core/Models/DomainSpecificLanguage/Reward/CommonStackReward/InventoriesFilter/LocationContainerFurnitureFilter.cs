// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LocationContainerFurnitureFilter
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public abstract class LocationContainerFurnitureFilter : IInventoriesFilter
    {
        // PORTED_RVA: 0x4749f48
        public bool Check(ref CommonInventoriesContext context)
        {
            if (context.Type == InventoriesContextTypes.LocationContainerFurnitureInventories)
            {
                return CheckByLocation(ref context);
            }
            return true;
        }

        protected abstract bool CheckByLocation(ref CommonInventoriesContext context);

        // PORTED_RVA: 0x4749f68
        protected LocationContainerFurnitureFilter()
        {
        }
    }
}
