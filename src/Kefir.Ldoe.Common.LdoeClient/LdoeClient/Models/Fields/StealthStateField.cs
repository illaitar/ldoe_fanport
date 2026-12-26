// PORTED_CLASS: LdoeClient.Models.Fields.StealthStateField
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.StealthState;

namespace LdoeClient.Models.Fields
{
    public class StealthStateField
    {
        private readonly IUpdater<IBattleCharacterEntity> _updater;
        private readonly IStealthState _stealthState;
        private bool _isDirty;
        private bool _oldValue;

        // PORTED_RVA: 0x89b1048
        // PORTED_RVA: 0x89b10e4
        public event StealthStateBoolHandler Changed;

        // PORTED_RVA: 0x89b124c
        public bool Value => _stealthState.IsInStealth();

        // PORTED_RVA: 0x89b1180
        public StealthStateField(IUpdater<IBattleCharacterEntity> updater, IStealthState stealthState)
        {
            _updater = updater;
            _stealthState = stealthState;
        }

        // PORTED_RVA: 0x89b11c4
        private void OnStateChanged(IStealthState stealthState, bool oldValue, bool newValue)
        {
            if (oldValue != newValue && !_isDirty)
            {
                _isDirty = true;
                _oldValue = oldValue;
            }
        }

        // PORTED_RVA: 0x89b11f0
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                Changed?.Invoke(_stealthState, _oldValue, Value);
            }
        }

        // PORTED_RVA: 0x89b12f0
        public void AddListeners()
        {
            _updater.Updated += OnUpdated;
            _stealthState.StateChanged += OnStateChanged;
        }

        // PORTED_RVA: 0x89b149c
        public void RemoveListeners()
        {
            _stealthState.StateChanged -= OnStateChanged;
            _updater.Updated -= OnUpdated;
        }
    }
}
