// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetStatReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetStatReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.StatReward
    {
        // PORTED_RVA: 0x47278a4
        public SetStatReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4727a30
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            GetResource(entity).SetAmount(Amount.Generate(entity, arguments));
            return new EmptyRewardResult(Type);
        }
    }
}
