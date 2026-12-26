// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.IncreaseCheckedDaysInDailyLoginReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class IncreaseCheckedDaysInDailyLoginReward : Reward
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x46f80e8
        public IncreaseCheckedDaysInDailyLoginReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x46f8250
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            int amount = (int)_amount.Generate(entity, arguments);
            entity.Context.Player.DailyLogin.IncreaseCheckedDays(amount);
            return EmptyRewardResult.Instance;
        }
    }
}
