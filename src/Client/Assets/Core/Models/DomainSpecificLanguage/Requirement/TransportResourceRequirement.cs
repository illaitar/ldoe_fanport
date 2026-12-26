// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TransportResourceRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TransportResourceRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _resource;
        private readonly double _amount;

        // PORTED_RVA: 0x477d350
        public string Resource => _resource;

        // PORTED_RVA: 0x477d358
        public TransportResourceRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = global::Extensions.RawNodeExtension.GetString(descrNode, "resource", string.Empty);
            _amount = global::Extensions.RawNodeExtension.GetDouble(descrNode, "amount");
        }

        // PORTED_RVA: 0x477d438
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Get<global::Assets.Core.Models.Resources.IResourceCollection>("resources")[_resource].GetAmount() >= _amount;
        }
    }
}
