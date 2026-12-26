// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TransportModuleRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TransportModuleRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _stackId;
        private readonly double _amount;

        // PORTED_RVA: 0x477d1f0
        public TransportModuleRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stackId = global::Extensions.RawNodeExtension.GetString(descrNode, "stack_id", string.Empty);
        }

        // PORTED_RVA: 0x477d2a0
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (entity is global::Assets.Core.Models.Transport.TransportModel transport)
            {
                return transport.ModuleBox.ContainsId(_stackId) || string.IsNullOrEmpty(_stackId);
            }
            return false;
        }
    }
}
