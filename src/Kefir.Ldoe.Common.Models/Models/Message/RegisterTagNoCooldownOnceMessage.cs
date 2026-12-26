// PORTED_CLASS: Models.Message.RegisterTagNoCooldownOnceMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class RegisterTagNoCooldownOnceMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _name = new StringProperty("name");

        // PORTED_RVA: 0x8b206f4
        public RegisterTagNoCooldownOnceMessage(string name)
            : base("register_tag_no_cd")
        {
            AddProperties();
            _name.Value = name;
        }

        // PORTED_RVA: 0x8b207dc
        private void AddProperties()
        {
            _data.AddProperty(_name);
        }
    }
}
