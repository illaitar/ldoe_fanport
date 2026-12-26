// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ZombieCatchingContractsResetReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ZombieCatchingContractsResetReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x47387d4
        public ZombieCatchingContractsResetReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47387dc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((Player)entity).ZombieCatchingContracts.SetNewContracts();
            return new EmptyRewardResult(Type);
        }
    }
}
