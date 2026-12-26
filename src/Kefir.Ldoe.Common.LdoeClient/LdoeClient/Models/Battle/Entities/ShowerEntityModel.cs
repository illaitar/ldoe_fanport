// PORTED_CLASS: LdoeClient.Models.Battle.Entities.ShowerEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle.Entities
{
    public class ShowerEntityModel : IShowerEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly IShowerEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly IBoolField _isOccupiedField;
        private readonly IIntField _occupiedEntityIndexField;

        // PORTED_RVA: 0x8a4d5b0
        public string Id => _entity.Id;

        // PORTED_RVA: 0x8a4d650
        public ICharacterDescription CharacterDescription => _entity.Character.Value;

        // PORTED_RVA: 0x8a4d768
        public IEntityDescription Description => _entity.Description;

        // PORTED_RVA: 0x8a4d808
        public IEntity EntityForBehavior => _entity;

        // PORTED_RVA: 0x8a4d810
        public IMoveModel MoveModel => _moveModel;

        // PORTED_RVA: 0x8a4d818
        public IBoolField IsOccupiedField => _isOccupiedField;

        // PORTED_RVA: 0x8a4d820
        public IIntField OccupiedEntityIndexField => _occupiedEntityIndexField;

        // PORTED_RVA: 0x8a4d0e0
        public ShowerEntityModel(int clientId, IUpdater<IShowerEntity> updater)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            _moveModel = new MoveModel(
                new TransformPositionField(updater, _entity.Transform),
                new TransformRotationField(updater, _entity.Transform));
            _isOccupiedField = new BoolField(updater, _entity.Occupied);
            _occupiedEntityIndexField = new IntField(updater, _entity.OccupiedByEntityIndex);
            AddListeners();
        }

        // PORTED_RVA: 0x8a4d4b0
        private void AddListeners()
        {
            _isOccupiedField.AddListener();
            _occupiedEntityIndexField.AddListener();
        }

        // PORTED_RVA: 0x8a4d828
        private void RemoveListeners()
        {
            _isOccupiedField.RemoveListener();
            _occupiedEntityIndexField.RemoveListener();
        }

        // PORTED_RVA: 0x8a4d930
        public void Dispose()
        {
            _moveModel.Dispose();
            RemoveListeners();
        }
    }
}
