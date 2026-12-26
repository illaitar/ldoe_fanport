// PORTED_CLASS: LdoeClient.Models.Battle.Updater.EntityUpdater`1
using System;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;

namespace LdoeClient.Models.Battle.Updater
{
    public class EntityUpdater<T> : AbstractEntityUpdater<T>, IPredictionUpdater<T>, IUpdater<T>, IEntityUpdater<T> where T : IEntity
    {
        // PORTED_RVA: 0x867f464
        public event Action PredictionUpdated;

        // PORTED_RVA: 0x867f59c
        public EntityUpdater(T entity)
        {
            _entity = entity;
        }

        // PORTED_RVA: 0x867f5d4
        public override void From(long ts, IValue value)
        {
            _entity.From(value);
        }

        // PORTED_RVA: 0x867f680
        public override void Update(long ts, IValue value)
        {
            _entity.Update(value);
        }

        // PORTED_RVA: 0x867f72c
        public void CompleteUpdate(long ts)
        {
            CallUpdated(ts);
        }

        // PORTED_RVA: 0x867f748
        public void CompletePrediction()
        {
            PredictionUpdated?.Invoke();
        }
    }
}
