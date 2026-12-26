// PORTED_CLASS: LdoeClient.Models.Battle.Entities.CarAlarmContainerEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Entities.Components;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.Business;
using Models.Model.CharacterDescription;
using Models.Model.Inventories;

namespace LdoeClient.Models.Battle.Entities
{
    public class CarAlarmContainerEntityModel : IChestContainerEntityModel, IBaseContainerEntityModel, INavEntityModel, IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel, INavGridObstacleEntityModel
    {
        private readonly AlarmComponentModel _alarmComponentModel;
        private readonly int _clientId;
        private readonly ICarAlarmContainerEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly IHealthModel _healthModel;
        private readonly INavModel _navModel;
        private readonly ISelectedObstacleField _obstacleField;
        private readonly IBoolField _lockedStateField;
        private readonly IInventoriesModel _inventories;
        private readonly IInventoryModel _inventory;
        private readonly IChestStateModel _chestState;

        // PORTED_RVA: 0x8a38d50
        public AlarmComponentModel AlarmComponentModel
        {
            get
            {
                return _alarmComponentModel;
            }
        }

        // PORTED_RVA: 0x8a38d58
        public ISelectedObstacleField ObstacleField
        {
            get
            {
                return _obstacleField;
            }
        }

        // PORTED_RVA: 0x8a39234
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a3892c
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a392d4
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a39374
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a3937c
        public IInventoryModel Inventory
        {
            get
            {
                return _inventory;
            }
        }

        // PORTED_RVA: 0x8a39384
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a3938c
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a39394
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a3939c
        public IChestStateModel ChestState
        {
            get
            {
                return _chestState;
            }
        }

        // PORTED_RVA: 0x8a37d64
        public CarAlarmContainerEntityModel(int clientId, IUpdater<ICarAlarmContainerEntity> updater, string inventoryId, LogChannel logChannel)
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
            _lockedStateField = new StateField(updater, _entity.States["locked"]);
            _alarmComponentModel = new AlarmComponentModel(new LongField(updater, updater.Entity.AlarmTs));
            _inventories = new InventoriesModel(
                updater.Entity.Id,
                updater,
                updater.Entity.Get<IInventories>("inventories"),
                logChannel,
                new EmptyBusinessGradeChecker());
            _inventory = _inventories.GetInventory(inventoryId);
            _chestState = new SimpleChestStateModel(_lockedStateField, _inventory);
            AddListeners();
        }

        // PORTED_RVA: 0x8a38a74
        private void AddListeners()
        {
            _inventories.Init();
            _chestState.Init();
            _obstacleField.AddListener();
            _lockedStateField.AddListener();
            _healthModel.AddListeners();
            _alarmComponentModel.AddListeners();
            _chestState.AddListeners();
        }

        // PORTED_RVA: 0x8a38ec4
        private void RemoveListeners()
        {
            _obstacleField.RemoveListener();
            _lockedStateField.RemoveListener();
            _healthModel.RemoveListeners();
            _alarmComponentModel.RemoveListeners();
            _chestState.RemoveListeners();
        }

        // PORTED_RVA: 0x65ca240
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a393a4
        public void Dispose()
        {
            RemoveListeners();
            _inventories.Dispose();
            _chestState.Dispose();
            _navModel.Dispose();
            _moveModel.Dispose();
        }
    }
}
