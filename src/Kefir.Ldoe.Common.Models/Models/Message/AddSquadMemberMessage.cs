// PORTED_CLASS: Models.Message.AddSquadMemberMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class AddSquadMemberMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _name = new StringProperty("name");
        private readonly LongProperty _index = new LongProperty("index", 0);

        // PORTED_RVA: 0x8b17768
        public AddSquadMemberMessage(string name, long index)
            : base("add_squad_member")
        {
            AddProperties();
            _name.Value = name;
            _index.Value = index;
        }

        // PORTED_RVA: 0x8b178dc
        private void AddProperties()
        {
            _data.AddProperty(_name);
            _data.AddProperty(_index);
        }
    }
}
