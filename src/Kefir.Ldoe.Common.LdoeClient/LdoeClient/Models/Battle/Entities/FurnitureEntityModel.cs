// PORTED_CLASS: LdoeClient.Models.Battle.Entities.FurnitureEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Entities.Components;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Builder;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class FurnitureEntityModel : IFurnitureEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly IFurnitureEntity _entity;
        private readonly MoveModel _moveModel;
        private readonly BuilderComponentModel _builderComponentModel;
        private readonly SlotFurnitureComponentModel _slotComponentModel;

        // PORTED_RVA: 0x8a3db5c
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a3dbfc
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a3dd14
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a3ddb4
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a3ddbc
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a3ddc4
        public IBuilderComponentModel BuilderComponentModel
        {
            get
            {
                return _builderComponentModel;
            }
        }

        // PORTED_RVA: 0x8a3ddcc
        public ISlotFurnitureComponentModel SlotComponentModel
        {
            get
            {
                return _slotComponentModel;
            }
        }

        // PORTED_RVA: 0x8a3d730
        public FurnitureEntityModel(int clientId, IUpdater<IFurnitureEntity> updater)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
            _builderComponentModel = new BuilderComponentModel(updater);
            _slotComponentModel = new SlotFurnitureComponentModel(_entity.FurnitureUseSlots, _entity.Furniture);
            AddListeners();
        }

        // PORTED_RVA: 0x8a3dafc
        private void AddListeners()
        {
            _builderComponentModel.AddListener();
            _slotComponentModel.AddListener();
        }

        // PORTED_RVA: 0x8a3db2c
        private void RemoveListeners()
        {
            _builderComponentModel.RemoveListener();
            _slotComponentModel.RemoveListener();
        }

        // PORTED_RVA: 0x8a3ddd4
        public void Dispose()
        {
            _moveModel.Dispose();
            RemoveListeners();
        }
    }
}
