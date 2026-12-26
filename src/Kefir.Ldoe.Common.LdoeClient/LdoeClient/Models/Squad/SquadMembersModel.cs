// PORTED_CLASS: LdoeClient.Models.Squad.SquadMembersModel
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.SquadChecksModel;
using Models.Model.SquadSettingsDescription;
using Models.Model.Tag;

namespace LdoeClient.Models.Squad
{
    public class SquadMembersModel : BaseUsersModel<ISquadMemberModel>, ISquadMembersModel, IBaseUsersModel<ISquadMemberModel>, IEnumerable<ISquadMemberModel>, IEnumerable
    {
        private readonly IUpdater<IUserTempEntity> _userTempUpdater;
        private readonly ISquadModel _squadModel;
        private readonly ISquadSettingsDescription _squadSettingsDescription;
        private readonly ISquadChecksModelField _squadChecksModelField;
        private readonly ITagDescription _tagDescription;

        // PORTED_RVA: 0x8960468
        public bool IsInviteAvailable => Count < _squadSettingsDescription.SquadMaxSize - 1 && !_squadModel.ReadyCheckInProgress;

        // PORTED_RVA: 0x89605c4
        public bool IsKickAvailable => !_squadModel.ReadyCheckInProgress;

        // PORTED_RVA: 0x895d2e4
        private ITags Members => _userTempUpdater.Entity.Get<ITags>("squad_members");

        // PORTED_RVA: 0x895cb64
        public SquadMembersModel(IUpdater<IUserTempEntity> userTempUpdater, ISquadModel squadModel, ISquadSettingsDescription squadSettingsDescription, ITagDescription tagDescription)
        {
            _userTempUpdater = userTempUpdater;
            _squadModel = squadModel;
            _squadSettingsDescription = squadSettingsDescription;
            _tagDescription = tagDescription;
            _squadChecksModelField = new SquadChecksModelField(_userTempUpdater, _userTempUpdater.Entity.SquadChecks);
        }

        // PORTED_RVA: 0x895cd50
        public void Whole()
        {
            Init();
        }

        // PORTED_RVA: 0x895cd98
        protected override void InnerInit()
        {
            foreach (string key in Members.Keys)
            {
                ITagModel tag = Members[key];
                SquadMemberModel member = CreateMember(tag.Name, tag.Index);
                _taggedDictionary.Add(member);
                InitApprovedMember(member, key);
            }

            AddListeners();
        }

        // PORTED_RVA: 0x895d934
        public override void Clear()
        {
            RemoveListeners();
            foreach (ISquadMemberModel member in _taggedDictionary)
            {
                RemoveMember(member);
            }

            base.Clear();
        }

        // PORTED_RVA: 0x895e0a0
        private void OnSquadMemberAdd(ICollectionModel<ITagModel> models, ITagModel addedMember)
        {
            string battleTag = _tagDescription.Format(addedMember.Name, addedMember.Index);
            if (TryGetValueByTag(battleTag, out ISquadMemberModel existing))
            {
                InitApprovedMember((SquadMemberModel)existing, addedMember.Id);
            }
            else
            {
                SquadMemberModel member = CreateMember(addedMember.Name, addedMember.Index);
                InitApprovedMember(member, addedMember.Id);
                OnAdded(member);
            }
        }

        // PORTED_RVA: 0x895e4a8
        private void OnSquadMemberRemove(ICollectionModel<ITagModel> models, ITagModel removedMember)
        {
            string battleTag = _tagDescription.Format(removedMember.Name, removedMember.Index);
            if (TryGetValueByTag(battleTag, out ISquadMemberModel existing))
            {
                OnRemoved(existing);
            }
        }

        // PORTED_RVA: 0x895e698
        public void AddSquadMember(string tagName, long tagIndex)
        {
            string battleTag = _tagDescription.Format(tagName, tagIndex);
            if (!ContainsKeyByTag(battleTag))
            {
                SquadMemberModel member = CreateMember(tagName, tagIndex);
                OnAdded(member);
            }
        }

        // PORTED_RVA: 0x895e7c0
        public void RemoveSquadMember(string tagName, long tagIndex)
        {
            string battleTag = _tagDescription.Format(tagName, tagIndex);
            if (TryGetValueByTag(battleTag, out ISquadMemberModel member) && member.State == SquadMemberState.ApprovedByServer)
            {
                ((SquadMemberModel)member).SetWaitingForServerRemove();
            }
        }

        // PORTED_RVA: 0x895e9b8
        public void SquadMemberAddFail(string tagName, long tagIndex)
        {
            string battleTag = _tagDescription.Format(tagName, tagIndex);
            if (TryGetValueByTag(battleTag, out ISquadMemberModel member) && member.State == SquadMemberState.WaitingForServerAdd)
            {
                RemoveMember(member);
                OnRemoved(member);
            }
        }

        // PORTED_RVA: 0x895eb58
        public void SquadMemberRemoveFail(string tagName, long tagIndex)
        {
            string battleTag = _tagDescription.Format(tagName, tagIndex);
            if (TryGetValueByTag(battleTag, out ISquadMemberModel member) && member.State == SquadMemberState.WaitingForServerRemove)
            {
                ((SquadMemberModel)member).SetApprovedByServer();
            }
        }

        // PORTED_RVA: 0x895ed50
        public void RemoveAllLocalMembers()
        {
            foreach (ISquadMemberModel member in _taggedDictionary)
            {
                if (member.State == SquadMemberState.WaitingForServerRemove)
                {
                    ((SquadMemberModel)member).SetApprovedByServer();
                }
            }

            List<ISquadMemberModel> toRemove = new List<ISquadMemberModel>();
            foreach (ISquadMemberModel member in _taggedDictionary)
            {
                if (member.State == SquadMemberState.WaitingForServerAdd)
                {
                    RemoveMember(member);
                    toRemove.Add(member);
                }
            }

            foreach (ISquadMemberModel member in toRemove)
            {
                OnRemoved(member);
            }
        }

        // PORTED_RVA: 0x895f54c
        public bool IsSquadMemberInvited(string tagName, long tagIndex)
        {
            return ContainsKeyByTag(_tagDescription.Format(tagName, tagIndex));
        }

        // PORTED_RVA: 0x895f62c
        public bool TryGetFirstError(out string tagName, out long tagIndex, out SquadMemberReadyCheckState errorState)
        {
            ISquadMemberModel member = _taggedDictionary.FirstOrDefault(m =>
                m.ReadyCheckState != SquadMemberReadyCheckState.None &&
                m.ReadyCheckState != SquadMemberReadyCheckState.WaitMemberResponse &&
                m.ReadyCheckState != SquadMemberReadyCheckState.Accept);
            if (member == null)
            {
                tagName = null;
                tagIndex = 0L;
                errorState = SquadMemberReadyCheckState.None;
                return false;
            }

            tagName = member.TagModel.Name;
            tagIndex = member.TagModel.Index;
            errorState = member.ReadyCheckState;
            return true;
        }

        // PORTED_RVA: 0x895f9ac
        private void OnSquadChecksChange()
        {
            foreach (ISquadMemberModel member in _taggedDictionary)
            {
                UpdateSquadMemberReadyCheckState(member);
            }
        }

        // PORTED_RVA: 0x89601c8
        private void OnSquadReadyCheckChange(string entityId, long oldValue, long newValue)
        {
            foreach (ISquadMemberModel member in _taggedDictionary)
            {
                UpdateSquadMemberReadyCheckState(member);
            }
        }

        // PORTED_RVA: 0x895fc4c
        private void UpdateSquadMemberReadyCheckState(ISquadMemberModel member)
        {
            SquadMemberModel squadMember = (SquadMemberModel)member;
            if (!squadMember.IsMemberOnServer)
            {
                return;
            }

            ISquadChecksModel checksModel = _squadChecksModelField.SquadChecksModel;
            SquadMemberReadyCheckState state;
            if (_squadModel.ReadyCheckPredictedTimeoutField.IsPredicted)
            {
                state = SquadMemberReadyCheckState.WaitMemberResponse;
            }
            else if (!checksModel.Contains(squadMember.ServerId))
            {
                state = _squadModel.ReadyCheckInProgress ? SquadMemberReadyCheckState.WaitMemberResponse : SquadMemberReadyCheckState.None;
            }
            else
            {
                switch (checksModel.GetValue(squadMember.ServerId))
                {
                    case "accept":
                        state = SquadMemberReadyCheckState.Accept;
                        break;
                    case "cancel":
                        state = SquadMemberReadyCheckState.Cancel;
                        break;
                    case "in_single":
                        state = SquadMemberReadyCheckState.InSingle;
                        break;
                    case "not_in_home":
                        state = SquadMemberReadyCheckState.InvalidLocation;
                        break;
                    case "energy_low":
                        state = SquadMemberReadyCheckState.EnergyLow;
                        break;
                    case "timeout":
                        state = SquadMemberReadyCheckState.Timeout;
                        break;
                    case "fail":
                    default:
                        state = SquadMemberReadyCheckState.Fail;
                        break;
                }
            }

            squadMember.SetReadyCheckState(state);
        }

        // PORTED_RVA: 0x895d430
        private SquadMemberModel CreateMember(string tagName, long tagIndex)
        {
            SquadMemberModel member = new SquadMemberModel(tagName, tagIndex, _tagDescription);
            member.AddListeners();
            return member;
        }

        // PORTED_RVA: 0x895d4b4
        private void InitApprovedMember(SquadMemberModel squadMemberModel, string serverId)
        {
            squadMemberModel.SetServerId(serverId);
            squadMemberModel.SetApprovedByServer();
            UpdateSquadMemberReadyCheckState(squadMemberModel);
        }

        // PORTED_RVA: 0x895e020
        private void RemoveMember(ISquadMemberModel member)
        {
            ((SquadMemberModel)member).RemoveListeners();
        }

        // PORTED_RVA: 0x895d524
        private void AddListeners()
        {
            Members.Added += OnSquadMemberAdd;
            Members.Removed += OnSquadMemberRemove;
            _squadChecksModelField.AddListener();
            _squadChecksModelField.Changed += OnSquadChecksChange;
            _squadModel.ReadyCheckPredictedTimeoutField.ValueChanged += OnSquadReadyCheckChange;
        }

        // PORTED_RVA: 0x895dc00
        private void RemoveListeners()
        {
            Members.Added -= OnSquadMemberAdd;
            Members.Removed -= OnSquadMemberRemove;
            _squadChecksModelField.RemoveListener();
            _squadChecksModelField.Changed -= OnSquadChecksChange;
            _squadModel.ReadyCheckPredictedTimeoutField.ValueChanged -= OnSquadReadyCheckChange;
        }
    }
}
