// PORTED_CLASS: Models.Message.CreateClanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class CreateClanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _name = new StringProperty("name");
        private readonly StringProperty _description = new StringProperty("description");
        private readonly StringProperty _language = new StringProperty("language");
        private readonly StringProperty _joinType = new StringProperty("join_type");

        // PORTED_RVA: 0x8b1aa38
        public CreateClanMessage(string name, string description, string language, string joinType)
            : base("create_clan")
        {
            AddProperties();
            _name.Value = name;
            _description.Value = description;
            _language.Value = language;
            _joinType.Value = joinType;
        }

        // PORTED_RVA: 0x8b1ac38
        private void AddProperties()
        {
            _data.AddProperty(_name);
            _data.AddProperty(_description);
            _data.AddProperty(_language);
            _data.AddProperty(_joinType);
        }
    }
}
