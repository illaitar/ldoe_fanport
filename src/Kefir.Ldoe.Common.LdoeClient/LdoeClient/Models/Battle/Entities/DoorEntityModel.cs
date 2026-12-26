// PORTED_CLASS: LdoeClient.Models.Battle.Entities.DoorEntityModel
#pragma warning disable 0414
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class DoorEntityModel : INavGridObstacleEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly IContainerDoorZombieBossEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly INavModel _navModel;
        private readonly IHealthModel _healthModel;
        private readonly ISelectedObstacleField _obstacleField;
        private BoosDoorState _prevState = BoosDoorState.Lock3;
        private BoosDoorState _state;

        // PORTED_RVA: 0x8a3b300
        public event Action<BoosDoorState, BoosDoorState> StateChanged;

        // PORTED_RVA: 0x8a3c168
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a3ba74
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a3c208
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a3c2a8
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a3c2b0
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a3c2b8
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a3c2c0
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a3c324
        public ISelectedObstacleField ObstacleField
        {
            get
            {
                return _obstacleField;
            }
        }

        // PORTED_RVA: 0x8a3c32c
        public BoosDoorState State
        {
            get
            {
                return _state;
            }
        }

        // PORTED_RVA: 0x8a3b460
        public DoorEntityModel(int clientId, IUpdater<IContainerDoorZombieBossEntity> updater)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
            IntField navCellField = new IntField(updater, _entity.NavCell);
            ByteField navNodeField = new ByteField(updater, _entity.NavNode);
            _navModel = new NavModel(navCellField, navNodeField);
            ResourceField healthField = new ResourceField(updater, _entity.Health);
            _healthModel = new HealthHistoryModel(_entity, CharacterDescription, healthField, _entity.HealthHistory);
            _obstacleField = new SelectedObstacleField(updater, _entity.Obstacle);
            UpdateState();
            AddListeners();
        }

        // PORTED_RVA: 0x8a3bc64
        private void AddListeners()
        {
            _obstacleField.AddListener();
            _healthModel.AddListeners();
            _healthModel.DamageReceived += OnHealthChanged;
            _healthModel.Died += OnDied;
        }

        // PORTED_RVA: 0x8a3bee4
        private void RemoveListeners()
        {
            _obstacleField.RemoveListener();
            _healthModel.RemoveListeners();
            _healthModel.DamageReceived -= OnHealthChanged;
            _healthModel.Died -= OnDied;
        }

        // PORTED_RVA: 0x6619008
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a3c2c8
        private void OnDied(string entityId)
        {
            UpdateState();
            CallStateChanged();
        }

        // PORTED_RVA: 0x8a3c2cc
        private void OnHealthChanged()
        {
            UpdateState();
            CallStateChanged();
        }

        // PORTED_RVA: 0x8a3bb8c
        private void UpdateState()
        {
            _prevState = _state;
            long health = _healthModel.Health;
            if (health >= 3)
            {
                _state = BoosDoorState.Lock3;
            }
            else if (health == 2)
            {
                _state = BoosDoorState.Lock2;
            }
            else if (health > 0)
            {
                _state = BoosDoorState.Lock1;
            }
            else
            {
                _state = BoosDoorState.Open;
            }
        }

        // PORTED_RVA: 0x8a3c300
        private void CallStateChanged()
        {
            if (StateChanged != null)
            {
                StateChanged(_prevState, _state);
            }
        }

        // PORTED_RVA: 0x8a3c334
        public void Dispose()
        {
            RemoveListeners();
            _navModel.Dispose();
            _moveModel.Dispose();
        }
    }
}
