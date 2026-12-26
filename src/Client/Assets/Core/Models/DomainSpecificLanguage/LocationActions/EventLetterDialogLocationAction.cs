// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.EventLetterDialogLocationAction
using Assets.Core.Game.Dialogs.EventLetter;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class EventLetterDialogLocationAction : LocationActionBase<EventLetterDialogLocationActionDescription>
    {
        private BattleContext _context;
        private readonly CharacterModel _character;
        private EventLetterDialog _dialog;

        // PORTED_RVA: 0x4557b64
        public EventLetterDialogLocationAction(EventLetterDialogLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4557c3c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4557c40
        protected override void OnStart()
        {
            _character.States.Deactivate("default");
            _character.States.Activate("busy");
            _dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<EventLetterDialog>("event_letter");
            if (!_dialog.CanBeUsed)
            {
                _dialog.Blocked = false;
                Complete();
                return;
            }
            _dialog.Setup("event_letter");
            _dialog.DialogHidden += OnDialogHidden;
            _dialog.Show();
        }

        // PORTED_RVA: 0x4557ecc
        private void OnDialogHidden()
        {
            Complete();
        }

        // PORTED_RVA: 0x4557f14
        public override void Update(double deltaTime)
        {
            _character.ChangeSpeed(0f);
            _character.ClearDpadSpeed();
        }

        // PORTED_RVA: 0x4557f48
        protected override void Completed()
        {
            base.Completed();
            if (_dialog != null)
            {
                _dialog.DialogHidden -= OnDialogHidden;
            }
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
        }

        // PORTED_RVA: 0x4558158
        protected override void Disposed()
        {
        }
    }
}
