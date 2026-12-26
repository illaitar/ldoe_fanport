// PORTED_CLASS: LdoeClient.Models.Battle.Entities.ResourceNodeEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class ResourceNodeEntityModel : IResourceNodeEntityModel, IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel, INavGridObstacleEntityModel
    {
        private readonly int _clientId;
        private readonly IResourceNodeEntity _entity;
        private readonly NavModel _navModel;
        private readonly ISelectedObstacleField _obstacleField;
        private readonly IHealthModel _healthModel;
        private readonly IMoveModel _moveModel;
        private readonly IBoolField _isEliteField;

        // PORTED_RVA: 0x8a4bfdc
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a4c07c
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a4c194
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a4c234
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a4c23c
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a4c244
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a4c24c
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a4c254
        public ISelectedObstacleField ObstacleField
        {
            get
            {
                return _obstacleField;
            }
        }

        // PORTED_RVA: 0x8a4c25c
        public IBoolField IsEliteField
        {
            get
            {
                return _isEliteField;
            }
        }

        // PORTED_RVA: 0x8a4b560
        public ResourceNodeEntityModel(int clientId, IUpdater<IResourceNodeEntity> updater)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            ResourceField healthField = new ResourceField(updater, _entity.Health);
            _healthModel = new HealthHistoryModel(_entity, _entity.Character.Value, healthField, _entity.HealthHistory);
            IntField navCellField = new IntField(updater, _entity.NavCell);
            ByteField navNodeField = new ByteField(updater, _entity.NavNode);
            _navModel = new NavModel(navCellField, navNodeField);
            _obstacleField = new SelectedObstacleField(updater, _entity.Obstacle);
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
            _isEliteField = new BoolField(updater, _entity.QuickTournamentEliteFlag);
            AddListeners();
        }

        // PORTED_RVA: 0x8a4bce4
        private void AddListeners()
        {
            _healthModel.AddListeners();
            _obstacleField.AddListener();
            _isEliteField.AddListener();
        }

        // PORTED_RVA: 0x8a4be5c
        private void RemoveListeners()
        {
            _obstacleField.RemoveListener();
            _healthModel.RemoveListeners();
            _isEliteField.RemoveListener();
        }

        // PORTED_RVA: 0x681cfd0
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a4c264
        public void Dispose()
        {
            RemoveListeners();
            _navModel.Dispose();
            _moveModel.Dispose();
        }
    }
}
