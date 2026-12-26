// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FakeSyncResourceReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FakeSyncResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        // PORTED_RVA: 0x46ee22c
        public IAmount Amount { get; }

        // PORTED_RVA: 0x46ee234
        public string ResourceId { get; }

        // PORTED_RVA: 0x46ee23c
        public FakeSyncResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ResourceId = descrNode.GetString("id", string.Empty);
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x46ee3c4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46ee430
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return 0.0;
        }
    }
}
