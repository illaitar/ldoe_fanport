// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SelfRaidRewardResult
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SelfRaidRewardResult : RewardResult
    {
        private readonly IList<IDictionary<string, int>> _lootStacks;
        private readonly double _overallCost;

        // PORTED_RVA: 0x473b824
        public double OverallCost => _overallCost;

        // PORTED_RVA: 0x473b82c
        public IList<IDictionary<string, int>> LootStacks => _lootStacks;

        // PORTED_RVA: 0x47226a4
        public SelfRaidRewardResult(string type, IList<IDictionary<string, int>> lootStacks, double overallCost)
            : base(type)
        {
            _lootStacks = lootStacks;
            _overallCost = overallCost;
        }
    }
}
