// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward.WeightReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward
{
    public class WeightReward : Description.Description, IWeightReward
    {
        // PORTED_RVA: 0x4739604
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x473960c
        public IReward Reward { get; }

        // PORTED_RVA: 0x4739614
        public IAmount Weight { get; }

        // PORTED_RVA: 0x473961c
        public bool Boosted { get; }

        // PORTED_RVA: 0x4739624
        public WeightReward(IDictionary<string, object> descrNode)
            : base(null, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            Weight = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("weight", 0));
            Boosted = descrNode.GetBool("boosted", false);
        }
    }
}
