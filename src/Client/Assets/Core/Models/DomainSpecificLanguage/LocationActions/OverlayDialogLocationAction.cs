// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OverlayDialogLocationAction
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OverlayDialogLocationAction : OverlayDialogLocationActionBase<OverlayDialogLocationActionDescriptionWithParams, ModalDialogController>
    {
        // PORTED_RVA: 0x4583e10
        public OverlayDialogLocationAction(OverlayDialogLocationActionDescriptionWithParams description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Dialog = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ModalDialogController>(description.DialogId);
        }

        // PORTED_RVA: 0x4583edc
        protected override void SetupDialog()
        {
            Dialog.SetupParams(Description.Params ?? EmptyRaw.Default);
        }
    }
}
