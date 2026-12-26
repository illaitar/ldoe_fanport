// PORTED_CLASS: Models.Message.SquadReadyCheckInviteCancelMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SquadReadyCheckInviteCancelMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _cancelReason = new StringProperty("cancel_reason");

        // PORTED_RVA: 0x8b22abc
        public SquadReadyCheckInviteCancelMessage(string cancelReason) : base("squad_ready_check_invite_cancel")
        {
            AddProperties();
            _cancelReason.Value = cancelReason;
        }

        // PORTED_RVA: 0x8b22ba4
        private void AddProperties()
        {
            _data.AddProperty(_cancelReason);
        }
    }
}
