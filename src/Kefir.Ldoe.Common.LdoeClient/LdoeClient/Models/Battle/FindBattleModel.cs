// PORTED_CLASS: LdoeClient.Models.Battle.FindBattleModel
using System;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.BattleDescription;

namespace LdoeClient.Models.Battle
{
    public class FindBattleModel : IFindBattleModel
    {
        public enum FindState
        {
            Inactive = 0,
            NeedSendFind = 1,
            WaitForJoin = 2,
        }

        private readonly IUserTempEntity _entity;
        private readonly IUserModel _userModel;
        private readonly IUserBattleModel _userBattleModel;
        private readonly IBattleSessionModel _battleSessionModel;
        private FindState _findState;
        private FindBattleType _lastFindBattleType;

        // PORTED_RVA: 0x8a0efe0
        // PORTED_RVA: 0x8a0f07c
        public event Action FindRequestReceived;

        // PORTED_RVA: 0x8a0f118
        // PORTED_RVA: 0x8a0f1c8
        public event Action<IValue> FindFailed;

        // PORTED_RVA: 0x8a0f278
        // PORTED_RVA: 0x8a0f328
        public event Action<FindBattleType> BattleFound;

        // PORTED_RVA: 0x8a0f3d8
        // PORTED_RVA: 0x8a0f488
        public event Action<IBattleDescription> SearchingBattleChanged;

        // PORTED_RVA: 0x8a0ffb8
        public bool IsFindRequestReceived => _findState == FindState.NeedSendFind;

        // PORTED_RVA: 0x8a0ffc8
        public FindBattleType LastFindBattleType => _lastFindBattleType;

        // PORTED_RVA: 0x8a0ffd0
        public FindState State => _findState;

        // PORTED_RVA: 0x8a0ffd8
        public IBattleDescription FieldSearchBattle => _entity.SearchBattle.Value;

        // PORTED_RVA: 0x8a0f774
        public bool IsSearchingInProgress => FieldSearchBattle != null;

        // PORTED_RVA: 0x8a0f538
        public FindBattleModel(
            IUpdater<IUserTempEntity> updater,
            IUserModel userModel,
            IUserBattleModel userBattleModel,
            IBattleSessionModel battleSessionModel)
        {
            _entity = updater.Entity;
            _userModel = userModel;
            _userBattleModel = userBattleModel;
            _battleSessionModel = battleSessionModel;
        }

        // PORTED_RVA: 0x8a0f644
        public void FindStart(FindBattleType findBattleType)
        {
            if (_findState == FindState.Inactive)
            {
                _findState = FindState.NeedSendFind;
                _lastFindBattleType = findBattleType;
                FindRequestReceived?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a0f670
        public void FindSent()
        {
            _findState = FindState.WaitForJoin;
        }

        // PORTED_RVA: 0x8a0f67c
        public void FindFail(IValue value)
        {
            if (_findState == FindState.WaitForJoin)
            {
                _findState = FindState.Inactive;
                FindFailed?.Invoke(value);
            }
        }

        // PORTED_RVA: 0x8a0f6a8
        public void FindAck()
        {
            BattleFound?.Invoke(_lastFindBattleType);
        }

        // PORTED_RVA: 0x8a0f6c8
        private void OnUserInit(bool isFirstWhole)
        {
            if (FieldSearchBattle == null && _findState == FindState.WaitForJoin)
            {
                _findState = FindState.Inactive;
                FindFailed?.Invoke(new StringValue("timeout"));
            }
        }

        // PORTED_RVA: 0x8a0f78c
        private void OnFoundRoomChange(string room)
        {
            if (_findState == FindState.WaitForJoin)
            {
                _findState = FindState.Inactive;
            }
        }

        // PORTED_RVA: 0x8a0f7a0
        private void OnSessionChangeCancel()
        {
            if (_findState == FindState.WaitForJoin)
            {
                _findState = FindState.Inactive;
                FindFailed?.Invoke(new StringValue("failed"));
            }
        }

        // PORTED_RVA: 0x8a0f840
        private void OnSearchingBattleChange(
            ISelectedModel<IBattleDescription> model,
            IBattleDescription oldValue,
            IBattleDescription newValue)
        {
            SearchingBattleChanged?.Invoke(newValue);
        }

        // PORTED_RVA: 0x8a0f860
        public void AddListener()
        {
            _userModel.Inited += OnUserInit;
            _userBattleModel.RoomChanged += OnFoundRoomChange;
            _entity.SearchBattle.ValueChanged += OnSearchingBattleChange;
            _battleSessionModel.ChangingCanceled += OnSessionChangeCancel;
        }

        // PORTED_RVA: 0x8a0fc08
        public void RemoveListener()
        {
            _userModel.Inited -= OnUserInit;
            _userBattleModel.RoomChanged -= OnFoundRoomChange;
            _entity.SearchBattle.ValueChanged -= OnSearchingBattleChange;
            _battleSessionModel.ChangingCanceled -= OnSessionChangeCancel;
        }
    }
}
