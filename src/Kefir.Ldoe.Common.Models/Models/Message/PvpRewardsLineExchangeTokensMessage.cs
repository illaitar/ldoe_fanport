// PORTED_CLASS: Models.Message.PvpRewardsLineExchangeTokensMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class PvpRewardsLineExchangeTokensMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _amount = new IntProperty("amount", 0);

        // PORTED_RVA: 0x8b20154
        public PvpRewardsLineExchangeTokensMessage(int amount)
            : base("pvp_rewards_line_exchange_tokens")
        {
            AddProperties();
            _amount.Value = amount;
        }

        // PORTED_RVA: 0x8b20240
        private void AddProperties()
        {
            _data.AddProperty(_amount);
        }
    }
}
