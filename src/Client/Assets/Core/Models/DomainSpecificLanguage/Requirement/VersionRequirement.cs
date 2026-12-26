// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.VersionRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class VersionRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _version;

        // PORTED_RVA: 0x477efec
        public VersionRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _version = global::Extensions.RawNodeExtension.GetString(descrNode, "version", string.Empty);
        }

        // PORTED_RVA: 0x477f09c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Get<global::Assets.Core.Models.Versions.VersionsModel>("versions").Check(_version);
        }
    }
}
