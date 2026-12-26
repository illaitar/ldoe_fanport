// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.AmountFormat.EmptyAmountFormatter
namespace Assets.Core.Game.Shop.RewardInfo.AmountFormat
{
    public class EmptyAmountFormatter : AmountFormatter
    {
        // PORTED_RVA: 0x48f7480
        public EmptyAmountFormatter(double amount) : base(amount)
        {
        }

        // PORTED_RVA: 0x48f74a8
        public override string GetFormattedAmount()
        {
            return string.Empty;
        }
    }
}
