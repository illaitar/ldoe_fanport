// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DotaGachaAdditionalRewardGeneratedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopGacha;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DotaGachaAdditionalRewardGeneratedRequirement : Requirement
    {
        private readonly string _gacha;

        // PORTED_RVA: 0x4759198
        public string Gacha => _gacha;

        // PORTED_RVA: 0x47591a0
        public DotaGachaAdditionalRewardGeneratedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _gacha = descrNode.GetString("gacha", "");
        }

        // PORTED_RVA: 0x4759254
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IShopDotaGacha gacha = entity.Get<ShopDotaGachas>("shop_dota_gachas")[_gacha];
            int rewardIndex = (int)arguments.GetDouble("reward_index");
            return gacha.IsAdditionalRewardGenerated(rewardIndex);
        }
    }
}
