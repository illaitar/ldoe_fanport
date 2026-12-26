// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.PlayerPositionOnGlobalMapInventoriesFilter
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class PlayerPositionOnGlobalMapInventoriesFilter : IInventoriesFilter
    {
        private readonly HashSet<string> _locations;
        private readonly bool _isBlacklist;
        private readonly bool _isGlobalMapSuitable;

        // PORTED_RVA: 0x474a830
        public PlayerPositionOnGlobalMapInventoriesFilter(IDictionary<string, object> descrNode)
        {
            _locations = descrNode.GetHashSetString("locations");
            _isBlacklist = descrNode.GetBool("is_blacklist", false);
            _isGlobalMapSuitable = descrNode.GetBool("is_global_map_suitable", false);
        }

        // PORTED_RVA: 0x474a910
        public bool Check(ref CommonInventoriesContext context)
        {
            GlobalMapMovement globalMapMovement = context.EntityContext.Player.GlobalMapMovement;
            if (!globalMapMovement.IsInsideLocation)
            {
                return _isGlobalMapSuitable;
            }
            return _locations.Contains(globalMapMovement.GlobalMapLocationDescription.Id) != _isBlacklist;
        }
    }
}
