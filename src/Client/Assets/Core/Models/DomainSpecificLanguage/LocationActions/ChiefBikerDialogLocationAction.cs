// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ChiefBikerDialogLocationAction
using Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ChiefBikerDialogLocationAction : OverlayDialogLocationActionBase<OverlayDialogLocationActionDescription, ChiefBikerDialog>
    {
        // PORTED_RVA: 0x453e6d4
        public ChiefBikerDialogLocationAction(
            OverlayDialogLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Dialog = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ChiefBikerDialog>("chief_biker");
        }

        // PORTED_RVA: 0x453e7b0
        protected override void SetupDialog()
        {
            Dialog.Setup(Description.ContentViewId);
        }
    }
}
