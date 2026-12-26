// PORTED_CLASS: Models.Systems.SpellCastSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.System;
using Models.Model.BattleInputContainer;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.Model.SpellInput;
using Models.Model.TargetInput;
using Models.SpellCastController;
using Models.Systems.SpellCast.SpellCastStartProcess;
using Models.Utils;

namespace Models.Systems
{
    public class SpellCastSystem : UpdateSystem<SpellCastSystemDescription>
    {
        private readonly ISpellCastStartProcess _airSpellCast;
        private readonly ISpellCastStartProcess _uidSpellCast;
        private readonly ISpellCastStartProcess _pointSpellCast;
        private readonly ISpellCastStartProcess _inventorySlotUidSpellCast;
        private readonly ISpellCastStartProcess _inventorySlotPointSpellCast;

        // PORTED_RVA: 0x8a8b2ac
        public SpellCastSystem(string id, SpellCastSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
            _airSpellCast = new AirSpellCastStartProcess(context.Loggers);
            _uidSpellCast = new UidSpellCastStartProcess(context.Loggers);
            _pointSpellCast = new PointSpellCastStartProcess(context.Loggers);
            _inventorySlotUidSpellCast = new InventoryItemUidSpellCastStartProcess(context.Loggers);
            _inventorySlotPointSpellCast = new InventoryItemPointSpellCastStartProcess(context.Loggers);
        }

        // PORTED_RVA: 0x8a8bb94
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                SpellCast(entity);
            }
        }

        // PORTED_RVA: 0x8a8be34
        private void SpellCast(IEntity entity)
        {
            IBattleInputContainer battleInputContainer = GetBattleInputContainer(entity);
            BattleInput input = battleInputContainer.Input;
            ITargetInput targetInput = GetTargetInput(entity);
            ISpellInput spellInput = GetSpellInput(entity);
            if (!battleInputContainer.ContainsNewInput || !input.SpellCastInput || !targetInput.IsHaveInput || !spellInput.IsHaveInput)
            {
                return;
            }
            ISpellDescription spellDescription = spellInput.SpellDescription;
            ISpellCastController spellCastController = GetSpellCastController(entity);
            ISpellCastStartProcess spellCastStartProcess = GetSpellCastStartProcess(targetInput);
            if (spellCastStartProcess != null && spellCastStartProcess.Check(entity, spellDescription, targetInput, spellCastController))
            {
                spellCastStartProcess.StartSpellCast(entity, spellDescription, targetInput, input.SpellCastClientStartTs);
            }
        }

        // PORTED_RVA: 0x8a8c540
        private ISpellCastStartProcess GetSpellCastStartProcess(ITargetInput targetInput)
        {
            if (targetInput.IsAirInput)
            {
                return _airSpellCast;
            }
            if (targetInput.IsIndexInput)
            {
                return _uidSpellCast;
            }
            if (targetInput.IsPointInput)
            {
                return _pointSpellCast;
            }
            if (targetInput.IsInventorySlotIndexInput)
            {
                return _inventorySlotUidSpellCast;
            }
            if (targetInput.IsInventorySlotPointInput)
            {
                return _inventorySlotPointSpellCast;
            }
            return null;
        }

        // PORTED_RVA: 0x8a8c18c
        private IBattleInputContainer GetBattleInputContainer(IEntity entity)
        {
            return entity.Get<IBattleInputContainer>("battle_input_container");
        }

        // PORTED_RVA: 0x8a8c3fc
        private ISpellCastController GetSpellCastController(IEntity entity)
        {
            return entity.Get<ISelectedSpellCastController>("spell_cast_controller").Value;
        }

        // PORTED_RVA: 0x8a8c25c
        private ITargetInput GetTargetInput(IEntity entity)
        {
            return entity.Get<ITargetInput>("target_input");
        }

        // PORTED_RVA: 0x8a8c32c
        private ISpellInput GetSpellInput(IEntity entity)
        {
            return entity.Get<ISpellInput>("spell_input");
        }
    }
}
