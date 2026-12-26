// PORTED_CLASS: LdoeClient.Models.Battle.Updater.PlayerUpdater`1
using System;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Controllers.BattleReconciliation;

namespace LdoeClient.Models.Battle.Updater
{
    public class PlayerUpdater<T> : AbstractEntityUpdater<T>, IPredictionUpdater<T>, IUpdater<T> where T : IEntity
    {
        private readonly IBattleReconciliation _battleReconciliation;

        // PORTED_RVA: 0x76fac00
        public event Action PredictionUpdated;

        // PORTED_RVA: 0x76fad38
        public PlayerUpdater(IBattleReconciliation battleReconciliation, T entity)
        {
            _battleReconciliation = battleReconciliation;
            _entity = entity;
        }

        // PORTED_RVA: 0x76fad84
        public void Prediction(long ts)
        {
            CallUpdated(ts);
        }

        // PORTED_RVA: 0x76fada0
        public override void From(long ts, IValue value)
        {
            _battleReconciliation.From(value);
            CallUpdated(ts);
        }

        // PORTED_RVA: 0x76fae78
        public override void Update(long ts, IValue value)
        {
            _battleReconciliation.Diff(value);
            CallUpdated(ts);
        }

        // PORTED_RVA: 0x76faf50
        public void CompletePrediction()
        {
            PredictionUpdated?.Invoke();
        }
    }
}
