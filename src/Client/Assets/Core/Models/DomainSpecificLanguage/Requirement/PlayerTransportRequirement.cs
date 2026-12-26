// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerTransportRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerTransportRequirement : Requirement
    {
        private readonly string _transport;
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4771590
        public PlayerTransportRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
            _transport = descrNode.GetString("transport", "motorcycle");
        }

        // PORTED_RVA: 0x4771790
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(((Player)entity).Transport.Get<TransportModel>(_transport), arguments);
        }
    }
}
