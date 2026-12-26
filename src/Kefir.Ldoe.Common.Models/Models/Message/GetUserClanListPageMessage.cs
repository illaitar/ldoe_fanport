// PORTED_CLASS: Models.Message.GetUserClanListPageMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class GetUserClanListPageMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _clanLanguage = new StringProperty("clan_language");
        private readonly LongProperty _pageIndex = new LongProperty("page_index", 0);

        // PORTED_RVA: 0x8b1c38c
        public GetUserClanListPageMessage(string clanLanguage, long pageIndex)
            : base("get_user_clan_list_page")
        {
            AddProperties();
            _clanLanguage.Value = clanLanguage;
            _pageIndex.Value = pageIndex;
        }

        // PORTED_RVA: 0x8b1c500
        private void AddProperties()
        {
            _data.AddProperty(_clanLanguage);
            _data.AddProperty(_pageIndex);
        }
    }
}
