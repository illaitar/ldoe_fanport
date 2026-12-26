// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.StatMaxRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class StatMaxRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _stat;

        // PORTED_RVA: 0x4779180
        public string Stat => _stat;

        // PORTED_RVA: 0x4779188
        public StatMaxRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stat = global::Extensions.RawNodeExtension.GetString(descrNode, "stat", string.Empty);
        }

        // PORTED_RVA: 0x4779238
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Resources.LimitedResource stat = entity.Get<global::Assets.Core.Models.Resources.IResourceCollection>("stats").Get<global::Assets.Core.Models.Resources.LimitedResource>(_stat);
            return stat.GetAmount() >= stat.Maximum;
        }
    }
}
