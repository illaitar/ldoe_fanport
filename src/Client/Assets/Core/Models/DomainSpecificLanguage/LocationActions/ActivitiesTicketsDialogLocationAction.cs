// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ActivitiesTicketsDialogLocationAction
using Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ActivitiesTicketsDialogLocationAction : OverlayDialogLocationActionBase<ActivitiesTicketsDialogLocationActionDescription, ActivitiesTicketsDialog>
    {
        // PORTED_RVA: 0x4519148
        public ActivitiesTicketsDialogLocationAction(
            ActivitiesTicketsDialogLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Dialog = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ActivitiesTicketsDialog>("activities_tickets_dialog");
        }

        // PORTED_RVA: 0x4519224
        protected override void SetupDialog()
        {
            Dialog.Setup(Description.ContentViewId, Description.ActivityId);
        }
    }
}
