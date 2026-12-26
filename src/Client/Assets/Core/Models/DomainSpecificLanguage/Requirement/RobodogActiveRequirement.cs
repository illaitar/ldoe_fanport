// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RobodogActiveRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class RobodogActiveRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x4776bc8
        public RobodogActiveRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4776c2c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Context.Player.RobodogModel.IsActive;
        }
    }
}
