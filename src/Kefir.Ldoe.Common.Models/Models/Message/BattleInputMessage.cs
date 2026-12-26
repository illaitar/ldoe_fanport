// PORTED_CLASS: Models.Message.BattleInputMessage
using Framework.Legacy.Core.Property;
using Models.Utils;

namespace Models.Message
{
    public class BattleInputMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly LongProperty _index = new LongProperty("index", 0);
        private readonly BoolListProperty _inputs = new BoolListProperty("inputs");
        private readonly FloatListProperty _velocity = new FloatListProperty("velocity");
        private readonly ByteListProperty _targetType = new ByteListProperty("target_type");
        private readonly IntListProperty _targetUid = new IntListProperty("target_uid");
        private readonly FloatListProperty _targetPoint = new FloatListProperty("target_point");
        private readonly StringListProperty _spellCastSpellId = new StringListProperty("spell_cast_spell_id");
        private readonly LongListProperty _spellCastClientStartTs = new LongListProperty("spell_cast_client_start_ts");
        private readonly StringListProperty _spellCastInventoryId = new StringListProperty("spell_cast_inventory_id");
        private readonly StringListProperty _spellCastSlotId = new StringListProperty("spell_cast_slot_id");
        private readonly ByteListProperty _states = new ByteListProperty("states");

        public long Index
        {
            // PORTED_RVA: 0x8b18f20
            get => _index.Value;
        }

        // PORTED_RVA: 0x8b185f4
        public BattleInputMessage(long index, BattleInput input0, BattleInput input1, BattleInput input2)
            : base("battle_input")
        {
            AddProperties();
            _index.Value = index;
            AddInput(input0);
            AddInput(input1);
            AddInput(input2);
        }

        // PORTED_RVA: 0x8b18a28
        private void AddProperties()
        {
            _data.AddProperty(_index);
            _data.AddProperty(_inputs);
            _data.AddProperty(_velocity);
            _data.AddProperty(_targetType);
            _data.AddProperty(_targetUid);
            _data.AddProperty(_targetPoint);
            _data.AddProperty(_spellCastSpellId);
            _data.AddProperty(_spellCastClientStartTs);
            _data.AddProperty(_spellCastInventoryId);
            _data.AddProperty(_spellCastSlotId);
            _data.AddProperty(_states);
        }

        // PORTED_RVA: 0x8b18d50
        private void AddInput(BattleInput input)
        {
            _inputs.Add(input.VelocityInput);
            _inputs.Add(input.SpellCastInput);
            _inputs.Add(input.StopCastInput);
            _velocity.Add(input.Velocity.x);
            _velocity.Add(input.Velocity.y);
            _targetType.Add(input.TargetType);
            _targetUid.Add(input.TargetUid);
            _targetPoint.Add(input.TargetPoint.x);
            _targetPoint.Add(input.TargetPoint.y);
            _spellCastSpellId.Add(input.SpellCastSpellId);
            _spellCastClientStartTs.Add(input.SpellCastClientStartTs);
            _spellCastInventoryId.Add(input.SpellCastInventoryId);
            _spellCastSlotId.Add(input.SpellCastSlotId);
            _states.Add((byte)((input.StealthInput & 3) | (input.ChatMode ? 4 : 0)));
        }
    }
}
