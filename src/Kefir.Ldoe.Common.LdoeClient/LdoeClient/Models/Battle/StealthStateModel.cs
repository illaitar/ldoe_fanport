// PORTED_CLASS: LdoeClient.Models.Battle.StealthStateModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.StealthState;

namespace LdoeClient.Models.Battle
{
    public class StealthStateModel : IStealthStateModel
    {
        private readonly StealthStateField _stealthStateField;

        // PORTED_RVA: 0x8a16fd8
        public event Action<IStealthState, bool, bool> Changed;

        // PORTED_RVA: 0x8a171f0
        public bool IsInStealth => _stealthStateField.Value;

        // PORTED_RVA: 0x8a17138
        public StealthStateModel(IUpdater<IBattleCharacterEntity> updater, IStealthState stealthState)
        {
            _stealthStateField = new StealthStateField(updater, stealthState);
        }

        // PORTED_RVA: 0x8a171bc
        private void OnStateChanged(IStealthState stealthState, bool oldValue, bool newValue)
        {
            if (oldValue != newValue)
            {
                Changed?.Invoke(stealthState, oldValue, newValue);
            }
        }

        // PORTED_RVA: 0x8a17208
        public void AddListeners()
        {
            _stealthStateField.Changed += OnStateChanged;
            _stealthStateField.AddListeners();
        }

        // PORTED_RVA: 0x8a172a8
        public void RemoveListeners()
        {
            _stealthStateField.Changed -= OnStateChanged;
            _stealthStateField.RemoveListeners();
        }
    }
}
