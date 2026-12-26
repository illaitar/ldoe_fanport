// PORTED_CLASS: Models.Message.ClanRequestByNameMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public abstract class ClanRequestByNameMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _name = new StringProperty("name");

        // PORTED_RVA: 0x8b1a118
        protected ClanRequestByNameMessage(string type, string name)
            : base(type)
        {
            AddProperties();
            _name.Value = name;
        }

        // PORTED_RVA: 0x8b1a1f0
        private void AddProperties()
        {
            _data.AddProperty(_name);
        }
    }
}
