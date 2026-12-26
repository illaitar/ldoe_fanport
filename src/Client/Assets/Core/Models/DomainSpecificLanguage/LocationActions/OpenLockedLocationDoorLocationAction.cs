// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenLockedLocationDoorLocationAction
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenLockedLocationDoorLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly string _triggerId;
        private readonly BattleContext _context;
        private readonly IPrice _price;
        private readonly CharacterModel _character;
        private readonly ILocationObject _target;
        private readonly IState _cancelled;
        private readonly IState _auto;

        // PORTED_RVA: 0x4580ad8
        public OpenLockedLocationDoorLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _context = context;
            _character = (CharacterModel)owner;
            _triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            string priceId = target.GetProperty<IPrimitiveProperty<string>>("price_id").Value;
            _price = _context.References.Prices[priceId].Price;
            _cancelled = _character.States["cancel_action"];
            _auto = _character.States["auto"];
        }

        // PORTED_RVA: 0x4580ff0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4580ff4
        protected override void OnStart()
        {
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());

            ActionStacksPayDialogController dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ActionStacksPayDialogController>("action_stacks_pay");
            if (!dialog.CanBeUsed)
            {
                Complete();
                return;
            }

            dialog.Setup(_character, _price, "open_locked_location_door", string.Empty, true, false, false);
            dialog.AddOnConfirm(OnConfirmClick);
            dialog.Show();

            _cancelled.Changed += OnCancel;
            _auto.Changed += OnAutoChanged;
            _character.States.Deactivate("player_stealth");
            _character.States.Activate("busy");
            _character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x45816b0
        private void OnConfirmClick(bool result)
        {
            if (result && _price.Check(_context.Player))
            {
                _price.Pay(_context.Player);
                _context.LocationModel.SetTrigger(_triggerId, true);
            }

            Complete();
        }

        // PORTED_RVA: 0x4581840
        private void OnAutoChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4581888
        private void OnCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45818d0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45818d4
        protected override void Completed()
        {
            base.Completed();
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
            _cancelled.Changed -= OnCancel;
            _auto.Changed -= OnAutoChanged;
            _context.ManagerModelView.DialogsModel.OverlayDialogs.Hide("action_stacks_pay");
        }

        // PORTED_RVA: 0x4581bec
        protected override void Disposed()
        {
        }
    }
}
