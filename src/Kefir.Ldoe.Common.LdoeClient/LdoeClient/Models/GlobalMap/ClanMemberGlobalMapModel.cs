// PORTED_CLASS: LdoeClient.Models.GlobalMap.ClanMemberGlobalMapModel
using LdoeClient.Models.Clan;

namespace LdoeClient.Models.GlobalMap
{
    public class ClanMemberGlobalMapModel : BaseMemberGlobalMapModel
    {
        private readonly IClanMemberModel _member;

        // PORTED_RVA: 0x8993590
        public override bool IsOnline => _member.IsOnline;

        // PORTED_RVA: 0x89934c0
        public ClanMemberGlobalMapModel(IClanMemberModel member, IClientTagModel tagModel) : base(member.ClanMember, tagModel)
        {
            _member = member;
        }

        // PORTED_RVA: 0x8993634
        public override void AddListener()
        {
            base.AddListener();
            _member.OnlineChanged += CallOnlineChanged;
        }

        // PORTED_RVA: 0x899372c
        public override void RemoveListener()
        {
            _member.OnlineChanged -= CallOnlineChanged;
        }
    }
}
