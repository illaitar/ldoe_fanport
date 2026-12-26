// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.HeroLevelUpAnalyticsTrackReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class HeroLevelUpAnalyticsTrackReward : Reward
    {
        private readonly IAmount _valueAmount;

        // PORTED_RVA: 0x46f4770
        public HeroLevelUpAnalyticsTrackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _valueAmount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("value_amount", 0));
        }

        // PORTED_RVA: 0x46f48d8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            int level = (int)_valueAmount.Generate(entity, arguments);
            string locationId = entity.Context.Location == null ? "global_map" : entity.Context.Location.Id;
            GameManager.Instance.AnalyticsManager.HeroLevelUp(level, locationId);
            return new EmptyRewardResult(Type);
        }
    }
}
