// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.LimitedInventoryStackRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class LimitedInventoryStackRewardResult : RewardResult
    {
        protected readonly string _stackId;
        protected readonly int _addAmount;
        protected readonly int _restAmount;

        // PORTED_RVA: 0x473b674
        public string StackId => _stackId;

        // PORTED_RVA: 0x473b67c
        public int AddAmount => _addAmount;

        // PORTED_RVA: 0x473b684
        public int RestAmount => _restAmount;

        // PORTED_RVA: 0x473b5e8
        public LimitedInventoryStackRewardResult(string type, string stackId, int addAmount, int restAmount)
            : base(type)
        {
            _stackId = stackId;
            _addAmount = addAmount;
            _restAmount = restAmount;
        }
    }
}
