// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DroneStartChargeReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DroneStartChargeReward : Reward
    {
        // PORTED_RVA: 0x46e70c0
        public DroneStartChargeReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46e70c8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.Drone.StartCharge();
            return EmptyRewardResult.Instance;
        }
    }
}
