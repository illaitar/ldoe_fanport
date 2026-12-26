// PORTED_CLASS: Models.Message.GetUserClanListFirstPageMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class GetUserClanListFirstPageMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _clanLanguage = new StringProperty("clan_language");

        // PORTED_RVA: 0x8b1c22c
        public GetUserClanListFirstPageMessage(string clanLanguage)
            : base("get_user_clan_list_first_page")
        {
            AddProperties();
            _clanLanguage.Value = clanLanguage;
        }

        // PORTED_RVA: 0x8b1c314
        private void AddProperties()
        {
            _data.AddProperty(_clanLanguage);
        }
    }
}
