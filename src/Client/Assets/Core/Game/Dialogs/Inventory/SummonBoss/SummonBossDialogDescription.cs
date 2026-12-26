// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.SummonBoss.SummonBossDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.SummonBoss
{
    public class SummonBossDialogDescription
    {
        public readonly string ResetAmountId;
        public readonly List<SummonBossDescription> Bosses;
        public readonly string ResetActionId;
        public readonly string ResetRequirementId;

        // PORTED_RVA: 0x509588c
        public SummonBossDialogDescription(IDictionary<string, object> descrNode)
        {
            ResetAmountId = descrNode.GetString("reset_amount_id", string.Empty);
            ResetActionId = descrNode.GetString("reset_action_id", string.Empty);
            ResetRequirementId = descrNode.GetString("reset_requirement_id", string.Empty);
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("bosses");
            Bosses = new List<SummonBossDescription>(nodeList.Count);
            foreach (IDictionary<string, object> bossNode in nodeList)
            {
                Bosses.Add(new SummonBossDescription(bossNode));
            }
        }
    }
}
