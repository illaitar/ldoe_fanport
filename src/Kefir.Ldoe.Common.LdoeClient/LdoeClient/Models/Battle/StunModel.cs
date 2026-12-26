// PORTED_CLASS: LdoeClient.Models.Battle.StunModel
using System;
using LdoeClient.Models.Fields;

namespace LdoeClient.Models.Battle
{
    public class StunModel : FieldsModel, IStunModel
    {
        private readonly ByteField _stunnedField;
        private byte _stunCount;
        private readonly ByteField _stunImmuneField;
        private byte _stunImmuneCount;
        private bool _isStunned;

        // PORTED_RVA: 0x8a17348
        public event Action<bool> StunChanged;

        // PORTED_RVA: 0x8a177f8
        public bool IsStunned => _stunnedField.Value != 0 && _stunImmuneField.Value == 0;

        // PORTED_RVA: 0x8a174a8
        public StunModel(ByteField stunnedField, ByteField stunImmuneField)
        {
            _stunnedField = stunnedField;
            _stunCount = _stunnedField.Value;
            _stunImmuneField = stunImmuneField;
            _stunImmuneCount = _stunImmuneField.Value;
            _isStunned = CheckStun(_stunCount, _stunImmuneCount);
            AddListeners();
        }

        // PORTED_RVA: 0x8a17560
        private void AddListeners()
        {
            _stunnedField.AddListener();
            _stunnedField.ValueChanged += OnStunnedChanged;
            _stunImmuneField.AddListener();
            _stunImmuneField.ValueChanged += OnStunImmuneChanged;
        }

        // PORTED_RVA: 0x8a17674
        private void OnStunnedChanged(string entityId, byte oldValue, byte newValue)
        {
            if (_stunCount != newValue)
            {
                _stunCount = newValue;
                UpdateState();
            }
        }

        // PORTED_RVA: 0x8a176cc
        private void OnStunImmuneChanged(string entityId, byte oldValue, byte newValue)
        {
            if (_stunImmuneCount != newValue)
            {
                _stunImmuneCount = newValue;
                UpdateState();
            }
        }

        // PORTED_RVA: 0x8a1768c
        private void UpdateState()
        {
            bool isStunned = CheckStun(_stunCount, _stunImmuneCount);
            if (_isStunned != isStunned)
            {
                _isStunned = isStunned;
                StunChanged?.Invoke(isStunned);
            }
        }

        // PORTED_RVA: 0x8a176e4
        private void RemoveListeners()
        {
            _stunnedField.ValueChanged -= OnStunnedChanged;
            _stunnedField.RemoveListener();
            _stunImmuneField.ValueChanged -= OnStunImmuneChanged;
            _stunImmuneField.RemoveListener();
        }

        // PORTED_RVA: 0x8a1754c
        private bool CheckStun(byte stunned, byte stunImmune)
        {
            return stunned != 0 && stunImmune == 0;
        }

        // PORTED_RVA: 0x8a1784c
        public void Dispose()
        {
            RemoveListeners();
        }
    }
}
