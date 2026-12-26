// PORTED_CLASS: Models.Message.RemoveSquadMemberMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class RemoveSquadMemberMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _index = new StringProperty("index");

        // PORTED_RVA: 0x8b20aec
        public RemoveSquadMemberMessage(string index)
            : base("remove_squad_member")
        {
            AddProperties();
            _index.Value = index;
        }

        // PORTED_RVA: 0x8b20bd4
        private void AddProperties()
        {
            _data.AddProperty(_index);
        }
    }
}
