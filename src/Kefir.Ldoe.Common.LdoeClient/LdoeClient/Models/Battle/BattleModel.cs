// PORTED_CLASS: LdoeClient.Models.Battle.BattleModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Utils;
using Models.BattleType;
using Models.Entities;
using Models.Model.BattleDescription;

namespace LdoeClient.Models.Battle
{
    public class BattleModel : IBattleModel
    {
        private readonly IUserEntity _userEntity;
        private readonly HashSet<string> _attackedEntity = new HashSet<string>();
        private readonly IField<byte> _leaveBattleReasonField;
        private bool _battleStarted;

        // PORTED_RVA: 0x89feeac
        // PORTED_RVA: 0x89fef48
        public event Action Inited;

        // PORTED_RVA: 0x89fefe4
        // PORTED_RVA: 0x89ff080
        public event Action BattleStarted;

        // PORTED_RVA: 0x89ff11c
        // PORTED_RVA: 0x89ff1b8
        public event Action Disconnected;

        // PORTED_RVA: 0x89ff254
        // PORTED_RVA: 0x89ff2f0
        public event Action OnBattleLeaveConfirmed;

        // PORTED_RVA: 0x89ffb90
        public bool IsInited => _battleStarted;

        // PORTED_RVA: 0x89ffb98
        public bool InBattle => FieldCurrentBattle != null;

        // PORTED_RVA: 0x89ffcfc
        public bool InCoopPartyBattle => FieldCurrentBattle != null && (CurrentBattleType == BattleType.WaitingRoom || CurrentBattleType == BattleType.CoopParty);

        // PORTED_RVA: 0x89ffbb0
        public IBattleDescription FieldCurrentBattle => _userEntity.Get<ISelectedModel<IBattleDescription>>("current_battle").Value;

        // PORTED_RVA: 0x89ffe44
        public bool IsClanBattle => FieldCurrentBattle != null && FieldCurrentBattle.IsClan;

        // PORTED_RVA: 0x89fff08
        public bool IsHomeBattle => FieldCurrentBattle != null && FieldCurrentBattle.IsHome;

        // PORTED_RVA: 0x89fffcc
        // PORTED_RVA: 0x89fffd4
        public bool IsLeaveConfirmed { get; private set; }

        // PORTED_RVA: 0x89fffdc
        // PORTED_RVA: 0x89fffe4
        public BattleCloseReason LastBattleCloseReason { get; private set; }

        // PORTED_RVA: 0x89ffd28
        public BattleType CurrentBattleType => (BattleType)_userEntity.CurrentBattleType.Value;

        // PORTED_RVA: 0x89ff38c
        public BattleModel(IUpdater<IUserEntity> userUpdater, IUpdater<IUserTempEntity> userTempUpdater)
        {
            _userEntity = userUpdater.Entity;
            _leaveBattleReasonField = new ByteField(userTempUpdater, userTempUpdater.Entity.BattleForceLeaveReason);
        }

        // PORTED_RVA: 0x89ff5e0
        public void Disconnect()
        {
            Disconnected?.Invoke();
        }

        // PORTED_RVA: 0x89ff5fc
        public void SetClanBattleClosed()
        {
            LastBattleCloseReason = BattleCloseReason.ClanBattleClosed;
        }

        // PORTED_RVA: 0x89ff608
        public void SetAfkBattleClosed()
        {
            LastBattleCloseReason = BattleCloseReason.Afk;
        }

        // PORTED_RVA: 0x89ff614
        public void SetApartmentPermissionsCloseReason()
        {
            LastBattleCloseReason = BattleCloseReason.ApartmentPermissions;
        }

        // PORTED_RVA: 0x89ff620
        public void SetApartmentGradeProcessCloseReason()
        {
            LastBattleCloseReason = BattleCloseReason.ApartmentGradeProcess;
        }

        // PORTED_RVA: 0x89ff62c
        public void SetDelayedLeaveCloseReason()
        {
            LastBattleCloseReason = BattleCloseReason.DelayedLeave;
        }

        // PORTED_RVA: 0x89ff638
        public void SetTimeoutCloseReason()
        {
            LastBattleCloseReason = BattleCloseReason.TimeoutClosed;
        }

        // PORTED_RVA: 0x89ff644
        public void ClearAttackedEntity()
        {
            _attackedEntity.Clear();
        }

        // PORTED_RVA: 0x89ff694
        public void Init()
        {
            bool wasStarted = _battleStarted;
            _battleStarted = true;
            ClientLogger.LogFormat(LogChannel.SYNC_EXIT, "BattleModel.Init");
            Inited?.Invoke();
            if (!wasStarted && BattleStarted != null)
            {
                IsLeaveConfirmed = false;
                LastBattleCloseReason = BattleCloseReason.None;
                BattleStarted();
            }
        }

        // PORTED_RVA: 0x89ff7a0
        public void ConfirmLeave()
        {
            ClientLogger.LogFormat(LogChannel.SYNC_EXIT, "BattleModel.ConfirmLocalLeave");
            if (!IsLeaveConfirmed)
            {
                IsLeaveConfirmed = true;
                OnBattleLeaveConfirmed?.Invoke();
            }
        }

        // PORTED_RVA: 0x89ff88c
        public void ResetLeaveConfirm()
        {
            IsLeaveConfirmed = false;
        }

        // PORTED_RVA: 0x89ff894
        public void Clear()
        {
            ClearAttackedEntity();
            _battleStarted = false;
        }

        // PORTED_RVA: 0x89ff8ac
        private void OnBattleLeaveReasonChange(string entityId, byte oldValue, byte newValue)
        {
            if (newValue != 0)
            {
                LastBattleCloseReason = (BattleCloseReason)newValue;
            }
        }

        // PORTED_RVA: 0x89ff8c0
        public void AddListener()
        {
            _leaveBattleReasonField.AddListener();
            _leaveBattleReasonField.ValueChanged += OnBattleLeaveReasonChange;
        }

        // PORTED_RVA: 0x89ffa24
        public void RemoveListener()
        {
            _leaveBattleReasonField.RemoveListener();
            _leaveBattleReasonField.ValueChanged -= OnBattleLeaveReasonChange;
        }
    }
}
