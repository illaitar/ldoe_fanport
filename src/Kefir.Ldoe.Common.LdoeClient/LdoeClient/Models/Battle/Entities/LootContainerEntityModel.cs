// PORTED_CLASS: LdoeClient.Models.Battle.Entities.LootContainerEntityModel
#pragma warning disable 0414
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.String;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using LdoeClient.Models.Skins;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.Business;
using Models.Model.CharacterDescription;
using Models.Model.Inventories;
using Models.Model.StringSetModel;
using Models.Model.Tag;

namespace LdoeClient.Models.Battle.Entities
{
    public class LootContainerEntityModel : IBaseContainerEntityModel, INavEntityModel, IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly ILootContainerEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly IHealthModel _healthModel;
        private readonly INavModel _navModel;
        private readonly ICharacterDescription _preCharacterDescription;
        private readonly string _preEntityId;
        private readonly IEnumerable<string> _equipSlots;
        private readonly IAppearanceModel _appearanceModel;
        private readonly ISelectedSkinsModel _selectedSkinsModel;
        private readonly IInventoriesModel _inventories;
        private readonly IInventoryModel _inventory;

        // PORTED_RVA: 0x8a3ed9c
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a3eac8
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a3ee3c
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a3eedc
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a3eee4
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a3eeec
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a3eef4
        public IInventoryModel Inventory
        {
            get
            {
                return _inventory;
            }
        }

        // PORTED_RVA: 0x8a3eefc
        public string PreEntityId
        {
            get
            {
                return _preEntityId;
            }
        }

        // PORTED_RVA: 0x8a3ef04
        public ICharacterDescription PreCharacterDescription
        {
            get
            {
                return _preCharacterDescription;
            }
        }

        // PORTED_RVA: 0x8a3ef0c
        public IEnumerable<string> EquipSlots
        {
            get
            {
                return _equipSlots;
            }
        }

        // PORTED_RVA: 0x8a3ef14
        public IAppearanceModel AppearanceModel
        {
            get
            {
                return _appearanceModel;
            }
        }

        // PORTED_RVA: 0x8a3ef1c
        public ISelectedSkinsModel SelectedSkinsModel
        {
            get
            {
                return _selectedSkinsModel;
            }
        }

        // PORTED_RVA: 0x8a3ef24
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a3ef2c
        public ITagModel SourceTag
        {
            get
            {
                return _entity.Tag;
            }
        }

        // PORTED_RVA: 0x8a3ddfc
        public LootContainerEntityModel(int clientId, IUpdater<ILootContainerEntity> updater, string inventoryId, LogChannel logChannel)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
            IntField navCellField = new IntField(updater, _entity.NavCell);
            ByteField navNodeField = new ByteField(updater, _entity.NavNode);
            _navModel = new NavModel(navCellField, navNodeField);
            _preEntityId = _entity.Get<IString>("pid").Value;
            _preCharacterDescription = _entity.Get<ISelectedModel<ICharacterDescription>>("pd").Value;
            _equipSlots = _entity.Get<IStringSetModel>("equip_slots");
            _appearanceModel = new AppearanceModel(updater, _entity.Appearance);
            _selectedSkinsModel = new SelectedSkinsModel(updater, _entity.Skins);
            ResourceField healthField = new ResourceField(updater, _entity.Health);
            _healthModel = new HealthHistoryModel(_entity, CharacterDescription, healthField, _entity.HealthHistory);
            _inventories = new InventoriesModel(
                updater.Entity.Id,
                updater,
                updater.Entity.Get<IInventories>("inventories"),
                logChannel,
                new EmptyBusinessGradeChecker());
            _inventory = _inventories.GetInventory(inventoryId);
            AddListeners();
        }

        // PORTED_RVA: 0x8a3ebe0
        private void AddListeners()
        {
            _inventories.Init();
            _healthModel.AddListeners();
        }

        // PORTED_RVA: 0x8a3ecf8
        private void RemoveListeners()
        {
            _healthModel.RemoveListeners();
        }

        // PORTED_RVA: 0x6730384
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a3efd0
        public void Dispose()
        {
            RemoveListeners();
            _inventories.Dispose();
            _moveModel.Dispose();
            _navModel.Dispose();
        }
    }
}
