// PORTED_CLASS: LdoeClient.Models.Battle.Entities.ClanChestEntityModel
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
    public class ClanChestEntityModel : IMovedEntityModel, IBattleEntityModel
    {
        private readonly IInventoriesModel _inventories;
        private readonly IInventoryModel _inventory;
        private readonly IMoveModel _moveModel;
        private readonly int _clientId;
        private readonly IClanChestEntity _entity;

        // PORTED_RVA: 0x8a3af74
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a3b014
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a3b12c
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a3b1cc
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a3b1d4
        public IInventoryModel Inventory
        {
            get
            {
                return _inventory;
            }
        }

        // PORTED_RVA: 0x8a3b1dc
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a3a9ac
        public ClanChestEntityModel(int clientId, IUpdater<IClanChestEntity> updater, string inventoryId, LogChannel logChannel)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            _inventories = new InventoriesModel(
                updater.Entity.Id,
                updater,
                updater.Entity.Get<IInventories>("inventories"),
                logChannel,
                new EmptyBusinessGradeChecker());
            _inventories.Init();
            _inventory = _inventories.GetInventory(inventoryId);
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
        }

        // PORTED_RVA: 0x8a3b1e4
        public void Dispose()
        {
            _inventories.Dispose();
            _moveModel.Dispose();
        }
    }
}
