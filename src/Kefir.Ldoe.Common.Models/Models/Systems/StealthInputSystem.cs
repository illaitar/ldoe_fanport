// PORTED_CLASS: Models.Systems.StealthInputSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.System;
using Models.Model.BattleInputContainer;
using Models.Model.CharacterDescription;
using Models.Model.StealthInput;
using Models.Utils;

namespace Models.Systems
{
    public class StealthInputSystem : UpdateSystem<StealthInputSystemDescription>
    {
        // PORTED_RVA: 0x8a8d1f4
        public StealthInputSystem(string id, StealthInputSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x8a8d264
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                StealthInputHandle(entity);
            }
        }

        // PORTED_RVA: 0x8a8d504
        private void StealthInputHandle(IEntity entity)
        {
            IBattleInputContainer battleInputContainer = GetBattleInputContainer(entity);
            BattleInput input = battleInputContainer.Input;
            IStealthInput stealthInput = GetStealthInput(entity);
            stealthInput.Clear();
            if (!battleInputContainer.ContainsNewInput || input.StealthInput == 0 || input.SpellCastInput)
            {
                return;
            }
            if (GetCharacterDescription(entity).IsStealthInputBlocked(entity))
            {
                return;
            }
            if (input.StealthInput == 1)
            {
                stealthInput.SetEnterStealthInput();
            }
            else if (input.StealthInput == 2)
            {
                stealthInput.SetLeaveStealthInput();
            }
        }

        // PORTED_RVA: 0x8a8d83c
        private IStealthInput GetStealthInput(IEntity entity)
        {
            return entity.Get<IStealthInput>("stealth_input");
        }

        // PORTED_RVA: 0x8a8d76c
        private IBattleInputContainer GetBattleInputContainer(IEntity entity)
        {
            return entity.Get<IBattleInputContainer>("battle_input_container");
        }

        // PORTED_RVA: 0x8a8d90c
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }
    }
}
