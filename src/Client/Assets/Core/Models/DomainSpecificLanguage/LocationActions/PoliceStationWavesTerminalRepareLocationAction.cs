// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PoliceStationWavesTerminalRepareLocationAction
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PoliceStationWavesTerminalRepareLocationAction : LocationActionBase<ActionLocationActionDescription>
    {
        private readonly CharacterModel _character;
        private readonly BattleContext _context;
        private readonly ILocationObject _target;
        private readonly IState _cancelled;
        private readonly IState _auto;
        private readonly IActionDescription _action;

        // PORTED_RVA: 0x458ce70
        public PoliceStationWavesTerminalRepareLocationAction(ActionLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _context = context;
            _character = (CharacterModel)owner;
            _cancelled = _character.States["cancel_action"];
            _auto = _character.States["auto"];
            _action = _context.References.Actions[Description.ActionId];
        }

        // PORTED_RVA: 0x458d10c
        protected override void OnInit()
        {
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());

            ActionStacksPayDialogController dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ActionStacksPayDialogController>("action_stacks_pay");
            dialog.Setup(_character, _action, "police_station_waves_terminal_repare");
            dialog.AddOnConfirm(OnConfirmClick);
            dialog.Show();

            _cancelled.Changed += OnCancel;
            _auto.Changed += OnAutoChanged;
            _character.States.Deactivate("player_stealth");
            _character.States.Activate("busy");
            _character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x458d768
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x458d76c
        private void OnConfirmClick(bool result)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", _context.LocationModel);
            if (result && _action.Check(_context.Player, arguments))
            {
                _action.Make(_context.Player, arguments);
            }

            Complete();
        }

        // PORTED_RVA: 0x458d92c
        private void OnAutoChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x458d974
        private void OnCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x458d9bc
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x458d9c0
        protected override void Completed()
        {
            base.Completed();
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
            _cancelled.Changed -= OnCancel;
            _auto.Changed -= OnAutoChanged;
            if (_context.ManagerModelView.DialogsModel.OverlayDialogs.IsShow("action_stacks_pay"))
            {
                _context.ManagerModelView.DialogsModel.OverlayDialogs.Hide("action_stacks_pay");
            }
        }

        // PORTED_RVA: 0x458dd1c
        protected override void Disposed()
        {
        }
    }
}
