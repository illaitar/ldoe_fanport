// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlayerDriverLeaveLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.States;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlayerDriverLeaveLocationAction : LocationObjectAction<PlayerLeaveLocationActionDescription>
    {
        private TransportModel _transport;

        public TransportModel Transport
        {
            // PORTED_RVA: 0x458c0e4
            get => _transport;
        }

        public CharacterModel LeavingCharacter
        {
            // PORTED_RVA: 0x458c0ec
            get => _transport.Driver;
        }

        // PORTED_RVA: 0x458c104
        public PlayerDriverLeaveLocationAction(PlayerLeaveLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _transport = (TransportModel)owner;
        }

        // PORTED_RVA: 0x458c200
        protected override void OnInit()
        {
            ResetStates();
            CharacterLeaveReward();
            LeaveLocationToGlobalMap();
        }

        // PORTED_RVA: 0x458c220
        private void ResetStates()
        {
            if (_transport.Driver.States["drive"].Activated && _transport.HasFuel())
            {
                LdoePlayerPrefs.SetInt("drive_transport", 1);
                _context.Player.Transport.SetCurrent(_transport);
            }

            _transport.Driver.States.Deactivate("stun_resist");
            _transport.Driver.States.Deactivate("indirect_transport_control");
            _transport.Driver.States.Deactivate("drive");
            _transport.Driver.States.Deactivate("drive_atv");
            _transport.Driver.States.Deactivate("drive_motorcycle");
            _transport.Driver.States.Deactivate("push_bike");
            _transport.Driver.SetTransport(null);
        }

        // PORTED_RVA: 0x458c640
        private void LeaveLocationToGlobalMap()
        {
            _transport.ResetDriver();
            _context.LocationModel.StopOnLeave();
            _context.Player.GlobalMapMovement.SetToGlobalMap();
        }

        // PORTED_RVA: 0x458c52c
        private void CharacterLeaveReward()
        {
            _transport.Ride();
            _transport.Driver.GetProperty<IStates>("states").Activate("leave_location");
        }

        // PORTED_RVA: 0x458c698
        public override void Update(double deltaTime)
        {
            Complete();
        }

        // PORTED_RVA: 0x458c6e0
        protected override void Disposed()
        {
        }
    }
}
