// PORTED_CLASS: LdoeClient.Models.SpellSlot.SpellSlotModel
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Model.SpellSlot;

namespace LdoeClient.Models.SpellSlot
{
    public class SpellSlotModel : FieldsModel, ISpellSlotModel, IListener
    {
        private readonly ISpellSlot _spellSlot;
        private readonly ILongField _cooldownTs;

        // PORTED_RVA: 0x8962914
        public bool InCooldown => !_spellSlot.CheckCooldown(true);

        // PORTED_RVA: 0x89629c8
        public ILongField CooldownTs => _cooldownTs;

        // PORTED_RVA: 0x89626b4
        public SpellSlotModel(IUpdater<IEntity> updater, IModels<ISpellSlot> spellSlots, string spellSlotId)
        {
            _spellSlot = spellSlots[spellSlotId];
            _cooldownTs = new SpellSlotCooldownField(updater, _spellSlot);
        }

        // PORTED_RVA: 0x89627d0
        public void AddListener()
        {
            _cooldownTs.AddListener();
        }

        // PORTED_RVA: 0x8962870
        public void RemoveListener()
        {
            _cooldownTs.RemoveListener();
        }
    }
}
