// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DebugLogReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class DebugLogReward : Reward
    {
        // PORTED_RVA: 0x46e3b94
        // PORTED_RVA: 0x46e3b9c
        public string Message { get; private set; }

        // PORTED_RVA: 0x46e3ba4
        public DebugLogReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Message = descrNode.GetString("message", "");
        }

        // PORTED_RVA: 0x46e3c34
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return EmptyRewardResult.Instance;
        }
    }
}
