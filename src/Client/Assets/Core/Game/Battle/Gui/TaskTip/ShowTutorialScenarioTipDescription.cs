// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.ShowTutorialScenarioTipDescription
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class ShowTutorialScenarioTipDescription : TaskTipDescription
    {
        // PORTED_RVA: 0x4c984bc
        public string Tutorial { get; }

        // PORTED_RVA: 0x4c984c4
        public ShowTutorialScenarioTipDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Tutorial = descrNode.GetString("tutorial", string.Empty);
        }

        // PORTED_RVA: 0x4c98550
        public override double GetPriority(EntityContext context) => _priority;
    }
}
