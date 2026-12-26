// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LocationWorkbenchIdsFurnitureFilter
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class LocationWorkbenchIdsFurnitureFilter : IInventoriesFilter
    {
        private readonly HashSet<string> _ids;
        private readonly bool _isBlacklist;

        // PORTED_RVA: 0x474a418
        public LocationWorkbenchIdsFurnitureFilter(IDictionary<string, object> descrNode)
        {
            _ids = descrNode.GetHashSetString("ids");
            _isBlacklist = descrNode.GetBool("is_blacklist", false);
        }

        // PORTED_RVA: 0x474a4c0
        public bool Check(ref CommonInventoriesContext context)
        {
            if (context.Type == InventoriesContextTypes.Workbench && context.Entity is WorkbenchFurnitureBuilding workbench)
            {
                return _ids.Contains(workbench.Id) != _isBlacklist;
            }
            return true;
        }
    }
}
