// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.AmountFormat.TimeAmountFormatter
using Utils;

namespace Assets.Core.Game.Shop.RewardInfo.AmountFormat
{
    public class TimeAmountFormatter : AmountFormatter
    {
        // PORTED_RVA: 0x48f7610
        public TimeAmountFormatter(double amount) : base(amount)
        {
        }

        // PORTED_RVA: 0x48f7638
        public override string GetFormattedAmount()
        {
            return TextHelper.ParsTime(_amount);
        }
    }
}
