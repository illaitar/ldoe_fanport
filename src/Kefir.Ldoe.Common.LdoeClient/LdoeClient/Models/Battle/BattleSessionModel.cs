// PORTED_CLASS: LdoeClient.Models.Battle.BattleSessionModel
using System;

namespace LdoeClient.Models.Battle
{
    public class BattleSessionModel : IBattleSessionModel
    {
        private BattleSessionState _lastNonChangingState;

        // PORTED_RVA: 0x89ffffc
        // PORTED_RVA: 0x8a00098
        public event Action NewBattleSessionStarted;

        // PORTED_RVA: 0x8a00134
        // PORTED_RVA: 0x8a001d0
        public event Action CurrentBattleSessionClosed;

        // PORTED_RVA: 0x8a0026c
        // PORTED_RVA: 0x8a00308
        public event Action ChangingCanceled;

        // PORTED_RVA: 0x8a003a4
        // PORTED_RVA: 0x8a00440
        public event Action CurrentRoomDeprecated;

        // PORTED_RVA: 0x89fffec
        // PORTED_RVA: 0x89ffff4
        public BattleSessionState State { get; private set; }

        // PORTED_RVA: 0x8a004dc
        public void StartNewBattleSession()
        {
            State = BattleSessionState.Running;
            _lastNonChangingState = BattleSessionState.Running;
            NewBattleSessionStarted?.Invoke();
        }

        // PORTED_RVA: 0x8a00500
        public void CloseCurrentBattleSession()
        {
            State = BattleSessionState.Closed;
            _lastNonChangingState = BattleSessionState.Closed;
            CurrentBattleSessionClosed?.Invoke();
        }

        // PORTED_RVA: 0x8a00520
        public void StartChanging()
        {
            State = BattleSessionState.Changing;
        }

        // PORTED_RVA: 0x8a0052c
        public void Cancel()
        {
            State = _lastNonChangingState;
            ChangingCanceled?.Invoke();
        }

        // PORTED_RVA: 0x8a00550
        public void DeprecateCurrentRoom()
        {
            CurrentRoomDeprecated?.Invoke();
        }

        // PORTED_RVA: 0x8a0056c
        public BattleSessionModel()
        {
        }
    }
}
