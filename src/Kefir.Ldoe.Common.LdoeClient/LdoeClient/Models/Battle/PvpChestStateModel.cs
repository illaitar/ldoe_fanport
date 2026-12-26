// PORTED_CLASS: LdoeClient.Models.Battle.PvpChestStateModel
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;

namespace LdoeClient.Models.Battle
{
    public class PvpChestStateModel : ChestStateModel, IPvpChestStateModel
    {
        private readonly IBoolField _lockedState;
        private readonly ILongTsModel _unlockTimer;
        private readonly IInventoryModel _chestInventory;
        private readonly ITimers _entityContextTimers;

        // PORTED_RVA: 0x8a16738
        public bool IsUnlocked => !_lockedState.Value;

        // PORTED_RVA: 0x8a167e8
        public long UnlockAvailableTimeLeft => _unlockTimer.Value - _entityContextTimers.Now;

        // PORTED_RVA: 0x8a15fe4
        public PvpChestStateModel(
            IBoolField lockedState,
            ILongTsModel unlockTimer,
            IInventoryModel chestInventory,
            ITimers entityContextTimers)
        {
            _lockedState = lockedState;
            _unlockTimer = unlockTimer;
            _chestInventory = chestInventory;
            _entityContextTimers = entityContextTimers;
        }

        // PORTED_RVA: 0x8a16058
        private void UpdateState()
        {
            SetState(GetState());
        }

        // PORTED_RVA: 0x8a160a0
        private ChestState GetState()
        {
            if (!_unlockTimer.IsElapsed)
            {
                return ChestState.Timer;
            }

            if (_lockedState.Value)
            {
                return ChestState.Locked;
            }

            return _chestInventory.IsEmpty() ? ChestState.Empty : ChestState.Unlocked;
        }

        // PORTED_RVA: 0x8a1625c
        private void OnLockedStateChanged(string entityId, bool oldValue, bool newValue)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x8a16260
        private void OnElapsed()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x8a16264
        private void OnInventoryChanged()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x8a16268
        public override void Init()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x8a1626c
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x8a16270
        public override void AddListeners()
        {
            _unlockTimer.Elapsed += OnElapsed;
            _lockedState.ValueChanged += OnLockedStateChanged;
            _chestInventory.Changed += OnInventoryChanged;
        }

        // PORTED_RVA: 0x8a164d0
        public override void RemoveListeners()
        {
            _unlockTimer.Elapsed -= OnElapsed;
            _lockedState.ValueChanged -= OnLockedStateChanged;
            _chestInventory.Changed -= OnInventoryChanged;
        }
    }
}
