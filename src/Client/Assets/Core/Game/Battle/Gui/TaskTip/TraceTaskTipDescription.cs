// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TraceTaskTipDescription
using System.Collections.Generic;
using Assets.Core.Models.Entity;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class TraceTaskTipDescription : TaskTipDescription
    {
        // PORTED_RVA: 0x4c99ea0
        public TraceTaskTipDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4c99ea4
        public override double GetPriority(EntityContext context) => _priority;
    }
}
