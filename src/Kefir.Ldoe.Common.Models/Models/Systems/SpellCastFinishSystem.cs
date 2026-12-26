// PORTED_CLASS: Models.Systems.SpellCastFinishSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.System;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.Model.SpellSlot;
using Models.SpellCastController;

namespace Models.Systems
{
    public class SpellCastFinishSystem : UpdateSystem<SpellCastFinishSystemDescription>
    {
        // PORTED_RVA: 0x8a8a7e0
        public SpellCastFinishSystem(string id, SpellCastFinishSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x8a8a850
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                ISelectedSpell selectedSpell = GetSelectedSpell(entity);
                if (selectedSpell.IsMarkCompleted)
                {
                    selectedSpell.Complete();
                }
                else if (selectedSpell.IsMarkInterrupted)
                {
                    ISpellCastController spellCastController = GetISpellCastController(entity);
                    ISpellSlotDescription spellSlot = selectedSpell.SpellDescription.SpellSlot;
                    if (spellSlot != null && spellCastController.IsPrecastState)
                    {
                        GetSpellSlots(entity)[spellSlot.Id].UnsetStartCast();
                    }
                    selectedSpell.Interrupt();
                }
            }
        }

        // PORTED_RVA: 0x8a8afc0
        private ISelectedSpell GetSelectedSpell(IEntity entity)
        {
            return entity.Get<ISelectedSpell>("sp");
        }

        // PORTED_RVA: 0x8a8b1d4
        private IModels<ISpellSlot> GetSpellSlots(IEntity entity)
        {
            return entity.Get<IModels<ISpellSlot>>("spell_slots");
        }

        // PORTED_RVA: 0x8a8b090
        private ISpellCastController GetISpellCastController(IEntity entity)
        {
            return entity.Get<ISelectedSpellCastController>("spell_cast_controller").Value;
        }
    }
}
