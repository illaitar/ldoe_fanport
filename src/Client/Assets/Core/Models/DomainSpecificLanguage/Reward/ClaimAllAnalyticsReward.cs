// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClaimAllAnalyticsReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClaimAllAnalyticsReward : AnalyticsTrackReward
    {
        public const string SingleRewardInfosKey = "claim_all_single_reward_infos";
        private readonly string _currencyId;

        // PORTED_RVA: 0x46d97a4
        public ClaimAllAnalyticsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _currencyId = descrNode.GetString("currency", "");
        }

        // PORTED_RVA: 0x46d9830
        // PORTED_RVA: 0x46d9c08
        // PORTED_RVA: 0x46d9c98
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (arguments == null || !arguments.ContainsKey(SingleRewardInfosKey))
            {
                return new EmptyRewardResult(Type);
            }

            List<SingleRewardInfo> infos = arguments.Get<List<SingleRewardInfo>>(SingleRewardInfosKey);
            double sum = infos.Where(info => info.AnalyticsId == _currencyId).Sum(info => info.Amount);
            if (sum <= 0.0)
            {
                return new EmptyRewardResult(Type);
            }

            arguments.Set("value", (long)sum);
            return base.OnAward(entity, arguments);
        }
    }
}
