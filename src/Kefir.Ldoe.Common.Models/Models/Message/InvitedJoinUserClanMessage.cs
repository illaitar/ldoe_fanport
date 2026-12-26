// PORTED_CLASS: Models.Message.InvitedJoinUserClanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class InvitedJoinUserClanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _clanId = new StringProperty("clanId");

        // PORTED_RVA: 0x8b1e67c
        public InvitedJoinUserClanMessage(string clanId)
            : base("invited_join_user_clan")
        {
            AddProperties();
            _clanId.Value = clanId;
        }

        // PORTED_RVA: 0x8b1e764
        private void AddProperties()
        {
            _data.AddProperty(_clanId);
        }
    }
}
