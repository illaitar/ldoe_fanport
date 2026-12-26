// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LocationContainerFurnitureTagFilter
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class LocationContainerFurnitureTagFilter : LocationContainerFurnitureFilter
    {
        private readonly HashSet<string> _tags;
        private readonly bool _isBlacklist;

        // PORTED_RVA: 0x474a0fc
        public LocationContainerFurnitureTagFilter(IDictionary<string, object> descrNode)
        {
            _tags = descrNode.GetHashSetString("tags");
            _isBlacklist = descrNode.GetBool("is_blacklist", false);
        }

        // PORTED_RVA: 0x474a1a4
        protected override bool CheckByLocation(ref CommonInventoriesContext context)
        {
            return context.ContainerFurnitureBuilding.FurnitureDescription.ContainsAnyTag(_tags) != _isBlacklist;
        }
    }
}
