// PORTED_CLASS: LdoeClient.Models.Battle.Entities.PoisonZoneModel
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Maths;
using Models.Model.CharacterDescription;
using Models.Model.Long;
using Models.Model.Vector2Model;

namespace LdoeClient.Models.Battle.Entities
{
    public class PoisonZoneModel : IMovedEntityModel, IBattleEntityModel
    {
        private readonly PoisonZoneEntity _entity;
        private readonly ITimers _timers;

        // PORTED_RVA: 0x8a48ddc
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a48de4
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a48dfc
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a48ea8
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a48ef0
        private int ClientId { get; set; }

        // PORTED_RVA: 0x8a48ef8
        public IMoveModel MoveModel { get; private set; }

        // PORTED_RVA: 0x8a48f08
        public IHealthModel HealthModel { get; private set; }

        // PORTED_RVA: 0x8a48f18
        private IVector2Model BoxSize { get; set; }

        // PORTED_RVA: 0x8a48f20
        private ILong FillingTime { get; set; }

        // PORTED_RVA: 0x8a48f28
        public ILong FillingEndTs { get; private set; }

        // PORTED_RVA: 0x8a48f38
        public PoisonZoneModel(int clientId, IUpdater<PoisonZoneEntity> updater, ITimers timers)
        {
            ClientId = clientId;
            _entity = updater.Entity;
            _timers = timers;
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            MoveModel = new MoveModel(positionField, rotationField);
            ResourceField healthField = new ResourceField(updater, _entity.Health);
            HealthModel = new HealthHistoryModel(_entity, CharacterDescription, healthField, _entity.HealthHistory);
            BoxSize = _entity.BoxSize;
            FillingTime = _entity.FillingTime;
            FillingEndTs = _entity.FillingEndTs;
            AddListeners();
        }

        // PORTED_RVA: 0x8a491dc
        private void AddListeners()
        {
            HealthModel.AddListeners();
        }

        // PORTED_RVA: 0x8a49280
        private void RemoveListeners()
        {
            HealthModel.RemoveListeners();
        }

        // PORTED_RVA: 0x679c958
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)HealthModel;
        }

        // PORTED_RVA: 0x8a49324
        public bool IsZoneActive()
        {
            return _entity.States["activated"].Value;
        }

        // PORTED_RVA: 0x8a49464
        public float CalculateCurrentFillingProgress()
        {
            return InverseLerpClamped(CalculateFillingStartTs(), _entity.FillingEndTs.Value, _timers.Now);
        }

        // PORTED_RVA: 0x8a49720
        public Vector2D CalculateCurrentSize()
        {
            return new Vector2D(_entity.BoxSize.Value.x, _entity.BoxSize.Value.y * CalculateCurrentFillingProgress());
        }

        // PORTED_RVA: 0x8a495c8
        public long CalculateFillingStartTs()
        {
            return _entity.FillingEndTs.Value - _entity.FillingTime.Value;
        }

        // PORTED_RVA: 0x8a496ec
        private static float InverseLerpClamped(long a, long b, long value)
        {
            if (b - a == 0)
            {
                return 0f;
            }

            float t = (float)(value - a) / (float)(b - a);
            if (t < 0f)
            {
                return 0f;
            }

            if (t > 1f)
            {
                return 1f;
            }

            return t;
        }

        // PORTED_RVA: 0x8a49878
        public void Dispose()
        {
            RemoveListeners();
            MoveModel.Dispose();
        }
    }
}
