// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DotaGachaDropRewardsHistoryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopGacha;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DotaGachaDropRewardsHistoryReward : Reward
    {
        private readonly string _gacha;

        // PORTED_RVA: 0x46e5ddc
        public DotaGachaDropRewardsHistoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _gacha = descrNode.GetString("gacha", "");
        }

        // PORTED_RVA: 0x46e5e6c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<ShopDotaGachas>("shop_dota_gachas")[_gacha].DropOpeningsAdditionalRewards();
            return new EmptyRewardResult(Type);
        }
    }
}
