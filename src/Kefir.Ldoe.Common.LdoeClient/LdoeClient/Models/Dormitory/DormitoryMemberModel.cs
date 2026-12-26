// PORTED_CLASS: LdoeClient.Models.Dormitory.DormitoryMemberModel
using System;
using LdoeClient.Models.Apartment;
using LdoeClient.Models.GlobalMap;
using LdoeClient.Models.OnlineMember;
using Models.Model.DormitoryMember;
using Models.Model.Tag;

namespace LdoeClient.Models.Dormitory
{
    public class DormitoryMemberModel : IDormitoryMemberModel, IApartmentTaggedModel, IOnlineTaggedModel, ITaggedModel
    {
        private readonly IDormitoryMember _model;
        private readonly DormitoryTagModel _tagModel;
        private readonly IGlobalMapUserModel _globalMapModel;
        private readonly IOnlineMemberModel _memberOnlineModel;
        private readonly DormitoryForeignApartmentModel _apartmentModel;

        // PORTED_RVA: 0x89b7eb0
        // PORTED_RVA: 0x89b7f4c
        public event Action OnlineChanged;

        // PORTED_RVA: 0x89b8698
        public string Id => _model.Id;

        // PORTED_RVA: 0x89b8738
        public IClientTagModel TagModel => _tagModel;

        // PORTED_RVA: 0x89b8740
        public IGlobalMapUserModel GlobalMapUserModel => _globalMapModel;

        // PORTED_RVA: 0x89b8748
        public IOnlineMemberModel MemberOnlineModel => _memberOnlineModel;

        // PORTED_RVA: 0x89b8750
        public IForeignApartmentModel ForeignApartmentModel => _apartmentModel;

        // PORTED_RVA: 0x89b8758
        public bool IsOnline => _memberOnlineModel.IsOnline;

        // PORTED_RVA: 0x89b7fe8
        public DormitoryMemberModel(IDormitoryMember model, ITagDescription tagDescription, IOnlineMemberModel memberOnlineModel)
        {
            _model = model;
            _memberOnlineModel = memberOnlineModel;
            _tagModel = new DormitoryTagModel(model, tagDescription);
            _globalMapModel = new DormitoryMemberGlobalMapModel(_model, _tagModel, memberOnlineModel);
            _apartmentModel = new DormitoryForeignApartmentModel(_model);
        }

        // PORTED_RVA: 0x89b8294
        public void AddListeners()
        {
            _tagModel.AddListener();
            _globalMapModel.AddListener();
            _apartmentModel.AddListeners();
            _memberOnlineModel.AddListeners();
            _memberOnlineModel.OnlineChanged += OnOnlineChanged;
        }

        // PORTED_RVA: 0x89b8484
        public void RemoveListeners()
        {
            _tagModel.RemoveListener();
            _globalMapModel.RemoveListener();
            _apartmentModel.RemoveListeners();
            _memberOnlineModel.RemoveListeners();
            _memberOnlineModel.OnlineChanged -= OnOnlineChanged;
        }

        // PORTED_RVA: 0x89b867c
        private void OnOnlineChanged(bool oldValue, bool newValue)
        {
            OnlineChanged?.Invoke();
        }
    }
}
