// PORTED_CLASS: Models.Message.InviteByNameClanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class InviteByNameClanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _tagName = new StringProperty("tag_name");
        private readonly LongProperty _tagIndex = new LongProperty("tag_index", 0);

        // PORTED_RVA: 0x8b1e444
        public InviteByNameClanMessage(string tagName, long tagIndex)
            : base("invite_by_name_clan")
        {
            AddProperties();
            _tagName.Value = tagName;
            _tagIndex.Value = tagIndex;
        }

        // PORTED_RVA: 0x8b1e5b8
        private void AddProperties()
        {
            _data.AddProperty(_tagName);
            _data.AddProperty(_tagIndex);
        }
    }
}
