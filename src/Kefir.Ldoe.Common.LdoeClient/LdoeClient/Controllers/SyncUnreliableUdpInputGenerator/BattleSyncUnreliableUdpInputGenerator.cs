// PORTED_CLASS: LdoeClient.Controllers.SyncUnreliableUdpInputGenerator.BattleSyncUnreliableUdpInputGenerator
using Framework.Legacy.Core.Now;
using Models.Maths;
using Models.Utils;

namespace LdoeClient.Controllers.SyncUnreliableUdpInputGenerator
{
    public class BattleSyncUnreliableUdpInputGenerator : IBattleSyncUnreliableUdpInputGenerator, ISyncUnreliableUdpInputGenerator
    {
        private readonly INow _now;
        private bool _newInput;
        private bool _velocityInput;
        private Vector2D _velocity;
        private byte _targetType;
        private int _targetUid;
        private Vector2D _targetPoint;
        private bool _spellCastInput;
        private string _spellCastSpellId;
        private bool _stopCastInput;
        private string _spellCastInventoryId;
        private string _spellCastSlotId;
        private byte _stealthInput;
        private bool _chatMode;

        // PORTED_RVA: 0x8a7f190
        // PORTED_RVA: 0x8a7f22c
        public event SyncUnreliableUdpInputGeneratorHandler Generated;

        // PORTED_RVA: 0x8a7f2c8
        public BattleSyncUnreliableUdpInputGenerator(INow now)
        {
            _now = now;
        }

        // PORTED_RVA: 0x8a7f2f8
        public void Generate()
        {
            if (_newInput)
            {
                BattleInput input = BuildBattleInput(_velocityInput, _velocity, _targetType, _targetUid, _targetPoint, _spellCastInput, _spellCastSpellId, (long)_now.Get, _stopCastInput, _spellCastInventoryId, _spellCastSlotId, _stealthInput);
                ClearInput();
                CallGenerated(input);
            }
        }

        // PORTED_RVA: 0x8a7f630
        public void SetVelocityInput(Vector2D velocity)
        {
            _velocity = velocity;
            _newInput = true;
            _velocityInput = true;
        }

        // PORTED_RVA: 0x8a7f640
        public void SetAirSpellCastInput(string spellId)
        {
            _newInput = true;
            _targetType = 1;
            _targetUid = 0;
            _targetPoint = Vector2D.Zero;
            _spellCastInput = true;
            _spellCastSpellId = spellId;
        }

        // PORTED_RVA: 0x8a7f6cc
        public void SetUidSpellCastInput(string spellId, int target)
        {
            _newInput = true;
            _targetType = 2;
            _targetUid = target;
            _targetPoint = Vector2D.Zero;
            _spellCastInput = true;
            _spellCastSpellId = spellId;
        }

        // PORTED_RVA: 0x8a7f760
        public void SetPointSpellCastInput(string spellId, Vector2D point)
        {
            _newInput = true;
            _targetType = 3;
            _targetUid = 0;
            _targetPoint = point;
            _spellCastInput = true;
            _spellCastSpellId = spellId;
        }

        // PORTED_RVA: 0x8a7f784
        public void SetInventorySlotUidSpellCastInput(string spellId, int target, string inventoryId, string slotId)
        {
            _newInput = true;
            _targetType = 2;
            _targetUid = target;
            _targetPoint = Vector2D.Zero;
            _spellCastInput = true;
            _spellCastSpellId = spellId;
            _spellCastInventoryId = inventoryId;
            _spellCastSlotId = slotId;
        }

        // PORTED_RVA: 0x8a7f848
        public void SetInventorySlotPointSpellCastInput(string spellId, Vector2D point, string inventoryId, string slotId)
        {
            _newInput = true;
            _targetUid = 0;
            _targetPoint = point;
            _spellCastInput = true;
            _spellCastSpellId = spellId;
            _spellCastInventoryId = inventoryId;
            _spellCastSlotId = slotId;
        }

        // PORTED_RVA: 0x8a7f8a0
        public void SetStopInput()
        {
            _newInput = true;
            _stopCastInput = true;
        }

        // PORTED_RVA: 0x8a7f8b0
        public void SetEnterStealthInput()
        {
            _newInput = true;
            _stealthInput = 1;
        }

        // PORTED_RVA: 0x8a7f8c0
        public void SetLeaveStealthInput()
        {
            _newInput = true;
            _stealthInput = 2;
        }

        // PORTED_RVA: 0x8a7f8d4
        public void SetChatMode(bool value)
        {
            if (_chatMode != value)
            {
                _chatMode = value;
                _newInput = true;
            }
        }

        // PORTED_RVA: 0x8a7f8f4
        public void Clear()
        {
            ClearInput();
        }

        // PORTED_RVA: 0x8a7f514
        private void ClearInput()
        {
            _newInput = false;
            _velocityInput = false;
            _velocity = Vector2D.Zero;
            _targetType = 0;
            _targetUid = 0;
            _targetPoint = Vector2D.Zero;
            _spellCastInput = false;
            _spellCastSpellId = string.Empty;
            _stopCastInput = false;
            _spellCastInventoryId = string.Empty;
            _spellCastSlotId = string.Empty;
            _stealthInput = 0;
        }

        // PORTED_RVA: 0x8a7f4cc
        private BattleInput BuildBattleInput(bool velocityInput, Vector2D velocity, byte targetType, int targetUid, Vector2D targetPoint, bool spellCastInput, string spellCastSpellId, long spellCastClientStartTs, bool stopCastInput, string spellCastInventoryId, string spellCastSlotId, byte stealthInput)
        {
            return new BattleInput(velocityInput, velocity, targetType, targetUid, targetPoint, spellCastInput, spellCastSpellId, spellCastClientStartTs, stopCastInput, spellCastInventoryId, spellCastSlotId, stealthInput, _chatMode);
        }

        // PORTED_RVA: 0x8a7f5e8
        private void CallGenerated(BattleInput battleInput)
        {
            Generated?.Invoke(battleInput);
        }
    }
}
