// PORTED_CLASS: LdoeClient.Models.SpellSlot.SpellSlotsModel
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.SpellSlot;

namespace LdoeClient.Models.SpellSlot
{
    public class SpellSlotsModel : ISpellSlotsModel, IListener
    {
        private readonly IDictionary<string, ISpellSlotModel> _spellSlots = new Dictionary<string, ISpellSlotModel>();

        // PORTED_RVA: 0x896351c
        public ISpellSlotModel this[string key] => _spellSlots[key];

        // PORTED_RVA: 0x89629d0
        public SpellSlotsModel(IUpdater<IEntity> updater, IModels<ISpellSlot> slots)
        {
            foreach (string key in slots.Keys)
            {
                _spellSlots.Add(key, new SpellSlotModel(updater, slots, key));
            }
        }

        // PORTED_RVA: 0x8962e10
        public void AddListener()
        {
            foreach (ISpellSlotModel spellSlot in _spellSlots.Values)
            {
                spellSlot.AddListener();
            }
        }

        // PORTED_RVA: 0x8963194
        public void RemoveListener()
        {
            foreach (ISpellSlotModel spellSlot in _spellSlots.Values)
            {
                spellSlot.RemoveListener();
            }
        }
    }
}
