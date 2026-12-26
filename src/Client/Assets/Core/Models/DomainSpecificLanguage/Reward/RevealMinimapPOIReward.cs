// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RevealMinimapPOIReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RevealMinimapPOIReward : Reward
    {
        // PORTED_RVA: 0x4719914
        public RevealMinimapPOIReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4719918
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity.Context.Location;
            if (location != null)
            {
                foreach (MajorMinorPointOfInterestModel poi in location.ActiveMajorMinorPointsOfInterests.Values)
                {
                    poi.MarkAsRevealed();
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
