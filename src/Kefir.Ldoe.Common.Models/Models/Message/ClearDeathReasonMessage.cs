// PORTED_CLASS: Models.Message.ClearDeathReasonMessage

namespace Models.Message
{
    public class ClearDeathReasonMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b1a268
        public ClearDeathReasonMessage()
            : base("clear_death_reason")
        {
        }
    }
}
