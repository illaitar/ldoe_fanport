// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.VignetteNotifyLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class VignetteNotifyLocationAction : LocationActionBase<VignetteNotifyLocationActionDescription>
    {
        private bool _start;
        private double _timer;
        private readonly BattleContext _context;
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x45cd99c
        public VignetteNotifyLocationAction(
            VignetteNotifyLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x45cda74
        protected override void OnInit()
        {
            _character.States.Deactivate("player_stealth");
            _character.States.Deactivate("default");
            _character.States.Activate("busy");
        }

        // PORTED_RVA: 0x45cdc54
        protected override void OnStart()
        {
            DelayLocationActionDescription vignette = _context.References.LocationActions.Get<DelayLocationActionDescription>("vignette");
            _context.LocationModel.Actions.AddAction(new DelayLocationAction<DelayLocationActionDescription>(vignette, _context, _character, _character.CurrentTarget.Item));
            _start = true;
        }

        // PORTED_RVA: 0x45cdd80
        public override void Update(double deltaTime)
        {
            if (!_start)
            {
                return;
            }

            _timer += deltaTime;
            if (_timer < 1.0)
            {
                return;
            }

            _start = false;
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddEntity("character", _context.Player.Character);
            Description.Reward.Award(_context.Player, arguments);
            ShowMessageNotifyDialog dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            dialog.Setup(Description.ContentViewId);
            dialog.AddOnConfirm(OnConfirmClick);
            dialog.Show();
        }

        // PORTED_RVA: 0x45ce000
        private void OnConfirmClick(bool result)
        {
            Complete();
            DelayLocationActionDescription vignetteOut = _context.References.LocationActions.Get<DelayLocationActionDescription>("vignette_out");
            _context.LocationModel.Actions.AddAction(new DelayLocationAction<DelayLocationActionDescription>(vignetteOut, _context, _character, _character.CurrentTarget.Item));
        }

        // PORTED_RVA: 0x45ce140
        protected override void Completed()
        {
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
            base.Completed();
        }

        // PORTED_RVA: 0x45ce2b8
        protected override void Disposed()
        {
        }
    }
}
