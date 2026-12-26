// PORTED_CLASS: Models.Message.Ratings.ClientToUserLocationAddCoopScoreMessage
using Framework.Legacy.Core.Property;
using Models.Message.Versioned;

namespace Models.Message.Ratings
{
    public class ClientToUserLocationAddCoopScoreMessage : VersionedMessage
    {
        private readonly StringProperty _location = new StringProperty("l");

        // PORTED_RVA: 0x8b26a60
        public ClientToUserLocationAddCoopScoreMessage(string locationId, string version)
            : base("client_to_user_location_coop_score", version)
        {
            _location.Value = locationId;
            _data.AddProperty(_location);
        }
    }
}
