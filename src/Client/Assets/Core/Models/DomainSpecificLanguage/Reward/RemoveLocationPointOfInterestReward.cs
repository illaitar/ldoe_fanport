// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveLocationPointOfInterestReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveLocationPointOfInterestReward : Reward
    {
        private readonly string _point;

        // PORTED_RVA: 0x47142d4
        public RemoveLocationPointOfInterestReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _point = descrNode.GetString("point", "");
        }

        // PORTED_RVA: 0x4714360
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity.Context.Location;
            if (location != null)
            {
                location.RemovePointOfInterest(_point);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
