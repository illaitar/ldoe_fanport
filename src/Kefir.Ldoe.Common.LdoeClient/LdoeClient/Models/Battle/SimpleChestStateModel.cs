// PORTED_CLASS: LdoeClient.Models.Battle.SimpleChestStateModel
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;

namespace LdoeClient.Models.Battle
{
    public class SimpleChestStateModel : ChestStateModel
    {
        private readonly IBoolField _lockedState;
        private readonly IInventoryModel _chestInventory;

        // PORTED_RVA: 0x8a1690c
        public SimpleChestStateModel(IBoolField lockedState, IInventoryModel chestInventory)
        {
            _lockedState = lockedState;
            _chestInventory = chestInventory;
        }

        // PORTED_RVA: 0x8a16950
        private void UpdateState()
        {
            SetState(GetState());
        }

        // PORTED_RVA: 0x8a16998
        private ChestState GetState()
        {
            if (_lockedState.Value)
            {
                return ChestState.Locked;
            }

            return _chestInventory.IsEmpty() ? ChestState.Empty : ChestState.Unlocked;
        }

        // PORTED_RVA: 0x8a16ad0
        private void OnLockedStateChanged(string entityId, bool oldValue, bool newValue)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x8a16ad4
        private void OnInventoryChanged()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x8a16ad8
        public override void Init()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x8a16adc
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x8a16ae0
        public override void AddListeners()
        {
            _lockedState.ValueChanged += OnLockedStateChanged;
            _chestInventory.Changed += OnInventoryChanged;
        }

        // PORTED_RVA: 0x8a16c90
        public override void RemoveListeners()
        {
            _lockedState.ValueChanged -= OnLockedStateChanged;
            _chestInventory.Changed -= OnInventoryChanged;
        }
    }
}
