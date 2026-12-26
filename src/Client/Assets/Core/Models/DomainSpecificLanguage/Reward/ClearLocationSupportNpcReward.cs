// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearLocationSupportNpcReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearLocationSupportNpcReward : Reward
    {
        // PORTED_RVA: 0x46da9a8
        public ClearLocationSupportNpcReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46da9b0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)arguments.GetObject("location");
            location.ClearAllLiveSupportNPCs();
            return new EmptyRewardResult("");
        }
    }
}
