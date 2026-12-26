// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.AmountFormat.PercentFormatter
namespace Assets.Core.Game.Shop.RewardInfo.AmountFormat
{
    public class PercentFormatter : AmountFormatter
    {
        // PORTED_RVA: 0x48f74c0
        public PercentFormatter(double amount) : base(amount)
        {
        }

        // PORTED_RVA: 0x48f74e8
        public override string GetFormattedAmount()
        {
            return string.Format("{0}%", (int)(_amount * 100.0));
        }
    }
}
