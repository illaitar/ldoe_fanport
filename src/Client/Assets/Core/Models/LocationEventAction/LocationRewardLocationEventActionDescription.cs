// PORTED_CLASS: Assets.Core.Models.LocationEventAction.LocationRewardLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.LocationEventAction
{
    public class LocationRewardLocationEventActionDescription : RewardLocationEventActionDescription
    {
        // PORTED_RVA: 0x5cde96c
        public LocationRewardLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5cdeb00
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            _reward.Award(location, arguments);
        }
    }
}
