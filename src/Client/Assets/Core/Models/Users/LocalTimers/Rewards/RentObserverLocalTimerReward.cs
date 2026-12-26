// PORTED_CLASS: Assets.Core.Models.Users.LocalTimers.Rewards.RentObserverLocalTimerReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Users.LocalTimers.Rewards
{
    public sealed class RentObserverLocalTimerReward : Reward
    {
        // PORTED_RVA: 0x6087e58
        public string LocalTimerId { get; }

        // PORTED_RVA: 0x6087e60
        public string GlobalTimerId { get; }

        // PORTED_RVA: 0x6087e68
        public RentObserverLocalTimerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LocalTimerId = descrNode.GetString("local_timer_id", string.Empty);
            GlobalTimerId = descrNode.GetString("global_timer_id", string.Empty);
        }

        // PORTED_RVA: 0x6087f38
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.LocalTimersStorage.RentObserverTimer(LocalTimerId, GlobalTimerId, true);
            return new EmptyRewardResult(Type);
        }
    }
}
