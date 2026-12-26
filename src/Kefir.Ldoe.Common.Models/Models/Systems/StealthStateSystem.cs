// PORTED_CLASS: Models.Systems.StealthStateSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.System;
using Models.Model.CharacterDescription;
using Models.Model.StealthInput;

namespace Models.Systems
{
    public class StealthStateSystem : UpdateSystem<StealthStateSystemDescription>
    {
        // PORTED_RVA: 0x8a8da5c
        public StealthStateSystem(string id, StealthStateSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x8a8dacc
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                StealthStateUpdate(entity);
            }
        }

        // PORTED_RVA: 0x8a8dd6c
        private void StealthStateUpdate(IEntity entity)
        {
            IStealthInput stealthInput = GetStealthInput(entity);
            if (!stealthInput.IsHaveInput)
            {
                return;
            }
            ICharacterDescription characterDescription = GetCharacterDescription(entity);
            if (stealthInput.IsEnterStealth)
            {
                characterDescription.MarkEnterStealth(entity);
            }
            else if (stealthInput.IsLeaveStealth)
            {
                characterDescription.MarkLeaveStealth(entity);
            }
        }

        // PORTED_RVA: 0x8a8dfc8
        private IStealthInput GetStealthInput(IEntity entity)
        {
            return entity.Get<IStealthInput>("stealth_input");
        }

        // PORTED_RVA: 0x8a8e098
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }
    }
}
