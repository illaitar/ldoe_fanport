// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ChatNotifyRadioRequiredLocationAction
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ChatNotifyRadioRequiredLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private const string RECIPE_ID = "recipe_035";
        private readonly BattleContext _context;
        private readonly IState _cancelled;
        private readonly IState _auto;
        private bool _overlayShown;

        // PORTED_RVA: 0x453ddf4
        public ChatNotifyRadioRequiredLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            CharacterModel character = (CharacterModel)owner;
            _cancelled = character.States["cancel_action"];
            _auto = character.States["auto"];
        }

        // PORTED_RVA: 0x453dfe4
        protected override void OnInit()
        {
            _cancelled.Changed += OnCancel;
            _auto.Changed += OnAutoChanged;
            CustomNotifyDialog dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<CustomNotifyDialog>("custom_notify");
            dialog.Setup("chat_notify_dialog");
            dialog.AddOnConfirm(OnConfirmClick);
            dialog.Show();
            _overlayShown = true;
        }

        // PORTED_RVA: 0x453e260
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x453e264
        private void OnConfirmClick(bool result)
        {
            if (result)
            {
                Dictionary<string, object> data = new Dictionary<string, object>
                {
                    { "recipe_id", RECIPE_ID }
                };
                _context.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("craft", data));
            }

            Complete();
        }

        // PORTED_RVA: 0x453e3e8
        private void OnAutoChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x453e430
        private void OnCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x453e478
        public override void Update(double deltaTime)
        {
            if (_overlayShown && !_context.ManagerModelView.DialogsModel.OverlayDialogs.IsShow("custom_notify"))
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x453e51c
        protected override void Completed()
        {
            base.Completed();
            _cancelled.Changed -= OnCancel;
            _auto.Changed -= OnAutoChanged;
        }

        // PORTED_RVA: 0x453e6d0
        protected override void Disposed()
        {
        }
    }
}
