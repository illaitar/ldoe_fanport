// PORTED_CLASS: Models.Message.ChangeUserClanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ChangeUserClanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _dayMessage = new StringProperty("day_message");
        private readonly StringProperty _description = new StringProperty("description");
        private readonly StringProperty _joinType = new StringProperty("join_type");

        // PORTED_RVA: 0x8b19d20
        public ChangeUserClanMessage(string dayMessage, string description, string joinType)
            : base("change_user_clan")
        {
            AddProperties();
            _dayMessage.Value = dayMessage;
            _description.Value = description;
            _joinType.Value = joinType;
        }

        // PORTED_RVA: 0x8b19ec8
        private void AddProperties()
        {
            _data.AddProperty(_dayMessage);
            _data.AddProperty(_description);
            _data.AddProperty(_joinType);
        }
    }
}
