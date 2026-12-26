// PORTED_CLASS: Models.Model.SpellSlot.SpellSlot
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.SpellSlot
{
    public class SpellSlot : DescribedModel<ISpellSlotDescription>, ISpellSlot, IDescribedModel<ISpellSlotDescription>, IModel, IProperty, IIdentified, IDescribed<ISpellSlotDescription>
    {
        private readonly LongProperty _cooldownTime = new LongProperty("cooldown_time", 0L);
        private readonly LongProperty _cooldownTs = new LongProperty("cooldown_ts", 0L);
        private readonly LongProperty _clientCooldownTs = new LongProperty("client_shift", 0L);

        // PORTED_RVA: 0x8b4f7c8
        // PORTED_RVA: 0x8b4f864
        public event SpellSlotLongChangedHandler ClientCooldownTsChanged;

        // PORTED_RVA: 0x8b4fd40
        public long ClientCooldownTs => _clientCooldownTs.Value;

        // PORTED_RVA: 0x8b4fdf0
        private long Now => _entity.Context.Timers.Now;

        // PORTED_RVA: 0x8b4f900
        public SpellSlot(string id, IEntity entity, ISpellSlotDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_cooldownTime);
            _data.AddProperty(_cooldownTs);
            _data.AddProperty(_clientCooldownTs);
            _clientCooldownTs.Updated += OnClientCooldownTsUpdated;
        }

        // PORTED_RVA: 0x8b4fb84
        public void SetStartCast(long precastTime, long cooldown, long startTs, long clientStartTs)
        {
            _cooldownTime.Value = cooldown;
            _cooldownTs.Value = cooldown + precastTime + startTs;
            ChangeClientCooldownTs(cooldown + precastTime + clientStartTs);
        }

        // PORTED_RVA: 0x8b4fcb4
        public void UnsetStartCast()
        {
            _cooldownTs.Value = 0L;
            ChangeClientCooldownTs(0L);
        }

        // PORTED_RVA: 0x8b4fc1c
        private void ChangeClientCooldownTs(long ts)
        {
            long oldValue = _clientCooldownTs.Value;
            _clientCooldownTs.Value = ts;
            CallClientCooldownTsChanged(oldValue, ts);
        }

        // PORTED_RVA: 0x8b4fd88
        public bool CheckCooldown(bool isClient)
        {
            return (isClient ? _clientCooldownTs.Value : _cooldownTs.Value) <= Now;
        }

        // PORTED_RVA: 0x8b4ff80
        private void OnClientCooldownTsUpdated(long oldValue, long newValue)
        {
            CallClientCooldownTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b4fd14
        private void CallClientCooldownTsChanged(long oldTs, long newTs)
        {
            ClientCooldownTsChanged?.Invoke(this, oldTs, newTs);
        }
    }
}
