// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowSpecialOfferDialogLocationAction
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowSpecialOfferDialogLocationAction : LocationObjectAction<ShowSpecialOfferDialogLocationActionDescription>
    {
        private readonly IModalWindow _dialogController;

        // PORTED_RVA: 0x459df64
        public ShowSpecialOfferDialogLocationAction(ShowSpecialOfferDialogLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _dialogController = Context.ManagerModelView.DialogsModel.OverlayDialogs.Get("special_offer_buy");
        }

        // PORTED_RVA: 0x459e030
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x459e034
        protected override void OnStart()
        {
            _dialogController.Show();
            Complete();
        }

        // PORTED_RVA: 0x459e0f8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459e0fc
        protected override void Disposed()
        {
        }
    }
}
