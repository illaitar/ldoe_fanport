// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.DotaGachaAdditionalRewardGeneratedRequirementObserver
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopGacha;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class DotaGachaAdditionalRewardGeneratedRequirementObserver : RequirementObserver<DotaGachaAdditionalRewardGeneratedRequirement>
    {
        private readonly IShopDotaGacha _dotaGacha;

        // PORTED_RVA: 0x478c678
        public DotaGachaAdditionalRewardGeneratedRequirementObserver(IEntity entity, DotaGachaAdditionalRewardGeneratedRequirement requirement)
            : base(entity, requirement)
        {
            _dotaGacha = _entity.Get<ShopDotaGachas>("shop_dota_gachas")[_requirement.Gacha];
        }

        // PORTED_RVA: 0x478c7c0
        protected override void OnAttach()
        {
            _dotaGacha.OnGachaOpened += OnGachaOpened;
            _dotaGacha.OnRewardResultGachaOpened += OnRewardResultGachaOpened;
        }

        // PORTED_RVA: 0x478c964
        private void OnGachaOpened(List<int> mainRewardIndexes, List<int> additionalRewardIndexes)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478c9ac
        private void OnRewardResultGachaOpened(List<IRewardResult> mainRewardResults, List<IRewardResult> additionalRewardResults)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478c9f4
        protected override void OnDetach()
        {
            _dotaGacha.OnGachaOpened -= OnGachaOpened;
            _dotaGacha.OnRewardResultGachaOpened -= OnRewardResultGachaOpened;
        }
    }
}
