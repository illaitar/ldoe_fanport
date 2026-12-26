// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LocationContainerFurnitureIdsFilter
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class LocationContainerFurnitureIdsFilter : LocationContainerFurnitureFilter
    {
        private readonly HashSet<string> _ids;
        private readonly bool _isBlacklist;

        // PORTED_RVA: 0x4749f70
        public LocationContainerFurnitureIdsFilter(IDictionary<string, object> descrNode)
        {
            _ids = descrNode.GetHashSetString("ids");
            _isBlacklist = descrNode.GetBool("is_blacklist", false);
        }

        // PORTED_RVA: 0x474a018
        protected override bool CheckByLocation(ref CommonInventoriesContext context)
        {
            return _ids.Contains(context.ContainerFurnitureBuilding.Id) != _isBlacklist;
        }
    }
}
