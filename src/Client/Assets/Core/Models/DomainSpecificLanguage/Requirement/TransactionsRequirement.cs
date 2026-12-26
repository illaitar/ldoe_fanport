// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TransactionsRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TransactionsRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477d02c
        public TransactionsRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477d090
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return ((global::Assets.Core.Models.Users.Player)entity).TransactionsCount > 0;
        }
    }
}
