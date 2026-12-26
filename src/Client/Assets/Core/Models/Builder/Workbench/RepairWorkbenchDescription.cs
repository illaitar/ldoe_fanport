// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.RepairWorkbenchDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class RepairWorkbenchDescription : WorkbenchDescription
    {
        // PORTED_RVA: 0x5ea3770
        public IAmount TimeToRepairOnePercentDurability { get; }

        // PORTED_RVA: 0x5ea3778
        public IAmount MinRepairTime { get; }

        // PORTED_RVA: 0x5ea3780
        public RepairWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TimeToRepairOnePercentDurability = BuildTypedDescription<IAmount>(
                descrNode.GetValue("time_to_repair_one_percent_durability", (object)1));
            MinRepairTime = BuildTypedDescription<IAmount>(
                descrNode.GetValue("min_repair_time", (object)1));
        }
    }
}
