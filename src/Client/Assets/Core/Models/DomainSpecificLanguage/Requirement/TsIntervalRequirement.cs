// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TsIntervalRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TsIntervalRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        public readonly double TsStart;
        public readonly double TsEnd;

        // PORTED_RVA: 0x477ed94
        public TsIntervalRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            TsStart = global::Extensions.RawNodeExtension.GetDouble(descrNode, "ts_start");
            TsEnd = global::Extensions.RawNodeExtension.GetDouble(descrNode, "ts_end");
        }

        // PORTED_RVA: 0x477ee54
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (global::Assets.Core.Manager.GameManager.Instance.TsNow.Now >= TsStart)
            {
                return global::Assets.Core.Manager.GameManager.Instance.TsNow.Now <= TsEnd;
            }
            return false;
        }
    }
}
