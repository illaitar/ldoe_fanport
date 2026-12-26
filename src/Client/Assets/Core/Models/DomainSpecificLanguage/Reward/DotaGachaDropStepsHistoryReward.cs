// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DotaGachaDropStepsHistoryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopGacha;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DotaGachaDropStepsHistoryReward : Reward
    {
        private readonly string _gacha;

        // PORTED_RVA: 0x46e6028
        public DotaGachaDropStepsHistoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _gacha = descrNode.GetString("gacha", "");
        }

        // PORTED_RVA: 0x46e60b8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<ShopDotaGachas>("shop_dota_gachas")[_gacha].DropStepsHistory();
            return new EmptyRewardResult(Type);
        }
    }
}
