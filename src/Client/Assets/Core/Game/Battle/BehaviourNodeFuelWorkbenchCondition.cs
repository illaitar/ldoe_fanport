// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeFuelWorkbenchCondition
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeFuelWorkbenchCondition : TypedDescription, IBehaviourConditionDescription
    {
        // PORTED_RVA: 0x4a46040
        public string WorkbenchId { get; set; }

        // PORTED_RVA: 0x4a46050
        public BehaviourNodeFuelWorkbenchCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            WorkbenchId = descrNode.GetString("workbench_id", "");
        }

        // PORTED_RVA: 0x4a46114
        public bool Check(Player player)
        {
            if (!BehaviourNodeDialogHelper.TryGetCurrentWorkbench(player, out IWorkbench workbench))
            {
                return false;
            }

            FuelWorkbench fuelWorkbench = workbench as FuelWorkbench;
            if (fuelWorkbench == null)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(WorkbenchId) && workbench.Id != WorkbenchId)
            {
                return false;
            }

            if (fuelWorkbench.Fuel > 0.0)
            {
                return true;
            }

            return fuelWorkbench.FuelInventories.Cells.Any(cell => !cell.IsEmpty() && fuelWorkbench.Description.Fuel.ContainsKey(cell.Stack.Id));
        }
    }
}
