// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SyncReferencesVersionAllowRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class SyncReferencesVersionAllowRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477a7dc
        public SyncReferencesVersionAllowRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477a840
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return global::Assets.Core.Manager.GameManager.Instance.SyncChecker.IsSyncReferencesVersionAllow;
        }
    }
}
