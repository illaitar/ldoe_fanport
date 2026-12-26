// PORTED_CLASS: LdoeClient.Models.Dormitory.DormitoryMemberOnlineModel
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.OnlineMember;
using Models.Model.DormitoryMember;

namespace LdoeClient.Models.Dormitory
{
    public class DormitoryMemberOnlineModel : OnlineMemberModel
    {
        private readonly IDormitoryMember _member;

        // PORTED_RVA: 0x89b8834
        protected override long OnlineTs => _member.OnlineTs;

        // PORTED_RVA: 0x89b87fc
        public DormitoryMemberOnlineModel(IDormitoryMember member, ITimers timers, long offlineDelay)
            : base(timers, offlineDelay)
        {
            _member = member;
        }

        // PORTED_RVA: 0x89b88d8
        public override void AddListeners()
        {
            _member.OnlineTsChanged += OnOnlineTsChanged;
            base.AddListeners();
        }

        // PORTED_RVA: 0x89b89d4
        public override void RemoveListeners()
        {
            _member.OnlineTsChanged -= OnOnlineTsChanged;
            base.RemoveListeners();
        }

        // PORTED_RVA: 0x89b8ad4
        private void OnOnlineTsChanged(IDormitoryMember member, long oldValue, long newValue)
        {
            OnTsChanged(oldValue, newValue);
        }
    }
}
