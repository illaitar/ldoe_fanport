// PORTED_CLASS: Models.Message.BuyDailyShopSlotMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class BuyDailyShopSlotMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _slot = new StringProperty("slot");
        private readonly BoolProperty _isReserve = new BoolProperty("is_reserve", false);
        private readonly LongProperty _period = new LongProperty("period", 0);

        // PORTED_RVA: 0x8b18f68
        public BuyDailyShopSlotMessage(string slot, bool isReserve, long period)
            : base("buy_daily_shop_slot")
        {
            AddProperties();
            _slot.Value = slot;
            _isReserve.Value = isReserve;
            _period.Value = period;
        }

        // PORTED_RVA: 0x8b19168
        private void AddProperties()
        {
            _data.AddProperty(_slot);
            _data.AddProperty(_isReserve);
            _data.AddProperty(_period);
        }
    }
}
