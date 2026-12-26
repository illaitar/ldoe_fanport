// PORTED_CLASS: LdoeClient.Models.Dormitory.DormitoryMembersModel
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.DormitoryMember;
using Models.Model.Tag;

namespace LdoeClient.Models.Dormitory
{
    public class DormitoryMembersModel : BaseDictionaryModels<IDormitoryMember, IDormitoryMemberModel>, IDormitoryMembersModel, IBaseUsersModel<IDormitoryMemberModel>, IEnumerable<IDormitoryMemberModel>, IEnumerable
    {
        private readonly ITagDescription _tagDescription;
        private readonly ITimers _timers;
        private readonly long _offlineDelay;
        private readonly IPlayerUidProvider _uidProvider;

        // PORTED_RVA: 0x89b8fcc
        public IDormitoryMemberModel Player => _taggedDictionary[_uidProvider.PlayerUid];

        // PORTED_RVA: 0x89b8ae4
        public DormitoryMembersModel(IUpdater<IDormitoryEntity> updater, ITagDescription tagDescription, ITimers timers, long offlineDelay, IPlayerUidProvider uidProvider)
            : base(updater.Entity.Members)
        {
            _tagDescription = tagDescription;
            _timers = timers;
            _uidProvider = uidProvider;
            _offlineDelay = offlineDelay;
        }

        // PORTED_RVA: 0x89b8c74
        public void Whole()
        {
            ClientLogger.LogFormat(LogChannel.TRASH, "[DormitoryMembers] Whole count: {0}", _taggedDictionary.Count);
            Init();
        }

        // PORTED_RVA: 0x89b8dfc
        protected override IDormitoryMemberModel CreateModel(IDormitoryMember item, bool innerInit)
        {
            var onlineModel = new DormitoryMemberOnlineModel(item, _timers, _offlineDelay);
            var model = new DormitoryMemberModel(item, _tagDescription, onlineModel);
            model.AddListeners();
            return model;
        }

        // PORTED_RVA: 0x89b8f2c
        protected override void RemoveModel(IDormitoryMemberModel model)
        {
            model.RemoveListeners();
        }
    }
}
