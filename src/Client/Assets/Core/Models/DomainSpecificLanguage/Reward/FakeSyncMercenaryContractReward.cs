// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FakeSyncMercenaryContractReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FakeSyncMercenaryContractReward : Reward
    {
        // PORTED_RVA: 0x46edd20
        public IAmount Amount { get; }

        // PORTED_RVA: 0x46edd28
        public string Id { get; }

        // PORTED_RVA: 0x46edd30
        public FakeSyncMercenaryContractReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Id = descrNode.GetString("id", string.Empty);
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x46edeb8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return new EmptyRewardResult(Type);
        }
    }
}
