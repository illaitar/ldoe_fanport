// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.SummonBoss.SummonBossLevelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.SummonBoss
{
    public class SummonBossLevelDescription
    {
        public readonly string ActionId;
        public readonly string AmountId;

        // PORTED_RVA: 0x50952d8
        public SummonBossLevelDescription(IDictionary<string, object> descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            AmountId = descrNode.GetString("amount_id", string.Empty);
        }
    }
}
