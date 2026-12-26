// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TransportRideRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TransportRideRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _transportId;

        // PORTED_RVA: 0x477d618
        public TransportRideRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = global::Extensions.RawNodeExtension.GetString(descrNode, "transport_id", string.Empty);
        }

        // PORTED_RVA: 0x477d6c8
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Transport.TransportModel transport = ((global::Assets.Core.Models.Users.Player)entity).Transport.GetGlobalMapTransport();
            if (transport == null)
            {
                return false;
            }
            return string.IsNullOrEmpty(_transportId) || transport.TransportDescription.Id == _transportId;
        }
    }
}
