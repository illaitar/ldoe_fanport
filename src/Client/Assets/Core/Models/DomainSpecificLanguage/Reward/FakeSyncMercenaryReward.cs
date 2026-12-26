// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FakeSyncMercenaryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FakeSyncMercenaryReward : Reward
    {
        // PORTED_RVA: 0x46edf24
        public string Id { get; }

        // PORTED_RVA: 0x46edf2c
        public FakeSyncMercenaryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Id = descrNode.GetString("id", string.Empty);
        }

        // PORTED_RVA: 0x46edfbc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return new EmptyRewardResult(Type);
        }
    }
}
