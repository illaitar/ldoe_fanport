// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LockReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Unlock;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LockReward : Reward
    {
        // PORTED_RVA: 0x4703950
        public LockReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4703954
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<UnlockModel>("unlock").Lock();
            return new EmptyRewardResult(Type);
        }
    }
}
