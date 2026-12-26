// PORTED_CLASS: Models.Message.Ratings.ClientToUserStartRecoveryTimerForCoopScoreMessage
using Framework.Legacy.Core.Property;
using Models.Message.Versioned;

namespace Models.Message.Ratings
{
    public class ClientToUserStartRecoveryTimerForCoopScoreMessage : VersionedMessage
    {
        private readonly StringProperty _location = new StringProperty("l");

        // PORTED_RVA: 0x8b26b90
        public ClientToUserStartRecoveryTimerForCoopScoreMessage(string locationId, string version)
            : base("client_to_user_start_recovery_timer_for_coop_score", version)
        {
            _location.Value = locationId;
            _data.AddProperty(_location);
        }
    }
}
