// PORTED_CLASS: LdoeClient.Controllers.BattleReconciliation.BattleReconciliationNewInputHandler
using Framework.Legacy.Ecs.Entity;
using Models.Utils;

namespace LdoeClient.Controllers.BattleReconciliation
{
    // PORTED_RVA: 0x8a817c4
    // PORTED_RVA: 0x8a818d0
    public delegate void BattleReconciliationNewInputHandler(IEntity entity, BattleInput input, long ts, long index);
}
