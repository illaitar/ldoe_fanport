// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerTransportIsBrokenRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerTransportIsBrokenRequirement : Requirement
    {
        private readonly string _transportId;

        // PORTED_RVA: 0x4771428
        public string TransportId => _transportId;

        // PORTED_RVA: 0x4771430
        public PlayerTransportIsBrokenRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", "motorcycle");
        }

        // PORTED_RVA: 0x47714e0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            TransportModel transport = ((Player)entity).Transport.Get<TransportModel>(_transportId);
            return transport.Health.GetAmount() <= transport.Resources["hp_broken_limit"].GetAmount();
        }
    }
}
