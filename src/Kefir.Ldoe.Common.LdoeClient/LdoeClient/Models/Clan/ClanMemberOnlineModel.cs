// PORTED_CLASS: LdoeClient.Models.Clan.ClanMemberOnlineModel
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.OnlineMember;
using Models.Model.ClanMember;

namespace LdoeClient.Models.Clan
{
    public class ClanMemberOnlineModel : OnlineMemberModel
    {
        private readonly IClanMember _member;

        // PORTED_RVA: 0x89cd808
        public override bool IsOnline => _member.IsOnline;

        // PORTED_RVA: 0x89cd8ac
        protected override long OnlineTs => _member.OnlineTs;

        // PORTED_RVA: 0x89cd7d0
        public ClanMemberOnlineModel(IClanMember member, ITimers timers, long offlineDelay)
            : base(timers, offlineDelay)
        {
            _member = member;
        }

        // PORTED_RVA: 0x89cd950
        public override void AddListeners()
        {
            _member.OnlineTsChanged += OnOnlineTsChanged;
            _member.OnlineChanged += MemberOnOnlineChanged;
            base.AddListeners();
        }

        // PORTED_RVA: 0x89cdb04
        public override void RemoveListeners()
        {
            _member.OnlineTsChanged -= OnOnlineTsChanged;
            _member.OnlineChanged -= MemberOnOnlineChanged;
            base.RemoveListeners();
        }

        // PORTED_RVA: 0x89cdcb8
        private void OnOnlineTsChanged(IClanMember clanMember, long oldValue, long newValue)
        {
            OnTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x89cdcc8
        private void MemberOnOnlineChanged(IClanMember clanMember, bool oldValue, bool newValue)
        {
            OnIsOnlineChanged(oldValue, newValue);
        }
    }
}
