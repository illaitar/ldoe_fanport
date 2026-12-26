// PORTED_CLASS: LdoeClient.Models.GlobalMap.DormitoryMemberGlobalMapModel
using LdoeClient.Models.OnlineMember;
using Models.Model.DormitoryMember;

namespace LdoeClient.Models.GlobalMap
{
    public class DormitoryMemberGlobalMapModel : BaseMemberGlobalMapModel
    {
        private readonly IOnlineMemberModel _memberOnlineModel;

        // PORTED_RVA: 0x8993a18
        public override bool IsOnline => _memberOnlineModel.IsOnline;

        // PORTED_RVA: 0x89939ec
        public DormitoryMemberGlobalMapModel(IDormitoryMember member, IClientTagModel tagModel, IOnlineMemberModel memberOnlineModel) : base(member, tagModel)
        {
            _memberOnlineModel = memberOnlineModel;
        }

        // PORTED_RVA: 0x8993abc
        public override void AddListener()
        {
            base.AddListener();
            _memberOnlineModel.OnlineChanged += OnOnlineChanged;
        }

        // PORTED_RVA: 0x8993bb4
        public override void RemoveListener()
        {
            base.RemoveListener();
            _memberOnlineModel.OnlineChanged -= OnOnlineChanged;
        }

        // PORTED_RVA: 0x8993cb0
        private void OnOnlineChanged(bool oldValue, bool newValue)
        {
            if (oldValue != newValue)
            {
                CallOnlineChanged();
            }
        }
    }
}
