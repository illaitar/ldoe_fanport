// PORTED_CLASS: LdoeClient.Models.Fields.SpellSlotCooldownField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.SpellSlot;

namespace LdoeClient.Models.Fields
{
    public class SpellSlotCooldownField : Field<long>, ILongField, IField<long>, IListener
    {
        private readonly ISpellSlot _spellSlot;

        // PORTED_RVA: 0x89b05c0
        public override long Value => _spellSlot.ClientCooldownTs;

        // PORTED_RVA: 0x89b02d8
        public SpellSlotCooldownField(IUpdater<IEntity> updater, ISpellSlot spellSlot) : base(updater)
        {
            _spellSlot = spellSlot;
        }

        // PORTED_RVA: 0x89b0344
        private void OnClientCooldownTsChanged(ISpellSlot spellslot, long oldts, long newts)
        {
            MarkDirty(oldts);
        }

        // PORTED_RVA: 0x89b039c
        public override void AddListener()
        {
            base.AddListener();
            _spellSlot.ClientCooldownTsChanged += OnClientCooldownTsChanged;
        }

        // PORTED_RVA: 0x89b04ac
        public override void RemoveListener()
        {
            base.RemoveListener();
            _spellSlot.ClientCooldownTsChanged -= OnClientCooldownTsChanged;
        }
    }
}
