// PORTED_CLASS: LdoeClient.Controllers.BattleReconciliation.IBattleReconciliation
using Framework.Legacy.Core.Value;
using Models.Utils;

namespace LdoeClient.Controllers.BattleReconciliation
{
    public interface IBattleReconciliation
    {
        event BattleReconciliationHandler ServerUpdated;
        event BattleReconciliationNewInputHandler OnNewInput;
        event BattleReconciliationPredictionHandler PredictionUpdated;
        event BattleReconciliationHandler Reconciliated;
        void Input(long index, long ts, BattleInput input);
        void Clear();
        void From(IValue value);
        void Diff(IValue value);
    }
}
