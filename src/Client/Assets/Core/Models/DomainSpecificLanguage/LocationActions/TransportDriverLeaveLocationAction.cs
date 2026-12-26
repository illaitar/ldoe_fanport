// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TransportDriverLeaveLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.States;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TransportDriverLeaveLocationAction : LocationObjectAction<SimpleLocationActionDescription>
    {
        private TransportModel _transport;
        private Characters.Characters _characters;

        public CharacterModel LeavingCharacter
        {
            // PORTED_RVA: 0x45baccc
            get;
            // PORTED_RVA: 0x45bacd4
            set;
        }

        // PORTED_RVA: 0x45bacdc
        public TransportDriverLeaveLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _transport = (TransportModel)owner;
        }

        // PORTED_RVA: 0x45badd8
        protected override void OnInit()
        {
            _characters = _context.LocationModel.Characters;
            LeavingCharacter = _characters.GetItem(_characters.GetIndex(_transport.Driver));
        }

        // PORTED_RVA: 0x45bae94
        protected override void OnStart()
        {
            _transport.Driver.GetProperty<IStates>("states").Activate("leave_location");
            string driverIndex = _characters.GetIndex(_transport.Driver);
            LeavingCharacter = _characters.GetItem(driverIndex);
            _characters.RemoveItem(driverIndex);
            IndexedTransportModels transports = _context.LocationModel.LocationTransports;
            string transportIndex = transports.GetIndex(_transport);
            transports.RemoveItem(transportIndex);
            Complete();
        }

        // PORTED_RVA: 0x45bb0c4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45bb0c8
        protected override void Disposed()
        {
        }
    }
}
