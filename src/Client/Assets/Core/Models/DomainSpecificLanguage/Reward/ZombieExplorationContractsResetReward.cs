// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ZombieExplorationContractsResetReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ZombieExplorationContractsResetReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x47388a8
        public ZombieExplorationContractsResetReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47388b0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((Player)entity).ZombieExplorationContracts.SetNewContracts();
            return new EmptyRewardResult(Type);
        }
    }
}
