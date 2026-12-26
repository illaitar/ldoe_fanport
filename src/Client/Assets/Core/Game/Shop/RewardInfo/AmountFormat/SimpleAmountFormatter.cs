// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.AmountFormat.SimpleAmountFormatter
using System.Globalization;

namespace Assets.Core.Game.Shop.RewardInfo.AmountFormat
{
    public class SimpleAmountFormatter : AmountFormatter
    {
        // PORTED_RVA: 0x48f7584
        public SimpleAmountFormatter(double amount) : base(amount)
        {
        }

        // PORTED_RVA: 0x48f75ac
        public override string GetFormattedAmount()
        {
            return _amount.ToString(CultureInfo.InvariantCulture);
        }
    }
}
