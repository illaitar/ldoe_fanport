// PORTED_CLASS: LdoeClient.Models.Battle.Entities.WorldObjectModel
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.CharacterDescription;
using Models.Model.State;

namespace LdoeClient.Models.Battle.Entities
{
    public class WorldObjectModel : INavGridObstacleEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly WorldObjectEntity _entity;

        // PORTED_RVA: 0x8a4df30
        public IEntity EntityForBehavior => _entity;

        // PORTED_RVA: 0x8a4df38
        public string Id => _entity.Id;

        // PORTED_RVA: 0x8a4df50
        public ICharacterDescription CharacterDescription => _entity.Character.Value;

        // PORTED_RVA: 0x8a4dffc
        public IEntityDescription Description => _entity.Description;

        // PORTED_RVA: 0x8a4e044
        public IModels<IState> States => _entity.States;

        // PORTED_RVA: 0x8a4e05c
        private int ClientId { get; set; }

        // PORTED_RVA: 0x8a4e064
        // PORTED_RVA: 0x8a4e06c
        public IMoveModel MoveModel { get; private set; }

        // PORTED_RVA: 0x8a4e074
        // PORTED_RVA: 0x8a4e07c
        public INavModel NavModel { get; private set; }

        // PORTED_RVA: 0x8a4e084
        // PORTED_RVA: 0x8a4e08c
        public IHealthModel HealthModel { get; private set; }

        // PORTED_RVA: 0x8a4e094
        // PORTED_RVA: 0x8a4e09c
        public ISelectedObstacleField ObstacleField { get; private set; }

        // PORTED_RVA: 0x8a4e0a4
        public WorldObjectModel(int clientId, IUpdater<WorldObjectEntity> updater)
        {
            ClientId = clientId;
            _entity = updater.Entity;
            MoveModel = new MoveModel(
                new TransformPositionField(updater, _entity.Transform),
                new TransformRotationField(updater, _entity.Transform));
            NavModel = new NavModel(
                new IntField(updater, _entity.NavCell),
                new ByteField(updater, _entity.NavNode));
            HealthModel = new HealthHistoryModel(
                _entity,
                CharacterDescription,
                new ResourceField(updater, _entity.Health),
                _entity.HealthHistory);
            ObstacleField = new SelectedObstacleField(updater, _entity.Obstacle);
            AddListeners();
        }

        // PORTED_RVA: 0x8a4e3ec
        private void AddListeners()
        {
            ObstacleField.AddListener();
            HealthModel.AddListeners();
        }

        // PORTED_RVA: 0x8a4e504
        private void RemoveListeners()
        {
            ObstacleField.RemoveListener();
            HealthModel.RemoveListeners();
        }

        // PORTED_RVA: 0x690fc0c
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)HealthModel;
        }

        // PORTED_RVA: 0x8a4e620
        public void Dispose()
        {
            RemoveListeners();
            NavModel.Dispose();
            MoveModel.Dispose();
        }
    }
}
