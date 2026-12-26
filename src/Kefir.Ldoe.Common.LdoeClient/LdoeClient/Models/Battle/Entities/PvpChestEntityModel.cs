// PORTED_CLASS: LdoeClient.Models.Battle.Entities.PvpChestEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.Business;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class PvpChestEntityModel : IPvpChestEntityModel, IChestContainerEntityModel, IBaseContainerEntityModel, INavEntityModel, IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel, INavGridObstacleEntityModel
    {
        private readonly int _clientId;
        private readonly IPvpChestEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly IHealthModel _healthModel;
        private readonly INavModel _navModel;
        private readonly ISelectedObstacleField _obstacleField;
        private readonly IBoolField _lockedStateField;
        private readonly LongTsModel _unlockTimer;
        private readonly IInventoriesModel _inventories;
        private readonly IInventoryModel _inventory;
        private readonly PvpChestStateModel _chestState;

        // PORTED_RVA: 0x8a4a9e8
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a4a4f8
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a4aa88
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a4ab28
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a4ab30
        public IInventoryModel Inventory
        {
            get
            {
                return _inventory;
            }
        }

        // PORTED_RVA: 0x8a4ab38
        public ISelectedObstacleField ObstacleField
        {
            get
            {
                return _obstacleField;
            }
        }

        // PORTED_RVA: 0x8a4ab40
        public ILongTsModel UnlockTimer
        {
            get
            {
                return _unlockTimer;
            }
        }

        // PORTED_RVA: 0x8a4ab48
        public IPvpChestStateModel StateModel
        {
            get
            {
                return _chestState;
            }
        }

        // PORTED_RVA: 0x8a4ab50
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a4ab58
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a4ab60
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a4ab68
        public IChestStateModel ChestState
        {
            get
            {
                return _chestState;
            }
        }

        // PORTED_RVA: 0x8a49924
        public PvpChestEntityModel(int clientId, IUpdater<IPvpChestEntity> updater, string inventoryId, ITimers entityContextTimers, LogChannel logChannel)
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
            _healthModel = new HealthModel(_entity, CharacterDescription, healthField);
            _obstacleField = new SelectedObstacleField(updater, _entity.Obstacle);
            _lockedStateField = new StateField(updater, _entity.States["locked"]);
            _unlockTimer = new LongTsModel(new LongField(updater, _entity.UnlockTs), _entity.Context.Timers);
            _inventories = new InventoriesModel(
                updater.Entity.Id,
                updater,
                updater.Entity.Inventories,
                logChannel,
                new EmptyBusinessGradeChecker());
            _inventory = _inventories.GetInventory(inventoryId);
            _chestState = new PvpChestStateModel(_lockedStateField, _unlockTimer, _inventory, entityContextTimers);
            AddListeners();
        }

        // PORTED_RVA: 0x8a4a610
        private void AddListeners()
        {
            _inventories.Init();
            _chestState.Init();
            _healthModel.AddListeners();
            _obstacleField.AddListener();
            _lockedStateField.AddListener();
            _unlockTimer.AddListeners();
            _chestState.AddListeners();
        }

        // PORTED_RVA: 0x8a4a83c
        private void RemoveListeners()
        {
            _healthModel.RemoveListeners();
            _obstacleField.RemoveListener();
            _lockedStateField.RemoveListener();
            _unlockTimer.RemoveListeners();
            _chestState.RemoveListeners();
        }

        // PORTED_RVA: 0x680146c
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a4ab70
        public void Dispose()
        {
            RemoveListeners();
            _chestState.Dispose();
            _inventories.Dispose();
            _navModel.Dispose();
            _moveModel.Dispose();
        }
    }
}
