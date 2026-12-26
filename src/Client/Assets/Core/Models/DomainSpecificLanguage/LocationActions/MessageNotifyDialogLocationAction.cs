// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MessageNotifyDialogLocationAction
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MessageNotifyDialogLocationAction : OverlayDialogLocationActionBase<OverlayDialogLocationActionDescription, ShowMessageNotifyDialog>
    {
        // PORTED_RVA: 0x45720ac
        public MessageNotifyDialogLocationAction(OverlayDialogLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Dialog = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
        }

        // PORTED_RVA: 0x4572188
        protected override void SetupDialog()
        {
            Dialog.Setup(Description.ContentViewId);
        }
    }
}
