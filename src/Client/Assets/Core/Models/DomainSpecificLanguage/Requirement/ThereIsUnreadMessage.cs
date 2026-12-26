// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ThereIsUnreadMessage
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ThereIsUnreadMessage : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477c220
        public ThereIsUnreadMessage(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477c284
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Context.AnalyticsManager.CountMessage > 0;
        }
    }
}
