// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.AmountFormat.AmountFormatter
namespace Assets.Core.Game.Shop.RewardInfo.AmountFormat
{
    public abstract class AmountFormatter : IAmountFormatter
    {
        protected readonly double _amount;

        // PORTED_RVA: 0x48f7458
        protected AmountFormatter(double amount)
        {
            _amount = amount;
        }

        public abstract string GetFormattedAmount();
    }
}
