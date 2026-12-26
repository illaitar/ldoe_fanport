// PORTED_CLASS: LdoeClient.Models.Battle.Entities.ChestContainerEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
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
    public class ChestContainerEntityModel : IChestContainerEntityModel, IBaseContainerEntityModel, INavEntityModel, IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel, INavGridObstacleEntityModel
    {
        private readonly int _clientId;
        private readonly IChestContainerEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly IHealthModel _healthModel;
        private readonly INavModel _navModel;
        private readonly ISelectedObstacleField _obstacleField;
        private readonly IBoolField _lockedStateField;
        private readonly IInventoriesModel _inventories;
        private readonly IInventoryModel _inventory;
        private readonly IChestStateModel _chestState;

        // PORTED_RVA: 0x8a3a620
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a3a040
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a3a6c0
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a3a760
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a3a768
        public IInventoryModel Inventory
        {
            get
            {
                return _inventory;
            }
        }

        // PORTED_RVA: 0x8a3a770
        public ISelectedObstacleField ObstacleField
        {
            get
            {
                return _obstacleField;
            }
        }

        // PORTED_RVA: 0x8a3a778
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a3a780
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a3a788
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a3a790
        public IChestStateModel ChestState
        {
            get
            {
                return _chestState;
            }
        }

        // PORTED_RVA: 0x8a395b8
        public ChestContainerEntityModel(int clientId, IUpdater<IChestContainerEntity> updater, string inventoryId, LogChannel logChannel)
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

        // PORTED_RVA: 0x8a3a158
        private void AddListeners()
        {
            _inventories.Init();
            _chestState.Init();
            _healthModel.AddListeners();
            _obstacleField.AddListener();
            _lockedStateField.AddListener();
            _chestState.AddListeners();
        }

        // PORTED_RVA: 0x8a3a428
        private void RemoveListeners()
        {
            _healthModel.RemoveListeners();
            _obstacleField.RemoveListener();
            _lockedStateField.RemoveListener();
            _chestState.RemoveListeners();
        }

        // PORTED_RVA: 0x65ce8d8
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a3a798
        public void Dispose()
        {
            RemoveListeners();
            _inventories.Dispose();
            _navModel.Dispose();
            _moveModel.Dispose();
            _chestState.Dispose();
        }
    }
}
