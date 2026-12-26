// PORTED_CLASS: Models.Message.RegisterTagMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class RegisterTagMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _name = new StringProperty("name");

        // PORTED_RVA: 0x8b20594
        public RegisterTagMessage(string name)
            : base("register_tag")
        {
            AddProperties();
            _name.Value = name;
        }

        // PORTED_RVA: 0x8b2067c
        private void AddProperties()
        {
            _data.AddProperty(_name);
        }
    }
}
