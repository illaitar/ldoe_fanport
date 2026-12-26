// PORTED_CLASS: Models.Systems.MoveSystem
using System.Collections.Generic;
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.System;
using Models.Model.CharacterDescription;
using Models.Model.Location;
using Models.Model.ProceduralLocation;
using Models.MovementController;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridMovement;

namespace Models.Systems
{
    public class MoveSystem : UpdateSystem<MoveSystemDescription>
    {
        private readonly INavGridMovement _playerMovement;
        private readonly INavGridMovement _aiMovement;
        private readonly INavGrid _navGrid;
        private readonly ILocationDescription _locationDescription;
        private readonly IProceduralLocationDescription _proceduralLocationDescription;
        private readonly IDictionary<IEntity, IMovementController> _controllers = new Dictionary<IEntity, IMovementController>();

        // PORTED_RVA: 0x8a89460
        public MoveSystem(string id, MoveSystemDescription description, IEntityContext context, INavGridMovement playerMovement, INavGridMovement aiMovement, INavGrid navGrid, ILocationDescription locationDescription, IProceduralLocationDescription proceduralLocationDescription)
            : base(id, description, context)
        {
            _playerMovement = playerMovement;
            _aiMovement = aiMovement;
            _navGrid = navGrid;
            _locationDescription = locationDescription;
            _proceduralLocationDescription = proceduralLocationDescription;
        }

        // PORTED_RVA: 0x8a89590
        public override void Add(IEntity entity)
        {
            _controllers.Add(entity, BuildMovementController(entity));
        }

        // PORTED_RVA: 0x8a8980c
        public override void Remove(IEntity entity)
        {
            _controllers.Remove(entity);
        }

        // PORTED_RVA: 0x8a898b8
        protected override void Tick(ITick tick)
        {
            foreach (IMovementController value in _controllers.Values)
            {
                value.Update();
            }
        }

        // PORTED_RVA: 0x8a89650
        private IMovementController BuildMovementController(IEntity entity)
        {
            ICharacterDescription value = entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
            INavGridMovement characterMovement = GetCharacterMovement(value);
            return new MovementController.MovementController(entity, characterMovement, _navGrid, _locationDescription, _proceduralLocationDescription);
        }

        // PORTED_RVA: 0x8a89c3c
        private INavGridMovement GetCharacterMovement(ICharacterDescription characterDescription)
        {
            return characterDescription.IsPlayer ? _playerMovement : _aiMovement;
        }
    }
}
