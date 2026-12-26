// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SyncVersionAllowRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class SyncVersionAllowRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477ae14
        public SyncVersionAllowRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477ae78
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return global::Assets.Core.Manager.GameManager.Instance.SyncChecker.IsSyncVersionAllow;
        }
    }
}
