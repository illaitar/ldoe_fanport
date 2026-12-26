// PORTED_CLASS: Assets.Core.Models.LocationEventAction.PlayerRewardLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.LocationEventAction
{
    public class PlayerRewardLocationEventActionDescription : RewardLocationEventActionDescription
    {
        // PORTED_RVA: 0x5cded24
        public PlayerRewardLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5cded28
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            _reward.Award(player, arguments);
        }
    }
}
