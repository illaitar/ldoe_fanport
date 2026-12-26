// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenFeedingDialogLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenFeedingDialogLocationAction : OpenPointOnBuildingDialogLocationAction
    {
        // PORTED_RVA: 0x45801ac
        public OpenFeedingDialogLocationAction(OpenDialogActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45802a8
        protected override Dictionary<string, object> GetArguments()
        {
            Dictionary<string, object> arguments = base.GetArguments();
            IWorkbench workbench = _target.GetProperty<IWorkbench>("workbench");
            arguments.Add("food_cell", workbench.InputInventories.InventoryParts[0].Cells[0]);
            return arguments;
        }
    }
}
