// PORTED_CLASS: Models.Systems.ClearPlayerInputSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.System;
using Models.Model.BattleInputContainer;

namespace Models.Systems
{
    public class ClearPlayerInputSystem : UpdateSystem<ClearPlayerInputSystemDescription>
    {
        // PORTED_RVA: 0x8a884bc
        public ClearPlayerInputSystem(string id, ClearPlayerInputSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x8a8852c
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                ClearPlayerInput(entity);
            }
        }

        // PORTED_RVA: 0x8a887cc
        private void ClearPlayerInput(IEntity entity)
        {
            GetBattleInputContainer(entity).Clear();
        }

        // PORTED_RVA: 0x8a88878
        private IBattleInputContainer GetBattleInputContainer(IEntity entity)
        {
            return entity.Get<IBattleInputContainer>("battle_input_container");
        }
    }
}
