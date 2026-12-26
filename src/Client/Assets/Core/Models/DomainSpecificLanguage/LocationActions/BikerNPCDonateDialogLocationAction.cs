// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BikerNPCDonateDialogLocationAction
using Assets.Core.Game.Dialogs.OverlayDialogs.BikerNPCDonate;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BikerNPCDonateDialogLocationAction : OverlayDialogLocationActionBase<BikerDonateDialogLocationActionDescription, BikerNPCDonateDialog>
    {
        // PORTED_RVA: 0x45253a0
        public BikerNPCDonateDialogLocationAction(
            BikerDonateDialogLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Dialog = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<BikerNPCDonateDialog>("biker_npc_dialog");
        }

        // PORTED_RVA: 0x452547c
        protected override void SetupDialog()
        {
            Dialog.Setup(Description.ContentViewId);
        }
    }
}
