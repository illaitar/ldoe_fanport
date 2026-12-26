// PORTED_CLASS: LdoeClient.Models.Dormitory.DormitoryMembersOnlineModel
using System;

namespace LdoeClient.Models.Dormitory
{
    public class DormitoryMembersOnlineModel : IDormitoryMembersOnlineModel
    {
        private readonly IDormitoryMembersModel _dormitoryMembersModel;
        private int _onlineCount;

        // PORTED_RVA: 0x89b90ec
        // PORTED_RVA: 0x89b9188
        public event Action OnlineCountChanged;

        // PORTED_RVA: 0x89ba624
        public int OnlineCount => _onlineCount;

        // PORTED_RVA: 0x89b9224
        public DormitoryMembersOnlineModel(IDormitoryMembersModel dormitoryMembersModel)
        {
            _dormitoryMembersModel = dormitoryMembersModel;
        }

        // PORTED_RVA: 0x89b9254
        private void UpdateOnlineCount()
        {
            int oldCount = _onlineCount;
            _onlineCount = 0;
            foreach (var member in _dormitoryMembersModel)
            {
                if (member.MemberOnlineModel.IsOnline)
                {
                    _onlineCount++;
                }
            }
            if (oldCount != _onlineCount)
            {
                OnlineCountChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x89b9634
        private void OnDormitoryMemberAdd(IDormitoryMemberModel member)
        {
            member.MemberOnlineModel.OnlineChanged += OnDormitoryMemberOnlineChange;
            UpdateOnlineCount();
        }

        // PORTED_RVA: 0x89b97a8
        private void OnDormitoryMemberRemove(IDormitoryMemberModel member)
        {
            member.MemberOnlineModel.OnlineChanged -= OnDormitoryMemberOnlineChange;
            UpdateOnlineCount();
        }

        // PORTED_RVA: 0x89b9920
        private void OnDormitoryMemberOnlineChange(bool oldValue, bool newValue)
        {
            UpdateOnlineCount();
        }

        // PORTED_RVA: 0x89b9924
        public void AddListener()
        {
            _dormitoryMembersModel.Inited += UpdateOnlineCount;
            _dormitoryMembersModel.Cleared += UpdateOnlineCount;
            _dormitoryMembersModel.Added += OnDormitoryMemberAdd;
            _dormitoryMembersModel.Removed += OnDormitoryMemberRemove;
            foreach (var member in _dormitoryMembersModel)
            {
                member.MemberOnlineModel.OnlineChanged += OnDormitoryMemberOnlineChange;
            }
            UpdateOnlineCount();
        }

        // PORTED_RVA: 0x89b9fa4
        public void RemoveListener()
        {
            _dormitoryMembersModel.Inited -= UpdateOnlineCount;
            _dormitoryMembersModel.Cleared -= UpdateOnlineCount;
            _dormitoryMembersModel.Added -= OnDormitoryMemberAdd;
            _dormitoryMembersModel.Removed -= OnDormitoryMemberRemove;
            foreach (var member in _dormitoryMembersModel)
            {
                member.MemberOnlineModel.OnlineChanged -= OnDormitoryMemberOnlineChange;
            }
        }
    }
}
