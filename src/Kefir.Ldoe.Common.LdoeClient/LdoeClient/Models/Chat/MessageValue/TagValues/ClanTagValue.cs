// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.TagValues.ClanTagValue
#pragma warning disable 0414

namespace LdoeClient.Models.Chat.MessageValue.TagValues
{
    public class ClanTagValue : TagValue
    {
        private readonly string _memberId;

        // PORTED_RVA: 0x89daa98
        public ClanTagValue(string memberId, string battleTag, string name, long index, OwnerType owner)
            : base(battleTag, name, index, owner)
        {
            _memberId = memberId;
        }
    }
}
