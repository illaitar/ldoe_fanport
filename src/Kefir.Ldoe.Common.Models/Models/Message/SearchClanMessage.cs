// PORTED_CLASS: Models.Message.SearchClanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SearchClanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _name = new StringProperty("name");

        // PORTED_RVA: 0x8b21348
        public SearchClanMessage(string name)
            : base("search_clan")
        {
            AddProperties();
            _name.Value = name;
        }

        // PORTED_RVA: 0x8b21430
        private void AddProperties()
        {
            _data.AddProperty(_name);
        }
    }
}
