// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.GlobalMapEventReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class GlobalMapEventReward : Reward
    {
        // PORTED_RVA: 0x46f3f34
        public GlobalMapEventReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46f3f38
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.GlobalMapMovement.SpawnEventsBehaviour();
            return new EmptyRewardResult(Type);
        }
    }
}
