// PORTED_CLASS: Models.Systems.SpellInputSystem
using Framework.Legacy.Core.References;
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.System;
using Models.Model.BattleInputContainer;
using Models.Model.Spell;
using Models.Model.SpellInput;
using Models.Utils;

namespace Models.Systems
{
    public class SpellInputSystem : UpdateSystem<SpellInputSystemDescription>
    {
        private readonly IReferences _references;

        // PORTED_RVA: 0x8a8c7a4
        public SpellInputSystem(string id, SpellInputSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
            _references = context.References;
        }

        // PORTED_RVA: 0x8a8c89c
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                SpellInputHandle(entity);
            }
        }

        // PORTED_RVA: 0x8a8cb3c
        private void SpellInputHandle(IEntity entity)
        {
            IBattleInputContainer battleInputContainer = GetBattleInputContainer(entity);
            BattleInput input = battleInputContainer.Input;
            ClearSpellInput(entity);
            if (battleInputContainer.ContainsNewInput && input.SpellCastInput)
            {
                ISpellDescription spellDescription = GetSpellDescription(input);
                SetSpellInput(entity, spellDescription);
            }
        }

        // PORTED_RVA: 0x8a8d058
        private void SetSpellInput(IEntity entity, ISpellDescription spellDescription)
        {
            if (spellDescription != null)
            {
                GetSpellInput(entity).SetSpell(spellDescription);
            }
        }

        // PORTED_RVA: 0x8a8ce1c
        private void ClearSpellInput(IEntity entity)
        {
            GetSpellInput(entity).Clear();
        }

        // PORTED_RVA: 0x8a8cec8
        private ISpellDescription GetSpellDescription(BattleInput battleInput)
        {
            string spellCastSpellId = battleInput.SpellCastSpellId;
            if (string.IsNullOrEmpty(spellCastSpellId))
            {
                return null;
            }
            if (_references.Get<ISpellDescription>("spells").TryGetValue(spellCastSpellId, out ISpellDescription result))
            {
                return result;
            }
            return null;
        }

        // PORTED_RVA: 0x8a8d11c
        private ISpellInput GetSpellInput(IEntity entity)
        {
            return entity.Get<ISpellInput>("spell_input");
        }

        // PORTED_RVA: 0x8a8cd4c
        private IBattleInputContainer GetBattleInputContainer(IEntity entity)
        {
            return entity.Get<IBattleInputContainer>("battle_input_container");
        }
    }
}
