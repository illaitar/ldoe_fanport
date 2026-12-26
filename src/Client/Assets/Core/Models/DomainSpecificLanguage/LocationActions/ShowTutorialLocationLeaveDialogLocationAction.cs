// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowTutorialLocationLeaveDialogLocationAction
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowTutorialLocationLeaveDialogLocationAction : LocationObjectAction<ShowTutorialLocationLeaveDialogLocationActionDescription>
    {
        private readonly CustomNotifyDialog _dialogController;

        // PORTED_RVA: 0x459e348
        public ShowTutorialLocationLeaveDialogLocationAction(ShowTutorialLocationLeaveDialogLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _dialogController = Context.ManagerModelView.DialogsModel.OverlayDialogs.Get<CustomNotifyDialog>("custom_notify");
        }

        // PORTED_RVA: 0x459e428
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x459e42c
        protected override void OnStart()
        {
            _dialogController.Setup("builder_tutorial_notify_dialog");
            _dialogController.Show();
            Complete();
        }

        // PORTED_RVA: 0x459e4b8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459e4bc
        protected override void Disposed()
        {
        }
    }
}
