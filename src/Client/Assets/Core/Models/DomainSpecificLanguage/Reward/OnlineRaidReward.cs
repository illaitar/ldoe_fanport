// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.OnlineRaidReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.RaidGraph;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class OnlineRaidReward : Reward
    {
        private readonly string _raidDescriptionId;

        // PORTED_RVA: 0x4706988
        public OnlineRaidReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _raidDescriptionId = descrNode.GetString("raid_description_id", "");
        }

        // PORTED_RVA: 0x4706a14
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)arguments.GetEntity("location");
            Raid raid = new Raid((Player)entity, location, _raidDescriptionId);
            raid.BuildGraph(false);
            HashSet<string> fullTollsSet = raid.GetFullTollsSet();
            raid.CalculateOnlineRaid(fullTollsSet);
            raid.SaveOnlineCalculationToLocation();
            return new EmptyRewardResult("");
        }
    }
}
