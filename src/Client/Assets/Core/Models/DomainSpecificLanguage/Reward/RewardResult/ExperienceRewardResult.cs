// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.ExperienceRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class ExperienceRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b54c
        // PORTED_RVA: 0x473b554
        public double Amount { get; private set; }

        // PORTED_RVA: 0x473b55c
        // PORTED_RVA: 0x473b564
        public int Level { get; private set; }

        // PORTED_RVA: 0x473b56c
        public ExperienceRewardResult(string type, double amount, int level)
            : base(type)
        {
            Amount = amount;
            Level = level;
        }
    }
}
