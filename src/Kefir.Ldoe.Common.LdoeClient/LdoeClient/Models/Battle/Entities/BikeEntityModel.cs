// PORTED_CLASS: LdoeClient.Models.Battle.Entities.BikeEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class BikeEntityModel : IBikeEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly IBikeEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly StringField _owner;
        private readonly StringField _skin;

        // PORTED_RVA: 0x8a37a08
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a37aa8
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a37bc0
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a37c60
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a37c68
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a37c70
        public StringField Owner
        {
            get
            {
                return _owner;
            }
        }

        // PORTED_RVA: 0x8a37c78
        public StringField Skin
        {
            get
            {
                return _skin;
            }
        }

        // PORTED_RVA: 0x8a37614
        public BikeEntityModel(int clientId, IUpdater<IBikeEntity> updater)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
            _owner = new StringField(updater, _entity.Owner);
            _skin = new StringField(updater, _entity.Skin);
            AddListeners();
        }

        // PORTED_RVA: 0x8a379d0
        private void AddListeners()
        {
            _owner.AddListener();
            _skin.AddListener();
        }

        // PORTED_RVA: 0x8a37c80
        private void RemoveListeners()
        {
            _owner.RemoveListener();
            _skin.RemoveListener();
        }

        // PORTED_RVA: 0x8a37cb8
        public void Dispose()
        {
            _moveModel.Dispose();
            RemoveListeners();
        }
    }
}
