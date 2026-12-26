// PORTED_CLASS: Models.Systems.StopCastInputSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.System;
using Models.Model.BattleInputContainer;
using Models.Model.CharacterDescription;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.SpellCastController;

namespace Models.Systems
{
    public class StopCastInputSystem : UpdateSystem<StopCastInputSystemDescription>
    {
        // PORTED_RVA: 0x8a8f33c
        public StopCastInputSystem(string id, StopCastInputSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x8a8f3ac
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                StopCastInput(entity);
            }
        }

        // PORTED_RVA: 0x8a8f64c
        private void StopCastInput(IEntity entity)
        {
            IBattleInputContainer battleInputContainer = GetBattleInputContainer(entity);
            ICharacterDescription characterDescription = GetCharacterDescription(entity);
            if (!battleInputContainer.ContainsNewInput || characterDescription.IsDead(entity) || characterDescription.IsStunned(entity) || !battleInputContainer.Input.StopCastInput)
            {
                return;
            }
            ISpellCastController spellCastController = GetSpellCastController(entity);
            if (!spellCastController.IsActive)
            {
                return;
            }
            ISpellDescription spellDescription = spellCastController.SpellDescription;
            bool isPrecastState = spellCastController.IsPrecastState;
            bool isCastState = spellCastController.IsCastState;
            bool isPostcastState = spellCastController.IsPostcastState;
            if ((isPrecastState && spellDescription.PrecastStopInterrupts) ||
                (isCastState && spellDescription.CastStopInterrupts) ||
                (isPostcastState && spellDescription.PostcastStopInterrupts))
            {
                spellCastController.MarkInterrupt();
            }
        }

        // PORTED_RVA: 0x8a8f9ac
        private IBattleInputContainer GetBattleInputContainer(IEntity entity)
        {
            return entity.Get<IBattleInputContainer>("battle_input_container");
        }

        // PORTED_RVA: 0x8a8fa7c
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }

        // PORTED_RVA: 0x8a8fbc4
        private ISpellCastController GetSpellCastController(IEntity entity)
        {
            return entity.Get<ISelectedSpellCastController>("spell_cast_controller").Value;
        }
    }
}
