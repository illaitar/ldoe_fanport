// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.RankChangeMessageValue
using Models.Model.ClanRank;

namespace LdoeClient.Models.Chat.MessageValue
{
    public class RankChangeMessageValue : BaseMessageValue
    {
        private readonly IClanRankDescription _oldRank;
        private readonly IClanRankDescription _newRank;
        private readonly string _memberTagName;

        // PORTED_RVA: 0x89e2030
        public IClanRankDescription OldRank => _oldRank;

        // PORTED_RVA: 0x89e2038
        public IClanRankDescription NewRank => _newRank;

        // PORTED_RVA: 0x89e2040
        public string MemberTagName => _memberTagName;

        // PORTED_RVA: 0x89d5cbc
        public RankChangeMessageValue(IClanRankDescription oldRank, IClanRankDescription newRank, string memberTagName, long ts)
            : base(ts, "rank_changed", "warning")
        {
            _oldRank = oldRank;
            _newRank = newRank;
            _memberTagName = memberTagName;
        }
    }
}
