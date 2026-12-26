// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.FrozenRewardOutcomeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards
{
    public sealed class FrozenRewardOutcomeDescription
    {
        // PORTED_RVA: 0x473ec70
        public string Id { get; }

        // PORTED_RVA: 0x473ec78
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x473ec80
        public IAmount Weight { get; }

        // PORTED_RVA: 0x473ec88
        public IReward Reward { get; }

        // PORTED_RVA: 0x473ec90
        public FrozenRewardOutcomeDescription(IDictionary<string, object> descrNode)
        {
            Id = descrNode.GetString("id", "");
            Requirement = Description.Description.BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Weight = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("weight", 0));
            Reward = Description.Description.BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }
    }
}
