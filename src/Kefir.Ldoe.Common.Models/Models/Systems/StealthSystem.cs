// PORTED_CLASS: Models.Systems.StealthSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.System;
using Models.Model.CharacterDescription;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.Model.StealthState;
using Models.SpellCastController;

namespace Models.Systems
{
    public class StealthSystem : UpdateSystem<StealthSystemDescription>
    {
        // PORTED_RVA: 0x8a8e1e8
        public StealthSystem(string id, StealthSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x8a8e258
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                StealthHandle(entity);
            }
        }

        // PORTED_RVA: 0x8a8e4f8
        private void StealthHandle(IEntity entity)
        {
            IStealthState stealthState = GetStealthState(entity);
            ICharacterDescription characterDescription = GetCharacterDescription(entity);
            ISpellCastController spellCastController = GetSpellCastController(entity);
            bool enterStealth = !stealthState.IsMarkedLeave() && stealthState.IsMarkedEnter() && !stealthState.IsInStealth();
            bool leaveStealth = stealthState.IsMarkedLeave() && stealthState.IsInStealth();
            ISpellDescription spellDescription = spellCastController.SpellDescription;
            bool isPrecastState = spellCastController.IsPrecastState;
            bool isCastState = spellCastController.IsCastState;
            bool isPostcastState = spellCastController.IsPostcastState;
            bool canEnterStealth = true;
            if (spellCastController.IsActive)
            {
                bool isStealthLocked = (isPrecastState && spellDescription.PrecastStealthLock) ||
                    (isCastState && (spellDescription.CastStealthLock || spellCastController.TimePastCastTs < spellDescription.CastStealthLockTime)) ||
                    (isPostcastState && spellDescription.PostcastStealthLock);
                canEnterStealth = !isStealthLocked;
            }
            stealthState.ClearMarks();
            if (!leaveStealth && !(enterStealth && canEnterStealth))
            {
                return;
            }
            if (enterStealth)
            {
                stealthState.Enter();
                if (spellCastController.IsActive &&
                    ((isPrecastState && spellDescription.PrecastStealthInterrupts) ||
                     (isCastState && spellDescription.CastStealthInterrupts) ||
                     (isPostcastState && spellDescription.PostcastStealthInterrupts)))
                {
                    spellCastController.MarkInterrupt();
                }
            }
            else
            {
                stealthState.Leave();
            }
            characterDescription.ModifySpeed(entity, enterStealth, characterDescription.StealthSpeedModifier);
        }

        // PORTED_RVA: 0x8a8efd8
        private IStealthState GetStealthState(IEntity entity)
        {
            return entity.Get<IStealthState>("stealth_state");
        }

        // PORTED_RVA: 0x8a8f0a8
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }

        // PORTED_RVA: 0x8a8f1f0
        private ISpellCastController GetSpellCastController(IEntity entity)
        {
            return entity.Get<ISelectedSpellCastController>("spell_cast_controller").Value;
        }
    }
}
