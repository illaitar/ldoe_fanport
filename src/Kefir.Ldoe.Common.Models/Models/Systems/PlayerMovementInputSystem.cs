// PORTED_CLASS: Models.Systems.PlayerMovementInputSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.System;
using Models.Model.BattleInputContainer;
using Models.Model.BoolModel;
using Models.Model.CharacterDescription;
using Models.Utils;

namespace Models.Systems
{
    public class PlayerMovementInputSystem : UpdateSystem<PlayerMovementInputSystemDescription>
    {
        // PORTED_RVA: 0x8a89cfc
        public PlayerMovementInputSystem(string id, PlayerMovementInputSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x8a89d6c
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                GeneratePlayerInput(entity);
            }
        }

        // PORTED_RVA: 0x8a8a00c
        private void GeneratePlayerInput(IEntity entity)
        {
            IBattleInputContainer battleInputContainer = GetBattleInputContainer(entity);
            ICharacterDescription characterDescription = GetCharacterDescription(entity);
            if (!battleInputContainer.ContainsNewInput && battleInputContainer.TryPeekFromQueue(out long num, out BattleInput battleInput))
            {
                battleInputContainer.SetNewInput(num, battleInput);
            }
            if (battleInputContainer.ContainsNewInput && !characterDescription.IsDead(entity) && !characterDescription.IsStunned(entity) && battleInputContainer.Input.VelocityInput)
            {
                characterDescription.SetVelocityByDirection(entity, battleInputContainer.Input.Velocity);
                GetMovementInputInProcess(entity).Value = true;
            }
        }

        // PORTED_RVA: 0x8a8a708
        private IBoolModel GetMovementInputInProcess(IEntity entity)
        {
            return entity.Get<IBoolModel>("movement_input_in_process");
        }

        // PORTED_RVA: 0x8a8a5c0
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }

        // PORTED_RVA: 0x8a8a4f0
        private IBattleInputContainer GetBattleInputContainer(IEntity entity)
        {
            return entity.Get<IBattleInputContainer>("battle_input_container");
        }
    }
}
