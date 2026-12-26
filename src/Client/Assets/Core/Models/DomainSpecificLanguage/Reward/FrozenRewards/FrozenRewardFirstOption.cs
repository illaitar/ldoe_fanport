// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.FrozenRewardFirstOption
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards
{
    public sealed class FrozenRewardFirstOption
    {
        // PORTED_RVA: 0x473ec60
        public string Id { get; }

        // PORTED_RVA: 0x473ec68
        public string Outcome { get; }

        // PORTED_RVA: 0x473e4c0
        public FrozenRewardFirstOption(IDictionary<string, object> descrNode)
        {
            Id = descrNode.GetString("id", "");
            Outcome = descrNode.GetString("outcome", "");
        }

        // PORTED_RVA: 0x473dff8
        public bool Matches(FrozenRewardOutcomeDescription outcome)
        {
            return string.IsNullOrEmpty(Outcome) || outcome.Id == Outcome;
        }
    }
}
