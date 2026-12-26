// PORTED_CLASS: Models.Systems.DropStealthBySpellCastSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.System;
using Framework.Legacy.Ecs.Timers;
using Models.Model.CharacterDescription;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.SpellCastController;

namespace Models.Systems
{
    public class DropStealthBySpellCastSystem : UpdateSystem<DropStealthBySpellCastSystemDescription>
    {
        private readonly ITimers _timers;

        // PORTED_RVA: 0x8a88950
        public DropStealthBySpellCastSystem(string id, DropStealthBySpellCastSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
            _timers = context.Timers;
        }

        // PORTED_RVA: 0x8a88a48
        protected override void Tick(ITick tick)
        {
            long now = _timers.Now;
            foreach (IEntity entity in _entities)
            {
                ISpellCastController spellCastController = GetSpellCastController(entity);
                ISpellDescription spellDescription = spellCastController.SpellDescription;
                ICharacterDescription characterDescription = GetCharacterDescription(entity);
                if ((spellCastController.IsPrecastStateStartNow(now) && spellDescription.DropStealthOnPrecastStart) ||
                    (spellCastController.IsCastStateStartNow(now) && spellDescription.DropStealthOnPrecastEnd) ||
                    (spellCastController.IsCastStateFirstTickStartNow(now) && spellDescription.DropStealthOnFirstCastTick))
                {
                    DropStealth(entity, characterDescription);
                }
            }
        }

        // PORTED_RVA: 0x8a89340
        private void DropStealth(IEntity entity, ICharacterDescription characterDescription)
        {
            if (characterDescription.IsInStealth(entity))
            {
                characterDescription.MarkLeaveStealth(entity);
            }
        }

        // PORTED_RVA: 0x8a891f8
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }

        // PORTED_RVA: 0x8a890b4
        private ISpellCastController GetSpellCastController(IEntity entity)
        {
            return entity.Get<ISelectedSpellCastController>("spell_cast_controller").Value;
        }
    }
}
