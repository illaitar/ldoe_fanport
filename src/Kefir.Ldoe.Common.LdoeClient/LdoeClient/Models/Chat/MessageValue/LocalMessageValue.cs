// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.LocalMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat.MessageValue
{
    public class LocalMessageValue : BaseTaggedMessageValue
    {
        private readonly string _characterId;

        // PORTED_RVA: 0x89e2018
        public string CharacterId => _characterId;

        // PORTED_RVA: 0x89dfbb4
        public LocalMessageValue(string characterId, TagValue tagValue, string message, long ts)
            : base(tagValue, message, ts, "local", "local")
        {
            _characterId = characterId;
        }
    }
}
