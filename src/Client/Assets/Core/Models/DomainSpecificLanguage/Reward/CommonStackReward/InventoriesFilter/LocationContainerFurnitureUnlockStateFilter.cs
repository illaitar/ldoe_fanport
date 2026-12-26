// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LocationContainerFurnitureUnlockStateFilter
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class LocationContainerFurnitureUnlockStateFilter : LocationContainerFurnitureFilter
    {
        private readonly bool _unlockState;

        // PORTED_RVA: 0x474a2dc
        public LocationContainerFurnitureUnlockStateFilter(IDictionary<string, object> descrNode)
        {
            _unlockState = descrNode.GetBool("unlock_state", false);
        }

        // PORTED_RVA: 0x474a350
        protected override bool CheckByLocation(ref CommonInventoriesContext context)
        {
            return context.ContainerFurnitureBuilding.UnlockModel.IsUnlocked == _unlockState;
        }
    }
}
