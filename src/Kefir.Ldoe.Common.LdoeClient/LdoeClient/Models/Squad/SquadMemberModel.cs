// PORTED_CLASS: LdoeClient.Models.Squad.SquadMemberModel
using System;
using Models.Model.Tag;

namespace LdoeClient.Models.Squad
{
    public class SquadMemberModel : ISquadMemberModel, ITaggedModel
    {
        private readonly IClientTagModel _tagModel;
        private string _serverId;
        private SquadMemberState _state;
        private SquadMemberReadyCheckState _readyCheckState;

        // PORTED_RVA: 0x895c514
        public event Action<ISquadMemberModel> StateChanged;

        // PORTED_RVA: 0x895c674
        public event Action ReadyCheckStateChanged;

        // PORTED_RVA: 0x895ca74
        public bool IsKickEnabled => _state == SquadMemberState.ApprovedByServer;

        // PORTED_RVA: 0x895ca84
        public bool IsMemberOnServer => _state == SquadMemberState.ApprovedByServer || _state == SquadMemberState.WaitingForServerRemove;

        // PORTED_RVA: 0x895ca98
        public string Id => _tagModel.BattleTag;

        // PORTED_RVA: 0x895cb3c
        public IClientTagModel TagModel => _tagModel;

        // PORTED_RVA: 0x895cb44
        public string ServerId => _serverId;

        // PORTED_RVA: 0x895cb4c
        public SquadMemberState State => _state;

        // PORTED_RVA: 0x895cb54
        public SquadMemberReadyCheckState ReadyCheckState => _readyCheckState;

        // PORTED_RVA: 0x895cb5c
        public bool IsSelected => false;

        // PORTED_RVA: 0x895c7ac
        public SquadMemberModel(string tagName, long tagIndex, ITagDescription tagDescription)
        {
            _tagModel = new SquadTagModel(tagName, tagIndex, tagDescription);
        }

        // PORTED_RVA: 0x895c894
        public void AddListeners()
        {
            _tagModel.AddListener();
        }

        // PORTED_RVA: 0x895c934
        public void RemoveListeners()
        {
            _tagModel.RemoveListener();
        }

        // PORTED_RVA: 0x895c9d8
        public void SetServerId(string serverId)
        {
            _serverId = serverId;
        }

        // PORTED_RVA: 0x895c9e0
        public void SetApprovedByServer()
        {
            if (_state != SquadMemberState.ApprovedByServer)
            {
                _state = SquadMemberState.ApprovedByServer;
                StateChanged?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x895ca14
        public void SetWaitingForServerRemove()
        {
            if (_state != SquadMemberState.WaitingForServerRemove)
            {
                _state = SquadMemberState.WaitingForServerRemove;
                StateChanged?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x895ca48
        public void SetReadyCheckState(SquadMemberReadyCheckState newState)
        {
            if (_readyCheckState != newState)
            {
                _readyCheckState = newState;
                ReadyCheckStateChanged?.Invoke();
            }
        }
    }
}
