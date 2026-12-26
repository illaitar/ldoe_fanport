// PORTED_CLASS: Models.MovementController.MovementController
using System;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Utility.Logger;
using Models.Maths;
using Models.Model.AfkTs;
using Models.Model.BoolModel;
using Models.Model.Byte;
using Models.Model.CharacterDescription;
using Models.Model.Int;
using Models.Model.Location;
using Models.Model.ProceduralLocation;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.Model.Transform;
using Models.Model.Vector2Model;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridMovement;
using Models.SpellCastController;

namespace Models.MovementController
{
    public class MovementController : IMovementController
    {
        private readonly IEntity _entity;
        private readonly INavGridMovement _navGridMovement;
        private readonly INavGrid _navGrid;
        private readonly ILocationDescription _locationDescription;
        private readonly IProceduralLocationDescription _proceduralLocationDescription;
        private readonly ITransformModel _transform;
        private readonly IVector2Model _velocity;
        private readonly ICharacterDescription _characterDescription;
        private readonly IBoolModel _stopped;
        private readonly IInt _navigationCell;
        private readonly IByte _navigationNode;
        private readonly IBoolModel _movementInputInProcess;
        private readonly ISpellCastController _spellCastController;
        private readonly IAfkTs _afkTs;
        private readonly ILogger _logger;

        // PORTED_RVA: 0x8b12efc
        public MovementController(IEntity entity, INavGridMovement navGridMovement, INavGrid navGrid, ILocationDescription locationDescription, IProceduralLocationDescription proceduralLocationDescription)
        {
            _entity = entity;
            _navGridMovement = navGridMovement;
            _navGrid = navGrid;
            _locationDescription = locationDescription;
            _proceduralLocationDescription = proceduralLocationDescription;
            _transform = entity.Get<ITransformModel>("t");
            _velocity = entity.Get<IVector2Model>("v");
            _characterDescription = entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
            _stopped = entity.Get<IBoolModel>("s");
            _navigationCell = entity.Get<IInt>("nav_cell");
            _navigationNode = entity.Get<IByte>("nav_node");
            _movementInputInProcess = entity.Get<IBoolModel>("movement_input_in_process");
            _spellCastController = entity.Get<ISelectedSpellCastController>("spell_cast_controller").Value;
            if (_characterDescription.IsPlayer)
            {
                _afkTs = entity.Get<IAfkTs>("afk_ts");
            }
            _logger = entity.Context.Loggers.Get("MovementController");
        }

        // PORTED_RVA: 0x8b138d8
        public void Update()
        {
            if (!_movementInputInProcess.Value)
            {
                return;
            }
            if (_characterDescription.IsPlayer && _characterDescription.IsInBubble(_entity))
            {
                _characterDescription.ClearBubble(_entity);
            }
            Vector2D velocity = _velocity.Value;
            if (_spellCastController.IsActive)
            {
                ISpellDescription spellDescription = _spellCastController.SpellDescription;
                bool isPrecastState = _spellCastController.IsPrecastState;
                bool isCastState = _spellCastController.IsCastState;
                bool isPostcastState = _spellCastController.IsPostcastState;
                if ((isPrecastState && spellDescription.PrecastMovementLock) ||
                    (isCastState && (spellDescription.CastMovementLock || _spellCastController.TimePastCastTs < spellDescription.CastMoveLockTime)) ||
                    (isPostcastState && spellDescription.PostcastMovementLock))
                {
                    velocity = Vector2D.Zero;
                }
                if (velocity.SqrMagnitude > 0f &&
                    ((isPrecastState && spellDescription.PrecastMoveInterrupts) ||
                     (isCastState && spellDescription.CastMoveInterrupts) ||
                     (isPostcastState && spellDescription.PostcastMoveInterrupts)))
                {
                    _spellCastController.MarkInterrupt();
                }
            }
            Vector2D offset = velocity * _characterDescription.GetSpeed(_entity);
            Move(offset, out Vector2D resultPosition, out int resultCellIndex, out byte resultNodeIndex);
            Vector2D realOffset = resultPosition - _transform.Position;
            Vector2D predictedNewPosition = _transform.Position + realOffset;
            if (_navGrid != null)
            {
                float startX = _navGrid.StartX;
                float startY = _navGrid.StartY;
                float endX = startX + _navGrid.CellSize * (float)_navGrid.Width;
                float endY = startY + _navGrid.CellSize * (float)_navGrid.Height;
                if (predictedNewPosition.x < startX || predictedNewPosition.x > endX || predictedNewPosition.y < startY || predictedNewPosition.y > endY)
                {
                    bool isProcedural = _proceduralLocationDescription != null;
                    string locationId = isProcedural ? _proceduralLocationDescription.Id : _locationDescription.Id;
                    string entityId = _entity.Id;
                    string characterId = _characterDescription.Id;
                    _logger.Warning(
                        "entity outside location [navgrid_start=({0}, {1}); navgrid_end=({2}, {3})] [is_procedural={4}; location_id={5}] [entity_id={6}; character_id={7}; predicted_new_position=({8}, {9})] [velocity_input={10}; velocity={11}; offset={12}] [old_pos={13}; old_cell={14}; old_node={15}] [new_pos={16}; new_cell={17}; new_node={18}] [real_offset={19}]",
                        startX,
                        startY,
                        endX,
                        endY,
                        isProcedural,
                        locationId,
                        entityId,
                        characterId,
                        predictedNewPosition.x,
                        predictedNewPosition.y,
                        _velocity.Value,
                        velocity,
                        offset,
                        _transform.Position,
                        _navigationCell.Value,
                        _navigationNode.Value,
                        resultPosition,
                        resultCellIndex,
                        resultNodeIndex,
                        realOffset);
                }
            }
            Translate(_transform, realOffset);
            SetDirection(_transform, velocity);
            SetNavigation(_navigationCell, _navigationNode, resultCellIndex, resultNodeIndex);
            UpdateAfk(realOffset);
            _movementInputInProcess.Value = false;
            UpdateStopped(velocity);
        }

        // PORTED_RVA: 0x8b15a5c
        private void UpdateStopped(Vector2D velocity)
        {
            SetStopped(_stopped, velocity.SqrMagnitude <= 1e-05f);
        }

        // PORTED_RVA: 0x8b150c0
        private void Move(Vector2D offset, out Vector2D resultPosition, out int resultCellIndex, out byte resultNodeIndex)
        {
            _navGridMovement.Move(_transform.Position, _navigationCell.Value, _navigationNode.Value, offset, out resultPosition, out resultCellIndex, out resultNodeIndex);
        }

        // PORTED_RVA: 0x8b15330
        private void Translate(ITransformModel transform, Vector2D offset)
        {
            if (offset.SqrMagnitude > 1e-05f)
            {
                transform.Translate(offset);
            }
        }

        // PORTED_RVA: 0x8b15434
        private void SetDirection(ITransformModel transform, Vector2D direction)
        {
            if (direction.SqrMagnitude > 1e-05f)
            {
                float angle = Vector2D.DirectionAngle(direction);
                if (Math.Abs(angle - transform.Rotation) > 1e-05f)
                {
                    transform.SetDirection(direction);
                }
            }
        }

        // PORTED_RVA: 0x8b155f0
        private void SetNavigation(IInt navigationCell, IByte navigationNode, int newCellIndex, byte newNodeIndex)
        {
            if (navigationCell.Value != newCellIndex)
            {
                navigationCell.Value = newCellIndex;
            }
            if (navigationNode.Value != newNodeIndex)
            {
                navigationNode.Value = newNodeIndex;
            }
        }

        // PORTED_RVA: 0x8b15ae0
        private void SetStopped(IBoolModel stopped, bool value)
        {
            if (stopped.Value != value)
            {
                stopped.Value = value;
            }
        }

        // PORTED_RVA: 0x8b157fc
        private void UpdateAfk(Vector2D realOffset)
        {
            if (_afkTs != null && realOffset.SqrMagnitude > 1e-05f)
            {
                _afkTs.MarkTsChanged(_entity.Context.Timers.Now);
            }
        }
    }
}
