// PORTED_CLASS: LdoeClient.Models.Battle.Entities.ResourceItemEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class ResourceItemEntityModel : IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly IResourceItemEntity _entity;
        private readonly IHealthModel _healthModel;
        private readonly IMoveModel _moveModel;

        // PORTED_RVA: 0x8a4b35c
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a4b0fc
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a4b3fc
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a4b49c
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a4b4a4
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a4b4ac
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a4ad20
        public ResourceItemEntityModel(int clientId, IUpdater<IResourceItemEntity> updater)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            ResourceField healthField = new ResourceField(updater, _entity.Health);
            _healthModel = new HealthHistoryModel(_entity, CharacterDescription, healthField, _entity.HealthHistory);
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
            AddListeners();
        }

        // PORTED_RVA: 0x8a4b214
        private void AddListeners()
        {
            _healthModel.AddListeners();
        }

        // PORTED_RVA: 0x8a4b2b8
        private void RemoveListeners()
        {
            _healthModel.RemoveListeners();
        }

        // PORTED_RVA: 0x68184ec
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a4b4b4
        public void Dispose()
        {
            RemoveListeners();
            _moveModel.Dispose();
        }
    }
}
