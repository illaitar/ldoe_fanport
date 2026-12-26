// PORTED_CLASS: Models.Message.KickUserClanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class KickUserClanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _target = new StringProperty("target");

        // PORTED_RVA: 0x8b1ec4c
        public KickUserClanMessage(string target)
            : base("kick_user_clan")
        {
            AddProperties();
            _target.Value = target;
        }

        // PORTED_RVA: 0x8b1ed34
        private void AddProperties()
        {
            _data.AddProperty(_target);
        }
    }
}
