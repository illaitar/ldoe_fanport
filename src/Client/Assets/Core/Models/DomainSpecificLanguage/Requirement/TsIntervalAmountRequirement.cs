// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TsIntervalAmountRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TsIntervalAmountRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477ea48
        // PORTED_RVA: 0x477ea50
        public global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount TsStart { get; private set; }

        // PORTED_RVA: 0x477ea58
        // PORTED_RVA: 0x477ea60
        public global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount TsEnd { get; private set; }

        // PORTED_RVA: 0x477ea68
        public TsIntervalAmountRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            TsStart = BuildTyped<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(global::Extensions.RawNodeExtension.GetNode(descrNode, "ts_start"));
            TsEnd = BuildTyped<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(global::Extensions.RawNodeExtension.GetNode(descrNode, "ts_end"));
        }

        // PORTED_RVA: 0x477eb68
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            double tsStart = TsStart.Generate(entity, arguments);
            double tsEnd = TsEnd.Generate(entity, arguments);
            double now = entity.Context.TsNow.Now;
            return now >= tsStart && now <= tsEnd;
        }
    }
}
