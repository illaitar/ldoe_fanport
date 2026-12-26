// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SyncAllowRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class SyncAllowRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x4779e2c
        public SyncAllowRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4779e90
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return global::Assets.Core.Manager.GameManager.Instance.SyncChecker.IsSyncAllow;
        }
    }
}
