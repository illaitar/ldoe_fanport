// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.DotaGachaOpeningsWithoutAdditionalRewardAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopGacha;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class DotaGachaOpeningsWithoutAdditionalRewardAmount : Amount
    {
        private readonly string _gacha;

        // PORTED_RVA: 0x47cf754
        public DotaGachaOpeningsWithoutAdditionalRewardAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _gacha = descrNode.GetString("gacha", string.Empty);
        }

        // PORTED_RVA: 0x47cf7e0
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            IShopDotaGacha gacha = entity.Get<ShopDotaGachas>("shop_dota_gachas")[_gacha];
            return gacha.NumOpeningsWithoutAdditionalReward((int)arguments.GetDouble("reward_index"));
        }
    }
}
