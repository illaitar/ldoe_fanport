// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CustomNotifyDialogLocationAction
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CustomNotifyDialogLocationAction : OverlayDialogLocationActionBase<OverlayDialogLocationActionDescription, CustomNotifyDialog>
    {
        // PORTED_RVA: 0x45442f4
        public CustomNotifyDialogLocationAction(OverlayDialogLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Dialog = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<CustomNotifyDialog>("custom_notify");
        }

        // PORTED_RVA: 0x45443d0
        protected override void SetupDialog()
        {
            Dialog.Setup(Description.ContentViewId);
        }
    }
}
