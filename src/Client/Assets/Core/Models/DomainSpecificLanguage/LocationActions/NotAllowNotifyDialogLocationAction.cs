// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.NotAllowNotifyDialogLocationAction
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class NotAllowNotifyDialogLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x4577c88
        public NotAllowNotifyDialogLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4577d60
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4577d64
        protected override void OnStart()
        {
            _character.States.Deactivate("default");
            _character.States.Activate("busy");

            ShowMessageNotifyDialog dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            if (!dialog.CanBeUsed)
            {
                Complete();
                return;
            }

            string caption = LocalizationManager.GetTermTranslation("ui_update_game_dialog_caption");
            string message = LocalizationManager.GetTermTranslation("ui_sync_update_game_dialog_message");
            dialog.SetText(caption, message);
            dialog.AddOnConfirm(_ => Complete());
            dialog.Show();
        }

        // PORTED_RVA: 0x4578078
        public override void Update(double deltaTime)
        {
            _character.ChangeSpeed(0f);
            _character.ClearDpadSpeed();
        }

        // PORTED_RVA: 0x45780ac
        protected override void Completed()
        {
            base.Completed();
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
        }

        // PORTED_RVA: 0x4578224
        protected override void Disposed()
        {
        }
    }
}
