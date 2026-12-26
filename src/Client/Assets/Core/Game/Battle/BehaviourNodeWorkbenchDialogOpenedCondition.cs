// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeWorkbenchDialogOpenedCondition
using System.Collections.Generic;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeWorkbenchDialogOpenedCondition : TypedDescription, IBehaviourConditionDescription
    {
        // PORTED_RVA: 0x4a48734
        public string WorkbenchId { get; set; }

        // PORTED_RVA: 0x4a48744
        public BehaviourNodeWorkbenchDialogOpenedCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            WorkbenchId = descrNode.GetString("workbench_id", "");
        }

        // PORTED_RVA: 0x4a48808
        public bool Check(Player player)
        {
            return BehaviourNodeDialogHelper.TryGetCurrentWorkbench(player, out IWorkbench workbench) &&
                   workbench.Id == WorkbenchId;
        }
    }
}
